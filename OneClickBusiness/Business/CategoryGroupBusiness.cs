using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickBusiness.Business
{
    public class CategoryGroupBusiness : BaseService
    {
        Functions f;
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        public CategoryGroupBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<CategoriesGroupVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_CategoriesGroup.Where(c => c.IsDeleted != true && c.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.Name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                query = query.OrderByDescending(p => p.CreatedDate);
            }

            var data = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new CategoriesGroupVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    PrinterName = p.PrinterName ?? "",
                    KitchenScreenIndex = p.KitchenScreenIndex,
                }).ToListAsync();

            var groupIds = data.Select(x => x.Id).ToList();

            var counts = Db.tbl_CategoriesGroupItem
                .Where(c => groupIds.Contains(c.GroupId) && c.IsDeleted != true && c.SysK == SysK)
                .GroupBy(c => c.GroupId)
                .Select(g => new
                {
                    GroupId = g.Key,
                    Count = g.Count()
                })
                .ToList();

            foreach (var item in data)
            {
                var cnt = counts.FirstOrDefault(x => x.GroupId == item.Id);
                item.CategoriesCount = cnt?.Count ?? 0;
            }

            return PagedResponse<CategoriesGroupVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }
        public async Task<CategoryGroupVM> GetByIdAsync(string id)
        {
            var obj = await Db.tbl_CategoriesGroup.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(x => new CategoryGroupVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    KitchenScreenIndex = x.KitchenScreenIndex,
                    PrinterName = x.PrinterName,
                    CategoryIds = Db.tbl_CategoriesGroupItem.Where(p => p.GroupId == id && p.SysK == SysK && p.IsDeleted != true).Select(p => p.CategoryId).ToList(),
                }).FirstOrDefaultAsync();

            if (obj == null)
                throw new NotFoundException(Messages.ItemNotFound);

            return obj;
        }

        public async Task<bool> AddEditAsync(CategoriesGroupDTO dto, string id = null)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.DataRequired);

            serverChangeDTOs.Clear();

            bool isNew = string.IsNullOrWhiteSpace(id);

            if (isNew)
            {
                if (await ExistsByNameAsync(dto.Name))
                    throw new ConflictException(Messages.NameAlreadyExists);
            }

            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_CategoriesGroup group;

                    if (isNew)
                    {
                        // ===== ADD =====
                        group = new tbl_CategoriesGroup
                        {
                            Id = Guid.NewGuid().ToString(),
                            Name = dto.Name,
                            PrinterName = dto.PrinterName,
                            KitchenScreenIndex = dto.KitchenScreenIndex,
                            IsDeleted = false,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        Db.tbl_CategoriesGroup.Add(group);
                    }
                    else
                    {
                        // ===== EDIT =====
                        group = await Db.tbl_CategoriesGroup
                            .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                        if (group == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        group.Name = dto.Name;
                        group.PrinterName = dto.PrinterName;
                        group.KitchenScreenIndex = dto.KitchenScreenIndex;
                        group.LastModifiedDate = DateTime.Now;
                        group.LastActionUserId = UserId;

                        // حذف العناصر القديمة
                        var oldItems = await Db.tbl_CategoriesGroupItem
                            .Where(p => p.GroupId == group.Id && p.IsDeleted != true && p.SysK == SysK)
                            .ToListAsync();

                        foreach (var item in oldItems)
                        {
                            item.IsDeleted = true;
                            item.LastActionUserId = UserId;
                            item.LastModifiedDate = DateTime.Now;

                            serverChangeDTOs.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Delete,
                                tableName = "tbl_CategoriesGroupItem",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    // ===== إضافة العناصر الجديدة =====
                    foreach (var catId in dto.CategoryIds)
                    {
                        var item = new tbl_CategoriesGroupItem
                        {
                            Id = Guid.NewGuid().ToString(),
                            CategoryId = catId,
                            GroupId = group.Id,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK,
                            IsDeleted = false
                        };

                        Db.tbl_CategoriesGroupItem.Add(item);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_CategoriesGroupItem",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", item.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // ===== حفظ + Commit =====
                    await Db.SaveChangesAsync();
                    tx.Commit();

                    // ===== ServerChanges بعد Commit فقط =====
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_CategoriesGroup",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", group.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    // ===== Insert Log بعد Commit =====
                    f.InsertIntoLog(
                        "tbl_CategoriesGroup",
                        "شاشة مجموعات الأقسام",
                        isNew ? "إضافة" : "تعديل",
                        isNew
                            ? $"تم إضافة مجموعة أقسام جديدة: {group.Name}"
                            : $"تم تعديل مجموعة أقسام: {group.Name}",
                        null,
                        null,
                        group.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    return true;
                }
                catch (Exception ex)
                {
                    tx.Rollback();

                    if (ex is ConflictException || ex is NotFoundException || ex is BadRequestException) throw;

                    throw new ServerException(Messages.ErrorWhileSaving, ex);
                }
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            serverChangeDTOs.Clear();

            var group = await Db.tbl_CategoriesGroup
                .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

            if (group == null)
                throw new NotFoundException(Messages.ItemNotFound);

            using (var tx = Db.Database.BeginTransaction())
            {
                try
                {
                    var items = await Db.tbl_CategoriesGroupItem
                        .Where(p => p.GroupId == id && p.SysK == SysK && p.IsDeleted != true)
                        .ToListAsync();

                    foreach (var item in items)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = DateTime.UtcNow;

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_CategoriesGroupItem",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", item.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    group.IsDeleted = true;
                    group.LastActionUserId = UserId;
                    group.LastModifiedDate = DateTime.UtcNow;

                    // ✅ تصحيح اسم الجدول
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_CategoriesGroup",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", group.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    var save = await Db.SaveChangesAsync();
                    tx.Commit(); // ✅ Commit الأول

                    if (save > 0)
                    {
                        // 🔄 Server Changes
                        foreach (var sc in serverChangeDTOs)
                        {
                            ServerChanges.SaveServerChanges(sc);
                        }

                        // 📝 Insert Log (بعد Commit)
                        f.InsertIntoLog(
                            "tbl_CategoriesGroup",
                            "شاشة مجموعات الأصناف",
                            "حذف",
                            $"تم حذف مجموعة أصناف: {group.Name}",
                            null,
                            null,
                            group.Id,
                            UserId,
                            SessionId,
                            SysK
                        );

                        return true;
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    tx.Rollback();

                    if (ex is ConflictException ||
                        ex is NotFoundException ||
                        ex is BadRequestException)
                        throw;

                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_CategoriesGroup
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }
    }
}