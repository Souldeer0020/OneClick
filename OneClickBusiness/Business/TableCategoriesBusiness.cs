using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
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
    public class TableCategoriesBusiness : BaseService
    {
        Functions f;

        public TableCategoriesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<TableCategoriesVM>> GetAllAsync(PaginationDTO dto, int? BranchId = null, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.TablesCategories.Where(u => u.IsDeleted != true && u.SysK == SysK && (BranchId == null || u.BranchId == BranchId));

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.Name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Name", sortingDto.Dir);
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
                .Select(p => new TableCategoriesVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    BranchName = p.tbl_branches.branch_name
                }).ToListAsync();

            return PagedResponse<TableCategoriesVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<TableCategoriesVM> GetByIdAsync(string id)
        {
            var addition = await Db.TablesCategories.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new TableCategoriesVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    BranchId = p.BranchId,
                    BranchName = p.tbl_branches.branch_name
                }).FirstOrDefaultAsync();

            if (addition == null)
                throw new NotFoundException(Messages.HallNotFound);

            var result = AutoMapperConfig._mapper.Map<TableCategoriesVM>(addition);

            return result;
        }

        public async Task<int> GetNextNoAsync(int branchId)
        {
            return (await Db.TablesCategories
                .Where(p => p.BranchId == branchId
                         && p.SysK == SysK
                         && p.IsDeleted != true)
                .Select(p => (int?)p.No)
                .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> AddEditTablesCategoryAsync(TablesCategoryDTO dto, bool isEdit)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var serverChanges = new List<ServerChangeDTO>();
                    TablesCategory entity;

                    if (isEdit)
                    {
                        if (await ExistsByNameAsync(dto.Name, dto.Id))
                            throw new BadRequestException(Messages.NameAlreadyExists);

                        entity = await Db.TablesCategories
                            .SingleOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);

                        if (entity == null)
                            return false;

                        if (entity.BranchId != dto.BranchId)
                        {
                            entity.No = await GetNextNoAsync(dto.BranchId);
                        }

                        entity.Name = dto.Name;
                        entity.BranchId = dto.BranchId;
                        entity.LastActionUserId = UserId;
                        entity.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "TablesCategories",
                            keysValues = new List<KeyValuePair<string, string>>{ new KeyValuePair<string, string>("Id", entity.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.Name))
                            throw new BadRequestException(Messages.NameAlreadyExists);
                        
                        entity = new TablesCategory
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = await GetNextNoAsync(dto.BranchId),
                            Name = dto.Name,
                            BranchId = dto.BranchId,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        Db.TablesCategories.Add(entity);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "TablesCategories",
                            keysValues = new List<KeyValuePair<string, string>>{ new KeyValuePair<string, string>("Id", entity.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    f.InsertIntoLog(
                        "TablesCategories",
                        "شاشة فئات الطاولات",
                        isEdit ? "تعديل" : "إضافة",
                        $"تم {(isEdit ? "تعديل" : "إضافة")} الفئة رقم {entity.No} - {entity.Name}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        null,
                        SysK
                    );

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var obj = await Db.TablesCategories
                        .FirstOrDefaultAsync(p =>
                            p.Id == id &&
                            p.IsDeleted != true &&
                            p.SysK == SysK);

                    if (obj == null)
                        throw new NotFoundException(Messages.ItemNotFound);

                    if (await HasRelatedCaptainAsync(id))
                        throw new ConflictException(Messages.HallCannotDeleteAssignedToCaptain);
                    // ===== حذف منطقي =====
                    obj.IsDeleted = true;
                    obj.LastActionUserId = UserId;
                    obj.LastModifiedDate = DateTime.Now;

                    // ===== ServerChange =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "TablesCategories",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", obj.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    // حفظ التغييرات في قاعدة البيانات
                    await Db.SaveChangesAsync();

                    // ===== Commit Transaction =====
                    tr.Commit();

                    // بعد الـ commit، إرسال ServerChanges
                    ServerChanges.SaveServerChanges(serverChange);

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "TablesCategories",
                        "شاشة فئات الطاولات",
                        "حذف",
                        $"تم حذف الفئة رقم {obj.No} - {obj.Name}",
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
                    throw;
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.TablesCategories
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        private async Task<bool> HasRelatedCaptainAsync(string hallId)
        {
            if (string.IsNullOrEmpty(hallId))
                return false;

            return await Db.tbl_SalaCaptain
                .AnyAsync(p => p.RelatedSalaId == hallId &&
                p.IsDeleted != true &&
                p.SysK == SysK
               );
        }

    }
}
