using static OneClickBusiness.Sync.ServerChanges;
using System.Data.Entity.Validation;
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
    public class SizeBusiness : BaseService
    {
        Functions f;
        Functions d = new Functions();

        public SizeBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<SizeVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_sizes.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.SizeName.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("SizeName", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Arrange", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("OrderNo", sortingDto.Dir);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderByDescending(p => p.CreatedDate);
            }

            var projectedQuery = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .Select(p => new SizeVM
                {
                    Id = p.Id,
                    Name = p.SizeName,
                    Arrange = p.OrderNo
                }).ToListAsync();

            return PagedResponse<SizeVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<SizeVM> GetByIdAsync(string id)
        {
            var result = await Db.tbl_sizes.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new SizeVM
                {
                    Id = p.Id,
                    Name = p.SizeName,
                    Arrange = p.OrderNo
                }).FirstOrDefaultAsync();

            if (result == null)
                throw new NotFoundException(Messages.ItemNotFound);

            return result;
        }

        public int GetNextSizeNo()
        {
            var max = Db.tbl_sizes
                .Where(x => x.SysK == SysK && x.IsDeleted != true)
                .Select(x => (int?)x.OrderNo)
                .Max();

            return (max ?? 0) + 1;
        }

        public async Task<tbl_sizes> AddEditSizeAsync(SizesDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var serverChanges = new List<ServerChangeDTO>();

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);

                    tbl_sizes size;

                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.SizeName))
                            throw new BadRequestException(Messages.NameAlreadyExists);

                        size = new tbl_sizes
                        {
                            Id = Guid.NewGuid().ToString(),
                            SizeName = dto.SizeName,
                            OrderNo = GetNextSizeNo(),
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        Db.tbl_sizes.Add(size);

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_sizes",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", size.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.SizeName, dto.Id))
                            throw new BadRequestException(Messages.NameAlreadyExists);

                        size = await Db.tbl_sizes.FirstOrDefaultAsync(p =>
                                        p.Id == dto.Id &&
                                        p.SysK == SysK &&
                                        p.IsDeleted != true);

                        if (size == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (dto.OrderNo.HasValue)
                        {
                            size.OrderNo = dto.OrderNo.Value;
                        }
                        size.SizeName = dto.SizeName;
                        size.LastActionUserId = UserId;
                        size.LastModifiedDate = DateTime.Now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_sizes",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", size.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // ===== Insert Log بعد Commit =====
                    f.InsertIntoLog(
                        "tbl_sizes",
                        "شاشة الأحجام",
                        isNew ? "إضافة" : "تعديل",
                        $"تم {(isNew ? "إضافة" : "تعديل")} حجم {size.SizeName}",
                        null,
                        null,
                        size.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== إرسال ServerChanges بعد Commit =====
                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    return size;
                }
                catch (DbEntityValidationException ex)
                {
                    var errors = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => $"{x.PropertyName}: {x.ErrorMessage}")
                        .ToList();

                    throw new Exception(string.Join(" | ", errors));
                }
            }
        }

        public async Task<bool> DeleteSizeAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var size = await Db.tbl_sizes
                        .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

                    if (size == null)
                        return false;

                    if (await IsSizeUsedInItems(id))
                        throw new ConflictException(Messages.IsSizeUsedInItems);

                    // ===== حذف منطقي =====
                    size.IsDeleted = true;
                    size.LastActionUserId = UserId;
                    size.LastModifiedDate = DateTime.Now;

                    // ===== تسجيل ServerChanges =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_sizes",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", size.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();

                    // ===== Commit Transaction =====
                    tr.Commit();

                    // ===== Insert Log بعد Commit =====
                    f.InsertIntoLog(
                        "tbl_sizes",
                        "شاشة الأحجام",
                        "حذف",
                        $"تم حذف الحجم {size.SizeName}",
                        null,
                        null,
                        size.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== إرسال ServerChanges بعد Commit =====
                    ServerChanges.SaveServerChanges(serverChange);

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

            return await Db.tbl_sizes
                .AnyAsync(p => p.SizeName == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        private async Task<bool> IsSizeUsedInItems(string sizeId)
        {
            return await Db.tbl_product.AnyAsync(c => c.size_Id == sizeId && c.IsDeleted != true && c.Deleted != true && c.SysK == SysK);
        }

        public async Task<bool> UpdateOrderAsync(string sizeId, int orderNo)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var size = await Db.tbl_sizes.FirstOrDefaultAsync(p =>
                        p.Id == sizeId &&
                        p.IsDeleted != true &&
                        p.SysK == SysK);

                    if (size == null)
                        throw new NotFoundException(Messages.ItemNotFound);

                    size.OrderNo = orderNo;
                    size.LastModifiedDate = DateTime.Now;
                    size.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_sizes",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", size.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    d.InsertIntoLog(
                        "tbl_sizes",
                        "شاشة المقاسات",
                        "تعديل ترتيب",
                        $"تم تعديل ترتيب المقاس {size.SizeName} إلى {orderNo}",
                        null,
                        null,
                        size.Id,
                        UserId,
                        null,
                        SysK);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
    }
}
