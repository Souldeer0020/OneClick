using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.Runtime.Remoting;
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
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class ExpensesBusiness : BaseService
    {
        Functions f = new Functions();
        MoneySafesBusiness moneyTrx = null;
        MoneySafeTransacionsBusiness moneyTrxBus = null;

        public ExpensesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            moneyTrx = new MoneySafesBusiness(uow);
            moneyTrxBus = new MoneySafeTransacionsBusiness(uow);
        }

        public async Task<ExpencesVM> GetById(string id)
        {
            var p = await Db.tbl_expences.FirstOrDefaultAsync(u => u.Id == id && u.IsDeleted != true && u.SysK == SysK);
            if (p == null)
                throw new NotFoundException(Messages.ItemNotFound);
            var obj = new ExpencesVM
            {
                Id = p.Id,
                No = p.No,
                Name = p.Name,
                Value = Math.Round(p.Value, 2).removeZeros(),
                Date_Time = p.Date_Time,
                UserName = p.tbl_users?.user_name,
                SideId = p.SideId,
                SideName = p.tbl_expences_sides?.side_name,
                SafeId = p.tbl_MoneySafeTrxs.Where(x => x.ExpencesId == p.Id && x.IsDeleted != true && x.SysK == p.SysK).Select(x => x.SafeId).FirstOrDefault(),
                BranchId = p.BranchId
            };
            return obj;
        }

        public async Task<PagedResponse<ExpencesVM, ExpencesSummaryVM>> GetAllAsync(PaginationDTO dto, ExpencesSM sm, SortingDto sortingDto = null)
        {
            try
            {
                if (dto == null)
                    dto = new PaginationDTO();
                if (sm == null)
                    sm = new ExpencesSM();

                var query = Db.tbl_expences
                            .Include(x => x.tbl_users)
                            .Include(x => x.tbl_expences_sides)
                            .Include(x => x.tbl_branches)
                            .Where(x => x.IsDeleted != true && x.SysK == SysK);

                if (sm.FromDate != null)
                {
                    sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                    query = query.Where(x => x.Date_Time >= sm.FromDate);
                }

                if (sm.ToDate != null)
                {
                    sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                    query = query.Where(x => x.Date_Time <= sm.ToDate);
                }

                if (sm.FromNum != null)
                    query = query.Where(x => x.No >= sm.FromNum);

                if (sm.ToNum != null)
                    query = query.Where(x => x.No <= sm.ToNum);

                if (!string.IsNullOrEmpty(sm.ExpencesSideId))
                    query = query.Where(x => x.SideId == sm.ExpencesSideId);

                if (!string.IsNullOrEmpty(sm.CasherId))
                    query = query.Where(x => x.Casher_Id == sm.CasherId);

                if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
                {
                    query = query.Where(x => x.BranchId == sm.BranchId.Value);
                }

                if (!string.IsNullOrWhiteSpace(dto.Search))
                {
                    string search = dto.Search.Trim();
                    query = query.Where(x => x.Name.Contains(search) || (x.tbl_expences_sides != null && x.tbl_expences_sides.side_name.Contains(search)));
                }

                var totalCounts = await query.CountAsync();

                // تطبيق الترتيب الديناميكي أو الافتراضي
                if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
                {
                    if (sortingDto.ColumnName.Equals("SideName", StringComparison.OrdinalIgnoreCase))
                    {
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.tbl_expences_sides.side_name)
                            : query.OrderByDescending(p => p.tbl_expences_sides.side_name);
                    }
                    else if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                    {
                        query = sortingDto.Dir
                            ? query.OrderBy(p => p.tbl_users.user_name)
                            : query.OrderByDescending(p => p.tbl_users.user_name);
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

                var rawData = await query
                    .Skip((dto.Page - 1) * dto.PageSize)
                    .Take(dto.PageSize).ToListAsync();

                var data = rawData.Select(p => new ExpencesVM
                {
                    Id = p.Id,
                    No = p.No,
                    Name = p.Name,
                    Value = Math.Round(p.Value, 2).removeZeros(),
                    Date_Time = p.Date_Time,
                    UserName = p.tbl_users?.user_name,
                    BranchName = p.tbl_branches?.branch_name,
                    SideId = p.SideId,
                    SideName = p.tbl_expences_sides?.side_name,
                    SafeId = p.tbl_MoneySafeTrxs.Where(x => x.ExpencesId == p.Id && x.IsDeleted != true && x.SysK == p.SysK).Select(x => x.SafeId).FirstOrDefault()

                }).ToList();

                var summary = new ExpencesSummaryVM
                {
                    TotalExpences = (await query.SumAsync(x => (decimal?)x.Value) ?? 0).removeZeros()
                };

                var resultWithSummary = PagedResponse<ExpencesVM, ExpencesSummaryVM>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
                f.InsertIntoLog("tbl_expences", " سجل المصروفات", "عرض", "عرض سجل المصروفات", null, null, null, UserId, SessionId, SysK);

                return resultWithSummary;
            }
            catch (Exception ex)
            {
                // يمكنك هنا تسجيل الخطأ (Logging) حسب نظام المشروع لديك، مثلاً:
                // _logger.LogError(ex, "Error while getting expenses list.");

                throw; // أو إرجاع استجابة فارغة أو معالجة الخطأ بالطريقة التي تناسب بنية المشروع
            }
        }


        public PagedResponse<ExpencesVM, ExpencesSummaryVM> GetAllAsync2(PaginationDTO dto, ExpencesSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new ExpencesSM();

            var query = Db.tbl_expences
                        .Include(x => x.tbl_users)
                        .Include(x => x.tbl_expences_sides)
                        .Include(x => x.tbl_branches)
                        .Where(x => x.IsDeleted != true && x.SysK == SysK);

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(x => x.Date_Time >= sm.FromDate);
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(x => x.Date_Time <= sm.ToDate);
            }

            if (sm.FromNum != null)
                query = query.Where(x => x.No >= sm.FromNum);

            if (sm.ToNum != null)
                query = query.Where(x => x.No <= sm.ToNum);

            if (!string.IsNullOrEmpty(sm.ExpencesSideId))
                query = query.Where(x => x.SideId == sm.ExpencesSideId);

            if (!string.IsNullOrEmpty(sm.CasherId))
                query = query.Where(x => x.Casher_Id == sm.CasherId);

            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                query = query.Where(x => x.BranchId == sm.BranchId.Value);
            }

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.Name.Contains(search) || (x.tbl_expences_sides != null && x.tbl_expences_sides.side_name.Contains(search)));
            }

            var totalCounts = query.Count();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("SideName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_expences_sides.side_name)
                        : query.OrderByDescending(p => p.tbl_expences_sides.side_name);
                }
                else if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_users.user_name)
                        : query.OrderByDescending(p => p.tbl_users.user_name);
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

            var rawData = query
                .Skip((dto.Page - 1) * dto.PageSize).Select(p => new
                {
                    p.Id,
                    p.No,
                    p.Name,
                    p.Value,
                    p.Date_Time,
                    UserName = p.tbl_users.user_name,
                    BranchName = p.tbl_branches.branch_name,
                    p.SideId,
                    SideName = p.tbl_expences_sides.side_name,
                    SafeId = p.tbl_MoneySafeTrxs
                  .Where(x => x.IsDeleted != true && x.SysK == p.SysK)
                  .Select(x => x.SafeId)
                  .FirstOrDefault()
                })
                .Take(dto.PageSize).ToList();

            var data = rawData.Select(p => new ExpencesVM
            {
                Id = p.Id,
                No = p.No,
                Name = p.Name,
                Value = Math.Round(p.Value, 2).removeZeros(),
                Date_Time = p.Date_Time,
                UserName = p.UserName,
                BranchName = p.BranchName,
                SideId = p.SideId,
                SideName = p.SideName,
                SafeId = p.SafeId
            }).ToList();
            //var data = rawData.Select(p => new ExpencesVM
            //{
            //    Id = p.Id,
            //    No = p.No,
            //    Name = p.Name,
            //    Value = Math.Round(p.Value, 2).removeZeros(),
            //    Date_Time = p.Date_Time,
            //    UserName = p.tbl_users?.user_name,
            //    BranchName = p.tbl_branches?.branch_name,
            //    SideId = p.SideId,
            //    SideName = p.tbl_expences_sides?.side_name,
            //    SafeId = p.tbl_MoneySafeTrxs.Where(x => x.ExpencesId == p.Id && x.IsDeleted != true && x.SysK == p.SysK).Select(x => x.SafeId).FirstOrDefault()
            //}).ToList();

            var summary = new ExpencesSummaryVM
            {
                TotalExpences = ( query.Sum(x => (decimal?)x.Value) ?? 0).removeZeros()
            };

            var resultWithSummary = PagedResponse<ExpencesVM, ExpencesSummaryVM>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
            f.InsertIntoLog("tbl_expences", " سجل المصروفات", "عرض", "عرض سجل المصروفات", null, null, null, UserId, SessionId, SysK);

            return resultWithSummary;
        }



        public async Task<PagedResponse<DropDownVM<string>>> GetAllExpensesSideAsync(PaginationDTO dto, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_expences_sides.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.side_name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("side_name", sortingDto.Dir);
                }
                else
                {
                    query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
                }
            }
            else
            {
                query = query.OrderBy(p => p.CreatedDate);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize).ToListAsync();

            var data = rawData.Select(p => new DropDownVM<string>
            {
                Id = p.Id,
                Name = p.side_name,
            }).ToList();

            var result = PagedResponse<DropDownVM<string>>.Create(data, dto.Page, dto.PageSize, totalCounts);

            return result;
        }

        public DropDownVM<string> GetExpensesSideById(string id)
        {
            var side = Db.tbl_expences_sides.FirstOrDefault(p =>
            p.Id == id &&
            p.SysK == SysK &&
            p.IsDeleted != true);

            if (side is null)
                throw new NotFoundException(Messages.ItemNotFound);

            return new DropDownVM<string> { Id = side.Id, Name = side.side_name };

        }

        public async Task<int> GetNoAsync()
        {
            return (await Db.tbl_expences
                            .Where(x => x.SysK == SysK)
                            .Select(x => (int?)x.No)
                            .MaxAsync() ?? 0) + 1;
        }

        public async Task<bool> AddEditExpencesAsync(ExpenceDTO dto, bool isEdit)
        {
            using (var trans = Db.Database.BeginTransaction())
            {
                try
                {
                    tbl_expences exp;

                    if (isEdit)
                    {
                        exp = await Db.tbl_expences.SingleAsync(p =>
                                p.Id == dto.Id &&
                                p.SysK == SysK &&
                                p.IsDeleted != true);

                        exp.Name = dto.Name;
                        exp.Value = dto.Value;
                        exp.Date_Time = dto.Date_Time;
                        exp.SideId = dto.SideId;
                        exp.BranchId = dto.BranchId;
                        exp.LastActionUserId = UserId;
                        exp.LastModifiedDate = DateTime.Now;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(dto.Id))
                            dto.Id = Guid.NewGuid().ToString();

                        exp = new tbl_expences
                        {
                            Id = dto.Id,
                            SysK = SysK,
                            Name = dto.Name,
                            Value = dto.Value,
                            Session_Id = dto.Session_Id,
                            Date_Time = dto.Date_Time,
                            IsDeleted = false,
                            No = dto.No,
                            Casher_Id = dto.Casher_Id,
                            SideId = dto.SideId,
                            BranchId = dto.BranchId,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId
                        };

                        Db.tbl_expences.Add(exp);
                    }

                    // 🔹 حفظ المصروف أولاً
                    await Db.SaveChangesAsync();

                    #region Money Safe Transactions

                    // حذف معاملات الخزينة القديمة
                    var oldSafes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.IsDeleted != true && p.ExpencesId == exp.Id && p.IsDeleted != true)
                        .ToListAsync();

                    foreach (var trx in oldSafes)
                    {
                        await moneyTrxBus.DeleteAsync(trx.Id);

                        ServerChanges.SaveServerChanges(new ServerChangeDTO()
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", trx.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });
                    }

                    // إضافة معاملات خزينة جديدة
                    if (dto.safes != null && dto.safes.Count > 0)
                    {
                        int nextNo = (await Db.tbl_MoneySafeTrxs
                                        .Where(x => x.SysK == SysK)
                                        .MaxAsync(x => (int?)x.No) ?? 0) + 1;

                        foreach (var safe in dto.safes)
                        {
                            if (dto.Value > 0)
                            {
                                var safeTrx = new tbl_MoneySafeTrxs()
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = nextNo++,
                                    ConstraintId = "2",
                                    MoneyIn = 0,
                                    MoneyOut = dto.Value,
                                    ExpencesId = exp.Id,
                                    CasherMachineId = MachineId,
                                    Date = dto.Date_Time,
                                    Notes = $"تسجيل مصروف رقم {exp.No} ({exp?.Name}) من الخزينة مباشرة",
                                    SafeId = safe.SafeId,
                                    SessionId = exp.Session_Id,
                                    UserId = dto.Casher_Id,
                                    InsertDate = DateTime.Now,
                                    IsDeleted = false,
                                    SysK = SysK
                                };

                                Db.tbl_MoneySafeTrxs.Add(safeTrx);

                                ServerChanges.SaveServerChanges(new ServerChangeDTO()
                                {
                                    connectionStr = Uow.CS,
                                    action = ServerAction.Insert,
                                    tableName = "tbl_MoneySafeTrxs",
                                    keysValues = new List<KeyValuePair<string, string>>()
                            {
                                new KeyValuePair<string, string>("Id", safeTrx.Id)
                            },
                                    machineId = Uow.MachineId,
                                    synchronization = Uow.sync,
                                    pos = Uow.pos,
                                    SysK = SysK
                                });
                            }
                        }

                        await Db.SaveChangesAsync();
                    }

                    #endregion

                    trans.Commit();

                    // ===== ServerChanges =====
                    ServerChangeDTO serverDto = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isEdit ? ServerAction.Update : ServerAction.Insert,
                        tableName = "tbl_expences",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", exp.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverDto);

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "tbl_expences",
                        "شاشة المصاريف",
                        isEdit ? "تعديل" : "إضافة",
                        isEdit
                            ? $"تم تعديل المصروف: {exp.Name}"
                            : $"تم إضافة مصروف جديد: {exp.Name}",
                        null,
                        null,
                        exp.Id,
                        dto.LastActionUserId ?? dto.CreatedUserId,
                        dto.Session_Id,
                        SysK
                    );

                    return true;
                }
                catch (Exception)
                {
                    trans.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task AddEditExpenceSideAsync(ExpenceSideDTO dto)
        {
            using (var transaction = Db.Database.BeginTransaction()) // 🌟 Transaction داخل القوسين
            {
                try
                {
                    tbl_expences_sides side;
                    bool isNew = string.IsNullOrEmpty(dto.Id);
                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.SideName))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        side = new tbl_expences_sides
                        {
                            Id = Guid.NewGuid().ToString(),
                            side_name = dto.SideName,
                            CreatedDate = dto.Date,
                            CreatedUserId = dto.UserId,
                            IsDeleted = false,
                            SysK = SysK
                        };
                        Db.tbl_expences_sides.Add(side);
                    }
                    else
                    {
                        side = await Db.tbl_expences_sides.FirstOrDefaultAsync(p => p.Id == dto.Id && p.SysK == SysK);
                        if (side == null)
                            throw new NotFoundException(Messages.ItemNotFound);

                        if (await ExistsByNameAsync(dto.SideName, dto.Id))
                            throw new ConflictException(Messages.NameAlreadyExists);

                        side.side_name = dto.SideName;
                        side.LastActionUserId = dto.UserId;
                        side.LastModifiedDate = dto.Date;
                    }

                    await Db.SaveChangesAsync();
                    transaction.Commit(); // 🌟 Commit قبل ServerChanges و Log

                    // ===== ServerChanges =====
                    ServerChangeDTO change = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_expences_sides",
                        keysValues = new List<KeyValuePair<string, string>>() { new KeyValuePair<string, string>("Id", side.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(change);

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "tbl_expences_sides",
                        "شاشة جهات المصاريف",
                        isNew ? "إضافة" : "تعديل",
                        isNew ? $"تم إضافة جهة مصروف جديدة: {side.side_name}" : $"تم تعديل جهة المصروف: {side.side_name}",
                        null,
                        null,
                        side.Id,
                        dto.UserId,
                        null, // هنا ممكن تحط SessionId لو موجود
                        SysK
                    );
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task<bool> DeleteExpenceAsync(string expenceId)
        {
            List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    // جلب المصروف
                    var exp = await Db.tbl_expences
                        .SingleOrDefaultAsync(p => p.Id == expenceId && p.SysK == SysK && p.IsDeleted != true);

                    if (exp == null)
                        return false;

                    // حذف منطقي
                    exp.IsDeleted = true;
                    exp.LastActionUserId = UserId;
                    exp.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();

                    #region Delete MoneySafeTrxs

                    var safes = await Db.tbl_MoneySafeTrxs
                        .Where(p => p.ExpencesId == exp.Id && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var safe in safes)
                    {
                        await moneyTrxBus.DeleteAsync(safe.Id);

                        serverChangeDTOs.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_MoneySafeTrxs",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", safe.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    #endregion

                    transaction.Commit();

                    // ===== ServerChanges =====
                    serverChangeDTOs.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_expences",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", exp.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    });

                    foreach (var sc in serverChangeDTOs)
                        ServerChanges.SaveServerChanges(sc);

                    // ===== Insert Log =====
                    f.InsertIntoLog(
                        "tbl_expences",
                        "شاشة المصاريف",
                        "حذف",
                        $"تم حذف المصروف: {exp.Name}",
                        null,
                        null,
                        exp.Id,
                        UserId,
                        null,
                        SysK
                    );

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw new ServerException(Messages.ErrorWhileDeleting);
                }
            }
        }

        public async Task<bool> DeleteExpenceSideAsync(string sideId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var side = await Db.tbl_expences_sides
                        .FirstOrDefaultAsync(p =>
                            p.Id == sideId &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                    if (side == null)
                        return false;

                    bool hasExpenses = await Db.tbl_expences.AnyAsync(x =>
                        x.SideId == sideId &&
                        x.SysK == SysK &&
                        x.IsDeleted != true);

                    if (hasExpenses)
                    {
                        throw new BadRequestException(
                            Messages.ExpenceSideHasTransactions);
                    }

                    side.IsDeleted = true;
                    side.LastActionUserId = UserId;
                    side.LastModifiedDate = DateTime.Now;

                    int saved = await Db.SaveChangesAsync();

                    transaction.Commit();

                    if (saved > 0)
                    {
                        var serverChange = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Delete,
                            tableName = "tbl_expences_sides",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", side.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        };

                        ServerChanges.SaveServerChanges(serverChange);

                        f.InsertIntoLog(
                            "tbl_expences_sides",
                            "شاشة المصاريف",
                            "حذف",
                            $"تم حذف جهة المصروف: {side.side_name}",
                            null,
                            null,
                            side.Id,
                            UserId,
                            null,
                            SysK
                        );

                        return true;
                    }

                    return false;
                }
                catch (BadRequestException)
                {
                    transaction.Rollback();
                    throw;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw new ServerException(Messages.ErrorWhileDeleting);
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_expences_sides
                .AnyAsync(p => p.side_name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }
        public ReportDTO GetExpencesReport(
        int? fromNo,
        int? toNo,
        DateTime? fromDate,
        DateTime? toDate,
        string sideId,
        int langIndex)
        {
            string where = $"And dbo.tbl_expences.SysK ='{SysK}'";

            if (fromNo != null)
                where = where + $" and tbl_expences.No >= {fromNo} ";

            if (toNo != null)
                where = where + $" and tbl_expences.No <= {toNo.Value} ";

            if (fromDate != null)
                where = where + $" and tbl_expences.Date_Time >= '{fromDate.Value.ToString("yyyy/MM/dd")}' ";

            if (toDate != null)
                where = where + $" and tbl_expences.Date_Time <= '{toDate.Value.ToString("yyyy/MM/dd")}'";

            if (!string.IsNullOrEmpty(sideId))
                where = where + $" and tbl_expences.SideId  = N'{sideId}'";


            string query = $@"SELECT 
                                     tbl_expences.Name,
                                     tbl_expences.Value,
                                     FORMAT(tbl_expences.Date_Time, 'yyyy/MM/dd hh:mm tt', 'ar-EG') AS [Date_Time],
                                     tbl_users.user_name,
                                     tbl_expences.No,
                                     tbl_expences.SideName,
                                     tbl_expences.SideId,
                                     tbl_expences.IsDeleted
                              FROM tbl_expences INNER JOIN
                                     tbl_users ON tbl_expences.Casher_Id = tbl_users.Id And tbl_expences.SysK = tbl_users.SysK
                              WHERE  ISNULL(tbl_expences.IsDeleted, 0) <> 1 {where} 
                              ORDER BY tbl_expences.No";

            string reportName = "Expences_AR.rpt";
            string reportTitle = "تقرير مصروفات";

            if (langIndex == 1)
            {
                reportName = "Expences_EN.rpt";
                reportTitle = "Expences Report";
            }

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
            };
        }

        public ReportDTO GetExpencesSmallReport(
        int? fromNo,
        int? toNo,
        DateTime? fromDate,
        DateTime? toDate,
        string sideId,
        int langIndex)
        {
            string where = $"And dbo.tbl_expences.SysK ='{SysK}'";

            if (fromNo != null)
                where = where + $" and tbl_expences.No >= {fromNo} ";

            if (toNo != null)
                where = where + $" and tbl_expences.No <= {toNo.Value} ";

            if (fromDate != null)
            {
                fromDate = DateFilterHelper.NormalizeFrom(fromDate);
                where = where + $" and tbl_expences.Date_Time >= '{fromDate.Value.ToString("yyyy/MM/dd")}' ";
            }

            if (toDate != null)
            {
                toDate = DateFilterHelper.NormalizeTo(toDate);
                where = where + $" and tbl_expences.Date_Time <= '{toDate.Value.ToString("yyyy/MM/dd")}'";
            }

            if (!string.IsNullOrEmpty(sideId))
                where = where + $" and tbl_expences.SideId  = N'{sideId}'";

            string query = $@"SELECT tbl_expences.Name, tbl_expences.Value, CONVERT(varchar(10), tbl_expences.Date_Time, 103) AS Date_Time, tbl_users.user_name, tbl_expences.No, tbl_expences.SideName, tbl_expences.SideId, tbl_expences.IsDeleted
                              FROM   tbl_expences INNER JOIN
                                     tbl_users ON tbl_expences.Casher_Id = tbl_users.Id And tbl_expences.SysK = tbl_users.SysK
                              WHERE  ISNULL(tbl_expences.IsDeleted, 0) <> 1 {where} ORDER BY tbl_expences.No";

            string reportName = langIndex == 1 ? "Expences_80mm_EN.rpt" : "Expences_80mm.rpt";
            string reportTitle = langIndex == 1 ? "Expences Report Small" : "تقرير مصروفات";

      

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
            };
        }
    }
}