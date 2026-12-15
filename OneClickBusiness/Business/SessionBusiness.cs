using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Exceptions;
using System.Collections.Generic;
using OneClickBusiness.Resources;
using OneClickBusiness.Services;
using System.Runtime.Remoting;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Sync;
using System.Data.SqlClient;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using System.Threading;
using System.Data;
using System.Linq;
using OneClickData;
using System;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.Business
{
    public class SessionBusiness : BaseService
    {
        Functions f;
        ReportsEmailService reportsEmailService;
        ReportFunctions reportFunctions;

        public SessionBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            reportsEmailService = new ReportsEmailService(uow);
            reportFunctions = new ReportFunctions(uow);
        }

        Functions d = new Functions();

        public async Task<PagedResponse<CasherSessionsVM>> GetCasherSessions(PaginationDTO dto, SessionSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new SessionSM();

            var culture = Thread.CurrentThread.CurrentCulture;

            var query = Db.tbl_casher_sessions.Where(u => u.IsDeleted != true && u.SysK == SysK);

            if (sm.BranchId.HasValue)
            {
                query = query.Where(x => x.Branch_Id == sm.BranchId.Value);
            }

            if (sm.FromNum.HasValue)
                query = query.Where(x => x.No >= sm.FromNum.Value);

            if (sm.ToNum.HasValue)
                query = query.Where(x => x.No <= sm.ToNum.Value);

            if (sm.FromDate.HasValue)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                query = query.Where(x => x.DateFrom >= sm.FromDate.Value);
            }

            if (sm.ToDate.HasValue)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                query = query.Where(x => x.DateTo <= sm.ToDate.Value);
            }

            if (!string.IsNullOrEmpty(sm.CashierId))
                query = query.Where(x => x.Casher_Id == sm.CashierId);

            var totalCounts = await query.CountAsync();

            // تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                // معالجة اسم عمود المستخدم إذا تم الفرز به
                if (sortingDto.ColumnName.Equals("UserName", StringComparison.OrdinalIgnoreCase))
                {
                    query = sortingDto.Dir
                        ? query.OrderBy(p => p.tbl_users.user_name)
                        : query.OrderByDescending(p => p.tbl_users.user_name);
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
                .Take(dto.PageSize)
                .ToListAsync();

            var data = rawData.Select(p => new CasherSessionsVM
            {
                CasherSessionId = p.Id,
                No = p.No,
                UserName = p.tbl_users != null ? (p.tbl_users.user_name ?? "-") : "-",
                CasherFinalValue = p.CasherFinalValue,
                DateFrom = p.DateFrom?.ToString("yyyy-MM-dd") ?? "",
                DateTo = p.DateTo?.ToString("yyyy-MM-dd") ?? "",
                PreBalance = Math.Round(p.PreBalance ?? 0, 3, MidpointRounding.AwayFromZero),
                FinalBalance = Math.Round(p.FinalBalance ?? 0, 3, MidpointRounding.AwayFromZero),
                DayInWeek = p.DateFrom.HasValue ? culture.DateTimeFormat.GetDayName(p.DateFrom.Value.DayOfWeek) : "",
                SessionStartTime = p.DateFrom?.ToString("hh:mm:ss tt", culture) ?? "",
                SessionEndTime = p.DateTo?.ToString("hh:mm:ss tt", culture) ?? "",
                Difference = p.Difference ?? 0
            }).ToList();

            return PagedResponse<CasherSessionsVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<bool> CloseSessionAsync(string sessionId, decimal finalBalance, decimal casherFinalValue)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var session = await Db.tbl_casher_sessions
                        .FirstOrDefaultAsync(p =>
                            p.Id == sessionId &&
                            p.SysK == SysK &&
                            p.IsDeleted != true);

                    if (session == null || session.Status == false)
                        return false;

                    tbl_branches branch = await Db.tbl_branches.Where(p => p.Id == BranchId && p.SysK == SysK && p.IsDeleted != true).FirstOrDefaultAsync();
                    if (branch.SalesBySession == true && await Db.tbl_SaleBills.Where(p => p.Session_Id == sessionId && p.IsDeleted != true && p.IsDone != true && p.is_refund != true && p.SysK == SysK).CountAsync() > 0)
                    {
                        throw new ConflictException(Messages.SessionCannotCloseHasPendingInvoices);
                    }

                    // ===== تحديث بيانات الجلسة =====
                    session.Status = false;
                    session.DateTo = DateTime.Now;
                    session.FinalBalance = finalBalance;
                    session.CasherFinalValue = casherFinalValue;
                    session.Difference = casherFinalValue - finalBalance;
                    session.LastModifiedDate = DateTime.Now;
                    session.LastActionUserId = UserId;

                    await Db.SaveChangesAsync();

                    transaction.Commit();

                    // ===== Insert Log بعد Commit =====
                    f.InsertIntoLog(
                        "tbl_casher_sessions",
                        "شاشة الجلسات",
                        "إغلاق",
                        $"تم إغلاق الجلسة رقم {session.No} برصيد نهائي {finalBalance}",
                        null,
                        null,
                        session.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== ServerChange بعد Commit =====
                    var change = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_casher_sessions",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", session.Id)
                        },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };
                    ServerChanges.SaveServerChanges(change);

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public async Task<tbl_casher_sessions> StartOrGetSessionAsync(decimal preBalance, bool login = false, decimal? preVodafoneBalance = null, decimal? preInstaBalance = null, decimal? preMainSafesBalance = null)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var session = await Db.tbl_casher_sessions
                        .FirstOrDefaultAsync(p =>
                            p.Branch_Id == Uow.BranchId &&
                            p.Casher_Id == Uow.UserId &&
                            p.Status == true &&
                            p.CacherMachineId == Uow.MachineId && p.SysK == SysK);

                    if (session != null)
                    {
                        return session;
                    }

                    if (!login)
                    {
                        var s = new tbl_casher_sessions
                        {
                            Id = Guid.NewGuid().ToString(),
                            No = Db.tbl_casher_sessions.Where(p => p.SysK == SysK).Count() + 1,
                            CacherMachineId = Uow.MachineId,
                            Branch_Id = Uow.BranchId,
                            Casher_Id = Uow.UserId,
                            DateFrom = DateTime.Now,
                            Status = true,
                            PreBalance = preBalance.removeZeros(),
                            PreInstaPayBalance = preInstaBalance?.removeZeros(),
                            PreMainSafeBalance = preMainSafesBalance?.removeZeros(),
                            PreVodafoneCashBalance = preVodafoneBalance?.removeZeros(),
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SysK = SysK,
                        };

                        Db.tbl_casher_sessions.Add(s);
                        await Db.SaveChangesAsync();

                        transaction.Commit();

                        // ===== Insert Log بعد التأكيد =====
                        f.InsertIntoLog(
                            "tbl_casher_sessions",
                            "شاشة الجلسات",
                            "إضافة",
                            $"تم فتح جلسة جديدة رقم {s.No}",
                            null,
                            null,
                            s.Id,
                            UserId,
                            null,
                            SysK
                        );

                        // ===== ServerChange بعد التأكيد =====
                        var sessionChange = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_casher_sessions",
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", s.Id)
                    },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        };
                        ServerChanges.SaveServerChanges(sessionChange);

                        return s;
                    }

                    // 👈 الحالة اللي كانت ناقصة
                    transaction.Commit();
                    return null;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw ex;
                }
            }
        }

        public async Task<string> GetCurrentSessionId()
        {
            var branch = await Db.tbl_branches.FindAsync(BranchId, SysK);

            if (branch.UseOneSession ?? false)
            {
                return await Db.tbl_casher_sessions.Where(p => p.SysK == SysK && p.Status == true).Select(p => p.Id).FirstOrDefaultAsync();
            }
            return await Db.tbl_casher_sessions.Where(p =>
          p.Branch_Id == BranchId &&
          p.Casher_Id == UserId &&
          p.Status == true &&
          p.SysK == SysK &&
          p.CacherMachineId == MachineId).Select(p => p.Id).FirstOrDefaultAsync();
        }

        public async Task<SessionDetails> GetSessionTotalAsync(string SessionId, string sysk)
        {
            if (string.IsNullOrEmpty(SessionId))
                return new SessionDetails();

            var session = await Db.tbl_casher_sessions
                .FirstOrDefaultAsync(p => p.IsDeleted != true && p.Id == SessionId && p.SysK == sysk);

            if (session == null)
                return new SessionDetails();

            string sessionId = session.Id;
            decimal OpenBalance = session.PreBalance ?? 0;

            var safeTransactions = await Db.tbl_MoneySafeTrxs
            .Where(p => (p.IsDeleted == null || p.IsDeleted == false)
                     && p.SessionId == sessionId
                     && p.SysK == sysk
                     && (p.tbl_SaleBills == null || p.tbl_SaleBills.IsDone == true))
            .Select(p => new { p.ConstraintId, p.MoneyIn, p.MoneyOut })
            .ToListAsync();

            decimal pushFromSafeTotal = safeTransactions.Where(t => t.ConstraintId == "2").Sum(t => t.MoneyOut ?? 0);

            decimal pullToSafeTotal = safeTransactions.Where(t => t.ConstraintId == "1" || t.ConstraintId == "3" || t.ConstraintId == "4").Sum(t => t.MoneyIn ?? 0);


            decimal InboxTotals = await Db.tbl_box_inout
                .Where(p => p.Session_Id == sessionId
                    && p.Is_In
                    && string.IsNullOrEmpty(p.SafeTrxID)
                    && (p.IsDeleted != true || p.IsDeleted == null)
                    && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Value) ?? 0;

            decimal SaleBillTotals = await Db.tbl_SaleBills
                .Where(p => (p.is_refund != true || p.is_refund == null)
                            && p.IsDone == true
                            && (p.IsDeleted != true || p.IsDeleted == null)
                            && p.Session_Id == sessionId && p.IsManyMoneySafes == false
                            && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Bill_Paid) ?? 0;

            decimal PurchaseRefundBillTotals = await Db.tbl_purchase_bills
                .Where(p => p.Is_Refund == true
                            && (p.IsDeleted != true || p.IsDeleted == null)
                            && p.Session_Id == sessionId
                            && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Paid) ?? 0;

            decimal InPayments = await Db.tbl_client_payments
                .Where(p => p.Session_Id == sessionId && (p.IsDeleted != true || p.IsDeleted == null) && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.RecievedFrom) ?? 0;

            decimal EmployeesPayments = await Db.tbl_employees_payments
                .Where(p => p.SessionId == sessionId && (p.IsDeleted != true || p.IsDeleted == null) && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Value) ?? 0;

            decimal InMoney = InboxTotals + SaleBillTotals + PurchaseRefundBillTotals + InPayments + EmployeesPayments + pushFromSafeTotal /*+ EmployeesPrizes*/;


            decimal SaleRefundBillTotals = await Db.tbl_SaleBills
                .Where(p => p.is_refund == true
                            && p.IsDone == true
                            && (p.IsDeleted != true || p.IsDeleted == null)
                            && p.Session_Id == sessionId
                            && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Bill_Paid) ?? 0;

            var purchaseTotals = await (from bill in Db.tbl_purchase_bills
                                        where bill.Session_Id == sessionId
                                              && bill.IsDeleted != true
                                              && !Db.tbl_MoneySafeTrxs.Any(t => t.PurchaseBillId == bill.Id
                                                                             && t.SafeId != null
                                                                             && t.IsDeleted != true)
                                        group bill by bill.Is_Refund into g
                                        select new
                                        {
                                            IsRefund = g.Key ?? false,
                                            TotalPaid = g.Sum(x => x.Paid ?? 0)
                                        }).ToListAsync();

            decimal totalPurchases = purchaseTotals.Where(x => !x.IsRefund).Sum(x => x.TotalPaid);
            decimal totalPurchaseRefunds = purchaseTotals.Where(x => x.IsRefund).Sum(x => x.TotalPaid);

            decimal netDrawerPurchases = totalPurchases - totalPurchaseRefunds;


            decimal OutboxTotals = await Db.tbl_box_inout
                .Where(p => !p.Is_In
                    && string.IsNullOrEmpty(p.SafeTrxID)
                    && (p.IsDeleted != true || p.IsDeleted == null)
                    && p.Session_Id == sessionId
                    && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Value) ?? 0;

            decimal OutPayments = await Db.tbl_client_payments
                .Where(p => p.Session_Id == sessionId && (p.IsDeleted != true || p.IsDeleted == null) && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Paidto) ?? 0;

            decimal ExpencesTotals = await Db.tbl_expences
                .Where(p => (p.IsDeleted != true || p.IsDeleted == null) && p.Session_Id == sessionId && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Value) ?? 0;

            decimal EmployeeAdvance = await Db.tbl_employee_advences
                .Where(p => (p.IsDeleted != true || p.IsDeleted == null) && p.SessionId == sessionId && p.SysK == sysk)
                .SumAsync(p => (decimal?)p.Value) ?? 0;

            decimal EmployeeSalaries = await (
                from gs in Db.tbl_given_salaries
                join s in Db.tbl_salary on gs.SalaryId equals s.Id
                where (gs.IsDeleted != true || gs.IsDeleted == null)
                   && (s.IsDeleted != true || s.IsDeleted == null)
                   && gs.SessionId == sessionId
                   && gs.SysK == sysk
                select (decimal?)s.NetSalary
            ).SumAsync() ?? 0;

            //decimal EmployeesPunishments = await Db.tbl_prizes_punishments
            //    .Where(p => p.SessionId == sessionId && (p.IsDeleted != true || p.IsDeleted == null) && p.SysK == sysk && p.IsPrize == false)
            //    .SumAsync(p => (decimal?)p.Value) ?? 0;

            // صافي الكاش الخارج = الحركات العادية + السحوبات اللي خرجت من الدرج راحت الخزنة الرئيسية
            decimal OutMoney = SaleRefundBillTotals + netDrawerPurchases + OutboxTotals + OutPayments + ExpencesTotals + EmployeeAdvance + EmployeeSalaries + pullToSafeTotal;


            // ==========================================================
            // 4. الحسبة الختامية المظبوطة
            // ==========================================================
            return new SessionDetails
            {
                openBalance = OpenBalance,
                InMoney = InMoney,
                //VisaInMoney = SaleBillVisaTotals,
                OutMoney = OutMoney,
                Balance = OpenBalance + InMoney - OutMoney // النتيجة هنا هتطابق شاشة الجرد تماماً
            };
        }

        public async Task<SessionDetailsVM> GetSessionDetails(string id)
        {
            var session = await Db.tbl_casher_sessions
                .Include(s => s.tbl_users)
                .Include(s => s.tbl_cashier_machines)
                .Include(s => s.tbl_branches)
                .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK && p.IsDeleted != true);

            if (session == null)
                throw new NotFoundException(Messages.ItemNotFound);

            // 1. جلب كل الفواتير الخاصة بالوردية في لستة واحدة في الذاكرة لتوفير الكويريز
            var salesData = await Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.Session_Id == id && p.SysK == SysK && p.IsDone == true)
                .Select(p => new { p.is_refund, p.FinalValue, p.CashPaid, p.VisaPaid, p.RestPaid, p.VatValue, p.paymentTypeId, p.PersonsCount, p.DiscountValue })
                .ToListAsync();

            // تقسيم المبيعات ومرتجع المبيعات في الذاكرة
            var regularSales = salesData.Where(x => x.is_refund != true).ToList();
            var refundSales = salesData.Where(x => x.is_refund == true).ToList();

            // 2. جلب فواتير المشتريات ومرتجع المشتريات
            var purchaseData = await Db.tbl_purchase_bills
                .Where(p => p.IsDeleted != true && p.Session_Id == id && p.SysK == SysK)
                .Select(p => new { p.Is_Refund, p.FinalValue, p.Paid, p.Rest, p.VatValue })
                .ToListAsync();

            var regularPurchases = purchaseData.Where(x => x.Is_Refund != true).ToList();
            var refundPurchases = purchaseData.Where(x => x.Is_Refund == true).ToList();

            // 3. جلب حركات تحويلات الخزائن (🚨 ميزة الربط والتحويل بين الدرج والخزنة)

            var safeTransactions = await Db.tbl_MoneySafeTrxs
    .Where(p => p.IsDeleted != true
             && p.SysK == SysK
             && p.SessionId == id)
    .Select(p => new
    {
        p.ConstraintId,
        p.MoneyIn,
        p.MoneyOut,
        p.BillId,
        p.SafeId
    })
    .ToListAsync();

            decimal pullToSafeTotal = safeTransactions
                .Where(t => t.ConstraintId == "1"
                         || t.ConstraintId == "3"
                         || t.ConstraintId == "4")
                .Sum(t => t.MoneyIn ?? 0);

            decimal pushFromSafeTotal = safeTransactions
                .Where(t => t.ConstraintId == "2")
                .Sum(t => t.MoneyOut ?? 0);

            decimal paidBank = safeTransactions
                .Where(t => t.BillId != null
                         && t.SafeId == "22222222")
                .Sum(t => t.MoneyIn ?? 0);

            //var safeTransactions = await Db.tbl_MoneySafeTrxs
            //    .Where(p => p.IsDeleted != true && p.SysK == SysK && p.SessionId == id)
            //    .Select(p => new { p.ConstraintId, p.MoneyIn, p.MoneyOut })
            //    .ToListAsync();

            //decimal pullToSafeTotal = safeTransactions.Where(t => t.ConstraintId == "1" || t.ConstraintId == "3" || t.ConstraintId == "4").Sum(t => t.MoneyIn ?? 0);
            //decimal pushFromSafeTotal = safeTransactions.Where(t => t.ConstraintId == "2").Sum(t => t.MoneyOut ?? 0);

            // 4. حسابات الكاش والفيزا التفصيلية (صافي = مبيعات - مرتجع)
            decimal netCashPaid = salesData.Where(x => x.is_refund == false).Sum(x => x.CashPaid ?? 0) - salesData.Where(x => x.is_refund == true).Sum(x => x.CashPaid ?? 0);
            decimal netVisaPaid = salesData.Where(x => x.is_refund == false).Sum(x => x.VisaPaid ?? 0) - salesData.Where(x => x.is_refund == true).Sum(x => x.VisaPaid ?? 0);
            decimal refundVisa = refundSales.Sum(x => x.VisaPaid ?? 0);
            decimal discounts = regularSales.Sum(x => x.DiscountValue ?? 0);
            int totalPersons = salesData.Sum(x => x.PersonsCount ?? 0);

            // 5. بقية الإجماليات للحركات الأخرى
            var expenses = await Db.tbl_expences.Where(p => p.IsDeleted != true && p.Session_Id == id && p.SysK == SysK).Select(p => p.Value).ToListAsync();
            var clientPayments = await
            (
                from cp in Db.tbl_client_payments
                join c in Db.tbl_clients
                    on cp.Client_Id equals c.Id
                where cp.Session_Id == id
                      && cp.IsDeleted != true
                      && cp.SysK == SysK
                select new
                {
                    cp.Paidto,
                    cp.RecievedFrom,
                    c.Is_customer,
                    c.Is_vendor
                }
            ).ToListAsync();

            var boxInOut = await Db.tbl_box_inout.Where(p => p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK).Select(p => new { p.Is_In, p.Value }).ToListAsync();

            var sessionTotal = await GetSessionTotalAsync(id, SysK);

            decimal expectedBalance = session.FinalBalance ?? sessionTotal.Balance;

            decimal actualBalance;
            decimal sessionFinal;

            // لو الوردية مفتوحة
            if (session.Status == true)
            {
                actualBalance = 0;
                sessionFinal = 0;
            }
            else
            {
                // لو الوردية مقفولة
                actualBalance = session.CasherFinalValue ?? 0;
                sessionFinal = session.Difference ?? (expectedBalance - actualBalance);
            }

            // بناء الـ ViewModel النهائي بكفاءة وبأرقام دقيقة
            return new SessionDetailsVM
            {
                SessionNo = session.No.ToString(),
                CasherName = session.tbl_users?.user_name,
                MachineName = session.tbl_cashier_machines?.Name,
                BranchName = session.tbl_branches?.branch_name,
                OpenBalance = session.PreBalance.ToString(),

                FinalTotal = expectedBalance.ToString(),

                ExpectedBalance = expectedBalance,
                ActualBalance = actualBalance,
                SessionFinal = sessionFinal,

                StartDate = session.DateFrom.Value.ToString("yyyy-MM-dd hh:mm"),
                EndDate = session.DateTo != null ? session.DateTo.Value.ToString("yyyy-MM-dd hh:mm") : Messages.NotClosedYet,
                Diference = (session.Difference ?? 0).ToString(),
                CasherFinalValue = (session.CasherFinalValue ?? 0).ToString(),
                Status = session.Status == true ? Messages.SessionIsOngoing : Messages.SessionClosed,

                // ================= Sales (صافي المبيعات بدون خلط) =================
                SalesCount = regularSales.Count,
                SaleFinalTotals = regularSales.Sum(x => x.FinalValue ?? 0),
                SalePaidTotals = regularSales.Sum(x => x.CashPaid ?? 0),
                SalePaidVisaTotals = regularSales.Sum(x => x.VisaPaid ?? 0),
                SaleRestTotals = regularSales.Where(x => x.paymentTypeId == 2).Sum(x => x.RestPaid ?? 0),
                SaleTaxTotals = regularSales.Sum(x => x.VatValue ?? 0),

                // ================= Sales Refund =================
                SalesRefundCount = refundSales.Count,
                SalesRefundFinalTotals = refundSales.Sum(x => x.FinalValue ?? 0),
                SalesRefundPaidTotals = refundSales.Sum(x => x.CashPaid ?? 0),
                SalesRefundRestTotals = refundSales.Sum(x => x.RestPaid ?? 0),
                SalesRefundTaxTotals = refundSales.Sum(x => x.VatValue ?? 0),

                // ================= Purchases =================
                PurchasesCount = regularPurchases.Count,
                PurchasesFinalTotals = regularPurchases.Sum(x => x.FinalValue ?? 0),
                PurchasesPaidTotals = regularPurchases.Sum(x => x.Paid ?? 0),
                PurchasesRestTotals = regularPurchases.Sum(x => x.Rest ?? 0),
                PurchasesTaxTotals = regularPurchases.Sum(x => x.VatValue ?? 0),

                // ================= Purchases Refund =================
                PurchasesRefundCount = refundPurchases.Count,
                PurchasesRefundFinalTotals = refundPurchases.Sum(x => x.FinalValue ?? 0),
                PurchasesRefundPaidTotals = refundPurchases.Sum(x => x.Paid ?? 0),
                PurchasesRefundRestTotals = refundPurchases.Sum(x => x.Rest ?? 0),
                PurchasesRefundTaxTotals = refundPurchases.Sum(x => x.VatValue ?? 0),

                // ================= Expences =================
                ExpencesCount = expenses.Count,
                ExpencesTotal = expenses.Sum(v => v),

                // ================= Client Payment =================
                PaidCount = clientPayments.Count(p => p.Paidto > 0),
                ClientPaidTotal = clientPayments.Where(x => x.Is_vendor == true).Sum(x => x.Paidto - x.RecievedFrom),
                RecieveCount = clientPayments.Count(p => p.RecievedFrom > 0),
                ClientRecieveTotal = clientPayments.Where(x => x.Is_customer == true).Sum(x => x.RecievedFrom - x.Paidto),

                // ================= BoxInOut =================
                BoxInCount = boxInOut.Count(p => p.Is_In == true),
                BoxOutCount = boxInOut.Count(p => p.Is_In == false),
                BoxInTotal = boxInOut.Where(p => p.Is_In == true).Sum(p => p.Value),
                BoxOutTotal = boxInOut.Where(p => p.Is_In == false).Sum(p => p.Value),

                // ================= الـ Safe Trxs المضافة لضبط التتابع =================
                // يمكنك إضافة حقول في الـ VM لو حابب تعرضهم بشكل منفصل بالشاشة:
                // PullToSafeTotal = pullToSafeTotal,
                // PushFromSafeTotal = pushFromSafeTotal,

                // ================= Employee Services =================
                EmpSalaries = await Db.tbl_salary.Where(p => p.SessionId == id).SumAsync(p => (decimal?)p.ReceveValue) ?? 0,
                EmpAdvances = await Db.tbl_employee_advences.Where(p => p.IsDeleted != true && p.SessionId == id && p.SysK == SysK).SumAsync(p => (decimal?)p.Value) ?? 0,
                EmpPayments = await Db.tbl_employees_payments.Where(p => p.IsDeleted != true && p.SessionId == id && p.SysK == SysK).SumAsync(p => (decimal?)p.Value) ?? 0,
                EmpPrizes = await Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.SessionId == id).SumAsync(p => p.IsPrize == true ? (decimal?)p.Value : -(decimal?)p.Value) ?? 0,

                // الصافي المحسوب من الـ Loop الفوق بعد تظبيطه بالذاكرة
                PaidCAsh = netCashPaid.ToString("G29"),
                PaidVis = netVisaPaid.ToString("G29"),
                PersonCount = totalPersons.ToString(),

                PaidBank = paidBank,
                Discounts = discounts,
                RefundSalesVisa = refundVisa,
            };
        }

        public async Task<ReportDTO> GetSessionDetailsReportAsync(string sessionId)
        {
            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            var session = await Db.tbl_casher_sessions.FindAsync(sessionId, SysK);
            if (session != null)
            {
                // =========================
                // Sale Bills
                // =========================
                var saleBills = Db.tbl_SaleBills
                    .Where(p => p.Session_Id == sessionId
                             && p.SysK == SysK
                             && p.IsDeleted != true
                             && p.IsDone == true)
                .ToList();

                var saleData = new SalesSummaryDto
                {
                    TakeAwayCount = saleBills.Count(p => p.type == "تيك اواي" && p.is_refund != true),
                    TakeAwayTotal = saleBills.Where(p => p.type == "تيك اواي" && p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,

                    DeliveryCount = saleBills.Count(p => p.type == "دليفري" && p.is_refund != true),
                    DeliveryService = saleBills.Where(p => p.type == "دليفري" && p.is_refund != true).Sum(p => (decimal?)p.ChargingCost) ?? 0,
                    DeliveryTotal = saleBills.Where(p => p.type == "دليفري" && p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,

                    SalaCount = saleBills.Count(p => p.type == "صالة" && p.is_refund != true),
                    SalaTotal = saleBills.Where(p => p.type == "صالة" && p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,

                    SalesCount = saleBills.Count(p => p.paymentTypeId == 1 && p.is_refund != true),
                    SalesAgelCount = saleBills.Count(p => p.paymentTypeId == 2 && p.is_refund != true),

                    SaleFinalTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    SalesTotalDiscounts = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.DiscountValue) ?? 0,
                    SalesTotalService = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.Service) ?? 0,
                    SalePaidTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.CashPaid) ?? 0,
                    SalePaidVisaTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.VisaPaid) ?? 0,
                    SaleRestTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.RestPaid) ?? 0,
                    SaleTaxTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.VatValue) ?? 0,

                    SalesRefundCount = saleBills.Count(p => p.is_refund == true),
                    SalesRefundFinalTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    SalesRefundPaidTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.Paid) ?? 0,
                    SalesRefundRestTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.Rest) ?? 0,
                    SalesRefundTaxTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.VatValue) ?? 0
                };

                // =========================
                // Purchase Bills
                // =========================
                var purchaseBills = Db.tbl_purchase_bills
                    .Where(p => p.Session_Id == sessionId
                             && p.SysK == SysK
                             && p.IsDeleted != true)
                    .ToList();

                var purchaseData = new PurchaseSummaryDto
                {
                    PurchasesCount = purchaseBills.Count(p => p.Is_Refund != true),
                    PurchasesFinalTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    PurchasesPaidTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.Paid) ?? 0,
                    PurchasesRestTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.Rest) ?? 0,
                    PurchasesTaxTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.VatValue) ?? 0,

                    PurchasesRefundCount = purchaseBills.Count(p => p.Is_Refund == true),
                    PurchasesRefundFinalTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    PurchasesRefundPaidTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.Paid) ?? 0,
                    PurchasesRefundRestTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.Rest) ?? 0,
                    PurchasesRefundTaxTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.VatValue) ?? 0
                };

                // =========================
                // Expences
                // =========================
                var expData = new ExpenseSummaryDto
                {
                    ExpencesCount = Db.tbl_expences.Count(p => p.Session_Id == sessionId && p.SysK == SysK && p.IsDeleted != true),
                    ExpencesTotal = Db.tbl_expences
                        .Where(p => p.Session_Id == sessionId && p.SysK == SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0
                };

                // =========================
                // Client Payments
                // =========================
                var clientPayments = Db.tbl_client_payments
                    .Where(p => p.Session_Id == sessionId && p.SysK == SysK && p.IsDeleted != true)
                    .ToList();

                var clientData = new ClientPaymentSymmaryDto
                {
                    PaidCount = clientPayments.Count(p => p.Paidto > 0),
                    ClientpaidTotal = clientPayments.Sum(p => (decimal?)p.Paidto) ?? 0,
                    ReciveCount = clientPayments.Count(p => p.RecievedFrom > 0),
                    ClientRecieveTotal = clientPayments.Sum(p => (decimal?)p.RecievedFrom) ?? 0
                };

                // =========================
                // Box In / Out
                // =========================
                var boxData = new BoxSymmaryDto
                {
                    BoxInCount = Db.tbl_box_inout.Count(p => p.Session_Id == sessionId && p.SysK == SysK && p.Is_In && p.IsDeleted != true),
                    BoxOutCount = Db.tbl_box_inout.Count(p => p.Session_Id == sessionId && p.SysK == SysK && !p.Is_In && p.IsDeleted != true),
                    BoxInTotal = Db.tbl_box_inout.Where(p => p.Session_Id == sessionId && p.SysK == SysK && p.Is_In && p.IsDeleted != true).Sum(p => (decimal?)p.Value) ?? 0,
                    BoxOutTotal = Db.tbl_box_inout.Where(p => p.Session_Id == sessionId && p.SysK == SysK && !p.Is_In && p.IsDeleted != true).Sum(p => (decimal?)p.Value) ?? 0
                };

                // =========================
                // Employees
                // =========================
                var empData = new EmployeeSymmaryDto
                {
                    EmpAdvances = Db.tbl_employee_advences
                        .Where(p => p.SessionId == sessionId && p.SysK == SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0,

                    EmpPayments = Db.tbl_employees_payments
                        .Where(p => p.SessionId == sessionId && p.SysK == SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0,

                    EmpPrizes = Db.tbl_prizes_punishments
                        .Where(p => p.SessionId == sessionId && p.SysK == SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0,

                    EmpSalaries = (
                        from g in Db.tbl_given_salaries
                        join s in Db.tbl_salary on g.SalaryId equals s.Id
                        where g.SessionId == sessionId
                           && g.SysK == SysK
                           && g.IsDeleted != true
                           && s.IsDeleted != true
                        select (decimal?)s.NetSalary
                    ).Sum() ?? 0
                };


                // =========================
                // Session Totals
                // =========================
                var sessionBalances = await GetSessionTotalAsync(sessionId, SysK);

                // =========================
                // Currency Name
                // =========================
                string currancyName = Db.tbl_branches
                    .FirstOrDefault(p => p.Id == BranchId && p.SysK == SysK)?.LogoUrl ?? "جنيه";

                // =========================
                // Fill RepParams (نفس اللي عندك بالظبط)
                // =========================


                RepParams.Add("CurrancyName", currancyName);
                RepParams.Add("UserName", session.tbl_users.user_name);
                RepParams.Add("StartDate", session.DateFrom?.ToString("yyyy-MM-dd HH:mm"));
                RepParams.Add("EndDate", session.DateTo?.ToString("yyyy-MM-dd HH:mm") ?? "");
                RepParams.Add("SessionNo", session.No);
                RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);

                RepParams.Add("TakeAwayCount", saleData.TakeAwayCount ?? 0);
                RepParams.Add("TakeAwayTotal", saleData.TakeAwayTotal ?? 0);
                RepParams.Add("DeliveryCount", saleData.DeliveryCount ?? 0);
                RepParams.Add("DeliveryService", saleData.DeliveryService ?? 0);
                RepParams.Add("DeliveryTotal", saleData.DeliveryTotal ?? 0);
                RepParams.Add("SalaCount", saleData.SalaCount ?? 0);
                RepParams.Add("SalaTotal", saleData.SalaTotal ?? 0);

                RepParams.Add("SaleBillsNo", saleData.SalesCount ?? 0);
                RepParams.Add("SaleBillsNoAgel", saleData.SalesAgelCount ?? 0);
                RepParams.Add("SaleBillTotal", saleData.SaleFinalTotals ?? 0);
                RepParams.Add("SaleTaxTotal", saleData.SaleTaxTotals ?? 0);
                RepParams.Add("SaleBillPaid", saleData.SalePaidTotals ?? 0);
                RepParams.Add("SaleBillPaidVisa", saleData.SalePaidVisaTotals ?? 0);
                RepParams.Add("TotalService", saleData.SalesTotalService ?? 0);
                RepParams.Add("SaleBillRest", saleData.SaleRestTotals ?? 0);
                RepParams.Add("salesTotalDiscounts", saleData.SalesTotalDiscounts ?? 0);

                RepParams.Add("RefundSaleBillsNo", saleData.SalesRefundCount ?? 0);
                RepParams.Add("RefundSaleBillsTotal", saleData.SalesRefundFinalTotals ?? 0);
                RepParams.Add("RefundSalesTaxTotal", saleData.SalesRefundTaxTotals ?? 0);
                RepParams.Add("RefundSaleBillPaid", saleData.SalesRefundPaidTotals ?? 0);
                RepParams.Add("RefundSaleBillReset", saleData.SalesRefundRestTotals ?? 0);

                RepParams.Add("PurchaseBillsNo", purchaseData.PurchasesCount ?? 0);
                RepParams.Add("PurchaseBillTotal", purchaseData.PurchasesFinalTotals ?? 0);
                RepParams.Add("PurchaseTaxTotal", purchaseData.PurchasesTaxTotals ?? 0);
                RepParams.Add("PurchaseBillPaid", purchaseData.PurchasesPaidTotals ?? 0);
                RepParams.Add("PurchaseBillRest", purchaseData.PurchasesRestTotals ?? 0);

                RepParams.Add("RefundPurchaseBillsNo", purchaseData.PurchasesRefundCount ?? 0);
                RepParams.Add("RefundPurchaseBillsTotal", purchaseData.PurchasesRefundFinalTotals ?? 0);
                RepParams.Add("RefundPurchaseTaxTotal", purchaseData.PurchasesRefundTaxTotals ?? 0);
                RepParams.Add("RefundPurchaseBillPaid", purchaseData.PurchasesRefundPaidTotals ?? 0);
                RepParams.Add("RefundPurchaseBillReset", purchaseData.PurchasesRefundRestTotals ?? 0);

                RepParams.Add("ExpencesNo", expData.ExpencesCount ?? 0);
                RepParams.Add("ExpencesTotal", expData.ExpencesTotal ?? 0);

                RepParams.Add("ReciveCount", clientData.ReciveCount ?? 0);
                RepParams.Add("TotalClientRecived", clientData.ClientRecieveTotal ?? 0);
                RepParams.Add("PaidCount", clientData.PaidCount ?? 0);
                RepParams.Add("TotalClientPaid", clientData.ClientpaidTotal ?? 0);

                RepParams.Add("BoxOutNo", boxData.BoxOutCount ?? 0);
                RepParams.Add("BoxOutTotal", boxData.BoxOutTotal ?? 0);
                RepParams.Add("BoxInNo", boxData.BoxInCount ?? 0);
                RepParams.Add("BoxInTotal", boxData.BoxInTotal ?? 0);

                RepParams.Add("EmpSalaries", empData.EmpSalaries ?? 0);
                RepParams.Add("EmpAdvances", empData.EmpAdvances ?? 0);
                RepParams.Add("EmpPayments", empData.EmpPayments ?? 0);
                RepParams.Add("EmpPrizes", empData.EmpPrizes ?? 0);

                RepParams.Add("OpenBalance", sessionBalances.openBalance);
                RepParams.Add("TotalIn", sessionBalances.InMoney);
                RepParams.Add("TotalInVisa", sessionBalances.VisaInMoney);
                RepParams.Add("TotalOut", sessionBalances.OutMoney);
                RepParams.Add("Balance", sessionBalances.Balance);
                RepParams.Add("Total", sessionBalances.Balance + sessionBalances.VisaInMoney);
                RepParams.Add("CasherBoxValue", session.CasherFinalValue?.ToString() ?? "0");
                RepParams.Add("Difference", (session.Difference ?? 0).ToString());
            }

            RepParams.Add("Title", "تفاصيل الوردية");

            string reportName = "AllDetails.rpt";
            return new ReportDTO
            {
                Query = null,
                ReportName = reportName,
                ReportTitle = "تفاصيل الوردية",
                Pairs = RepParams
            };
        }

        public async Task<bool> RecalculateFinalBalanceForAllShift()
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var sessions = await Db.tbl_casher_sessions
                        .Where(x => x.SysK == SysK && x.IsDeleted != true)
                        .OrderByDescending(p => p.No)
                        .ToListAsync();

                    // لتخزين الـ Ids بعد نجاح الحفظ
                    List<string> changedIds = new List<string>();

                    foreach (var x in sessions)
                    {
                        // جلب إجمالي السيشن
                        var s = await GetSessionTotalAsync(x.Id, SysK);

                        decimal balance = s.Balance.removeZeros();

                        // تحديث القيم
                        x.FinalBalance = balance;

                        x.Difference =
                            (balance - (x.CasherFinalValue ?? 0))
                            .removeZeros();

                        x.LastModifiedDate = DateTime.Now;
                        x.LastActionUserId = UserId;

                        // حفظ الـ Id للـ Sync بعد الـ Commit
                        changedIds.Add(x.Id);

                        // ===== Logs =====
                        f.InsertIntoLog(
                            "tbl_casher_sessions",
                            "تحديث الجلسات",
                            "تعديل",
                            $"تحديث السيشن رقم {x.No} بالرصيد النهائي {x.FinalBalance}",
                            null,
                            null,
                            x.Id,
                            UserId,
                            null,
                            SysK
                        );
                    }

                    // حفظ كل التعديلات
                    await Db.SaveChangesAsync();

                    // Commit أولًا
                    transaction.Commit();

                    // ===== ServerChanges بعد نجاح الحفظ =====
                    foreach (var id in changedIds)
                    {
                        ServerChanges.SaveServerChanges(
                            new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Update,
                                tableName = "tbl_casher_sessions",
                                keysValues = new List<KeyValuePair<string, string>>
                                {
                            new KeyValuePair<string, string>("Id", id)
                                },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = Uow.SysK
                            });
                    }

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public async Task<bool> UpdateOpeningBalanceAsync(string sessionId, decimal newPreBalance, DateTime dateFrom, DateTime? dateTo)
        {
            // ===== 1️⃣ جلب الجلسة =====
            var session = await Db.tbl_casher_sessions
                .FirstOrDefaultAsync(x => x.Id == sessionId && x.SysK == SysK && x.IsDeleted != true);

            if (session == null)
                throw new BadRequestException(Messages.ItemNotFound);

            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {

                    // ===== 2️⃣ تعديل البيانات =====
                    session.PreBalance = newPreBalance;
                    session.DateFrom = dateFrom;

                    if (session.DateTo != null)
                        session.DateTo = dateTo;

                    // ===== 3️⃣ إعادة الحساب =====
                    var s = await GetSessionTotalAsync(session.Id, SysK);
                    decimal balance = s.Balance.removeZeros();

                    session.FinalBalance = balance;
                    session.Difference = (balance - (session.CasherFinalValue ?? 0)).removeZeros();
                    session.LastModifiedDate = DateTime.Now;
                    session.LastActionUserId = UserId;

                    // ===== 4️⃣ ServerChanges =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_casher_sessions",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", session.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // ===== 5️⃣ Insert Log =====
                    f.InsertIntoLog(
                        "tbl_casher_sessions",
                        "تعديل الرصيد الافتتاحي",
                        "تعديل",
                        $"تحديث الرصيد الافتتاحي للوردية رقم {session.No} إلى {session.PreBalance}",
                        null,
                        null,
                        session.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== 6️⃣ Save + Commit =====
                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        public async Task<bool> UpdateCasherFinalValueAsync(string sessionId, decimal casherFinalValue, DateTime dateFrom, DateTime? dateTo)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    // ===== 1️⃣ جلب الجلسة =====
                    var session = await Db.tbl_casher_sessions
                        .FirstOrDefaultAsync(x => x.Id == sessionId && x.SysK == SysK && x.IsDeleted != true);

                    if (session == null)
                        return false;

                    // ===== 2️⃣ تعديل البيانات =====
                    session.CasherFinalValue = casherFinalValue;
                    session.DateFrom = dateFrom;

                    if (session.DateTo != null)
                        session.DateTo = dateTo;

                    // ===== 3️⃣ إعادة الحساب =====
                    var s = await GetSessionTotalAsync(session.Id, SysK);

                    decimal balance = s.Balance.removeZeros();

                    session.FinalBalance = balance;
                    session.Difference = (balance - (session.CasherFinalValue ?? 0)).removeZeros();

                    session.LastModifiedDate = DateTime.Now;
                    session.LastActionUserId = UserId;

                    // ===== 4️⃣ ServerChanges =====
                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_casher_sessions",
                        keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", session.Id)
                },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = Uow.SysK
                    };
                    ServerChanges.SaveServerChanges(serverChange);

                    // ===== 5️⃣ Insert Log =====
                    f.InsertIntoLog(
                        "tbl_casher_sessions",
                        "تعديل المبلغ الفعلي",
                        "تعديل",
                        $"تحديث المبلغ الفعلي للوردية رقم {session.No} إلى {session.CasherFinalValue} والفرق {session.Difference}",
                        null,
                        null,
                        session.Id,
                        UserId,
                        null,
                        SysK
                    );

                    // ===== 6️⃣ Save + Commit =====
                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving);
                }
            }
        }

        #region Session Report 

        public class SessionTotals
        {
            public decimal PaidCash { get; set; }
            public decimal PaidVisa { get; set; }
            public int PersonCount { get; set; }
        }

        public async Task<SessionDetailsVM> GetSessionReportExact(string id)
        {
            var session = await Db.tbl_casher_sessions
                .Include("tbl_users")
                .Include("tbl_cashier_machines")
                .Include("tbl_branches")
                .FirstOrDefaultAsync(p => p.Id == id && p.SysK == SysK);

            if (session == null)
                return null;

            var result = new SessionDetailsVM();

            result.SessionNo = session.No.ToString();
            result.CasherName = session.tbl_users?.user_name;
            result.MachineName = session.tbl_cashier_machines?.Name;
            result.BranchName = session.tbl_branches?.branch_name;
            result.OpenBalance = session.PreBalance?.ToString();
            result.StartDate = session.DateFrom?.ToString("yyyy/MM/dd");
            result.EndDate = session.DateTo != null ? session.DateTo.Value.ToString("yyyy-MM-dd hh:mm") : Messages.NotClosedYet;
            result.Status = session.Status == true ? Messages.SessionIsOngoing : Messages.SessionClosed;
            result.CasherFinalValue = session.CasherFinalValue?.ToString();
            result.Diference = session.Difference?.ToString();
            result.FinalTotal = (await GetSessionTotalAsync(id, SysK)).Balance.ToString();

            // ================= SALES =================
            var saleQuery = Db.tbl_SaleBills
                .Where(p => p.IsDeleted != true &&
                            p.Session_Id == id &&
                            p.IsDone == true &&
                            p.SysK == SysK);

            result.SalesCount = await saleQuery
                .Where(p => p.is_refund != true)
                .CountAsync();

            result.SaleFinalTotals = await saleQuery
                .Where(p => p.is_refund != true)
                .SumAsync(p => (decimal?)p.FinalValue) ?? 0;

            result.SalePaidTotals =
                (await saleQuery.Where(p => p.is_refund != true)
                    .SumAsync(p => (decimal?)p.Bill_Paid) ?? 0);

            result.SaleRestTotals = await saleQuery
                .Where(p => p.paymentTypeId == 2 && p.is_refund != true)
                .SumAsync(p => (decimal?)p.Bill_Rest) ?? 0;

            result.SaleTaxTotals = await saleQuery
                .Where(p => p.is_refund != true)
                .SumAsync(p => (decimal?)p.VatValue) ?? 0;

            // ================= SALES REFUND =================
            var refundQuery = saleQuery.Where(p => p.is_refund == true);

            result.SalesRefundCount = await refundQuery.CountAsync();
            result.SalesRefundFinalTotals = await refundQuery.SumAsync(p => (decimal?)p.FinalValue) ?? 0;
            result.SalesRefundPaidTotals = await refundQuery.SumAsync(p => (decimal?)p.Bill_Paid) ?? 0;
            result.SalesRefundRestTotals = await refundQuery.SumAsync(p => (decimal?)p.Bill_Rest) ?? 0;
            result.SalesRefundTaxTotals = await refundQuery.SumAsync(p => (decimal?)p.VatValue) ?? 0;

            // ================= PURCHASES =================
            var purchaseQuery = Db.tbl_purchase_bills
                .Where(p => p.IsDeleted != true && p.Session_Id == id && p.SysK == SysK);

            var purchaseNormal = purchaseQuery.Where(p => p.Is_Refund != true);

            result.PurchasesCount = await purchaseNormal.CountAsync();
            result.PurchasesFinalTotals = await purchaseNormal.SumAsync(p => (decimal?)p.FinalValue) ?? 0;
            result.PurchasesPaidTotals = await purchaseNormal.SumAsync(p => (decimal?)p.Paid) ?? 0;
            result.PurchasesRestTotals = await purchaseNormal.SumAsync(p => (decimal?)p.Rest) ?? 0;
            result.PurchasesTaxTotals = await purchaseNormal.SumAsync(p => (decimal?)p.VatValue) ?? 0;

            var purchaseRefund = purchaseQuery.Where(p => p.Is_Refund == true);

            result.PurchasesRefundCount = await purchaseRefund.CountAsync();
            result.PurchasesRefundFinalTotals = await purchaseRefund.SumAsync(p => (decimal?)p.FinalValue) ?? 0;
            result.PurchasesRefundPaidTotals = await purchaseRefund.SumAsync(p => (decimal?)p.Paid) ?? 0;
            result.PurchasesRefundRestTotals = await purchaseRefund.SumAsync(p => (decimal?)p.Rest) ?? 0;
            result.PurchasesRefundTaxTotals = await purchaseRefund.SumAsync(p => (decimal?)p.VatValue) ?? 0;

            // ================= EXPENSES =================
            var expQuery = Db.tbl_expences
                .Where(p => p.IsDeleted != true && p.Session_Id == id && p.SysK == SysK);

            result.ExpencesCount = await expQuery.CountAsync();
            result.ExpencesTotal = await expQuery.SumAsync(p => (decimal?)p.Value) ?? 0;

            // ================= CLIENT AND SUPPLIER PAYMENTS =================
            result.PaidCount = await Db.tbl_client_payments.CountAsync(p => p.Paidto > 0 && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK);
            result.ClientPaidTotal = await Db.tbl_client_payments.Where(p => p.Paidto > 0 && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK).SumAsync(p => (decimal?)p.Paidto) ?? 0;
            result.RecieveCount = await Db.tbl_client_payments.CountAsync(p => p.RecievedFrom > 0 && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK);
            result.ClientRecieveTotal = await Db.tbl_client_payments.Where(p => p.RecievedFrom > 0 && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK).SumAsync(p => (decimal?)p.RecievedFrom) ?? 0;

            // ================= BOX IN OUT =================
            result.BoxInCount = await Db.tbl_box_inout.CountAsync(p => p.Is_In == true && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK);
            result.BoxOutCount = await Db.tbl_box_inout.CountAsync(p => p.Is_In == false && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK);
            result.BoxInTotal = await Db.tbl_box_inout.Where(p => p.Is_In == true && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK).SumAsync(p => (decimal?)p.Value) ?? 0;
            result.BoxOutTotal = await Db.tbl_box_inout.Where(p => p.Is_In == false && p.Session_Id == id && p.IsDeleted != true && p.SysK == SysK).SumAsync(p => (decimal?)p.Value) ?? 0;

            // ================= EMPLOYEES =================
            result.EmpSalaries = await (
                                         from gs in Db.tbl_given_salaries
                                         join s in Db.tbl_salary on gs.SalaryId equals s.Id
                                         where gs.SessionId == id
                                            && gs.SysK == SysK
                                            && s.SysK == SysK
                                            && gs.IsDeleted != true
                                            && s.IsDeleted != true
                                         select (decimal?)s.NetSalary
                                     ).SumAsync() ?? 0;

            result.EmpAdvances = await Db.tbl_employee_advences.Where(p => p.IsDeleted != true && p.SessionId == id && p.SysK == SysK).SumAsync(p => (decimal?)p.Value) ?? 0;
            result.EmpPayments = await Db.tbl_employees_payments.Where(p => p.IsDeleted != true && p.SessionId == id && p.SysK == SysK).SumAsync(p => (decimal?)p.Value) ?? 0;
            result.EmpPrizes = await Db.tbl_prizes_punishments.Where(p => p.IsDeleted != true && p.SessionId == id && p.SysK == SysK).SumAsync(p => p.IsPrize == true ? (decimal?)p.Value : -(decimal?)p.Value) ?? 0;

            // ================= RAW SQL =================
            string sql = @"
        SELECT 
            ISNULL(SUM(CASE WHEN ISNULL(is_refund,0)=0 
                THEN ISNULL(CashPaid,0) 
                ELSE -1*ISNULL(CashPaid,0) END),0) AS PaidCash,
            ISNULL(SUM(CASE WHEN ISNULL(is_refund,0)=0 
                THEN ISNULL(VisaPaid,0) 
                ELSE -1*ISNULL(VisaPaid,0) END),0) AS PaidVisa,
            ISNULL(SUM(ISNULL(PersonsCount,0)),0) AS PersonCount
        FROM tbl_SaleBills
        WHERE ISNULL(IsDeleted,0)<>1
            AND ISNULL(IsDone,0)=1
            AND Session_Id = @SessionId
            AND SysK = @SysK";

            var raw = await Db.Database
                      .SqlQuery<SessionTotals>(
                          sql,
                          new SqlParameter("@SessionId", id),
                          new SqlParameter("@SysK", SysK))
                      .FirstOrDefaultAsync();

            result.PaidCAsh = raw?.PaidCash.ToString("G29");
            result.PaidVis = raw?.PaidVisa.ToString("G29");
            result.PersonCount = raw?.PersonCount.ToString();

            return result;
        }

        #endregion

        #region Close Session

        public async Task<bool> CloseSessionWithDetailsAsync(string sessionId, string userId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var session = await Db.tbl_casher_sessions
                        .Include("tbl_SaleBills")
                        .FirstOrDefaultAsync(p => p.Id == sessionId && p.SysK == SysK);

                    if (session == null)
                        return false;

                    await Db.Entry(session).ReloadAsync();

                    var sessionTotal = await GetSessionTotalAsync(sessionId, SysK);

                    session.DateTo = DateTime.Now;
                    session.Status = false;
                    session.FinalBalance = sessionTotal.Balance;
                    session.LastModifiedDate = DateTime.Now;
                    session.LastActionUserId = userId;

                    var pendingBills = session.tbl_SaleBills
                        .Where(p => p.IsDone != true)
                        .ToList();

                    foreach (var item in pendingBills)
                    {
                        item.IsDone = true;

                        if (item.type == "دليفري" && item.DeliveryManId == null)
                        {
                            var lastBill = session.tbl_SaleBills
                                .Where(p => p.DeliveryManId != null)
                                .OrderByDescending(p => p.Count)
                                .FirstOrDefault();

                            if (lastBill != null)
                                item.DeliveryManId = lastBill.DeliveryManId;
                        }

                        item.LastModifiedDate = DateTime.Now;
                        item.LastActionUserId = userId;
                    }

                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    var serverChange = new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_casher_sessions",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", session.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    };

                    f.InsertIntoLog("tbl_casher_sessions", "الوردية", "إغلاق", $"تم إنهاء الوردية رقم {session.No}", null, null, session.Id, userId, null, SysK);

                    // 🔹 لكل فاتورة
                    foreach (var item in pendingBills)
                    {
                        serverChange = new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", session.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        };

                        f.InsertIntoLog("tbl_SaleBills", "الوردية", "تحديث",
                    $"تم إنهاء الفاتورة رقم {item.Count}", null, null, item.Id, userId, null, SysK);
                    }

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        #endregion

        #region Recalculate Session

        public async Task<bool> RecalculateSessionAsync(string sessionId, string userId)
        {
            var session = await Db.tbl_casher_sessions
                .FirstOrDefaultAsync(p => p.Id == sessionId && p.SysK == SysK && p.IsDeleted != true);

            if (session == null)
                return false;

            await Db.Entry(session).ReloadAsync();

            var sessionTotal = await GetSessionTotalAsync(sessionId, SysK);

            session.FinalBalance = sessionTotal.Balance;
            session.LastModifiedDate = DateTime.Now;
            session.LastActionUserId = userId;

            await Db.SaveChangesAsync();
            var serverChange = new ServerChangeDTO
            {
                connectionStr = Uow.CS,
                action = ServerAction.Update,
                tableName = "tbl_casher_sessions",
                keysValues = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("Id", session.Id)
                },
                machineId = Uow.MachineId,
                synchronization = Uow.sync,
                pos = Uow.pos,
                SysK = SysK
            };

            // 🔹 Log
            f.InsertIntoLog("tbl_casher_sessions", "الوردية", "تحديث",
                $"تم إعادة حساب الرصيد للوردية رقم {session.No}",
                null, null, session.Id, userId, null, SysK);

            return true;
        }

        #endregion

        public ReportDTO GetSessionReport(
        DateNumberSM sm,
        string userId,
        int? langIndex = 0,
        int? branchId = null)
        {
            sm = sm ?? new DateNumberSM();
            string where = $"And  tbl_casher_sessions.SysK ='{SysK}'";

            if (sm.FromNum != null)
                where = where + $" and tbl_casher_sessions.No >= {sm.FromNum} ";

            if (sm.ToNum != null)
                where = where + $" and tbl_casher_sessions.No <= {sm.ToNum} ";

            if (sm.FromDate != null)
                where = where + $" and tbl_casher_sessions.DateFrom >= '{sm.FromDate.Value.ToString("yyyy/MM/dd")}' ";

            if (sm.ToDate != null)
                where = where + $" and tbl_casher_sessions.DateFrom <= '{sm.ToDate.Value.ToString("yyyy/MM/dd")}'";

            if (!string.IsNullOrEmpty(userId))
                where = where + $" and tbl_casher_sessions.Casher_Id = N'{userId}'";

            if (branchId != null)
                where = where + $" and tbl_casher_sessions.Branch_Id = N'{branchId}'";
            string sqlCulture = langIndex == 1 ? "en-US" : "ar-EG";
            string query = $@"SELECT   
                                     tbl_casher_sessions.No,
                              		 tbl_casher_sessions.Casher_Id,
                              		 tbl_users.user_name,
                              		 tbl_casher_sessions.Status,CASE Status WHEN 'True' THEN N' الجلسة فعالة ' WHEN 'False' THEN N' تم الاغلاق'  END  as CurrentStatus, 
                              		 FORMAT(tbl_casher_sessions.DateFrom, 'yyyy/MM/dd hh:mm tt', '{sqlCulture}') AS [DateFrom],
                              		 FORMAT(tbl_casher_sessions.DateTo, 'yyyy/MM/dd hh:mm tt', '{sqlCulture}') AS [DateTo],
                              		 tbl_casher_sessions.PreBalance, 
                                     tbl_casher_sessions.FinalBalance,
                              		 tbl_casher_sessions.Branch_Id,
                              		 tbl_branches.branch_name,
                              		 tbl_casher_sessions.CasherFinalValue,
                              		 tbl_casher_sessions.Difference  
                              FROM   tbl_casher_sessions INNER JOIN
                                     tbl_users ON tbl_casher_sessions.Casher_Id = tbl_users.Id And tbl_casher_sessions.SysK = tbl_users.SysK INNER JOIN
                                     tbl_branches ON tbl_casher_sessions.Branch_Id = tbl_branches.Id And tbl_casher_sessions.SysK = tbl_branches.SysK
                              where  1=1 {where}  ";

            string reportName = "Shifts_AR.rpt";
            string reportTitle = "تقرير الورديات";

            if (langIndex == 1)
            {
                reportName = "Shifts_EN.rpt";
                reportTitle = "Shifts Reports";
            }
            var parameters = new Dictionary<string, object>
            {
                { "TotalFinal", Convert.ToDecimal($"select isnull(sum(FinalBalance),0) from({query})x".ExecuteScalar(Uow.CS))},
                { "TotalDiff", Convert.ToDecimal($"select isnull(sum(Difference),0) from({query})x".ExecuteScalar(Uow.CS))},
            };

            return new ReportDTO
            {
                Query = $"{query} ORDER BY tbl_casher_sessions.No",
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = parameters
            };
        }

        public async Task<DailySalesReportDTO> GetDailySalesReport(string sessionId, int langIndex)
        {


            string reportName = langIndex == 1 ? "ProductCollection_EN.rpt" : "ProductCollection.rpt";
            string reportTitle = langIndex == 1 ? "Products Collection" : "تجميع بالاصناف";

            Dictionary<string, object> pairs = new Dictionary<string, object>();

            DataTable data = new DataTable();

            if (!string.IsNullOrEmpty(sessionId))
            {
                LoadViewSoldItemsCache();

                data = d.GetItemsSoldQuantityAdo(SysK,
                    null,
                    sessionId,
                    null,
                    null,
                    null,
                    null,
                    "",
                    null,
                    null,
                    null);

                var session = await Db.tbl_casher_sessions
                    .Include(x => x.tbl_users)
                    .FirstOrDefaultAsync(x => x.SysK == SysK && x.Id == sessionId);

                if (session != null)
                {
                    pairs.Add("CasherName", session.tbl_users?.user_name ?? "");
                    pairs.Add("startDate", session.DateFrom?.ToString("yyyy/MM/dd") ?? "");
                }

                #region Summation 
                var salesQuery = Db.tbl_SaleBills.Where(p =>
            p.SysK == SysK &&
            p.IsDeleted != true &&
            p.IsDone == true &&
            p.Session_Id == sessionId);

                var normalSalesQuery = salesQuery.Where(p => p.is_refund != true);

                var refundSalesQuery = salesQuery.Where(p => p.is_refund == true);

                // Sales
                decimal saleFinalTotals = await normalSalesQuery.SumAsync(p => (decimal?)p.Total) ?? 0;

                decimal salesTotalDiscounts = await normalSalesQuery.SumAsync(p => (decimal?)p.DiscountValue) ?? 0;

                decimal salesTotalService = await normalSalesQuery.SumAsync(p => (decimal?)p.Service) ?? 0;

                decimal salesTotalDeliveryService = await normalSalesQuery.SumAsync(p => (decimal?)p.ChargingCost) ?? 0;

                decimal saleTaxTotals = await normalSalesQuery.SumAsync(p => (decimal?)p.VatValue) ?? 0;

                decimal salesCount = await normalSalesQuery.CountAsync();

                decimal cashPaid = await normalSalesQuery.SumAsync(p => (decimal?)p.CashPaid) ?? 0;

                decimal visaPaid = await normalSalesQuery.SumAsync(p => (decimal?)p.VisaPaid) ?? 0;

                decimal totalValue = await normalSalesQuery.SumAsync(p => (decimal?)p.FinalValue) ?? 0;

                // Refunds
                decimal refundTax = await refundSalesQuery.SumAsync(p => (decimal?)p.VatValue) ?? 0;

                decimal refundService = await refundSalesQuery.SumAsync(p => (decimal?)p.Service) ?? 0;

                decimal refundDelivery = await refundSalesQuery.SumAsync(p => (decimal?)p.ChargingCost) ?? 0;

                decimal refundDiscount = await refundSalesQuery.SumAsync(p => (decimal?)p.DiscountValue) ?? 0;

                decimal refundTotalBills = await refundSalesQuery.SumAsync(p => (decimal?)p.Total) ?? 0;

                decimal refundCount = await refundSalesQuery.CountAsync();

                decimal totalRefundValue = await refundSalesQuery.SumAsync(p => (decimal?)p.FinalValue) ?? 0;

                // Final Calculations
                decimal totalSalesAfterRefund = saleFinalTotals;
                decimal totalCountAfterRefund = salesCount;

                decimal totalDiscountsAfterRefund = salesTotalDiscounts - refundDiscount;

                decimal totalTaxAfterRefund = saleTaxTotals - refundTax;

                decimal totalServiceAfterRefund = salesTotalService - refundService;

                decimal totalDeliveryAfterRefund = salesTotalDeliveryService - refundDelivery;

                decimal totalValueAfterRefund = totalValue - totalRefundValue;

                decimal totalCashPaid = cashPaid - totalRefundValue;
                #endregion

                #region Safes Calculation
                // جلب الخزن الافتراضية للماكينة الحالية
                var machine = await Db.tbl_cashier_machines.FirstOrDefaultAsync(m => m.Id == session.CacherMachineId && m.SysK == SysK);

                decimal mainSafeTotal = 0;
                decimal instaSafeTotal = 0;
                decimal vodafoneSafeTotal = 0;

                if (machine != null)
                {
                    var sessionbus = new SessionBusiness(Uow);

                    var mainSafesResult = sessionbus.Get_SasfeBalance(machine.DefaultMainSafeId, sessionId);
                    var instaResult = sessionbus.Get_SasfeBalance(machine.DefaultInstaSafeId, sessionId);
                    var vodafoneResult = sessionbus.Get_SasfeBalance(machine.DefaultVodafoneCashSafeId, sessionId);

                    mainSafeTotal = mainSafesResult?.TotalBalance ?? 0;
                    instaSafeTotal = instaResult?.TotalBalance ?? 0;
                    vodafoneSafeTotal = vodafoneResult?.TotalBalance ?? 0;
                }
                #endregion

                // Parameters
                pairs.Add("TotalItems", totalSalesAfterRefund);
                pairs.Add("TotalRefundItems", totalRefundValue);
                pairs.Add("ItemsCount", totalCountAfterRefund);
                pairs.Add("RefundCount", refundCount);
                pairs.Add("TotalDis", totalDiscountsAfterRefund);
                pairs.Add("TotalVat", totalTaxAfterRefund);
                pairs.Add("TotalService", totalServiceAfterRefund);
                pairs.Add("TotalDeliveryService", totalDeliveryAfterRefund);
                pairs.Add("NetValue", totalValueAfterRefund);
                pairs.Add("CashPaid", totalCashPaid);
                pairs.Add("VisaPaid", visaPaid);

                // إضافة قيم الخزن للتقرير
                pairs.Add("MainSafeTotal", mainSafeTotal);
                pairs.Add("InstaSafeTotal", instaSafeTotal);
                pairs.Add("VodafoneSafeTotal", vodafoneSafeTotal);

                reportName = langIndex == 1 ? "ProductCollectionSession_80mm-EN.rpt" : "ProductCollectionSession_80mm.rpt";
            }

            return new DailySalesReportDTO
            {
                Items = data,
                ReportTitle = reportTitle,
                ReportName = reportName,
                Pairs = pairs
            };
        }

        private void LoadViewSoldItemsCache()
        {
            string connectionString = Uow.CS;

            string sql = @"
                           IF OBJECT_ID('dbo.ViewSoldItemsCache', 'U') IS NULL
                           BEGIN
                               SELECT * INTO dbo.ViewSoldItemsCache
                               FROM dbo.View_SoldItems;
                           
                               CREATE INDEX IX_SoldItemsCache_Date ON dbo.ViewSoldItemsCache(Date);
                           END
                           ELSE
                           BEGIN
                               TRUNCATE TABLE dbo.ViewSoldItemsCache;
                           
                               INSERT INTO dbo.ViewSoldItemsCache
                               SELECT * FROM dbo.View_SoldItems;
                           END
                           ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    //MessageBox.Show("تم إنشاء أو تحديث الكاش بنجاح ✅", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorInquiring, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public ReportDTO GetSelectedSessionReport(string sessionId, int langIndex)
        {
            var data = reportsEmailService.getSessionReport(sessionId, langIndex);

            return new ReportDTO
            {
                Query = data.Query,
                ReportName = data.ReportName,
                ReportTitle = data.ReportTitle,
                Pairs = data.Pairs
            };
        }

        public DataTable GetSessionDetailsRows(string sessionId)
        {

            string query = $@" DECLARE @SessionId NVARCHAR(50)=N'{sessionId}'
                               DECLARE @SysK NVARCHAR(50)=N'{SysK}';

            SELECT
            ROW_NUMBER() OVER
            (
                ORDER BY
                [Date] ASC,
                Priority ASC,
                [Type] DESC,
                Paid
            ) AS [Row#],
            
            [Date],
            Serial,
            Discription,
            Person AS Side,
            Final,
            
            CASE WHEN [Type]=1 THEN Paid ELSE 0 END AS Creditor,
            CASE WHEN [Type]=0 THEN Paid ELSE 0 END AS Depitor,
            
            0.00 AS Balance
            
            FROM
            (
            
            -------------------------------------------------
            -- SALE
            -------------------------------------------------
            
            SELECT
            Id,
            [Date],
            [Count] AS Serial,
            N'فاتورة بيع' AS Discription,
            ISNULL(FinalValue,0) AS Final,
            ISNULL(Bill_Paid,0) AS Paid,
            1 AS [Type],
            Client_Name AS Person,
            1 AS Priority
            
            FROM tbl_SaleBills
            
            WHERE
            Session_Id=@SessionId And SysK=@SysK
            AND ISNULL(IsDeleted,0)=0
            AND ISNULL(is_refund,0)=0
            
            UNION ALL
            
            -------------------------------------------------
            -- SALE REFUND
            -------------------------------------------------
            
            SELECT
            Id,
            [Date],
            [Count] AS Serial,
            N'مرتجع بيع' AS Discription,
            ISNULL(FinalValue,0) AS Final,
            ISNULL(Bill_Paid,0) AS Paid,
            0 AS [Type],
            Client_Name AS Person,
            1 AS Priority
            
            FROM tbl_SaleBills
            
            WHERE
            Session_Id=@SessionId And SysK=@SysK
            AND ISNULL(IsDeleted,0)=0
            AND ISNULL(is_refund,0)=1
            
            UNION ALL
            
            -------------------------------------------------
            -- PURCHASE
            -------------------------------------------------
            
            SELECT
            pb.Id,
            pb.[Date],
            pb.No AS Serial,
            N'فاتورة شراء' AS Discription,
            ISNULL(pb.FinalValue,0) AS Final,
            ISNULL(pb.Paid,0) AS Paid,
            0 AS [Type],
            ISNULL(c.client_name,'') AS Person,
            1 AS Priority
            
            FROM tbl_purchase_bills pb
            LEFT JOIN tbl_clients c
            ON pb.Client_Id=c.Id And pb.SysK=c.SysK
            
            WHERE
            pb.Session_Id=@SessionId 
            AND pb.SysK=@SysK
            AND ISNULL(pb.IsDeleted,0)=0
            AND ISNULL(pb.Is_Refund,0)=0
            
            UNION ALL
            
            -------------------------------------------------
            -- PURCHASE REFUND
            -------------------------------------------------
            
            SELECT
            pb.Id,
            pb.[Date],
            pb.No AS Serial,
            N'مرتجع شراء' AS Discription,
            ISNULL(pb.FinalValue,0) AS Final,
            ISNULL(pb.Paid,0) AS Paid,
            1 AS [Type],
            ISNULL(c.client_name,'') AS Person,
            1 AS Priority
            
            FROM tbl_purchase_bills pb
            LEFT JOIN tbl_clients c
            ON pb.Client_Id=c.Id And pb.SysK=c.SysK
            
            WHERE
            pb.Session_Id=@SessionId And pb.SysK=@SysK
            AND ISNULL(pb.IsDeleted,0)=0
            AND ISNULL(pb.Is_Refund,0)=1
            
            UNION ALL
            
            -------------------------------------------------
            -- EXPENSES
            -------------------------------------------------
            
            SELECT
            Id,
            Date_Time AS [Date],
            No AS Serial,
            N'مصروفات نثرية' AS Discription,
            Value AS Final,
            Value AS Paid,
            0 AS [Type],
            Name AS Person,
            1 AS Priority
            
            FROM tbl_expences
            
            WHERE
            Session_Id=@SessionId And SysK=@SysK
            AND ISNULL(IsDeleted,0)=0
            
            UNION ALL
            
            -------------------------------------------------
            -- BOX OUT
            -------------------------------------------------
            
            SELECT
            Id,
            [Date],
            No AS Serial,
            N'سحب من الخزينة' AS Discription,
            Value AS Final,
            Value AS Paid,
            0 AS [Type],
            Side AS Person,
            2 AS Priority
            
            FROM tbl_box_inout
            
            WHERE
            Is_In=0
            AND SafeTrxID IS NULL
            AND ISNULL(IsDeleted,0)=0
            AND Session_Id=@SessionId
            And SysK=@SysK
            UNION ALL
            
            -------------------------------------------------
            -- BOX IN
            -------------------------------------------------
            
            SELECT
            Id,
            [Date],
            No AS Serial,
            N'ايداع الي الخزينة' AS Discription,
            Value AS Final,
            Value AS Paid,
            1 AS [Type],
            Side AS Person,
            2 AS Priority
            
            FROM tbl_box_inout
            
            WHERE
            Is_In=1
            AND SafeTrxID IS NULL
            AND ISNULL(IsDeleted,0)=0
            AND Session_Id=@SessionId
            And SysK=@SysK
            UNION ALL
            
            -------------------------------------------------
            -- CUSTOMER PAYMENT
            -------------------------------------------------
            
            SELECT
            cp.Id,
            cp.Date_Time AS [Date],
            cp.No AS Serial,
            N'سداد عميل (' + ISNULL(cp.Notes,'') + ')' AS Discription,
            (cp.RecievedFrom-cp.Paidto) AS Final,
            (cp.RecievedFrom-cp.Paidto) AS Paid,
            1 AS [Type],
            c.client_name AS Person,
            1 AS Priority
            
            FROM tbl_client_payments cp
            INNER JOIN tbl_clients c
            ON cp.Client_Id=c.Id And cp.SysK=c.SysK
            
            WHERE
            c.Is_customer=1
            AND ISNULL(c.Is_vendor,0)=0
            AND (cp.RecievedFrom>0 OR cp.Paidto>0)
            AND cp.Is_Cash=1
            AND cp.Session_Id=@SessionId
            AND ISNULL(cp.IsDeleted,0)=0
            And cp.SysK=@SysK
            UNION ALL
            
            -------------------------------------------------
            -- SUPPLIER PAYMENT
            -------------------------------------------------
            
            SELECT
            cp.Id,
            cp.Date_Time AS [Date],
            cp.No AS Serial,
            N'سداد مورد (' + ISNULL(cp.Notes,'') + ')' AS Discription,
            (cp.Paidto-cp.RecievedFrom) AS Final,
            (cp.Paidto-cp.RecievedFrom) AS Paid,
            0 AS [Type],
            c.client_name AS Person,
            1 AS Priority
            
            FROM tbl_client_payments cp
            INNER JOIN tbl_clients c
            ON cp.Client_Id=c.Id And cp.SysK=c.SysK
            
            WHERE
            c.Is_vendor=1
            AND ISNULL(c.Is_customer,0)=0
            AND (cp.Paidto>0 OR cp.RecievedFrom>0)
            AND cp.Is_Cash=1
            AND cp.Session_Id=@SessionId
            AND ISNULL(cp.IsDeleted,0)=0
            And cp.SysK=@SysK
            UNION ALL
            
            -------------------------------------------------
            -- CUSTOMER & SUPPLIER
            -------------------------------------------------
            
            SELECT
            cp.Id,
            cp.Date_Time AS [Date],
            cp.No AS Serial,
            
            CASE
            WHEN cp.RecievedFrom>0
            THEN N'سداد عميل (' + ISNULL(cp.Notes,'') + ')'
            ELSE N'سداد مورد (' + ISNULL(cp.Notes,'') + ')'
            END AS Discription,
            
            ABS(cp.RecievedFrom-cp.Paidto) AS Final,
            ABS(cp.RecievedFrom-cp.Paidto) AS Paid,
            
            CASE
            WHEN cp.RecievedFrom>0 THEN 1
            ELSE 0
            END AS [Type],
            
            c.client_name AS Person,
            1 AS Priority
            
            FROM tbl_client_payments cp
            INNER JOIN tbl_clients c
            ON cp.Client_Id=c.Id And cp.SysK=c.SysK
            
            WHERE
            c.Is_vendor=1
            AND c.Is_customer=1
            AND (cp.Paidto>0 OR cp.RecievedFrom>0)
            AND cp.Is_Cash=1
            AND cp.Session_Id=@SessionId
            AND ISNULL(cp.IsDeleted,0)=0
            And cp.SysK=@SysK
            
            UNION ALL
            
            -------------------------------------------------
            -- EMPLOYEE ADVANCE
            -------------------------------------------------
            
            SELECT
            ea.Id,
            ea.[Date],
            ea.No AS Serial,
            N'سلفة موظف' AS Discription,
            ISNULL(ea.Value,0) AS Final,
            ISNULL(ea.Value,0) AS Paid,
            0 AS [Type],
            e.EmpName AS Person,
            1 AS Priority
            
            FROM tbl_employee_advences ea
            INNER JOIN tbl_employees e
            ON ea.EmployeeId=e.Id And ea.SysK=e.SysK
            
            WHERE
            ISNULL(ea.IsDeleted,0)=0
            AND ea.SessionId=@SessionId
            AND ea.SysK=@SysK

            UNION ALL
            
            -------------------------------------------------
            -- EMPLOYEE PAYMENT
            -------------------------------------------------
            
            SELECT
            ep.Id,
            ep.[Date],
            ep.No AS Serial,
            N'سداد سلفة موظف' AS Discription,
            ISNULL(ep.Value,0) AS Final,
            ISNULL(ep.Value,0) AS Paid,
            1 AS [Type],
            e.EmpName AS Person,
            1 AS Priority
            
            FROM tbl_employees_payments ep
            INNER JOIN tbl_employees e
            ON ep.EmployeeId=e.Id And ep.SysK=e.SysK

            
            WHERE
            ISNULL(ep.IsDeleted,0)=0
            AND ep.SessionId=@SessionId
            AND ep.SysK=@SysK

            UNION ALL
            
            -------------------------------------------------
            -- SALARY
            -------------------------------------------------
            
            SELECT
            gs.Id,
            gs.[Date],
            gs.No AS Serial,
            N'تسليم راتب لموظف' AS Discription,
            
            ISNULL(s.NetSalary,0) AS Final,
            ISNULL(s.NetSalary,0) AS Paid,
            
            0 AS [Type],
            
            e.EmpName AS Person,
            1 AS Priority
            
            FROM tbl_given_salaries gs
            INNER JOIN tbl_employees e
            ON gs.EmployeeId=e.Id And gs.SysK=e.SysK
            
            INNER JOIN tbl_salary s
            ON gs.SalaryId=s.Id And gs.SysK=s.SysK
            
            WHERE
            gs.SessionId=@SessionId
            AND ISNULL(gs.IsDeleted,0)=0
            And gs.SysK=@SysK

            UNION ALL
            
            -------------------------------------------------
            -- SAFE TO SESSION
            -- ConstraintId = 2
            -------------------------------------------------
            
            SELECT
            mst.Id,
            mst.[Date],
            mst.No AS Serial,
            N'إيداع للوردية من الخزينة' AS Discription,
            
            ISNULL(mst.MoneyOut,0) AS Final,
            ISNULL(mst.MoneyOut,0) AS Paid,
            
            1 AS [Type],
            
            ms.Name AS Person,
            2 AS Priority
            
            FROM tbl_MoneySafeTrxs mst
            INNER JOIN tbl_MoneySafes ms
            ON mst.SafeId = ms.Id And mst.SysK = ms.SysK
            
            WHERE
            ISNULL(mst.IsDeleted,0)=0
            AND mst.ConstraintId='2'
            AND mst.SessionId=@SessionId
            AND mst.SysK=@SysK

            UNION ALL
            
            -------------------------------------------------
            -- SESSION TO SAFE
            -- ConstraintId = 1
            -------------------------------------------------
            
            SELECT
            mst.Id,
            mst.[Date],
            mst.No AS Serial,
            N'سحب من الوردية للخزينة' AS Discription,
            
            ISNULL(mst.MoneyIn,0) AS Final,
            ISNULL(mst.MoneyIn,0) AS Paid,
            
            0 AS [Type],
            
            ms.Name AS Person,
            2 AS Priority
            
            FROM tbl_MoneySafeTrxs mst
            INNER JOIN tbl_MoneySafes ms
            ON mst.SafeId = ms.Id And mst.SysK = ms.SysK
            
            WHERE
            ISNULL(mst.IsDeleted,0)=0
            AND mst.ConstraintId='1'
            AND mst.SessionId=@SessionId
            AND mst.SysK=@SysK

            UNION ALL
            
            -------------------------------------------------
            -- VISA COLLECTION
            -- ConstraintId = 3
            -------------------------------------------------
            
            SELECT
            mst.Id,
            mst.[Date],
            mst.No AS Serial,
            N'تحصيل فيزا من فاتورة بيع' AS Discription,
            
            ISNULL(mst.MoneyIn,0) AS Final,
            ISNULL(mst.MoneyIn,0) AS Paid,
            
            0 AS [Type],
            
            ms.Name AS Person,
            2 AS Priority
            
            FROM tbl_MoneySafeTrxs mst
            INNER JOIN tbl_MoneySafes ms
            ON mst.SafeId = ms.Id And mst.SysK = ms.SysK
            
            WHERE
            ISNULL(mst.IsDeleted,0)=0
            AND mst.ConstraintId='3'
            AND mst.SessionId=@SessionId
            AND mst.SysK=@SysK

            UNION ALL
            
            -------------------------------------------------
            -- BANK TRANSFER COLLECTION
            -- ConstraintId = 4
            -------------------------------------------------
            
            SELECT
            mst.Id,
            mst.[Date],
            mst.No AS Serial,
            N'تحصيل تحويل بنكي من فاتورة بيع' AS Discription,
            
            ISNULL(mst.MoneyIn,0) AS Final,
            ISNULL(mst.MoneyIn,0) AS Paid,
            
            0 AS [Type],
            
            ms.Name AS Person,
            2 AS Priority
            
            FROM tbl_MoneySafeTrxs mst
            INNER JOIN tbl_MoneySafes ms
            ON mst.SafeId = ms.Id And mst.SysK = ms.SysK
            
            WHERE
            ISNULL(mst.IsDeleted,0)=0
            AND mst.ConstraintId='4'
            AND mst.SessionId=@SessionId
            AND mst.SysK=@SysK
            ) X
            
            ORDER BY
                [Date] ASC,
                Priority ASC,
                [Type] DESC,
                Paid
            ";
            DataTable dt = d.GetDataTable(query);

            if (dt == null || dt.Rows.Count == 0)
                return dt;

            //=========================
            // Opening Balance
            //=========================

            decimal openBalance = 0;
            DateTime sessionDate = DateTime.Now;

            var session = Db.tbl_casher_sessions
                .FirstOrDefault(x =>
                    x.Id == sessionId &&
                    x.SysK == SysK &&
                    x.IsDeleted != true);

            if (session != null)
            {
                openBalance = session.PreBalance ?? 0;
                sessionDate = session.DateFrom ?? DateTime.Now;
            }

            DataRow openBalanceRow = dt.NewRow();

            openBalanceRow["Row#"] = 0;
            openBalanceRow["Date"] = sessionDate;
            openBalanceRow["Serial"] = 0;
            openBalanceRow["Discription"] = "رصيد افتتاحي لليومية";
            openBalanceRow["Side"] = "";
            openBalanceRow["Final"] = openBalance;

            openBalanceRow["Creditor"] =
                openBalance >= 0 ? openBalance : 0;

            openBalanceRow["Depitor"] =
                openBalance < 0 ? Math.Abs(openBalance) : 0;

            openBalanceRow["Balance"] = openBalance;

            dt.Rows.InsertAt(openBalanceRow, 0);

            //=========================
            // Running Balance
            //=========================

            decimal balance = openBalance;
            int index = -1;

            dt.Columns["Balance"].ReadOnly = false;

            foreach (DataRow row in dt.Rows)
            {
                index++;

                decimal creditor =
                    decimal.TryParse(row["Creditor"]?.ToString(), out var c)
                    ? c : 0;

                decimal depitor =
                    decimal.TryParse(row["Depitor"]?.ToString(), out var d)
                    ? d : 0;

                if (index > 0)
                {
                    balance += creditor;
                    balance -= depitor;

                    row["Balance"] = balance;
                }
            }

            return dt;
        }

        public async Task<ReportDTO> GetSessionSalesReport(string sessionId)
        {
            var session = await Db.tbl_casher_sessions
                .Include(x => x.tbl_users)
                .FirstOrDefaultAsync(x =>
                    x.Id == sessionId &&
                    x.SysK == SysK &&
                    x.IsDeleted != true);

            if (session == null)
                throw new NotFoundException(Messages.ItemNotFound);

            var collectionBusiness = new CollectionProductsBusiness(Uow);

            DataTable dt = collectionBusiness.GetItemsSoldQuantityAdo(SessionId: sessionId);

            var sales = await Db.tbl_SaleBills
                .Where(x =>
                    x.Session_Id == sessionId &&
                    x.SysK == SysK &&
                    x.IsDeleted != true &&
                    x.IsDone == true)
                .ToListAsync();

            var normalSales = sales
                .Where(x => x.is_refund != true)
                .ToList();

            var refundSales = sales
                .Where(x => x.is_refund == true)
                .ToList();

            //==========================
            // Sales
            //==========================

            decimal saleFinalTotals = normalSales.Sum(x => x.Total ?? 0);
            decimal salesDiscounts = normalSales.Sum(x => x.DiscountValue ?? 0);
            decimal salesService = normalSales.Sum(x => x.Service ?? 0);
            decimal salesDelivery = normalSales.Sum(x => x.ChargingCost ?? 0);
            decimal salesVat = normalSales.Sum(x => x.VatValue ?? 0);
            int salesCount = normalSales.Count;
            decimal cashPaid = normalSales.Sum(x => x.CashPaid ?? 0);
            decimal visaPaid = normalSales.Sum(x => x.VisaPaid ?? 0);
            decimal finalValue = normalSales.Sum(x => x.FinalValue ?? 0);

            //==========================
            // Refund
            //==========================

            decimal refundVat = refundSales.Sum(x => x.VatValue ?? 0);
            decimal refundService = refundSales.Sum(x => x.Service ?? 0);
            decimal refundDelivery = refundSales.Sum(x => x.ChargingCost ?? 0);
            decimal refundDiscount = refundSales.Sum(x => x.DiscountValue ?? 0);
            decimal refundTotal = refundSales.Sum(x => x.Total ?? 0);
            int refundCount = refundSales.Count;
            decimal refundFinal = refundSales.Sum(x => x.FinalValue ?? 0);

            //==========================
            // Final Totals
            //==========================

            decimal totalItems = saleFinalTotals;
            decimal totalDiscount = salesDiscounts - refundDiscount;
            decimal totalVat = salesVat - refundVat;
            decimal totalService = salesService - refundService;
            decimal totalDelivery = salesDelivery - refundDelivery;
            decimal netValue = finalValue - refundFinal;
            decimal totalCash = cashPaid - refundFinal;

            var report = new ReportDTO
            {
                ReportName = "ProductCollectionSession_80mm.rpt",
                ReportTitle = "تجميع بالأصناف",
                DataTable = dt,
                Pairs = new Dictionary<string, object>()
            };

            report.Pairs.Add("CasherName", session.tbl_users?.user_name);
            report.Pairs.Add("startDate", session.DateFrom?.ToString("yyyy/MM/dd"));
            report.Pairs.Add("TotalItems", totalItems);
            report.Pairs.Add("TotalRefundItems", refundFinal);
            report.Pairs.Add("ItemsCount", salesCount);
            report.Pairs.Add("RefundCount", refundCount);
            report.Pairs.Add("TotalDis", totalDiscount);
            report.Pairs.Add("TotalVat", totalVat);
            report.Pairs.Add("TotalService", totalService);
            report.Pairs.Add("TotalDeliveryService", totalDelivery);
            report.Pairs.Add("NetValue", netValue);
            report.Pairs.Add("CashPaid", totalCash);
            report.Pairs.Add("VisaPaid", visaPaid);

            return report;
        }

        public async Task<ReportDTO> GetPrintAllDetailsReportAsync(string sessionId, int langIndex = 0)
        {
            var session = await Db.tbl_casher_sessions
                .Include(x => x.tbl_users)
                .Include(x => x.tbl_cashier_machines)
                .FirstOrDefaultAsync(p => p.Id == sessionId && p.SysK == SysK && p.IsDeleted != true);

            if (session == null)
                throw new NotFoundException(Messages.ItemNotFound);

            // ==========================================
            // 0. جلب جدول تفاصيل الأصناف (DataTable)
            // ==========================================
            var collectionBusiness = new CollectionProductsBusiness(Uow);
            DataTable dt = collectionBusiness.GetItemsSoldQuantityAdo(SessionId: sessionId);

            // جلب اسم الطابعة المخصصة للماكينة الحالية
            string receiptPrinter = await Db.tbl_cashier_machines
                .Where(x => x.Id == MachineId && x.SysK == SysK)
                .Select(x => x.Reciept_Printer_Name)
                .FirstOrDefaultAsync() ?? "";

            Dictionary<string, object> repParams = new Dictionary<string, object>();

            // =========================
            // 1. SaleBills
            // =========================
            string sqlSaleBills = @"
        SELECT 
            SUM(CASE WHEN type = N'تيك اواي' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN 1 ELSE 0 END) AS TakeAwayCount,
            SUM(CASE WHEN type = N'تيك اواي' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN FinalValue ELSE 0 END) AS TakeAwayTotal,

            SUM(CASE WHEN type = N'دليفري' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN 1 ELSE 0 END) AS DeliveryCount,
            SUM(CASE WHEN type = N'دليفري' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN ChargingCost ELSE 0 END) AS DeliveryService,
            SUM(CASE WHEN type = N'دليفري' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN FinalValue ELSE 0 END) AS DeliveryTotal,

            SUM(CASE WHEN type = N'صالة' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN 1 ELSE 0 END) AS SalaCount,
            SUM(CASE WHEN type = N'صالة' AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN FinalValue ELSE 0 END) AS SalaTotal,

            SUM(CASE WHEN paymentTypeId = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN 1 ELSE 0 END) AS SalesCount,
            SUM(CASE WHEN paymentTypeId = 2 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN 1 ELSE 0 END) AS SalesAgelCount,

            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN FinalValue ELSE 0 END) AS SaleFinalTotals,
            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN DiscountValue ELSE 0 END) AS SalesTotalDiscounts,
            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN Service ELSE 0 END) AS SalesTotalService,
            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN CashPaid ELSE 0 END) AS SalePaidTotals,
            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN VisaPaid ELSE 0 END) AS SalePaidVisaTotals,
            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN RestPaid ELSE 0 END) AS SaleRestTotals,
            SUM(CASE WHEN (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 AND (is_refund = 0 OR is_refund IS NULL) THEN VatValue ELSE 0 END) AS SaleTaxTotals,

            -- Refund Sales
            SUM(CASE WHEN is_refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 THEN 1 ELSE 0 END) AS SalesRefundCount,
            SUM(CASE WHEN is_refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 THEN FinalValue ELSE 0 END) AS SalesRefundFinalTotals,
            SUM(CASE WHEN is_refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 THEN Paid ELSE 0 END) AS SalesRefundPaidTotals,
            SUM(CASE WHEN is_refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 THEN Rest ELSE 0 END) AS SalesRefundRestTotals,
            SUM(CASE WHEN is_refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) AND IsDone = 1 THEN VatValue ELSE 0 END) AS SalesRefundTaxTotals

        FROM tbl_SaleBills 
        WHERE Session_Id = @sid AND SysK = @sysk";

            var saleData = await Db.Database.SqlQuery<SalesSummaryDto>(
                sqlSaleBills,
                new SqlParameter("@sid", sessionId),
                new SqlParameter("@sysk", SysK)
            ).FirstOrDefaultAsync() ?? new SalesSummaryDto();

            // =========================
            // 2. PurchaseBills
            // =========================
            string sqlPurchases = @"
        SELECT
            SUM(CASE WHEN (Is_Refund = 0 OR Is_Refund IS NULL) AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN 1 ELSE 0 END) AS PurchasesCount,
            SUM(CASE WHEN (Is_Refund = 0 OR Is_Refund IS NULL) AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN FinalValue ELSE 0 END) AS PurchasesFinalTotals,
            SUM(CASE WHEN (Is_Refund = 0 OR Is_Refund IS NULL) AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN Paid ELSE 0 END) AS PurchasesPaidTotals,
            SUM(CASE WHEN (Is_Refund = 0 OR Is_Refund IS NULL) AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN Rest ELSE 0 END) AS PurchasesRestTotals,
            SUM(CASE WHEN (Is_Refund = 0 OR Is_Refund IS NULL) AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN VatValue ELSE 0 END) AS PurchasesTaxTotals,

            -- Refund Purchases
            SUM(CASE WHEN Is_Refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN 1 ELSE 0 END) AS PurchasesRefundCount,
            SUM(CASE WHEN Is_Refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN FinalValue ELSE 0 END) AS PurchasesRefundFinalTotals,
            SUM(CASE WHEN Is_Refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN Paid ELSE 0 END) AS PurchasesRefundPaidTotals,
            SUM(CASE WHEN Is_Refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN Rest ELSE 0 END) AS PurchasesRefundRestTotals,
            SUM(CASE WHEN Is_Refund = 1 AND (IsDeleted = 0 OR IsDeleted IS NULL) THEN VatValue ELSE 0 END) AS PurchasesRefundTaxTotals

        FROM tbl_purchase_bills 
        WHERE Session_Id = @sid AND SysK = @sysk";

            var purchaseData = await Db.Database.SqlQuery<PurchaseSummaryDto>(
                sqlPurchases,
                new SqlParameter("@sid", sessionId),
                new SqlParameter("@sysk", SysK)
            ).FirstOrDefaultAsync() ?? new PurchaseSummaryDto();

            // =========================
            // 3. Expences
            // =========================
            string sqlExpences = @"
        SELECT COUNT(*) AS ExpencesCount,
               SUM(Value) AS ExpencesTotal
        FROM tbl_expences 
        WHERE (IsDeleted = 0 OR IsDeleted IS NULL) AND Session_Id = @sid AND SysK = @sysk";

            var expData = await Db.Database.SqlQuery<ExpenseSummaryDto>(
                sqlExpences,
                new SqlParameter("@sid", sessionId),
                new SqlParameter("@sysk", SysK)
            ).FirstOrDefaultAsync() ?? new ExpenseSummaryDto();

            // =========================
            // 4. Client Payments
            // =========================
            string sqlClient = @"
        SELECT 
            SUM(CASE WHEN Paidto > 0 THEN 1 ELSE 0 END) AS PaidCount,
            SUM(Paidto) AS ClientpaidTotal,
            SUM(CASE WHEN RecievedFrom > 0 THEN 1 ELSE 0 END) AS ReciveCount,
            SUM(RecievedFrom) AS ClientRecieveTotal
        FROM tbl_client_payments 
        WHERE (IsDeleted = 0 OR IsDeleted IS NULL) AND Session_Id = @sid AND SysK = @sysk";

            var clientData = await Db.Database.SqlQuery<ClientPaymentSymmaryDto>(
                sqlClient,
                new SqlParameter("@sid", sessionId),
                new SqlParameter("@sysk", SysK)
            ).FirstOrDefaultAsync() ?? new ClientPaymentSymmaryDto();

            // =========================
            // 5. Box In/Out
            // =========================
            string sqlBox = @"
        SELECT 
            SUM(CASE WHEN Is_In = 1 THEN 1 ELSE 0 END) AS BoxInCount,
            SUM(CASE WHEN Is_In = 0 THEN 1 ELSE 0 END) AS BoxOutCount,
            SUM(CASE WHEN Is_In = 1 THEN Value ELSE 0 END) AS BoxInTotal,
            SUM(CASE WHEN Is_In = 0 THEN Value ELSE 0 END) AS BoxOutTotal
        FROM tbl_box_inout 
        WHERE (IsDeleted = 0 OR IsDeleted IS NULL) AND Session_Id = @sid AND SysK = @sysk";

            var boxData = await Db.Database.SqlQuery<BoxSymmaryDto>(
                sqlBox,
                new SqlParameter("@sid", sessionId),
                new SqlParameter("@sysk", SysK)
            ).FirstOrDefaultAsync() ?? new BoxSymmaryDto();

            // =========================
            // 6. Employees
            // =========================
            string sqlEmp = @"
        SELECT
            (SELECT ISNULL(SUM(CAST(s.NetSalary AS decimal)), 0) 
             FROM tbl_given_salaries g 
             INNER JOIN tbl_salary s ON g.SalaryId = s.Id AND g.SysK = s.SysK 
             WHERE g.SessionId = @sid AND g.SysK = @sysk AND (g.IsDeleted = 0 OR g.IsDeleted IS NULL) AND (s.IsDeleted = 0 OR s.IsDeleted IS NULL)) AS EmpSalaries,

            (SELECT ISNULL(SUM(Value), 0) FROM tbl_employee_advences WHERE (IsDeleted = 0 OR IsDeleted IS NULL) AND SessionId = @sid AND SysK = @sysk) AS EmpAdvances,
            (SELECT ISNULL(SUM(Value), 0) FROM tbl_employees_payments WHERE (IsDeleted = 0 OR IsDeleted IS NULL) AND SessionId = @sid AND SysK = @sysk) AS EmpPayments,
            (SELECT ISNULL(SUM(Value), 0) FROM tbl_prizes_punishments WHERE (IsDeleted = 0 OR IsDeleted IS NULL) AND SessionId = @sid AND SysK = @sysk) AS EmpPrizes";

            var empData = await Db.Database.SqlQuery<EmployeeSymmaryDto>(
                sqlEmp,
                new SqlParameter("@sid", sessionId),
                new SqlParameter("@sysk", SysK)
            ).FirstOrDefaultAsync() ?? new EmployeeSymmaryDto();

            // =========================
            // 7. Session Totals
            // =========================
            var sessionBalances = await GetSessionTotalAsync(sessionId, SysK);

            // =========================
            // 8. Currency Name
            // =========================
            string currancyName = (await Db.tbl_branches
                .FirstOrDefaultAsync(p => p.Id == BranchId && p.SysK == SysK))?.LogoUrl ?? Messages.EgyptianPound;

            var reportName = "AllDetails.rpt";
            var reportTitle = "تفاصيل الوردية";
            if (langIndex == 1)
            {
                reportName = "AllDetails_EN.rpt";
                reportTitle = "Shift Details";
            }
            // =========================
            // Fill Parameters
            // =========================
            repParams.Add("ReceiptPrinter", receiptPrinter); // تمرير الطابعة ضمن الـ Pairs تحسباً للاحتياج
            repParams.Add("CurrancyName", currancyName);
            repParams.Add("UserName", session.tbl_users?.user_name ?? "");
            repParams.Add("StartDate", session.DateFrom?.ToString("yyyy-MM-dd HH:mm"));
            repParams.Add("EndDate", session.DateTo?.ToString("yyyy-MM-dd HH:mm") ?? "");
            repParams.Add("SessionNo", session.No);
            repParams.Add("MachineNo", session.tbl_cashier_machines?.Name ?? "");

            repParams.Add("TakeAwayCount", saleData.TakeAwayCount ?? 0);
            repParams.Add("TakeAwayTotal", saleData.TakeAwayTotal ?? 0);
            repParams.Add("DeliveryCount", saleData.DeliveryCount ?? 0);
            repParams.Add("DeliveryService", saleData.DeliveryService ?? 0);
            repParams.Add("DeliveryTotal", saleData.DeliveryTotal ?? 0);
            repParams.Add("SalaCount", saleData.SalaCount ?? 0);
            repParams.Add("SalaTotal", saleData.SalaTotal ?? 0);

            repParams.Add("SaleBillsNo", saleData.SalesCount ?? 0);
            repParams.Add("SaleBillsNoAgel", saleData.SalesAgelCount ?? 0);
            repParams.Add("SaleBillTotal", saleData.SaleFinalTotals ?? 0);
            repParams.Add("SaleTaxTotal", saleData.SaleTaxTotals ?? 0);
            repParams.Add("SaleBillPaid", saleData.SalePaidTotals ?? 0);
            repParams.Add("SaleBillPaidVisa", saleData.SalePaidVisaTotals ?? 0);
            repParams.Add("TotalService", saleData.SalesTotalService ?? 0);
            repParams.Add("SaleBillRest", saleData.SaleRestTotals ?? 0);
            repParams.Add("salesTotalDiscounts", saleData.SalesTotalDiscounts ?? 0);

            repParams.Add("RefundSaleBillsNo", saleData.SalesRefundCount ?? 0);
            repParams.Add("RefundSaleBillsTotal", saleData.SalesRefundFinalTotals ?? 0);
            repParams.Add("RefundSalesTaxTotal", saleData.SalesRefundTaxTotals ?? 0);
            repParams.Add("RefundSaleBillPaid", saleData.SalesRefundPaidTotals ?? 0);
            repParams.Add("RefundSaleBillReset", saleData.SalesRefundRestTotals ?? 0);

            repParams.Add("PurchaseBillsNo", purchaseData.PurchasesCount ?? 0);
            repParams.Add("PurchaseBillTotal", purchaseData.PurchasesFinalTotals ?? 0);
            repParams.Add("PurchaseTaxTotal", purchaseData.PurchasesTaxTotals ?? 0);
            repParams.Add("PurchaseBillPaid", purchaseData.PurchasesPaidTotals ?? 0);
            repParams.Add("PurchaseBillRest", purchaseData.PurchasesRestTotals ?? 0);

            repParams.Add("RefundPurchaseBillsNo", purchaseData.PurchasesRefundCount ?? 0);
            repParams.Add("RefundPurchaseBillsTotal", purchaseData.PurchasesRefundFinalTotals ?? 0);
            repParams.Add("RefundPurchaseTaxTotal", purchaseData.PurchasesRefundTaxTotals ?? 0);
            repParams.Add("RefundPurchaseBillPaid", purchaseData.PurchasesRefundPaidTotals ?? 0);
            repParams.Add("RefundPurchaseBillReset", purchaseData.PurchasesRefundRestTotals ?? 0);

            repParams.Add("ExpencesNo", expData.ExpencesCount ?? 0);
            repParams.Add("ExpencesTotal", expData.ExpencesTotal ?? 0);

            repParams.Add("ReciveCount", clientData.ReciveCount ?? 0);
            repParams.Add("TotalClientRecived", clientData.ClientRecieveTotal ?? 0);
            repParams.Add("PaidCount", clientData.PaidCount ?? 0);
            repParams.Add("TotalClientPaid", clientData.ClientpaidTotal ?? 0);

            repParams.Add("BoxOutNo", boxData.BoxOutCount ?? 0);
            repParams.Add("BoxOutTotal", boxData.BoxOutTotal ?? 0);
            repParams.Add("BoxInNo", boxData.BoxInCount ?? 0);
            repParams.Add("BoxInTotal", boxData.BoxInTotal ?? 0);

            repParams.Add("EmpSalaries", empData.EmpSalaries ?? 0);
            repParams.Add("EmpAdvances", empData.EmpAdvances ?? 0);
            repParams.Add("EmpPayments", empData.EmpPayments ?? 0);
            repParams.Add("EmpPrizes", empData.EmpPrizes ?? 0);

            repParams.Add("OpenBalance", sessionBalances.openBalance);
            repParams.Add("TotalIn", sessionBalances.InMoney);
            repParams.Add("TotalInVisa", sessionBalances.VisaInMoney);
            repParams.Add("TotalOut", sessionBalances.OutMoney);
            repParams.Add("Balance", sessionBalances.Balance);
            repParams.Add("Total", sessionBalances.Balance + sessionBalances.VisaInMoney);
            repParams.Add("CasherBoxValue", session.CasherFinalValue?.ToString() ?? "0");
            repParams.Add("Difference", (session.Difference ?? 0).ToString());
            repParams.Add("Title", reportTitle);

            return new ReportDTO
            {
                ReportName = reportName,
                ReportTitle = reportTitle,
                DataTable = dt,
                Pairs = repParams
            };
        }

        public ReportDTO GetMoneySafeSessionReport(string sessionId, int langIndex = 0)
        {
            var session = Db.tbl_casher_sessions
                .Include(x => x.tbl_users)
                .FirstOrDefault(x =>
                    x.Id == sessionId &&
                    x.SysK == SysK &&
                    x.IsDeleted != true);

            if (session == null)
                throw new NotFoundException(Messages.ItemNotFound);

            string query = @"
                            select
                                tbl_MoneySafes.Name as Name,
                                SUM(tbl_MoneySafeTrxs.MoneyIn) as MoneyIn,
                                SUM(tbl_MoneySafeTrxs.MoneyOut) as MoneyOut
                            from tbl_MoneySafeTrxs
                            left join tbl_MoneySafes
                                on tbl_MoneySafes.Id = tbl_MoneySafeTrxs.SafeId
                            where SessionId = @SessionId
                                and (tbl_MoneySafeTrxs.IsDeleted <> 1 or tbl_MoneySafeTrxs.IsDeleted is null)
                                and tbl_MoneySafeTrxs.SysK = @SysK
                            group by tbl_MoneySafes.Name";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@SessionId", sessionId),
                new SqlParameter("@SysK", SysK)
            };

            DataTable dt = f.GetDataTable(query, parameters);

            if (dt == null || dt.Rows.Count == 0)
                return null;

            Dictionary<string, object> pairs = new Dictionary<string, object>();

            pairs.Add("No", session.No);
            pairs.Add("Name", session.tbl_users?.user_name);
            pairs.Add("StartDate", session.DateFrom?.ToString("yyyy-MM-dd hh:mm tt"));
        
            var reportName = "MoneySafeSession.rpt";
            var reportTitle = "تقرير الخزائن للوردية";
          
            if (langIndex == 1)
            {
                reportName = "MoneySafeSession_EN.rpt";
                reportTitle = "Shift Safes Report";
            }

            return new ReportDTO
            {
                Query = null,
                SqlParameters = parameters,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = pairs,
                DataTable = dt
            };
        }
        public BalanceSafesInSessionModel Get_SasfeBalance(
    string moneySafeId,
    string sessionId)
        {
            var model = new BalanceSafesInSessionModel();

            var transactions = Uow.db.tbl_MoneySafeTrxs.Where(m =>
                    m.SafeId == moneySafeId &&
                    m.IsDeleted != true &&
                    m.SysK == SysK &&
                    m.SessionId == sessionId);

            #region OpenBalance
            model.OpenBalance = Uow.db.tbl_MoneySafes.Where(s => s.Id == moneySafeId &&
                                                                 s.SysK == SysK &&
                                                                 s.IsDeleted != true).Select(s => (decimal?)s.OpenBalance).FirstOrDefault() ?? 0;
            #endregion

            #region Sales / Purchase / Expenses / Salaries
            var summary = transactions
               .GroupBy(x => 1)
               .Select(g => new
               {
                   SaleBalance = g
                       .Where(x =>
                           x.tbl_SaleBills != null &&
                           x.tbl_SaleBills.IsDone == true &&
                           x.tbl_SaleBills.is_refund != true)
                       .Sum(x => (decimal?)x.MoneyIn) ?? 0,

                   SaleRefundBalance = g
                       .Where(x =>
                           x.tbl_SaleBills != null &&
                           x.tbl_SaleBills.IsDone == true &&
                           x.tbl_SaleBills.is_refund == true)
                       .Sum(x => (decimal?)x.MoneyOut) ?? 0,

                   ExpensesBalance = g
                       .Where(x => x.ExpencesId != null)
                       .Sum(x => (decimal?)x.MoneyOut) ?? 0,

                   SalariesBalance = g
                       .Where(x => x.SalariesId != null)
                       .Sum(x => (decimal?)x.MoneyOut) ?? 0,

                   AdvanceBalance = g
                       .Where(x => x.EmpAdvencesId != null)
                       .Sum(x => (decimal?)x.MoneyOut) ?? 0,

                   EmployeePaymentBalance = g
                       .Where(x => x.EmpPaymentsId != null)
                       .Sum(x => (decimal?)x.MoneyIn) ?? 0,

                   ClientPaymentIn = g
                       .Where(x => x.ClientPaymentId != null)
                       .Sum(x => (decimal?)x.MoneyIn) ?? 0,

                   ClientPaymentOut = g
                       .Where(x => x.ClientPaymentId != null)
                       .Sum(x => (decimal?)x.MoneyOut) ?? 0,

                   BoxIn = g
                       .Where(x => x.BoxInOutId != null)
                       .Sum(x => (decimal?)x.MoneyIn) ?? 0,

                   BoxOut = g
                       .Where(x => x.BoxInOutId != null)
                       .Sum(x => (decimal?)x.MoneyOut) ?? 0
               }).FirstOrDefault();
            #endregion

            #region Purchase
            model.Purchase_Balence =
               transactions
                   .Where(m =>
                       m.PurchaseBillId != null &&
                       Uow.db.tbl_purchase_bills.Any(p =>
                           p.Id == m.PurchaseBillId &&
                           p.Is_Refund != true))
                   .Sum(m => (decimal?)m.MoneyOut) ?? 0;

            model.PurchaseRefund_Balence =
                transactions
                    .Where(m =>
                        m.PurchaseBillId != null &&
                        Uow.db.tbl_purchase_bills.Any(p =>
                            p.Id == m.PurchaseBillId &&
                            p.Is_Refund == true))
                    .Sum(m => (decimal?)m.MoneyIn) ?? 0;
            #endregion

            #region FinalTotals
            var finalTotals = transactions
               .Where(m =>
                   !Uow.db.tbl_SaleBills.Any(b =>
                       b.Id == m.BillId &&
                       b.IsDone == false &&
                       b.IsDeleted != true))
               .GroupBy(x => 1)
               .Select(g => new
               {
                   TotalIn = g.Sum(x => (decimal?)x.MoneyIn) ?? 0,
                   TotalOut = g.Sum(x => (decimal?)x.MoneyOut) ?? 0
               })
               .FirstOrDefault();

            model.TotalBalance =
                model.OpenBalance +
                (finalTotals?.TotalIn ?? 0) -
                (finalTotals?.TotalOut ?? 0);
            #endregion

            if (summary != null)
            {
                model.Sale_Balence = summary.SaleBalance;
                model.SaleRefund_Balence = summary.SaleRefundBalance;
                model.Expenses_Balence = summary.ExpensesBalance;
                model.SalariesAndAdvance_Balence = summary.SalariesBalance + summary.AdvanceBalance - summary.EmployeePaymentBalance;
                model.PaymentClientsAndVendors_Balence = summary.ClientPaymentIn - summary.ClientPaymentOut;
                model.BoxInAndOut_Balence = summary.BoxIn - summary.BoxOut;
            }

            return model;
        }
    }

    public class SessionDetails
    {
        public decimal openBalance { get; set; }
        public decimal InMoney { get; set; }
        public decimal VisaInMoney { get; set; }
        public decimal OutMoney { get; set; }
        public decimal Balance { get; set; }

    }
    public class BalanceSafesInSessionModel
    {
        public decimal? Purchase_Balence { get; set; }
        public decimal? PurchaseRefund_Balence { get; set; }
        public decimal? Sale_Balence { get; set; }
        public decimal? SaleRefund_Balence { get; set; }
        public decimal? Expenses_Balence { get; set; }
        public decimal? SalariesAndAdvance_Balence { get; set; }
        public decimal? PaymentClientsAndVendors_Balence { get; set; }
        public decimal? BoxInAndOut_Balence { get; set; }

        public decimal? TotalBalance { get; set; }
        public decimal? OpenBalance { get; set; }
    }
}