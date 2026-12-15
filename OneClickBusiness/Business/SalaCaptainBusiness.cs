using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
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

namespace OneClickBusiness.Business
{
    public class SalaCaptainBusiness : BaseService
    {
        Functions f;

        public SalaCaptainBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<SalaCaptainVM>> GetAllAsync(PaginationDTO dto, SalaCaptainSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new SalaCaptainSM();

            var query = Db.tbl_SalaCaptain.Where(u => u.IsDeleted != true && u.SysK == SysK);

            #region Filter
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.sc_Name.Contains(search) ||
                                         p.sc_Phone1.Contains(search) ||
                                         p.sc_Phone2.Contains(search) ||
                                         p.sc_Address.Contains(search));
            }

            if (sm.NoFrom != null)
                query = query.Where(o => o.Number >= sm.NoFrom);

            if (sm.NoTo != null)
                query = query.Where(o => o.Number <= sm.NoTo);

            if (sm.BranchId.HasValue)
            {
                query = query.Where(p => p.BranchId == sm.BranchId.Value);
            }

            if (!string.IsNullOrEmpty(sm.Phone))
                query = query.Where(o => o.sc_Phone1.Contains(sm.Phone) || o.sc_Phone2.Contains(sm.Phone));
            #endregion

            var totalCounts = await query.CountAsync();

            // 1. بناء الاستعلام والـ Join والـ Projection أولاً
            var projectedQueryable = from p in query
                                     join t in Db.TablesCategories
                                         on p.RelatedSalaId equals t.Id into pt
                                     from t in pt.DefaultIfEmpty()
                                     where t == null || (t.IsDeleted != true && t.SysK == SysK)
                                     select new SalaCaptainVM
                                     {
                                         Id = p.Id,
                                         No = p.Number,
                                         HallId = t != null ? t.Id : null,
                                         HallName = t != null ? t.Name : null,
                                         SalaCaptainName = p.sc_Name,
                                         Phone1 = p.sc_Phone1,
                                         Phone2 = p.sc_Phone2,
                                         Address = p.sc_Address,
                                         BirthDate = p.sc_BirthDate.ToString(),
                                         Available = p.Availabe ?? false,
                                         Default = p.Default ?? false,
                                         Image = p.sc_image,
                                         IdImage = p.sc_idImage,
                                         WarrantyIdNumber = p.sc_warrantyidNumber,
                                         IdNumber = p.sc_idNumber,
                                         BranchId = p.BranchId,
                                         BranchName = p.tbl_branches.branch_name
                                     };

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    projectedQueryable = sortingDto.Dir ? projectedQueryable.OrderBy(x => x.No) : projectedQueryable.OrderByDescending(x => x.No);
                }
                else if (sortingDto.ColumnName.Equals("SalaCaptainName", StringComparison.OrdinalIgnoreCase))
                {
                    projectedQueryable = sortingDto.Dir ? projectedQueryable.OrderBy(x => x.SalaCaptainName) : projectedQueryable.OrderByDescending(x => x.SalaCaptainName);
                }
                else if (sortingDto.ColumnName.Equals("Phone1", StringComparison.OrdinalIgnoreCase))
                {
                    projectedQueryable = sortingDto.Dir ? projectedQueryable.OrderBy(x => x.Phone1) : projectedQueryable.OrderByDescending(x => x.Phone1);
                }
                else
                {
                    projectedQueryable = projectedQueryable.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                projectedQueryable = projectedQueryable.OrderByDescending(x => x.No);
            }

            // 3. تطبيق الـ Skip والـ Take وجلب النتائج
            var projectedQuery = await projectedQueryable
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            return PagedResponse<SalaCaptainVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<SalaCaptainDetailsVM> GetByIdAsync(string id)
        {
            var query = await (
                from p in Db.tbl_SalaCaptain
                join h in Db.TablesCategories.Where(x => x.SysK == SysK && x.IsDeleted != true)
                    on p.RelatedSalaId equals h.Id into hallJoin
                from h in hallJoin.DefaultIfEmpty()

                where p.Id == id && p.IsDeleted != true && p.SysK == SysK

                select new SalaCaptainDetailsVM
                {
                    Id = p.Id,
                    No = p.Number,
                    SalaCaptainName = p.sc_Name,
                    Phone1 = p.sc_Phone1 != null ? p.sc_Phone1.Trim() : "",
                    Phone2 = p.sc_Phone2 != null ? p.sc_Phone2.Trim() : "",
                    Address = p.sc_Address,
                    BirthDate = p.sc_BirthDate.ToString(),
                    Available = p.Availabe ?? false,
                    Default = p.Default ?? false,
                    Image = p.sc_image,
                    IdImage = p.sc_idImage,
                    WarrantyIdNumber = p.sc_warrantyidNumber,
                    IdNumber = p.sc_idNumber,
                    HallId = h.Id,
                    HallName = h.Name,
                    BranchId = p.BranchId
                }
            ).FirstOrDefaultAsync();

            if (query == null)
                throw new NotFoundException(Messages.ItemNotFound);

            return query;
        }

        public int GetNextCaptainNo(int? branchId = null)
        {
            var query = Db.tbl_SalaCaptain.Where(x => x.SysK == SysK && x.IsDeleted != true);

            if (branchId != null)
                query = query.Where(x => x.BranchId == branchId);

            var max = query.Select(x => (int?)x.Number).Max();

            return (max ?? 0) + 1;
        }

        public async Task<bool> AddEditSalaCaptainAsync(string id, SalaCaptainDTO dto, bool isMobile = false)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_SalaCaptain entity;

                    bool isEdit = !string.IsNullOrEmpty(id);

                    if (isEdit)
                    {
                        if (await ExistsByNameAsync(dto.SalaCaptainName, id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        entity = await Db.tbl_SalaCaptain.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK);
                        if (entity == null) return false; // لو مش موجود
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.SalaCaptainName))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        entity = new tbl_SalaCaptain
                        {
                            Number = GetNextCaptainNo(),
                            Id = Guid.NewGuid().ToString(),
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId, // معرف المستخدم الحالي
                            Availabe = false,
                            SysK = SysK
                        };
                        Db.tbl_SalaCaptain.Add(entity);
                    }

                    if (isMobile)
                        entity.Default = dto.Default ?? false;
                    // ===== تحديث الحقول من DTO =====
                    entity.sc_Name = dto.SalaCaptainName;
                    entity.sc_Phone1 = dto.Phone1;
                    entity.sc_Phone2 = dto.Phone2;
                    entity.sc_Address = dto.Address;
                    entity.sc_BirthDate = dto.BirthDate;
                    entity.sc_idNumber = dto.IdNumber;
                    entity.RelatedSalaId = dto.TableCategoryId;
                    entity.sc_warrantyidNumber = dto.WarrantyIdNumber;
                    entity.sc_image = dto.Image;
                    entity.sc_idImage = dto.IdImage;
                    entity.LastModifiedDate = DateTime.Now;
                    entity.LastActionUserId = UserId;
                    entity.Availabe = true;
                    entity.BranchId = dto.BranchId;
                    // ===== إنشاء ServerChanges =====
                    var serverChanges = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_SalaCaptain",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", entity.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK

                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ===== Insert Log بعد commit =====
                    f.InsertIntoLog(
                        "tbl_SalaCaptain",
                        "شاشة الكباتن",
                        isEdit ? "تعديل" : "إضافة",
                        $"تم {(isEdit ? "تعديل" : "إضافة")} بيانات الكابتن {entity.sc_Name}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // إرسال ServerChanges بعد التأكيد
                    ServerChanges.SaveServerChanges(serverChanges);

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    string errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    string fullStackTrace = ex.StackTrace;

                    throw;
                }
            } // نهاية الـ using
        }
        
        public async Task<bool> DeleteAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var obj = await Db.tbl_SalaCaptain
                        .FirstOrDefaultAsync(p =>
                            p.Id == id &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (obj == null)
                        throw new BadRequestException(Messages.ItemNotFound);
                 
                    if (await HasRelatedBillAsync(id))
                        throw new ConflictException(Messages.CannotDeleteCaptainWithInvoices);
                    // ===== تحديث الحقول للحذف =====
                    obj.IsDeleted = true;
                    obj.LastModifiedDate = DateTime.Now;
                    obj.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    // ===== Commit الترانزاكشن =====
                    tr.Commit();

                    // ===== Insert Log بعد التأكيد =====
                    f.InsertIntoLog(
                        "tbl_SalaCaptain",
                        "شاشة الكباتن",
                        "حذف",
                        $"تم حذف بيانات الكابتن {obj.sc_Name}",
                        null,
                        null,
                        obj.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== حفظ ServerChange بعد التأكيد =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_SalaCaptain",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    // استخراج تفاصيل الخطأ الداخلي (InnerException) إن وجد
                    string errorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    string fullStackTrace = ex.StackTrace;

                    throw; 
                }
            }
        }

        public async Task ToggleCaptainAvailabilityAsync(List<string> captainIds)
        {
            var captains = await Db.tbl_SalaCaptain
                .Where(d => captainIds.Contains(d.Id) && d.SysK == SysK && d.IsDeleted != true)
                .ToListAsync();

            foreach (var captain in captains)
            {
                captain.Availabe = !(captain.Availabe ?? false);
                captain.LastModifiedDate = DateTime.Now;
                captain.LastActionUserId = UserId;
            }

            await Db.SaveChangesAsync();
            foreach (var d in captains)
            {
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerChanges.ServerAction.Update,
                    tableName = "tbl_SalaCaptain",
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = Uow.SysK,
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) }

                });
            }
        }

        public async Task SetAvailableByCaptainId(string Id)
        {
            var salaCaptain = await Db.tbl_SalaCaptain.FirstOrDefaultAsync(d => d.Id == Id && d.SysK == SysK && (d.IsDeleted != true));

            if (salaCaptain != null)
            {
                if (salaCaptain.Availabe == false)
                    salaCaptain.Availabe = true;

                else
                    salaCaptain.Availabe = false;

                salaCaptain.LastActionUserId = UserId;
                salaCaptain.LastModifiedDate = DateTime.Now;

                Db.SaveChanges();
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerChanges.ServerAction.Update,
                    tableName = "tbl_SalaCaptain",
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = Uow.SysK,
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", salaCaptain.Id) }

                });
            }
        }

        public void SetAvailable(string id, bool value)
        {
            var captain = Db.tbl_SalaCaptain
                .FirstOrDefault(d => d.Id == id && d.SysK == SysK && d.IsDeleted != true);

            if (captain != null)
            {
                captain.Availabe = value;
                captain.LastModifiedDate = DateTime.Now;
                captain.LastActionUserId = UserId;

                Db.SaveChanges();
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerChanges.ServerAction.Update,
                    tableName = "tbl_SalaCaptain",
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = Uow.SysK,
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", captain.Id) }

                });
            }
        }

        public async Task SetAllAvailable()
        {
            var salaCaptain = Db.tbl_SalaCaptain.Where(d => d.SysK == SysK && (d.IsDeleted == false || d.IsDeleted == null)).ToList();

            foreach (var d in salaCaptain)
            {
                d.Availabe = true;
                d.LastActionUserId = UserId;
                d.LastModifiedDate = DateTime.Now;
            }
            await Db.SaveChangesAsync();
            foreach (var d in salaCaptain)
            {
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerChanges.ServerAction.Update,
                    tableName = "tbl_SalaCaptain",
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = Uow.SysK,
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) }

                });
            }
        }

        public async Task SetAllNonAvailable()
        {
            var salaCaptain = Db.tbl_SalaCaptain.Where(d => d.SysK == SysK && (d.IsDeleted == false || d.IsDeleted == null)).ToList();

            foreach (var d in salaCaptain)
            {
                d.Availabe = false;
                d.LastActionUserId = UserId;
                d.LastModifiedDate = DateTime.Now;
            }
            await Db.SaveChangesAsync();
            foreach (var d in salaCaptain)
            {
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = Uow.CS,
                    action = ServerChanges.ServerAction.Update,
                    tableName = "tbl_SalaCaptain",
                    machineId = Uow.MachineId,
                    synchronization = Uow.sync,
                    pos = Uow.pos,
                    SysK = Uow.SysK,
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", d.Id) }

                });
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_SalaCaptain
                .AnyAsync(p => p.sc_Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        private async Task<bool> HasRelatedBillAsync(string captainId)
        {
            if (string.IsNullOrEmpty(captainId))
                return false;

            return await Db.tbl_SaleBills
                .AnyAsync(p => p.SalaCaptinId == captainId &&
                p.IsDeleted != true &&
                p.SysK == SysK 
               );
        }    
    }
}
