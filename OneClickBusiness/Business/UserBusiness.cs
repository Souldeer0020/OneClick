using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Common;

namespace OneClickBusiness.Business
{
    public class UserBusiness : BaseService
    {
        Functions d;
        public UserBusiness(UnitOfWork uow) : base(uow)
        {
            d = new Functions(uow.db);
        }

        public int GetNextNo()
        {
            return (Db.tbl_users
                .Where(p => p.SysK == SysK && p.IsDeleted != true)
                .Max(p => (int?)p.No) ?? 0) + 1;
        }

        public async Task<PagedResponse<UserVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_users.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.user_name.Contains(search) || p.user_username.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("user_name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("user_username", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Email", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("user_email", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_branches.branch_name);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.No);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new UserVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.user_name,
                    UserName = p.user_username,
                    Email = p.user_email,
                    BranchName = p.tbl_branches.branch_name,
                    Authourized = p.Authourized ?? false,
                    IsAdmin = p.Is_Admin ?? false
                }).ToListAsync();

            return PagedResponse<UserVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<UserVM> GetByIdAsync(string id)
        {
            var result = await Db.tbl_users.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new UserVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.user_name,
                    UserName = p.user_username,
                    Email = p.user_email,
                    BranchId = p.branch_id,
                    Password = p.user_password,
                    BranchName = p.tbl_branches.branch_name,
                    Authourized = p.Authourized ?? false,
                    IsAdmin = p.Is_Admin ?? false
                }).FirstOrDefaultAsync();

            if (result == null)
                throw new NotFoundException(Messages.UserNotFound);

            return result;
        }

        public async Task<bool> AddEditUserAsync(UserDTO dto, string id = null)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.DataRequired);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_users obj;
                    bool isEdit = !string.IsNullOrEmpty(id);

                    if (isEdit)
                    {
                        obj = await Db.tbl_users.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);
                        if (obj == null)
                            throw new NotFoundException(Messages.UserNotFound);

                        if (await ExistsByNameAsync(dto.Name, id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        if (await ExistsByUsernameAsync(dto.username, id))
                            throw new ConflictException(Messages.UsernameAlreadyExists);

                        obj.user_name = dto.Name;
                        obj.user_username = dto.username;
                        obj.user_email = dto.Email;
                        if (dto.IsNewPassword)
                            obj.user_password = Functions.Encrypt(dto.Pass);
                        obj.branch_id = dto.BranchId;
                        obj.LastActionUserId = UserId;
                        obj.LastModifiedDate = DateTime.Now;
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.Name))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        if (await ExistsByUsernameAsync(dto.username))
                            throw new ConflictException(Messages.UsernameAlreadyExists);
                        
                        obj = new tbl_users
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = GetNextNo(),
                            user_name = dto.Name,
                            user_username = dto.username,
                            user_email = dto.Email,
                            branch_id = dto.BranchId,
                            user_password = Functions.Encrypt(dto.Pass),
                            Authourized = true,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            SysK = SysK,
                            CreatedDate = DateTime.Now,
                            Is_SuperAdmin = false,
                            Is_Admin = false,
                        };
                        Db.tbl_users.Add(obj);
                    }

                    // ===== ServerChange =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // بعد الـ commit: إرسال ServerChange
                    ServerChanges.SaveServerChanges(serverChange);

                    // بعد الـ commit: تسجيل اللوج
                    d.InsertIntoLog(
                        "tbl_users",
                        "سجل المستخدمين",
                        isEdit ? "تعديل" : "إضافة",
                        $"{(isEdit ? "تعديل" : "إضافة")} بيانات المستخدم باسم {obj.user_name}",
                        null,
                        null,
                        obj.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteUserAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var obj = await Db.tbl_users
                        .FirstOrDefaultAsync(p =>
                            p.Id == id &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (obj == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    if (obj.Is_SuperAdmin ?? false)
                        throw new ConflictException(Messages.CannotDeleteSystemUser);

                    if (await Db.tbl_casher_sessions.AnyAsync(p => p.Casher_Id == obj.Id && p.SysK == SysK && p.IsDeleted != true))
                        throw new ConflictException(Messages.UserCannotDeleteHasSessions);

                    // ===== حذف منطقي =====
                    obj.Authourized = false;
                    obj.IsDeleted = true;
                    obj.LastModifiedDate = DateTime.Now;
                    obj.LastActionUserId = UserId;

                    // ===== ServerChange =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();

                    // Commit بعد التأكيد
                    tr.Commit();

                    // بعد الـ commit: إرسال ServerChange
                    ServerChanges.SaveServerChanges(serverChange);

                    // بعد الـ commit: تسجيل اللوج
                    d.InsertIntoLog(
                        "tbl_users",
                        "سجل المستخدمين",
                        "حذف",
                        $"تم حذف المستخدم باسم {obj.user_name}",
                        null,
                        null,
                        obj.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_users
                .AnyAsync(p => p.user_name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        private async Task<bool> ExistsByUsernameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_users
                .AnyAsync(p => p.user_username == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        public async Task<bool> GrantAdmin(string id)
        {

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var user = await Db.tbl_users.FirstOrDefaultAsync(u =>
                        u.Id == id && u.IsDeleted != true && u.SysK == SysK);

                    if (user == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    user.Is_Admin = true;
                    user.LastActionUserId = UserId;
                    user.LastModifiedDate = DateTime.Now;

                    string encId = Functions.Encrypt(id);

                    var admin = await Db.tbl_admin.FirstOrDefaultAsync(p =>
                        p.UserId == encId && p.SysK == SysK && p.IsDeleted != true);

                    string adminId;

                    if (admin != null)
                    {
                        admin.IsDeleted = false;
                        admin.LastActionUserId = UserId;
                        admin.LastModifiedDate = DateTime.Now;

                        adminId = admin.Id;
                    }
                    else
                    {
                        var newAdmin = new tbl_admin()
                        {
                            Id = Guid.NewGuid().ToString(),
                            UserId = encId,
                            IsDeleted = false,
                            InsertDate = DateTime.Now,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        Db.tbl_admin.Add(newAdmin);

                        adminId = newAdmin.Id;
                    }

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // ServerChange tbl_users
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", user.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // ServerChange tbl_admin
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = admin == null ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_admin",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", adminId)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    d.InsertIntoLog(
                        "tbl_users",
                        "تعيين المستخدم كمسئول",
                        "تعيين كمسئول",
                        "تم تعيين المستخدم رقم " + user.No +
                        " كمسئول. اسم المستخدم: " + user.user_name,
                        null,
                        null,
                        user.Id,
                        UserId,
                        null,
                        Uow.SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw;
                }
            }
        }

        public async Task<bool> RevokeAdmin(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var user = await Db.tbl_users.FirstOrDefaultAsync(u =>
                        u.Id == id && u.IsDeleted != true && u.SysK == SysK);

                    if (user == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    user.Is_Admin = false;
                    user.LastActionUserId = UserId;
                    user.LastModifiedDate = DateTime.Now;

                    string encId = Functions.Encrypt(id);

                    var admin = await Db.tbl_admin.FirstOrDefaultAsync(p =>
                        p.UserId == encId && p.IsDeleted != true && p.SysK == SysK);

                    if (admin != null)
                    {
                        admin.IsDeleted = true;
                        admin.LastActionUserId = UserId;
                        admin.LastModifiedDate = DateTime.Now;
                    }

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // ServerChange tbl_users
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", user.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // ServerChange tbl_admin
                    if (admin != null)
                    {
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_admin",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", admin.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    d.InsertIntoLog(
                        "tbl_users",
                        "الغاء تعيين المستخدم كمسئول",
                        "الغاء تعيين كمسئول",
                        "الغاء تعيين كمسئول للمستخدم رقم " +
                        user.No + " اسم المستخدم هو " + user.user_name,
                        null,
                        null,
                        user.Id,
                        UserId,
                        null,
                        Uow.SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw;
                }
            }
        }

        public async Task<bool> GrantAccess(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var user = await Db.tbl_users.FirstOrDefaultAsync(u =>
                        u.Id == id && u.IsDeleted != true && u.SysK == SysK);

                    if (user == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    user.Authourized = true;
                    user.LastActionUserId = UserId;
                    user.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // ServerChange
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", user.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // Log
                    d.InsertIntoLog(
                        "tbl_users",
                        "تفعيل سماحية الدخول للمستخدم",
                        "تفعيل سماحية الدخول",
                        "تم تفعيل سماحية الدخول للمستخدم رقم " +
                        user.No + " اسم المستخدم هو " + user.user_name,
                        null,
                        null,
                        user.Id,
                        UserId,
                        null,
                        Uow.SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw;
                }
            }
        }

        public async Task<bool> RevokeAccess(string id)

        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var user = await Db.tbl_users.FirstOrDefaultAsync(u =>
                        u.Id == id && u.IsDeleted != true && u.SysK == SysK);

                    if (user == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    user.Authourized = false;
                    user.LastActionUserId = UserId;
                    user.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // ServerChange
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", user.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // Log
                    d.InsertIntoLog(
                        "tbl_users",
                        "الغاء تفعيل سماحية الدخول للمستخدم",
                        "الغاء تفعيل سماحية الدخول",
                        "تم الغاء سماحية الدخول للمستخدم رقم " +
                        user.No + " اسم المستخدم هو " + user.user_name,
                        null,
                        null,
                        user.Id,
                        UserId,
                        null,
                        Uow.SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw;
                }
            }
        }

        public async Task<PagedResponse<UserPermissionsVM>> GetAllUserPermissionsAsync(PaginationDTO dto, string userId)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var user = await Db.tbl_users
                .Where(u => u.Id == userId && u.IsDeleted != true && u.SysK == SysK)
                .AsNoTracking()
                .Select(u => new
                {
                    u.Id,
                    u.Is_Admin,
                    u.user_name
                })
                .FirstOrDefaultAsync();

            if (user == null)
                return PagedResponse<UserPermissionsVM>.Create(null, dto.Page, dto.PageSize, 0);

            var query =
                from perm in Db.Permissions
                where (perm.IsDeleted != true || perm.IsDeleted == null)
                      && perm.SysK == SysK
                select new
                {
                    PermissionId = perm.Id,
                    PermissionName = perm.Name,
                    PermissionNameEn = perm.NameEn,
                    PermissionGroupName = perm.PermissionGroup.Name,
                    PermissionGroupNameEn = perm.PermissionGroup.NameEn,
                    GroupId = perm.GroupId,
                    OrderNo = perm.OrderNo,
                    HasPermission =
                        user.Is_Admin == true ||
                        Db.UsersPermissions.Any(up =>
                            up.PermissionID == perm.Id &&
                            up.UserId == user.Id &&
                            up.SysK == SysK &&
                            (up.IsDeleted != true || up.IsDeleted == null))
                };

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                var search = dto.Search.Trim();

                query = query.Where(x =>
                    x.PermissionName.Contains(search) ||
                    x.PermissionGroupName.Contains(search) ||
                    x.PermissionNameEn.Contains(search) ||
                    x.PermissionGroupNameEn.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            var dataList = await query
                .OrderBy(x => x.GroupId)
                .ThenBy(x => x.OrderNo)
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(x => new
                {
                    x.PermissionId,
                    x.PermissionName,
                    x.PermissionNameEn,
                    x.PermissionGroupName,
                    x.PermissionGroupNameEn,
                    x.HasPermission,
                    x.GroupId,
                    x.OrderNo
                })
                .ToListAsync();

            var data = dataList
                .Select(x => new UserPermissionsVM
                {
                    Id = x.PermissionId,
                    No = x.OrderNo ?? 1,
                    UserName = user.user_name,
                    PermissionGroupName = x.PermissionGroupName.GetLocalized(x.PermissionGroupNameEn),
                    PermissionName = x.PermissionName.GetLocalized(x.PermissionNameEn),
                    HasPermission = x.HasPermission,
                    GroupId = x.GroupId
                })
                .ToList();

            return PagedResponse<UserPermissionsVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<List<PermissionGroupVM>> GetUserPermissionGroups(string userId)
        {
            var user = await Db.tbl_users
                .Where(u => u.Id == userId && u.IsDeleted != true && u.SysK == SysK)
                .AsNoTracking()
                .Select(u => new { u.Id, u.Is_Admin })
                .FirstOrDefaultAsync();

            if (user == null)
                return new List<PermissionGroupVM>();

            var permissions = await (
                from perm in Db.Permissions.AsNoTracking()
                where (perm.IsDeleted != true || perm.IsDeleted == null)
                      && perm.SysK == SysK
                orderby perm.GroupId, perm.OrderNo
                select new
                {
                    Id = perm.Id,
                    Name = perm.Name,
                    NameEn = perm.NameEn,
                    GroupId = perm.GroupId,
                    GroupName = perm.PermissionGroup.Name,
                    GroupNameEn = perm.PermissionGroup.NameEn,
                    HasPermission =
                        user.Is_Admin == true ||
                        Db.UsersPermissions.Any(up =>
                            up.PermissionID == perm.Id &&
                            up.UserId == user.Id &&
                            up.SysK == SysK &&
                            (up.IsDeleted != true || up.IsDeleted == null))
                })
                .ToListAsync();

            var result = permissions
                .Select((x, index) => new
                {
                    x.GroupId,
                    GroupName = x.GroupName.GetLocalized(x.GroupNameEn),
                    Permission = new PermissionItemVM
                    {
                        Id = x.Id,
                        No = index + 1,
                        PermissionName = x.Name.GetLocalized(x.NameEn),
                        HasPermission = x.HasPermission
                    }
                })
                .GroupBy(x => new { x.GroupId, x.GroupName })
                .Select(g => new PermissionGroupVM
                {
                    GroupId = g.Key.GroupId,
                    GroupName = g.Key.GroupName,
                    Permissions = g.Select(x => x.Permission).ToList()
                })
                .ToList();

            return result;
        }

        public async Task<bool> AssignUserPermissionsAsync(List<UserPermissionDto> permissions, string userId)
        {
            if (permissions == null || !permissions.Any())
                return false;

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var user = await Db.tbl_users.FirstOrDefaultAsync(u =>
                        u.Id == userId &&
                        u.IsDeleted != true &&
                        u.SysK == SysK);

                    if (user == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    var existingPermissions = await Db.UsersPermissions
                        .Where(p =>
                            p.UserId == userId &&
                            p.SysK == SysK)
                        .ToListAsync();

                    int nextId = (await Db.UsersPermissions
                        .Where(p => p.SysK == SysK)
                        .MaxAsync(p => (int?)p.Id) ?? 0) + 1;

                    var serverChanges = new List<ServerChangeDTO>();

                    foreach (var item in permissions)
                    {
                        var perm = existingPermissions.FirstOrDefault(p =>
                            p.PermissionID == item.PermissionId);

                        if (item.HasPermission)
                        {
                            if (perm == null)
                            {
                                var newPermission = new UsersPermission
                                {
                                    Id = nextId++,
                                    UserId = userId,
                                    PermissionID = item.PermissionId,
                                    IsDeleted = false,
                                    CreatedDate = DateTime.Now,
                                    CreatedUserId = UserId,
                                    SysK = SysK
                                };

                                Db.UsersPermissions.Add(newPermission);

                                serverChanges.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "UsersPermissions",
                                    keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", newPermission.Id.ToString())
                            },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                            else if (perm.IsDeleted == true)
                            {
                                perm.IsDeleted = false;
                                perm.LastModifiedDate = DateTime.Now;
                                perm.LastActionUserId = UserId;

                                serverChanges.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "UsersPermissions",
                                    keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", perm.Id.ToString())
                            },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }
                        else
                        {
                            if (perm != null && perm.IsDeleted != true)
                            {
                                perm.IsDeleted = true;
                                perm.LastModifiedDate = DateTime.Now;
                                perm.LastActionUserId = UserId;

                                serverChanges.Add(new ServerChangeDTO
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "UsersPermissions",
                                    keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", perm.Id.ToString())
                            },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }
                    }

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    foreach (var change in serverChanges)
                    {
                        ServerChanges.SaveServerChanges(change);
                    }

                    d.InsertIntoLog(
                        "UsersPermissions",
                        "صلاحيات المستخدمين",
                        "تعديل",
                        "تم تعديل صلاحيات المستخدم " + user.user_name,
                        null,
                        null,
                        user.Id,
                        UserId,
                        null,
                        SysK);

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> ChangeCommandsPasswordAsync(string userId, CommandPasswordDTO dto)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var currentUser = await Db.tbl_users.FirstOrDefaultAsync(p =>
                        p.Id == UserId &&
                        p.IsDeleted != true &&
                        p.SysK == SysK);

                    if (currentUser == null)
                        throw new BadRequestException(Messages.NoPermission);

                    var user = await Db.tbl_users.FirstOrDefaultAsync(p =>
                        p.Id == userId &&
                        p.IsDeleted != true &&
                        p.SysK == SysK);

                    if (user == null)
                        throw new NotFoundException(Messages.UserNotFound);

                    if (user.Is_Admin != true)
                        throw new BadRequestException(Messages.UserMustBeResponsible);

                    // Super Admin يمكنه التغيير مباشرة
                    if (currentUser.Is_SuperAdmin == true)
                    {
                    }
                    else if (currentUser.Is_Admin == true && currentUser.Id == userId)
                    {
                        // لو يوجد كلمة مرور حالية يجب التحقق منها
                        if (!string.IsNullOrEmpty(user.CommandsPassword))
                        {
                            string oldPass = Functions.Encrypt(dto.OldPassword);

                            if (user.CommandsPassword != oldPass)
                                throw new BadRequestException(Messages.InvalidPassword);
                        }
                    }
                    else
                    {
                        throw new BadRequestException(Messages.NoPermission);
                    }

                    user.LastActionUserId = UserId;
                    user.LastModifiedDate = DateTime.Now;
                    user.CommandsPassword = string.IsNullOrWhiteSpace(dto.Password)
                        ? null
                        : Functions.Encrypt(dto.Password);

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // Server Change
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_users",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", user.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    // Log
                    d.InsertIntoLog(
                        "tbl_users",
                        "تغيير كلمة السر",
                        "تغيير كلمة سر المستخدم",
                        "تم تغيير كلمة سر الأوامر للمستخدم رقم " +
                        user.No + " اسم المستخدم هو " + user.user_name,
                        null,
                        null,
                        user.Id,
                        UserId,
                        null,
                        Uow.SysK);

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> HasCommandPassword(string userId)
        {
            return await Db.tbl_users
                .AnyAsync(p => p.Id == userId &&
                               p.CommandsPassword != null &&
                               p.IsDeleted != true &&
                               p.SysK == SysK);
        }

        public bool IsAdmin(string userId)
        {
            string USerIdEncyripted = Helper.Encrypt(userId);
            bool admin = Db.tbl_admin.Where(p => p.IsDeleted != true).Select(x => x.UserId).Any(p => p == USerIdEncyripted);
            return admin;
        }

    }
}
