using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickData.Extentions;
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
    public class UnitBusiness : BaseService
    {
        Functions f;

        public UnitBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.db);
        }

        public async Task<PagedResponse<UnitVM>> GetAllAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_units.Where(u => u.IsDeleted != true && u.SysK == SysK);

            var projectedQuery = from u in query
                                 join parent in query on u.ParentUnitId equals parent.Id into parentJoin
                                 from parent in parentJoin.DefaultIfEmpty()
                                 select new UnitVM
                                 {
                                     Id = u.Id,
                                     Name = u.Name,
                                     ParentUnitId = u.ParentUnitId,
                                     ParentUnitName = parent != null ? parent.Name : "",
                                     IsMainUnit = u.IsMainUnit,
                                     QuantityFromParent = u.QuantityFromParent ?? 1,
                                     CreatedDate = u.CreatedDate
                                 };

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                projectedQuery = projectedQuery.Where(p => p.Name.Contains(search) || p.ParentUnitName.Contains(search));
            }

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                projectedQuery = projectedQuery.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                projectedQuery = projectedQuery.OrderByDescending(p => p.CreatedDate);
            }

            var totalCounts = await projectedQuery.CountAsync();

            var data = await projectedQuery
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            f.InsertIntoLog("tbl_units", " سجل الوحدات", "عرض", "عرض سجل الوحدات", null, null, null, UserId, null, SysK);

            return PagedResponse<UnitVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<UnitVM> GetByIdAsync(string id)
        {
            try
            {
                tbl_units unit = await Db.tbl_units.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                if (unit == null)
                    throw new BadRequestException(Messages.UnitNotFound);

                var result = new UnitVM()
                {
                    Id = unit.Id,
                    Name = unit.Name,
                    ParentUnitId = unit.ParentUnitId,
                    ParentUnitName = Uow.db.tbl_units.FirstOrDefault(u => u.Id == unit.ParentUnitId && u.SysK == Uow.SysK && u.IsDeleted != true)?.Name,
                    IsMainUnit = unit.IsMainUnit,
                    QuantityFromParent = (unit.QuantityFromParent ?? 1).removeZeros()
                };
                return result;
            }
            catch (BadRequestException)
            {
                throw;
            }
        }

        public async Task<UnitVM> AddEditUnitAsync(UnitDTO dto, string id = null)
        {
            if (dto == null)
                throw new BadRequestException(Messages.DataRequired);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.NameRequired);


            bool isNew = string.IsNullOrEmpty(id);
            tbl_units unit;

            if (isNew)
            {
                if (await ExistsByNameAsync(dto.Name))
                    throw new BadRequestException(Messages.NameAlreadyExists);

                unit = new tbl_units
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = dto.Name,
                    IsDeleted = false,
                    ParentUnitId = dto.ParentUnitId,
                    QuantityFromParent = dto.QuantityFromParent <= 0 ? 1 : dto.QuantityFromParent.removeZeros(),
                    IsMainUnit = string.IsNullOrEmpty(dto.ParentUnitId),
                    CreatedUserId = UserId,
                    SysK = SysK,
                    CreatedDate = DateTime.Now
                };

                Db.tbl_units.Add(unit);
            }
            else
            {
                if (await ExistsByNameAsync(dto.Name, id))
                    throw new BadRequestException(Messages.NameAlreadyExists);

                unit = await Db.tbl_units.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                if (unit == null)
                    throw new NotFoundException(Messages.UnitNotFound);

                if (!string.IsNullOrEmpty(dto.ParentUnitId) && await IsMainUnitHasChildUnitASync(id))
                    throw new BadRequestException(Messages.CannotEditUnitWithSubUnits);

                unit.Name = dto.Name;
                unit.ParentUnitId = dto.ParentUnitId;
                unit.QuantityFromParent = dto.QuantityFromParent < 1 ? 1 : dto.QuantityFromParent;
                unit.IsMainUnit = dto.ParentUnitId == null;
                unit.LastActionUserId = UserId;
                unit.LastModifiedDate = DateTime.Now;
            }

            // ===== ServerChange =====
            var serverChange = new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = isNew ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_units",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", unit.Id) },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            };
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // بعد الـ commit: إرسال ServerChanges
                    ServerChanges.SaveServerChanges(serverChange);

                    // بعد الـ commit: Insert Log
                    f.InsertIntoLog(
                        "tbl_units",
                        "شاشة الوحدات",
                        isNew ? "إضافة" : "تعديل",
                        $"تم {(isNew ? "إضافة" : "تعديل")} الوحدة: {unit.Name}",
                        null,
                        null,
                        unit.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return AutoMapperConfig._mapper.Map<UnitVM>(unit);
                }
                catch (BadRequestException)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteUnitAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                throw new BadRequestException(Messages.ItemSelectionRequired);

            if (id == "1")
                throw new BadRequestException("لا يمكن حذف هذه الوحده");

            var unit = await Db.tbl_units.FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

            if (unit == null)
                throw new NotFoundException(Messages.UnitNotFound);

            if (await IsMainUnitHasChildUnitASync(id))
                throw new BadRequestException(Messages.CannotDeleteUnitWithSubUnits);

            if (await IsUnitRelatedWithItemASync(id))
                throw new BadRequestException(Messages.UnitCannotDeleteInUse);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    // ===== حذف منطقي =====
                    unit.IsDeleted = true;
                    unit.DeletedDate = DateTime.Now;
                    unit.LastActionUserId = UserId;
                    unit.LastModifiedDate = DateTime.Now;

                    // ===== ServerChange =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_units",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", unit.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // بعد الـ commit: إرسال ServerChanges
                    ServerChanges.SaveServerChanges(serverChange);

                    // بعد الـ commit: تسجيل اللوج
                    f.InsertIntoLog(
                        "tbl_units",
                        "سجل الوحدات",
                        "حذف",
                        "حذف بيان وحدة باسم " + unit.Name,
                        null,
                        null,
                        unit.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch (BadRequestException)
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        private async Task<bool> IsUnitRelatedWithItemASync(string id)
        {
            return await Db.tbl_product
                    .Where(u => u.UnitId == id && u.SysK == SysK && u.IsDeleted != true)
                    .Select(u => 1)
                    .Union(
                        Db.tbl_component
                        .Where(u => u.UnitId == id && u.SysK == SysK && u.IsDeleted != true)
                        .Select(u => 1)
                    )
                    .AnyAsync();
        }

        private async Task<bool> IsMainUnitHasChildUnitASync(string id)
        {
            return await Db.tbl_units.AnyAsync(u => u.ParentUnitId == id && u.IsDeleted != true && u.SysK == SysK);
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_units
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }
    }
}
