using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.Auto_Mapper;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using OneClickData.Models;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class TableBusiness : BaseService
    {
        Functions f;

        public TableBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<TableVM>> GetAllAsync(PaginationDTO dto, TableSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new TableSM();

            var query = Db.tbl_Tables.Where(u => u.IsDeleted != true && u.SysK == SysK && ((sm.BranchId == null || sm.BranchId == 0) || u.BranchId == sm.BranchId));

            if (!string.IsNullOrWhiteSpace(sm.HallId))
                query = query.Where(x => x.TableCategoryId == sm.HallId);

            if (sm.TableNoFrom.HasValue)
                query = query.Where(x => x.No >= sm.TableNoFrom);

            if (sm.TableNoTo.HasValue)
                query = query.Where(x => x.No <= sm.TableNoTo.Value);

            if (sm.ChairNoFrom.HasValue)
                query = query.Where(x => x.ChairsCount >= sm.ChairNoFrom);

            if (sm.ChairNoTo.HasValue)
                query = query.Where(x => x.ChairsCount <= sm.ChairNoTo.Value);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p => p.Name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // 1. تجهيز الـ Projection أولاً
            var projectedQueryable = query.Select(p => new TableVM
            {
                Id = p.Id,
                No = p.No,
                Name = p.Name,
                BranchId = p.BranchId,
                BranchName = p.tbl_branches.branch_name,
                ChairsCount = p.ChairsCount,
                IsAvailable = !Db.tbl_SaleBills.Any(q => q.IsDeleted != true && q.is_refund != true && q.IsDone != true && q.TableId == p.Id && q.SysK == SysK),
                TableCategoryId = p.TableCategoryId,
                HallName = p.TablesCategory.Name
            });

            // 2. تطبيق الترتيب الديناميكي أو الافتراضي بعد الـ Projection لضمان عمل Skip و Take
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    projectedQueryable = sortingDto.Dir ? projectedQueryable.OrderBy(x => x.No) : projectedQueryable.OrderByDescending(x => x.No);
                }
                else if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    projectedQueryable = sortingDto.Dir ? projectedQueryable.OrderBy(x => x.Name) : projectedQueryable.OrderByDescending(x => x.Name);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    projectedQueryable = sortingDto.Dir ? projectedQueryable.OrderBy(x => x.BranchName) : projectedQueryable.OrderByDescending(x => x.BranchName);
                }
                else
                {
                    projectedQueryable = projectedQueryable.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                projectedQueryable = projectedQueryable.OrderByDescending(p => p.No);
            }

            var projectedQuery = await projectedQueryable
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            return PagedResponse<TableVM>.Create(projectedQuery, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<TableVM> GetByIdAsync(string id)
        {
            var addition = await Db.tbl_Tables.Where(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK)
                .Select(p => new TableVM
                {

                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    BranchId = p.BranchId,
                    BranchName = p.tbl_branches.branch_name,
                    ChairsCount = p.ChairsCount,
                    IsAvailable = !Db.tbl_SaleBills.Any(q => q.IsDeleted != true && q.is_refund != true && q.IsDone != true && q.TableId == p.Id && q.SysK == SysK),
                    TableCategoryId = p.TableCategoryId,
                    HallName = p.TablesCategory.Name
                }).FirstOrDefaultAsync();

            if (addition == null)
                throw new NotFoundException(Messages.TableNotFound);


            var result = AutoMapperConfig._mapper.Map<TableVM>(addition);

            return result;
        }

        public async Task<int> GetMaxNo(int branchId, string hallId)
        {
            return (await Db.tbl_Tables
                .Where(p =>
                    p.BranchId == branchId &&
                    p.TableCategoryId == hallId &&
                    p.SysK == SysK &&
                    p.IsDeleted != true)
                .Select(p => (int?)p.No)
                .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> AddEditTableAsync(TableDTO dto, bool isEdit)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_Tables entity;

                    if (isEdit)
                    {
                        if (await ExistsByNameAsync(dto.Name, dto.TableCategoryId, dto.Id))
                            throw new BadRequestException(Messages.NameAlreadyExists);

                        entity = await Db.tbl_Tables.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);
                        if (entity == null) return false;

                        entity.LastActionUserId = UserId;
                        entity.LastModifiedDate = DateTime.Now;
                    }
                    else
                    {
                        if (await ExistsByNameAsync(dto.Name, dto.TableCategoryId))
                            throw new BadRequestException(Messages.NameAlreadyExists);
                        entity = new tbl_Tables
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = dto.No,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };
                        Db.tbl_Tables.Add(entity);
                    }

                    // ===== Mapping =====

                    entity.ChairsCount = dto.ChairsCount;
                    entity.Name = dto.Name;
                    entity.BranchId = dto.BranchId;
                    entity.TableCategoryId = dto.TableCategoryId;

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    // ===== Insert Log بعد Commit =====
                    f.InsertIntoLog(
                        "tbl_Tables",
                        "شاشة الطاولات",
                        isEdit ? "تعديل" : "إضافة",
                        $"تم {(isEdit ? "تعديل" : "إضافة")} طاولة رقم {entity.No}",
                        null,
                        null,
                        entity.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== Server Changes =====
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_Tables",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", entity.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();

                    var fullMessage = ex.InnerException != null
                        ? ex.InnerException.InnerException?.Message ?? ex.InnerException.Message
                        : ex.Message;

                    throw new Exception(fullMessage);
                }

            }
        }

        public async Task<tbl_Tables> DeleteTableAsync(string id)
        {
            using (var tr = Db.Database.BeginTransaction()) // ✅ BeginTransaction بين قوسين
            {
                try
                {
                    var table = await Db.tbl_Tables
                        .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

                    if (table == null)
                        return null;

                    table.IsDeleted = true;
                    table.LastActionUserId = UserId;
                    table.LastModifiedDate = DateTime.Now;

                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_Tables",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", table.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK

                    };

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    // بعد الـ commit
                    f.InsertIntoLog(
                        "tbl_Tables",
                        "شاشة الطاولات",
                        "حذف",
                        $"تم حذف الطاولة رقم {table.No}",
                        null,
                        null,
                        table.Id,
                        UserId,
                        null,
                        SysK
                    );

                    ServerChanges.SaveServerChanges(serverChange);


                    return table; // نرجع الـ entity علشان الاسم/الرقم في اللوج
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }
        
        private async Task<bool> ExistsByNameAsync(string name, string TableCategoryId, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_Tables
                .AnyAsync(p => p.Name == name &&
                p.TableCategoryId == TableCategoryId &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        public async Task<tbl_TablesReservations> AddEditReservationAsync(TableReservationDTO dto, bool isEdit)
        {
            using (var tran = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_TablesReservations reservation;
                    ServerAction action;
                    string logType;
                    string logDesc;

                    if (isEdit)
                    {
                        reservation = await Db.tbl_TablesReservations
                            .FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK && p.IsDeleted != true);

                        if (reservation == null)
                            return null;

                        // ===== Update Fields =====
                        reservation.FromDate = dto.FromDate;
                        reservation.FromTime = dto.FromTime;
                        reservation.No = dto.No;
                        reservation.MoneyPaid = dto.MoneyPaid;
                        reservation.TableId = dto.TableId;
                        reservation.ClientId = dto.ClientId;

                        reservation.LastModifiedDate = DateTime.Now;
                        reservation.LastActionUserId = UserId;

                        action = ServerAction.Update;
                        logType = "تعديل";
                        logDesc = $"تعديل بيان حجز الطاولة رقم {reservation.No}";
                    }
                    else
                    {
                        reservation = new tbl_TablesReservations
                        {
                            Id = Guid.NewGuid().ToString(),
                            FromDate = dto.FromDate,
                            FromTime = dto.FromTime,
                            No = dto.No,
                            MoneyPaid = dto.MoneyPaid,
                            TableId = dto.TableId,
                            ClientId = dto.ClientId,
                            BranchId = dto.BranchId,
                            SysK = Uow.SysK,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            LastModifiedDate = DateTime.Now,
                            LastActionUserId = UserId,
                            IsDeleted = false
                        };

                        Db.tbl_TablesReservations.Add(reservation);

                        action = ServerAction.Insert;
                        logType = "اضافة";
                        logDesc = $"اضافة حجز طاولة برقم {reservation.No}";
                    }

                    await Db.SaveChangesAsync();

                    // ✅ Commit الأول
                    tran.Commit();

                    // ✅ ServerChanges بعد Commit
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = action,
                        tableName = "tbl_TablesReservations",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", reservation.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    // ✅ Insert Log بعد Commit
                    f.InsertIntoLog(
                        "tbl_TablesReservations",
                        "شاشة حجز الطاولات",
                        logType,
                        logDesc,
                        null,
                        null,
                        reservation.Id,
                        UserId,
                        null,
                        Uow.SysK
                    );

                    return reservation;
                }
                catch (Exception ex)
                {
                    tran.Rollback();

                    var fullMessage = ex.InnerException?.InnerException?.Message
                                      ?? ex.InnerException?.Message
                                      ?? ex.Message;

                    throw new Exception(fullMessage);
                }
            }
        }

        public async Task<bool> DeleteReservationAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var reservation = await Db.tbl_TablesReservations
                        .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

                    if (reservation == null)
                        return false;

                    // ===== حذف منطقي =====
                    reservation.IsDeleted = true;
                    reservation.LastActionUserId = UserId;
                    reservation.LastModifiedDate = DateTime.Now;

                    // ===== تسجيل ServerChanges =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_TablesReservations",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", reservation.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };

                    await Db.SaveChangesAsync();

                    // ===== Commit Transaction =====
                    tr.Commit();

                    // ===== Insert Log بعد Commit =====
                    f.InsertIntoLog(
                        "tbl_TablesReservations",
                        "شاشة حجز الطاولات",
                        "حذف",
                        $"تم حذف بيان الطاولة رقم {reservation.No}",
                        null,
                        null,
                        reservation.Id,
                        UserId,
                        null,
                        Uow.SysK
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
        
    }
}
