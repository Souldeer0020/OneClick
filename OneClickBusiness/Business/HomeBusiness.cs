using System.Collections.Generic;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.VM;
using OneClickData.Models;
using System.Data.Entity;
using System.Linq;
using System;

namespace OneClickBusiness.Business
{
    public class HomeBusiness : BaseService
    {
        private readonly SessionBusiness _sessionBusiness;

        public HomeBusiness(UnitOfWork uow, SessionBusiness sessionBusiness)
            : base(uow)
        {
            _sessionBusiness = sessionBusiness;
        }
        
        public async Task<HomeDashboardResponse> GetDashboardAsync(bool isAdmin)
        {
            var session = await GetCurrentSessionAsync();

            var sessionId = session?.Id;

            var canLoadDashboard = isAdmin || session != null;

            var saleQuery = GetSaleBillsQuery(sessionId);

            var tablesCount = await GetTablesCountAsync();

            var saleBills = canLoadDashboard
                ? await GetSaleBillsAsync(saleQuery)
                : new List<SaleBillDashboardDto>();
            
            var sessionReport = canLoadDashboard
                ? await GetSessionReportAsync(session, sessionId)
                : new SessionReportDto();
            
            var currentOrders = canLoadDashboard
                ? await GetCurrentOrdersAsync(saleQuery)
                : new List<CurrentOrderDto>();
            
            var deletedOrdersCount = canLoadDashboard
                ? await GetDeletedOrdersCountAsync()
                : 0;
            
            var now = DateTime.Now;
            
            var response = new HomeDashboardResponse
            {
                CurrentOrdersCount = saleBills.Count(x =>
                    x.IsDone != true &&
                    x.IsDeleted != true),

                DeletedOrdersCount = deletedOrdersCount,

                DailyOrdersCount = saleBills.Count(x =>
                    x.IsDeleted != true),

                MonthlyOrdersCount = saleBills.Count(x =>
                    x.IsDeleted != true &&
                    x.Date.Month == now.Month &&
                    x.Date.Year == now.Year),
                
                BusyTablesCount = saleBills.Count(x =>
                    x.TableId != null &&
                    x.IsDone != true &&
                    x.IsDeleted != true),
                
                CurrentTakeawayCount = saleBills.Count(x =>
                    x.IsDone != true &&
                    x.type == "تيك اواي" &&
                    x.IsDeleted != true),
                
                CurrentDeliveryCount = saleBills.Count(x =>
                    x.IsDone != true &&
                    x.type == "دليفري" &&
                    x.IsDeleted != true),
                
                AllTablesCount = tablesCount,

                CurrentOrder = currentOrders,

                SessionReport = sessionReport
            };
            
            response.EmptyTablesCount = response.AllTablesCount - response.BusyTablesCount;
            
            return response;
        }

        private async Task<CurrentSessionDto> GetCurrentSessionAsync()
        {
            return await Db.tbl_casher_sessions
                .Where(p =>
                    p.Branch_Id == BranchId &&
                    p.Casher_Id == UserId &&
                    p.Status == true &&
                    p.SysK == SysK &&
                    p.CacherMachineId == MachineId)
                .Select(p => new CurrentSessionDto
                {
                    Id = p.Id,
                    PreBalance = p.PreBalance
                })
                .FirstOrDefaultAsync();
        }

        private IQueryable<tbl_SaleBills> GetSaleBillsQuery(string sessionId)
        {
            var query = Db.tbl_SaleBills
                .Where(b =>
                    b.BranchId == BranchId &&
                    b.SysK == SysK);
            
            if (sessionId != null)
                query = query.Where(x => x.Session_Id == sessionId);
            
            return query;
        }

        private async Task<List<SaleBillDashboardDto>> GetSaleBillsAsync(IQueryable<tbl_SaleBills> query)
        {
            return await query
                .Select(b => new SaleBillDashboardDto
                {
                    IsDone = b.IsDone,
                    IsDeleted = b.IsDeleted,
                    is_refund = b.is_refund,
                    TableId = b.TableId,
                    type = b.type,
                    Date = b.Date
                })
                .ToListAsync();
        }

        private async Task<int> GetTablesCountAsync()
        {
            return await Db.tbl_Tables
                .CountAsync(x =>
                    x.BranchId == BranchId &&
                    x.IsDeleted != true);
        }

        private async Task<List<CurrentOrderDto>> GetCurrentOrdersAsync(IQueryable<tbl_SaleBills> query)
        {
            return await query
                .Where(x =>
                    x.IsDone == false &&
                    x.IsDeleted != true)
                .OrderBy(x => x.Count)
                .Take(10)
                .Select(x => new CurrentOrderDto
                {
                    Count = x.Count,
                    Date = x.Date,
                    Type = x.type,
                    FinalValue = x.FinalValue
                })
                .ToListAsync();
        }

        private async Task<int> GetDeletedOrdersCountAsync()
        {
            return await Db.tbl_SaleBills.CountAsync(x =>
                x.BranchId == BranchId &&
                x.SysK == SysK &&
                x.IsDeleted == true);
        }

        private async Task<SessionReportDto> GetSessionReportAsync(CurrentSessionDto session, string sessionId)
        {
            var sales = await GetSalesDashboardAsync(sessionId);

            var purchases = await GetPurchaseDashboardAsync(sessionId);

            var expenses = await GetExpensesAsync(sessionId);

            var boxIn = await GetBoxInAsync(sessionId);

            var boxOut = await GetBoxOutAsync(sessionId);

            var receivedClients = await GetClientPaymentsAsync(sessionId);

            var paidVendors = await GetPaidToVendorsAsync(sessionId);

            var employeeAdvances = await GetEmployeeAdvancesAsync(sessionId);

            var salaries = await GetEmployeeSalariesAsync(sessionId);
            
            var report = new SessionReportDto
            {
                PreBalance = session?.PreBalance ?? 0,
                TotalSales = sales.TotalSales,
                TotalCashSales = sales.Cash,
                TotalVisaSales = sales.Visa,
                TotalAgelSales = sales.Agel,
                TotalRefundSales = sales.Refunds,
                TotalPurchases = purchases.Purchases,
                TotalAgelPurchases = purchases.Agel,
                TotalRefundPurchases = purchases.Refunds,
                TotalExpenses = expenses,
                TotalBoxIn = boxIn,
                TotalBoxOut = boxOut,
                ReceivedFromClients = receivedClients,
                PaidToVendors = paidVendors,
                EmployeeAdvances = employeeAdvances,
                EmployeeSalaries = salaries
            };
            
            report.FinalTotal =
                (session?.PreBalance ?? 0)
                + report.NetCashSales
                - report.NetPurchases
                - report.TotalExpenses
                + report.TotalBoxIn
                + report.ReceivedFromClients
                - report.TotalBoxOut
                - report.PaidToVendors
                - report.EmployeeAdvances
                - report.EmployeeSalaries
                + report.TotalVisaSales;
            
            if (session != null)
            {
                report.Balance = (await _sessionBusiness.GetSessionTotalAsync(sessionId, SysK)).Balance;
            }
            
            return report;
        }

        private async Task<SalesDashboardDto> GetSalesDashboardAsync(string sessionId)
        {
            var query = GetSaleBillsQuery(sessionId);
            
            return await query.Where(x => x.IsDeleted != true).GroupBy(x => 1)
                .Select(g => new SalesDashboardDto
                {
                    TotalSales =
                        g.Where(x =>
                            x.IsDone == true &&
                            x.is_refund != true)
                        .Sum(x => (decimal?)x.FinalValue) ?? 0,

                    Cash =
                        g.Where(x =>
                            x.IsDone == true &&
                            x.is_refund != true)
                        .Sum(x => (decimal?)x.CashPaid) ?? 0,
                    
                    Visa =
                        g.Where(x =>
                            x.IsDone == true &&
                            x.is_refund != true)
                        .Sum(x => (decimal?)x.VisaPaid) ?? 0,
                    
                    Agel =
                        g.Where(x =>
                            x.IsDone == true &&
                            x.paymentTypeId == 2 &&
                            x.is_refund != true)
                        .Sum(x => (decimal?)x.Bill_Rest) ?? 0,
                    
                    Refunds =
                        g.Where(x =>
                            x.IsDone == true &&
                            x.is_refund == true)
                        .Sum(x => (decimal?)x.CashPaid) ?? 0
                })
                .FirstOrDefaultAsync() 
                ??
                new SalesDashboardDto();
        }

        private async Task<PurchaseDashboardDto> GetPurchaseDashboardAsync(string sessionId)
        {
            var query = Db.tbl_purchase_bills
                .Where(x => x.Branch_Id == BranchId
                         && x.SysK == SysK
                         && (x.IsDeleted != true || x.IsDeleted == null));

            if (!string.IsNullOrEmpty(sessionId))
            {
                query = query.Where(x => x.Session_Id == sessionId
                                      && !Db.tbl_MoneySafeTrxs.Any(t => t.PurchaseBillId == x.Id
                                                                     && t.SafeId != null
                                                                     && t.IsDeleted != true));
            }

            return await query
                .GroupBy(x => 1)
                .Select(g => new PurchaseDashboardDto
                {
                    // إجمالي المدفوع للمشتريات الكاش
                    Purchases = g.Where(x => x.Is_Refund != true)
                                 .Sum(x => (decimal?)x.Paid) ?? 0,

                    Agel = g.Where(x => x.paymentTypeId == "2" && x.Is_Refund != true)
                        .Sum(x => (decimal?)x.Rest) ?? 0,

                    // إجمالي المسترد النقدي لمرتجعات المشتريات
                    Refunds = g.Where(x => x.Is_Refund == true)
                               .Sum(x => (decimal?)x.Paid) ?? 0
                })
                .FirstOrDefaultAsync() ?? new PurchaseDashboardDto();
        }

        private async Task<decimal> GetExpensesAsync(string sessionId)
        {
            var query = Db.tbl_expences
                .Where(x => x.SysK == SysK && x.IsDeleted != true);

            if (sessionId != null)
            {
                query = query.Where(x => x.Session_Id == sessionId);
            }

            // 🔹 استبعاد أي مصروف له سجل في جدول حركات الخزينة
            query = query.Where(exp => !Db.tbl_MoneySafeTrxs
                .Any(trx => trx.ExpencesId == exp.Id && trx.IsDeleted != true));

            return await query
                .SumAsync(x => (decimal?)x.Value)
                ?? 0;
        }

        private async Task<decimal> GetBoxInAsync(string sessionId)
        {
            var query = Db.tbl_box_inout
                .Where(x => x.SysK == SysK);

            if (sessionId != null)
                query = query.Where(x => x.Session_Id == sessionId);

            return await query
                .Where(x =>
                    x.Is_In == true &&
                    x.IsDeleted != true &&
                    x.SafeTrxID == null) // 🔹 استبعاد المقبوضات المرتبطة بمعاملات الخزينة
                .SumAsync(x => (decimal?)x.Value)
                ?? 0;
        }

        private async Task<decimal> GetBoxOutAsync(string sessionId)
        {
            var query = Db.tbl_box_inout
                .Where(x => x.SysK == SysK);

            if (sessionId != null)
                query = query.Where(x => x.Session_Id == sessionId);

            return await query
                .Where(x =>
                    x.Is_In == false &&
                    x.IsDeleted != true &&
                    x.SafeTrxID == null) // 🔹 استبعاد المدفوعات المرتبطة بمعاملات الخزينة
                .SumAsync(x => (decimal?)x.Value)
                ?? 0;
        }

        private async Task<decimal> GetClientPaymentsAsync(string sessionId)
        {
            var query = Db.tbl_client_payments
                .AsNoTracking()
                .Where(x => x.SysK == SysK && x.IsDeleted != true);

            if (sessionId != null)
            {
                query = query.Where(x => x.Session_Id == sessionId);
            }

            // استبعاد السندات التي تم ربطها بحركات الخزينة
            query = query.Where(cp => !Db.tbl_MoneySafeTrxs.Any(safe => safe.ClientPaymentId == cp.Id && safe.IsDeleted != true && safe.SysK == SysK));

            return await query
                .SumAsync(x => (decimal?)x.RecievedFrom) ?? 0m;
        }

        private async Task<decimal> GetPaidToVendorsAsync(string sessionId)
        {
            var query = Db.tbl_client_payments
                .AsNoTracking()
                .Where(x => x.SysK == SysK && x.IsDeleted != true);

            if (sessionId != null)
            {
                query = query.Where(x => x.Session_Id == sessionId);
            }

            // استبعاد السندات التي تم ربطها بحركات الخزينة
            query = query.Where(cp => !Db.tbl_MoneySafeTrxs.Any(safe => safe.ClientPaymentId == cp.Id && safe.IsDeleted != true && safe.SysK == SysK));

            return await query
                .SumAsync(x => (decimal?)x.Paidto) ?? 0m;
        }

        private async Task<decimal> GetEmployeeAdvancesAsync(string sessionId)
        {
            var query = Db.tbl_employee_advences
                .AsNoTracking()
                .Where(x => x.BranchId == BranchId && x.SysK == SysK && x.IsDeleted != true);

            if (sessionId != null)
            {
                query = query.Where(x => x.SessionId == sessionId);
            }

            // استبعاد السلف التي تم ربطها بحركات الخزينة
            query = query.Where(ea => !Db.tbl_MoneySafeTrxs.Any(safe => safe.EmpAdvencesId == ea.Id && safe.IsDeleted != true && safe.SysK == SysK));

            return await query
                .SumAsync(x => (decimal?)x.Value) ?? 0m;
        }

        private async Task<decimal> GetEmployeeSalariesAsync(string sessionId)
        {
            var query = Db.tbl_salary
                .AsNoTracking()
                .Where(x => x.BranchId == BranchId && x.SysK == SysK && x.IsDeleted != true);

            if (sessionId != null)
            {
                query = query.Where(x => x.SessionId == sessionId);
            }

            // استبعاد المرتبات التي تم صرفها أو ربطها بحركات الخزينة
            query = query.Where(s => !Db.tbl_MoneySafeTrxs.Any(safe => safe.SalariesId == s.Id && safe.IsDeleted != true && safe.SysK == SysK));

            return await query
                .SumAsync(x => (decimal?)x.ReceveValue) ?? 0m;
        }
    }
}