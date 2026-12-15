using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using OneClickData.Extentions;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Data.SqlClient;
using OneClickData.Models;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Data;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class MoneySafesBusiness : BaseService
    {
        Functions f;
        public MoneySafesBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<MoneySafesVM>> GetAllAsync(PaginationDTO dto, int? branchId, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var query = Db.tbl_MoneySafes
                .Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (branchId != null)
                query = query.Where(x => x.BranchId == branchId);

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(x => x.Name.Contains(search));
            }

            var totalCounts = await query.CountAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("No", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("Name", sortingDto.Dir);
                }
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_branches.branch_name)
                        : query.OrderByDescending(p => p.tbl_branches.branch_name);
                }
                else if (sortingDto.ColumnName.Equals("OpenBalance", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderByDynamic("OpenBalance", sortingDto.Dir);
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

            var entities = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            var data = entities.Select(p => new MoneySafesVM
            {
                Id = p.Id,
                No = p.No,
                Name = p.Name,
                BranchName = p.tbl_branches?.branch_name,
                OpenBalance = p.OpenBalance,
                IsDefault = p.IsDefault ?? false,
                IsVisa = p.IsVisa ?? false,
                IsVisible = p.IsVisible ?? false
            }).ToList();

            return PagedResponse<MoneySafesVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<MoneySafesVM> GetByIdAsync(string id)
        {
            var obj = await Db.tbl_MoneySafes.FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);
            if (obj is null)
                throw new NotFoundException(Messages.TreasuryNotFound);

            MoneySafesVM moneySafe = new MoneySafesVM()
            {
                Id = obj.Id,
                No = obj.No,
                Name = obj.Name,
                BranchId = obj.BranchId,
                BranchName = obj.tbl_branches.branch_name,
                OpenBalance = obj.OpenBalance,
                IsDefault = obj.IsDefault ?? false,
                IsVisa = obj.IsVisa ?? false,
                IsVisible = obj.IsVisible ?? false
            };

            return moneySafe;
        }

        public async Task<int> GetMoneySafeMaxNoAsync()
        {
            var max = await Db.tbl_MoneySafes.Where(x => x.SysK == SysK).Select(x => (int?)x.No).MaxAsync();
            return (max ?? 0) + 1;
        }

        public async Task<bool> AddEditMoneySafeAsync(MoneySafeDTO dto)
        {
            if (dto == null)
                throw new BadRequestException(Messages.DataRequired);

            if (dto.OpenBalance < 0)
                throw new BadRequestException(Messages.OpeningBalanceCannotBeNegative);

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new BadRequestException(Messages.TreasuryNameRequired);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    bool isNew = string.IsNullOrEmpty(dto.Id);
                    tbl_MoneySafes obj;

                    if (!await Db.tbl_branches.AnyAsync(p =>
                        p.Id == dto.BranchId &&
                        p.IsDeleted != true &&
                        p.SysK == SysK))
                    {
                        throw new BadRequestException(Messages.TreasuryBranchRequired);
                    }

                    if (dto.IsVisa)
                    {
                        bool hasAnotherVisaSafe = await Db.tbl_MoneySafes.AnyAsync(x =>
                            x.IsDeleted != true &&
                            x.SysK == SysK &&
                            x.BranchId == dto.BranchId &&
                            x.IsVisa == true &&
                            x.Id != dto.Id);

                        if (hasAnotherVisaSafe)
                            throw new ConflictException(Messages.CannotInsertTwoVisaSafe);
                    }

                    if (isNew)
                    {
                        if (await ExistsByNameAsync(dto.Name))
                            throw new ConflictException(Messages.TreasuryAlreadyExists);

                        obj = new tbl_MoneySafes
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = dto.No,
                            IsDefault = dto.IsDefault,
                            IsVisa = dto.IsVisa,
                            IsVisible = dto.IsVisible,
                            BranchId = dto.BranchId,
                            Name = dto.Name,
                            OpenBalance = dto.OpenBalance,
                            IsDeleted = false,
                            InsertDate = DateTime.Now,
                            CreatedUserId = UserId,
                            CreatedDate = DateTime.Now,
                            SysK = SysK
                        };

                        Db.tbl_MoneySafes.Add(obj);
                    }
                    else
                    {
                        obj = await Db.tbl_MoneySafes.FirstOrDefaultAsync(p =>
                            p.Id == dto.Id &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                        if (obj == null)
                            throw new NotFoundException(Messages.TreasuryNotFound);

                        if (await ExistsByNameAsync(dto.Name, dto.Id))
                            throw new ConflictException(Messages.TreasuryAlreadyExists);

                        obj.BranchId = dto.BranchId;
                        obj.Name = obj.Id != "11111111" ? dto.Name : obj.Name;
                        obj.No = dto.No;
                        obj.IsDefault = dto.IsDefault;
                        obj.IsVisa = dto.IsVisa;
                        obj.IsVisible = dto.IsVisible;
                        obj.OpenBalance = dto.OpenBalance;
                        obj.LastActionUserId = UserId;
                        obj.LastModifiedDate = DateTime.Now;
                    }

                    await Db.SaveChangesAsync();

                    tr.Commit();

                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = isNew ? ServerAction.Insert : ServerAction.Update,
                        tableName = "tbl_MoneySafes",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", obj.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverChange);

                    f.InsertIntoLog(
                        "tbl_MoneySafes",
                        "شاشة الخزينة",
                        isNew ? "إضافة" : "تعديل",
                        isNew
                            ? $"تم إضافة خزينة {obj.Name}"
                            : $"تم تعديل خزينة {obj.Name}",
                        null,
                        null,
                        obj.Id,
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

        public async Task<bool> DeleteMoneySafeAsync(string id)
        {
            if (id == "1")
                throw new ConflictException(Messages.CantDeleteMainSafes);

            var obj = await Db.tbl_MoneySafes
                        .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted != true && p.SysK == SysK);

            if (obj == null)
                throw new NotFoundException(Messages.TreasuryNotFound);

            if (obj.Id == "11111111" || obj.Id == "22222222")
            {
                throw new ConflictException(Messages.SafeCannotBeDeleted);
            }

            if (obj.tbl_MoneySafeTrxs.Any(x => x.IsDeleted != true && x.SysK == SysK))
                throw new ConflictException(Messages.CannotDeleteTreasuryWithTransactions);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    obj.IsDeleted = true;
                    obj.LastModifiedDate = DateTime.Now;
                    obj.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Delete,
                        tableName = "tbl_MoneySafes",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", obj.Id.ToString()) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    f.InsertIntoLog(
                        "tbl_MoneySafes",
                        "شاشة الخزينة",
                        "حذف",
                        $"تم حذف خزينة {obj.Name}",
                        null,
                        null,
                        obj.Id.ToString(),
                        UserId,
                        null,
                        SysK);

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw new ServerException(Messages.ErrorSavingData);
                }
            }
        }

        private async Task<bool> ExistsByNameAsync(string name, string excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            name = name.Trim();

            return await Db.tbl_MoneySafes
                .AnyAsync(p => p.Name == name &&
                p.IsDeleted != true &&
                p.SysK == SysK &&
                (excludeId == null || p.Id != excludeId));
        }

        public async Task<MoneySafeResponseVM> GetMoneySafeReport(PaginationDTO dto, string safeId)
        {
            if (dto == null)
                dto = new PaginationDTO();

            var response = new MoneySafeResponseVM
            {
                Summary = new MoneySafeSummaryVM
                {
                    OpenBalance = 0,
                    TotalMoneyIn = 0,
                    TotalMoneyOut = 0,
                    FinalBalance = 0,
                },
                Data = new List<MoneySafesTrxsVM>(),
                Page = dto.Page,
                PageSize = dto.PageSize,
                TotalCounts = 0,
                TotalPages = 0
            };

            var safe = await Db.tbl_MoneySafes
                .FirstOrDefaultAsync(p => p.Id == safeId && p.IsDeleted != true && p.SysK == SysK);

            if (safe == null)
                return response;

            var query = Db.tbl_MoneySafeTrxs
                .Where(p => p.IsDeleted != true && p.SafeId == safeId && p.SysK == SysK);

            decimal moneyIn = await query.SumAsync(p => p.MoneyIn) ?? 0;
            decimal moneyOut = await query.SumAsync(p => p.MoneyOut) ?? 0;

            response.Summary = new MoneySafeSummaryVM
            {
                OpenBalance = safe.OpenBalance ?? 0,
                TotalMoneyIn = moneyIn,
                TotalMoneyOut = moneyOut,
                FinalBalance = (safe.OpenBalance ?? 0) + moneyIn - moneyOut,
            };

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string search = dto.Search.Trim();
                query = query.Where(p =>
                    p.Notes.Contains(search) ||
                    p.tbl_MoneySafeConstraints.Name.Contains(search));
            }

            response.TotalCounts = await query.CountAsync();
            response.TotalPages = (int)Math.Ceiling(
                response.TotalCounts / (double)dto.PageSize);

            var data = await query
                .OrderByDescending(p => p.No)
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize).ToListAsync();

            response.Data = data
                .Select(x => new MoneySafesTrxsVM
                {
                    Id = x.Id,
                    No = x.No,
                    Date = x.Date.ToShortDateString(),
                    Time = x.Date.ToShortTimeString(),
                    MachineName = x.tbl_cashier_machines.Name,
                    SafeName = x.tbl_MoneySafes.Name,
                    ConstraintName = x.tbl_MoneySafeConstraints.Name.GetLocalized(x.tbl_MoneySafeConstraints.NameEn),
                    MoneyIn = x.MoneyIn ?? 0,
                    MoneyOut = x.MoneyOut ?? 0,
                    Session = x.tbl_casher_sessions == null
                        ? ""
                        : x.tbl_casher_sessions.No.ToString(),
                    Notes = x.Notes
                }).ToList();

            return response;
        }

        public async Task<MonthlySafeReportVM> GetMonthlySafeReportAsync(DateSM sm, string sessionId, int langIndex = 0)
        {

            if (sm == null)
                sm = new DateSM();
            MonthlySafeReportVM AllList = new MonthlySafeReportVM();

            sm.FromDate = sm.FromDate ?? DateTime.Now;
            sm.ToDate = sm.ToDate ?? DateTime.Now.AddDays(1).AddSeconds(-1);

            sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
            sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);

            #region loadSessions
            var lst = await Db.tbl_casher_sessions.Where(p => p.SysK == SysK && p.DateFrom >= sm.FromDate && p.DateTo <= sm.ToDate && p.IsDeleted != true).OrderByDescending(p => p.No).ToListAsync();

            var sessions = lst.Select(x => new
            {
                x.Id,
                x.No,
                x.DateFrom,
                x.DateTo,
                PreBalance = Math.Round((double)x.PreBalance, 2, MidpointRounding.AwayFromZero),
                FinalBalance = Math.Round(x.FinalBalance == null ? 0 : x.FinalBalance.Value, MidpointRounding.AwayFromZero),
                x.tbl_users.user_name
            }).ToList();

            foreach (var session in sessions)
            {
                CasherSessions tbl_Casher_SessionsVM = new CasherSessions()
                {
                    Id = session.Id,
                    No = session.No,
                    DateFrom = session.DateFrom?.ToString("yyyy/MM/dd  hh:mm tt") ?? "",
                    DateTo = session.DateTo?.ToString("yyyy/MM/dd  hh:mm tt") ?? "",
                    UserName = session.user_name,
                    PreBalance = (decimal)session.PreBalance,
                    FinalBalance = session.FinalBalance.removeZeros()
                };
                AllList.CasherSessions.Add(tbl_Casher_SessionsVM);
            }

            #endregion
            #region loadInOut
            var lst2 = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.IsDeleted != true).Select(x => new
            {
                Id = x.Id,
                Value = x.Value,
                IsIn = x.Is_In,
                Date = x.Date,
                Side = (x.Side != null && x.Side != "")
            ? x.Side
            : Db.tbl_MoneySafeTrxs
                .Where(m => m.BoxInOutId == x.Id && m.SysK == SysK && m.IsDeleted != true)
                .Select(m => langIndex == 1 ? m.tbl_MoneySafeConstraints.NameEn : m.tbl_MoneySafeConstraints.Name)
                .FirstOrDefault(),
                Safe = Db.tbl_MoneySafeTrxs.Where(m => m.Id == x.SafeTrxID && m.SysK == SysK && m.IsDeleted != true).Select(m => m.tbl_MoneySafes.Name).FirstOrDefault(),

                SessionId = x.Session_Id
            })
            .Union(Db.tbl_expences.Where(p => p.IsDeleted != true && p.SysK == SysK).Select(x => new
            {
                Id = x.Id,
                Value = x.Value,
                IsIn = false,
                Date = x.Date_Time,
                Side = x.tbl_expences_sides.side_name,
                Safe = Db.tbl_MoneySafeTrxs.Where(m => m.ExpencesId == x.Id && m.SysK == SysK && m.IsDeleted != true).Select(m => m.tbl_MoneySafes.Name).FirstOrDefault(),
                SessionId = x.Session_Id,
            })).OrderBy(p => p.Date).ToListAsync();

            if (!string.IsNullOrEmpty(sessionId))
                lst2 = lst2.Where(p => p.SessionId == sessionId).ToList();
            else
                lst2 = lst2.Where(p => p.Date >= sm.FromDate && p.Date <= sm.ToDate).ToList();

            foreach (var item in lst2)
            {
                BoxInOut tbl_box_inoutVM = new BoxInOut()
                {
                    Side = item.Side,
                    Date = item.Date.ToString(),
                    Value = item.Value,
                    Type = item.IsIn ? Messages.Incoming : Messages.Outgoing,
                    Safe = item.Safe
                };
                AllList.BoxInOut.Add(tbl_box_inoutVM);
            }
            #endregion
            #region loadItems
            DataTable Data = null;
            if (!string.IsNullOrEmpty(sessionId))
                Data = GetItemsSoldQuantityAdo(SysK, BranchId, sessionId, null, null, null, null);
            else
                Data = GetItemsSoldQuantityAdo(SysK, BranchId, null, null, null, sm.FromDate, sm.ToDate);

            object sumObject = (object)Data.Compute("Sum(totalP)", string.Empty);

            foreach (DataRow item in Data.Rows)
            {
                ViewSoldItemsCacheVM ViewSoldItemsCacheVM = new ViewSoldItemsCacheVM()
                {
                    No = Convert.ToInt32(item["No"]),
                    Barcode = item["Barcode"].ToString(),
                    Name = item["Name"].ToString(),
                    Categoryname = item["category_name"].ToString(),
                    PriceList = Convert.ToDecimal(item["PriceList"]),
                    Quantity = Convert.ToDecimal(item["totalQ"]),
                    TotalPBeforeDis = Convert.ToDecimal(item["totalPBeforeDis"]),
                    AvgPrice = (Double)item["avgPrice"],
                    ProductUnitName = item["ProductUnitName"].ToString(),
                };
                AllList.SoldItems.Add(ViewSoldItemsCacheVM);
            }
            #endregion

            decimal totalIn = lst2.Where(p => p.IsIn == true).Sum(p => p.Value).removeZeros();
            decimal totalOut = lst2.Where(p => p.IsIn != true).Sum(p => p.Value).removeZeros();
            decimal totalSales = sumObject == DBNull.Value ? 0 : Convert.ToDecimal(sumObject).removeZeros();
            var cSum = calcSum(totalSales, totalIn, totalOut);
            AllList.TotalIn = totalIn;
            AllList.TotalOut = totalOut;
            AllList.TotalSales = totalSales;
            AllList.Final = cSum;
            return AllList;
        }

        private DataTable GetItemsSoldQuantityAdo(string sysK, int? BranchId = null, string SessionId = null, string CategoryId = null, string type = null, DateTime? datefrom = null, DateTime? dateto = null, string search = "", int? menuId = null, DateTime? sessiondate = null, string SalaCaptainId = null)
        {
            string Query = $@"
SELECT 
    No, 
    Barcode, 
    Name,
    category_name, 
    PriceList,
    totalQ, 
    totalPBeforeDis, 
    ROUND((totalPBeforeDis / NULLIF(totalQ,0)), 2) as avgPrice,
    ProductUnitName, 
    DiscountValue, 
    totalP, 
    TotalCost
FROM (
    SELECT
        No,
        Barcode,
        Name,
        category_name,
        CONVERT(float, PriceList) as PriceList,

        CONVERT(float, SUM(Quantity * QuantityFromParentForSoldUnit) 
            / MAX(QuantityFromParentForProductUnit)) AS totalQ,

        CONVERT(float, SUM(TotalPrice)) AS totalP,

        ProductUnitName,

        SUM(DiscountValue) AS DiscountValue,

        CONVERT(float, SUM(TotalPrice + DiscountValue)) AS totalPBeforeDis,

        CONVERT(float, SUM(TotalCost)) as TotalCost

    FROM View_SoldItems 
    WHERE 1=1 AND SysK = '{sysK}' ";

            if (SessionId != null)
                Query += $" and Session_Id=N'{SessionId}' ";

            if (CategoryId != null)
                Query += $" and Category_Id =N'{CategoryId}' ";

            if (SalaCaptainId != null)
                Query += $" and SalaCaptinId =N'{SalaCaptainId}' ";

            if (menuId != null)
                Query += $" and MenuId = {menuId} ";

            if (datefrom != null)
                Query += $" and Date >= '{datefrom.Value:yyyy-MM-dd HH:mm:ss}'";

            if (dateto != null)
                Query += $" and Date < '{dateto.Value:yyyy-MM-dd HH:mm:ss}'";

            if (sessiondate != null)
                Query += $" and StartSession >= '{sessiondate.Value:yyyy-MM-dd}' and StartSession < '{sessiondate.Value.AddDays(1):yyyy-MM-dd}'";

            if (type != null)
                Query += $" and type=N'{type}' ";

            if (BranchId != null)
                Query += $" and BranchId={BranchId} ";

            if (!string.IsNullOrWhiteSpace(search))
                Query += $" and Name like N'%{search}%' ";

            Query += @"
    GROUP BY 
        No, 
        Barcode, 
        Name, 
        category_name, 
        ProductUnitName, 
        PriceList
) x
WHERE totalQ <> 0
ORDER BY totalQ DESC";

            return f.GetDataTable(Query);
        }

        private decimal calcSum(decimal TotalSales, decimal TotalIn, decimal TotalOut)
        {
            return (Convert.ToDecimal(TotalIn) + Convert.ToDecimal(TotalSales) - Convert.ToDecimal(TotalOut)).removeZeros();
        }

        #region Get Safe Statement With Summary

        public SafeStatementResponseVM GetSafeStatementWithSummary(SafeStatementFilterDTO dto)
        {
            var response = new SafeStatementResponseVM();

            if (dto == null || string.IsNullOrEmpty(dto.SafeId))
                return response;

            DateTime? startDate = DateFilterHelper.NormalizeFrom(dto.FromDate);
            DateTime? endDate = DateFilterHelper.NormalizeTo(dto.ToDate);

            string query = $@"DECLARE @MoneySafeId NVARCHAR(50) = N'{dto.SafeId}';

        SELECT
            t.Id AS Id,
            t.Date AS [date],
            t.No AS OperationNo,
            ISNULL(t.Notes, '') + '---' + ISNULL(t.SafeNotes,'') AS Statement,

            CASE
                WHEN t.MoneyIn > 0 THEN CONVERT(decimal(18,2), t.MoneyIn)
                WHEN t.MoneyOut < 0 THEN CONVERT(decimal(18,2), ABS(t.MoneyOut))
                ELSE 0
            END AS depitor,

            CASE
                WHEN t.MoneyOut > 0 THEN CONVERT(decimal(18,2), t.MoneyOut)
                WHEN t.MoneyIn < 0 THEN CONVERT(decimal(18,2), ABS(t.MoneyIn))
                ELSE 0
            END AS creditor

        FROM tbl_MoneySafeTrxs t
        WHERE t.SafeId = @MoneySafeId
            AND (t.IsDeleted <> 1 OR t.IsDeleted IS NULL)
            AND t.SysK = '{SysK}'

            -- ✅ استبعاد الفواتير اللي IsDone = false
            AND NOT EXISTS (
                SELECT 1 
                FROM tbl_SaleBills b 
                WHERE b.Id = t.BillId 
                  AND b.IsDone = 0
                  AND (b.IsDeleted IS NULL OR b.IsDeleted = 0)
            )";

            DataTable dt = f.GetDataTable(query);

            var trxs = dt.AsEnumerable()
                .Select(r => new
                {
                    Id = r["Id"].ToString(),
                    Date = Convert.ToDateTime(r["date"]),
                    OperationNo = r["OperationNo"]?.ToString(),
                    Statement = r["Statement"].ToString(),
                    depitor = Convert.ToDecimal(r["depitor"]),
                    creditor = Convert.ToDecimal(r["creditor"])
                })
                .ToList();

            // Search Filter
            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                trxs = trxs
                    .Where(x =>
                        x.Statement != null &&
                        x.Statement.IndexOf(dto.Search, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            // Date Filter
            trxs = trxs
                .Where(x =>
                    (startDate == null || x.Date >= startDate) &&
                    (endDate == null || x.Date <= endDate))
                .OrderBy(x => x.Date)
                .ToList();

            decimal openingBalance = 0;

            if (startDate != null)
            {
                string openQuery = $@"
            DECLARE @DateTo DATETIME = '{startDate:yyyy-MM-dd HH:mm:ss}';

            SELECT
                ISNULL(S.OpenBalance,0)
                + ISNULL(SUM(T.MoneyIn),0)
                - ISNULL(SUM(T.MoneyOut),0) AS Balance
            FROM tbl_MoneySafes S
            LEFT JOIN tbl_MoneySafeTrxs T
                ON T.SafeId = S.Id
                AND (T.IsDeleted = 0 OR T.IsDeleted IS NULL)
                AND T.Date < @DateTo
                AND T.SysK = S.SysK
                -- ✅ استبعاد الفواتير اللي IsDone = false
                AND NOT EXISTS (
                    SELECT 1 
                    FROM tbl_SaleBills b 
                    WHERE b.Id = T.BillId 
                      AND b.IsDone = 0
                      AND (b.IsDeleted IS NULL OR b.IsDeleted = 0)
                )
            WHERE S.Id = '{dto.SafeId}'
                AND S.SysK = '{SysK}'
                AND ISNULL(S.IsDeleted,0) <> 1
            GROUP BY S.OpenBalance";

                DataTable openDt = f.GetDataTable(openQuery);

                if (openDt.Rows.Count > 0)
                    openingBalance = openDt.Rows[0].Field<decimal?>("Balance") ?? 0;
            }
            else
            {
                string openQuery = $@"
            SELECT ISNULL(OpenBalance,0) AS OpenBalance
            FROM tbl_MoneySafes
            WHERE Id = '{dto.SafeId}'
                AND SysK = '{SysK}'
                AND ISNULL(IsDeleted,0) <> 1
            ";

                DataTable openDt = f.GetDataTable(openQuery);

                if (openDt.Rows.Count > 0)
                    openingBalance = openDt.Rows[0].Field<decimal?>("OpenBalance") ?? 0;
            }

            decimal balance = openingBalance;
            decimal totalIn = 0;
            decimal totalOut = 0;

            if (openingBalance != 0)
            {
                response.Data.Add(new SafeAccountVM
                {
                    Id = "0",
                    Date = startDate ?? DateTime.Now,
                    OperationNo = "",
                    Statement = Messages.OpeningBalance,
                    depitor = openingBalance >= 0 ? openingBalance : 0,
                    creditor = openingBalance < 0 ? Math.Abs(openingBalance) : 0,
                    balance = openingBalance
                });
            }

            foreach (var trx in trxs)
            {
                balance += trx.depitor - trx.creditor;

                totalIn += trx.depitor;
                totalOut += trx.creditor;

                response.Data.Add(new SafeAccountVM
                {
                    Id = trx.Id,
                    Date = trx.Date,
                    OperationNo = trx.OperationNo,
                    Statement = trx.Statement,
                    depitor = trx.depitor,
                    creditor = trx.creditor,
                    balance = balance
                });
            }

            response.Summary = new SafeStatementSummaryVM
            {
                OpeningBalance = openingBalance,
                TotalIn = totalIn,
                TotalOut = totalOut,
                FinalBalance = balance
            };

            return response;
        }

        public class SafeStatementResponseVM
        {
            public List<SafeAccountVM> Data { get; set; } = new List<SafeAccountVM>();
            public SafeStatementSummaryVM Summary { get; set; } = new SafeStatementSummaryVM();
        }

        #endregion

        #region Get Safe Balance Async

        public async Task<decimal> GetSafeBalanceAsync(string safeId, DateTime dateTo)
        {
            var safe = await Db.tbl_MoneySafes
                .Where(x =>
                    x.Id == safeId &&
                    x.IsDeleted != true &&
                    x.SysK == SysK)
                .Select(x => new
                {
                    x.OpenBalance
                })
                .FirstOrDefaultAsync();

            if (safe == null)
                return 0;

            decimal openBalance = safe.OpenBalance ?? 0;

            // ✅ جلب IDs الفواتير اللي IsDone = false
            var excludedBillIds = await Db.tbl_SaleBills
                .Where(b =>
                    b.IsDone == false &&
                    (b.IsDeleted == null || b.IsDeleted == false))
                .Select(b => b.Id)
                .ToListAsync();

            var result = await Db.tbl_MoneySafeTrxs
                .Where(x =>
                    x.SafeId == safeId &&
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    x.Date < dateTo &&
                    // ✅ استبعاد الحركات المتعلقة بفواتير IsDone = false
                    (x.BillId == null || !excludedBillIds.Contains(x.BillId)))
                .GroupBy(x => 1)
                .Select(g => new
                {
                    MoneyIn = g.Sum(x => (decimal?)x.MoneyIn) ?? 0,
                    MoneyOut = g.Sum(x => (decimal?)x.MoneyOut) ?? 0
                })
                .FirstOrDefaultAsync();

            if (result == null)
                return openBalance;

            return openBalance + result.MoneyIn - result.MoneyOut;
        }

        #endregion

        #region Load All Safes Async

        public async Task<List<SafeSettlementRowDTO>> LoadAllSafesAsync(DateTime dateTo)
        {
            var safes = await Db.tbl_MoneySafes
                .Where(x =>
                    x.IsDeleted != true && x.IsVisible == true &&
                    x.SysK == SysK)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    OpenBalance = x.OpenBalance ?? 0
                })
                .ToListAsync();

            // ✅ جلب IDs الفواتير اللي IsDone = false
            var excludedBillIds = await Db.tbl_SaleBills
                .Where(b =>
                    b.IsDone == false &&
                    (b.IsDeleted == null || b.IsDeleted == false))
                .Select(b => b.Id)
                .ToListAsync();

            var trxs = await Db.tbl_MoneySafeTrxs
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    x.Date < dateTo &&
                    // ✅ استبعاد الحركات المتعلقة بفواتير IsDone = false
                    (x.BillId == null || !excludedBillIds.Contains(x.BillId)))
                .GroupBy(x => x.SafeId)
                .Select(g => new
                {
                    SafeId = g.Key,
                    MoneyIn = g.Sum(x => (decimal?)x.MoneyIn) ?? 0,
                    MoneyOut = g.Sum(x => (decimal?)x.MoneyOut) ?? 0
                })
                .ToListAsync();

            var result = from s in safes
                         join t in trxs on s.Id equals t.SafeId into gj
                         from sub in gj.DefaultIfEmpty()
                         select new SafeSettlementRowDTO
                         {
                             SafeId = s.Id,
                             SafeName = s.Name,
                             Balance = s.OpenBalance + (sub?.MoneyIn ?? 0) - (sub?.MoneyOut ?? 0),
                             RealBalance = 0,
                             Increase = 0,
                             Decrease = 0
                         };

            return result.ToList();
        }

        #endregion

        #region Save Settlement Async

        public async Task<bool> SaveSettlementAsync(List<SafeSettlementRowDTO> rows, DateTime trxDate)
        {
            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var row in rows)
                    {
                        if (row.Increase == 0 && row.Decrease == 0)
                            continue;

                        int nextNo = await GetNextNoAsync();

                        var trx = new tbl_MoneySafeTrxs
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = nextNo,
                            CasherMachineId = Uow.MachineId,
                            ConstraintId = "8",
                            Date = trxDate,
                            MoneyIn = row.Increase,
                            MoneyOut = row.Decrease,
                            SafeId = row.SafeId,
                            Notes = "تسوية الخزنة",
                            InsertDate = DateTime.Now,
                            IsDeleted = false,
                            SysK = SysK
                        };

                        Db.tbl_MoneySafeTrxs.Add(trx);

                        ServerChanges.SaveServerChanges(
                            new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_MoneySafeTrxs",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });

                        f.InsertIntoLog("tbl_MoneySafeTrxs", "تسوية الخزائن", "إضافة", $"تم تسوية خزنة رقم {nextNo}", null, null, trx.Id, UserId, null, SysK);
                    }

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    return true;
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        #endregion

        #region Get Next No Async

        private async Task<int> GetNextNoAsync()
        {
            var max = await Db.tbl_MoneySafeTrxs.Where(x => x.SysK == SysK).Select(x => (int?)x.No).MaxAsync();
            return (max ?? 0) + 1;
        }

        #endregion

        #region Get All Safes Balance Async

        public async Task<List<SafeBalanceDTO>> GetAllSafesBalanceAsync(DateTime? dateTo = null)
        {
            DateTime date = dateTo ?? DateTime.Now.AddDays(1);

            var safes = await Db.tbl_MoneySafes
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    OpenBalance = x.OpenBalance ?? 0,
                    x.InsertDate
                })
                .ToListAsync();

            // ✅ جلب IDs الفواتير اللي IsDone = false
            var excludedBillIds = await Db.tbl_SaleBills
                .Where(b =>
                    b.IsDone == false &&
                    (b.IsDeleted == null || b.IsDeleted == false))
                .Select(b => b.Id)
                .ToListAsync();

            var trxsQuery = Db.tbl_MoneySafeTrxs
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    // ✅ استبعاد الحركات المتعلقة بفواتير IsDone = false
                    (x.BillId == null || !excludedBillIds.Contains(x.BillId)));

            if (dateTo != null)
            {
                trxsQuery = trxsQuery.Where(x =>
                    x.Date < date ||
                    (x.Date == null && x.tbl_MoneySafes.InsertDate < date));
            }

            var trxs = await trxsQuery
                .GroupBy(x => x.SafeId)
                .Select(g => new
                {
                    SafeId = g.Key,
                    MoneyIn = g.Sum(x => (decimal?)x.MoneyIn) ?? 0,
                    MoneyOut = g.Sum(x => (decimal?)x.MoneyOut) ?? 0
                })
                .ToListAsync();

            var result = from s in safes
                         join t in trxs on s.Id equals t.SafeId into gj
                         from sub in gj.DefaultIfEmpty()
                         select new SafeBalanceDTO
                         {
                             SafeId = s.Id,
                             SafeName = s.Name,
                             TotalMoneyIn = s.OpenBalance + (sub?.MoneyIn ?? 0),
                             TotalMoneyOut = (sub?.MoneyOut ?? 0),
                             Balance = (s.OpenBalance + (sub?.MoneyIn ?? 0)) - (sub?.MoneyOut ?? 0)
                         };

            return result
                .OrderBy(x => x.SafeName)
                .ToList();
        }

        #endregion

        public decimal GetTotalSafesBalance(List<SafeBalanceDTO> data)
        {
            return data?.Sum(x => x.Balance) ?? 0;
        }

        #region Statement

        public SafeStatementDTO GetSafeStatement(string safeId, DateTime? startDate, DateTime? endDate, string lang = "ar")
        {
            var company = Db.tbl_Company.FirstOrDefault(c => c.SysK == SysK && c.IsDeleted != true);
            var branch = Db.tbl_branches.FirstOrDefault(b => b.Id == BranchId && b.SysK == SysK && b.IsDeleted != true);
            var safe = Db.tbl_MoneySafes.FirstOrDefault(s => s.Id == safeId && s.SysK == SysK && s.IsDeleted != true);

            var trxs = GetSafeStatementDetails(safeId, lang);

            trxs = trxs
                .OrderBy(p => p.Date)
                .Where(p =>
                    (startDate == null || p.Date >= startDate) &&
                    (endDate == null || p.Date <= endDate))
                .OrderBy(p => p.Date)
                .ToList();

            decimal balance = 0;
            decimal totalDepits = 0;
            decimal totalCredits = 0;

            var rows = new List<SafeAccountRowDTO>();

            foreach (var item in trxs)
            {
                decimal tempBalance = item.Depit - item.Credit;
                balance += tempBalance;

                totalDepits += item.Depit;
                totalCredits += item.Credit;

                rows.Add(new SafeAccountRowDTO
                {
                    Id = item.Id,
                    Date = item.Date,
                    OperationNo = item.OperationNo ?? "",
                    Statement = item.Statement,
                    Depit = item.Depit == 0 ? 0 : Math.Round(item.Depit, 2),
                    Credit = item.Credit == 0 ? 0 : Math.Round(item.Credit, 2),
                    Balance = balance
                });
            }

            return new SafeStatementDTO
            {
                CompanyName = company?.branch_name ?? "",
                BranchAddress = branch?.branch_address ?? "",
                BranchMobile = (branch?.branch_mobile + " - " + branch?.branch_mobile2) ?? "",
                ImageUrl = company?.HeaderSlideUrl ?? "",
                SafeName = safe?.Name ?? "",
                StartDate = startDate == null ? "" : startDate.Value.ToLongDateString(),
                EndDate = endDate == null ? "" : endDate.Value.ToLongDateString(),
                Rows = rows,
                TotalDepits = totalDepits,
                TotalCredits = totalCredits,
                FinalBalance = balance
            };
        }

        private List<SafeAccountRowDTO> GetSafeStatementDetails(string safeId, string lang)
        {
            string query = @"
             DECLARE @MoneySafeId NVARCHAR(50) = @SafeId
             DECLARE @SysKParam NVARCHAR(50) = @SysK

             SELECT  
                 tbl_MoneySafeTrxs.Id AS Id, 
                 Date AS [date], 
                 No AS OperationNo, 
                 ISNULL(Notes, '') + '---' + ISNULL(SafeNotes,'') AS Statement,  
                 CONVERT(decimal(18,2), MoneyIn) AS Depit, 
                 CONVERT(decimal(18,2), MoneyOut) AS Credit,
                 0 AS Balance

             FROM tbl_MoneySafeTrxs
             WHERE (SafeId = @MoneySafeId OR @MoneySafeId IS NULL)
               AND (IsDeleted <> 1 OR IsDeleted IS NULL) 
               AND SysK = @SysKParam

               -- ✅ استبعاد الفواتير اللي IsDone = false
               AND NOT EXISTS (
                   SELECT 1 
                   FROM tbl_SaleBills b 
                   WHERE b.Id = tbl_MoneySafeTrxs.BillId 
                     AND b.IsDone = 0
                     AND (b.IsDeleted IS NULL OR b.IsDeleted = 0)
               )

             UNION ALL

             SELECT 
                 tbl_MoneySafes.Id AS Id,
                 InsertDate AS [date],
                 1 AS OperationNo,
                CASE 
                    WHEN @Lang = 'en' THEN N'Opening Balance'
                    ELSE N'رصيد افتتاحي'
                END AS Statement,
                 CONVERT(decimal(18,2), OpenBalance) AS Depit,
                 CONVERT(decimal(18,2), 0) AS Credit,
                 0 AS Balance

             FROM tbl_MoneySafes
             WHERE (Id = @MoneySafeId OR @MoneySafeId IS NULL)
               AND (OpenBalance <> 0) 
               AND SysK = @SysKParam 
               AND ISNULL(IsDeleted,0) <> 1
             ";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@SafeId", safeId),
                new SqlParameter("@SysK", SysK),
                new SqlParameter("@Lang", lang)
            };

            DataTable dt = f.GetDataTable(query, parameters);

            return dt.AsEnumerable().Select(r => new SafeAccountRowDTO
            {
                Id = r["Id"].ToNullableString(),
                Date = Convert.ToDateTime(r["date"]),
                OperationNo = r["OperationNo"]?.ToString(),
                Statement = r["Statement"].ToString(),
                Depit = r["Depit"].ToDecimal(),
                Credit = r["Credit"].ToDecimal(),
                Balance = 0
            }).ToList();
        }

        #endregion

        #region Machine Default Safes

        /// <summary>
        /// تحديث الخزائن الافتراضية لنقطة البيع
        /// </summary>
        public async Task<bool> UpdateMachineDefaultSafesAsync(CashierMachineSafesDTO dto)
        {
            if (dto == null)
                throw new BadRequestException(Messages.DataRequired);

            if (dto.MachineId <= 0)
                throw new BadRequestException(Messages.MustSelectPOS);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {
                    var machine = await Db.tbl_cashier_machines.FirstOrDefaultAsync(p =>
                        p.Id == dto.MachineId &&
                        p.SysK == SysK &&
                        p.IsDeleted != true);

                    if (machine == null)
                        throw new NotFoundException(Messages.POSNotFound);

                    if (!string.IsNullOrEmpty(dto.DefaultMainSafeId))
                    {
                        var mainSafeExists = await Db.tbl_MoneySafes.AnyAsync(x =>
                            x.Id == dto.DefaultMainSafeId &&
                            x.SysK == SysK &&
                            x.IsDeleted != true &&
                            (x.IsVisible == true || x.IsVisible == null));

                        if (!mainSafeExists)
                            throw new NotFoundException(Messages.MainSafeDoesNotExist);
                    }

                    if (!string.IsNullOrEmpty(dto.DefaultInstaSafeId))
                    {
                        var instaSafeExists = await Db.tbl_MoneySafes.AnyAsync(x =>
                            x.Id == dto.DefaultInstaSafeId &&
                            x.SysK == SysK &&
                            x.IsDeleted != true &&
                            (x.IsVisible == true || x.IsVisible == null));

                        if (!instaSafeExists)
                            throw new NotFoundException(Messages.InstapaySafeDoesNotExist);
                    }

                    if (!string.IsNullOrEmpty(dto.DefaultVodafoneCashSafeId))
                    {
                        var vodafoneSafeExists = await Db.tbl_MoneySafes.AnyAsync(x =>
                            x.Id == dto.DefaultVodafoneCashSafeId &&
                            x.SysK == SysK &&
                            x.IsDeleted != true &&
                            (x.IsVisible == true || x.IsVisible == null));

                        if (!vodafoneSafeExists)
                            throw new NotFoundException(Messages.VodafoneSafeDoesNotExist);
                    }

                    machine.DefaultMainSafeId = dto.DefaultMainSafeId;
                    machine.DefaultInstaSafeId = dto.DefaultInstaSafeId;
                    machine.DefaultVodafoneCashSafeId = dto.DefaultVodafoneCashSafeId;
                    machine.LastActionUserId = UserId;
                    machine.LastModifiedDate = DateTime.Now;

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_cashier_machines",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", machine.Id.ToString())
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    ServerChanges.SaveServerChanges(serverChange);

                    f.InsertIntoLog(
                        "tbl_cashier_machines",
                        "شاشة الخزائف الافتراضية",
                        "تعديل",
                        $"تحديث الخزائف الافتراضية لنقطة البيع: {machine.Name}",
                        null,
                        null,
                        machine.Id.ToString(),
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

        /// <summary>
        /// جلب قائمة نقاط البيع
        /// </summary>
        public async Task<List<CashierMachineDTO>> GetCashierMachinesAsync()
        {
            return await Db.tbl_cashier_machines
                .Where(p => p.SysK == SysK && p.IsDeleted != true)
                .OrderBy(p => p.Name)
                .Select(p => new CashierMachineDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    DefaultMainSafeId = p.DefaultMainSafeId,
                    DefaultInstaSafeId = p.DefaultInstaSafeId,
                    DefaultVodafoneCashSafeId = p.DefaultVodafoneCashSafeId
                })
                .ToListAsync();
        }

        /// <summary>
        /// جلب بيانات نقطة بيع مع خزائنها
        /// </summary>
        public async Task<CashierMachineDTO> GetCashierMachineWithSafesAsync(int machineId)
        {
            return await Db.tbl_cashier_machines
                .Where(p => p.Id == machineId && p.SysK == SysK && p.IsDeleted != true)
                .Select(p => new CashierMachineDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    DefaultMainSafeId = p.DefaultMainSafeId,
                    DefaultInstaSafeId = p.DefaultInstaSafeId,
                    DefaultVodafoneCashSafeId = p.DefaultVodafoneCashSafeId
                })
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// جلب قائمة الخزائن المتاحة
        /// </summary>
        public async Task<List<MoneySafeDTO>> GetAvailableSafesAsync()
        {
            return await Db.tbl_MoneySafes
                .Where(x =>
                    x.IsDeleted != true &&
                    x.SysK == SysK &&
                    (x.IsVisible == true || x.IsVisible == null))
                .OrderBy(x => x.Name)
                .Select(x => new MoneySafeDTO
                {
                    Id = x.Id,
                    Name = x.Name,
                    OpenBalance = x.OpenBalance ?? 0,
                    IsDefault = x.IsDefault ?? false,
                    IsVisa = x.IsVisa ?? false
                })
                .ToListAsync();
        }

        #endregion
    }
}