using OneClickBusiness.Base;
using OneClickBusiness.VM;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Business
{
    public class ProfitBusiness : BaseService
    {
        public ProfitBusiness(UnitOfWork uow) : base(uow) { }


        public async Task<ReportData> GetDailyProfitAsync(DateTime startDate, DateTime endDate, int? branchId)
        {
            var dailyTotals = await GetDailyTotalsAsync(
                startDate,
                endDate,
                BranchId: branchId
            );

            var totalsLookup = dailyTotals.ToDictionary(x => x.BillDate.Date);

            var dailyExpenses = await GetDailyExpensesAsync(startDate, endDate, branchId);
            var expensesLookup = dailyExpenses.ToDictionary(
                x => x.ExpenseDate.Date,
                x => x.TotalExpense ?? 0m);
            var finalResult = new List<object>();

            decimal totalSales = 0,
                    totalCost = 0,
                    totalExpences = 0,
                    totalProfit = 0,
                    totalNetProfit = 0;

            for (DateTime currentDay = startDate.Date;
                 currentDay <= endDate.Date;
                 currentDay = currentDay.AddDays(1))
            {
                ItemProfitVM dayTotal;
                totalsLookup.TryGetValue(currentDay.Date, out dayTotal);

                decimal expences;

                if (!expensesLookup.TryGetValue(currentDay.Date, out expences))
                    expences = 0m;

                decimal sales = dayTotal?.TotalPrice ?? 0m;
                decimal costs = dayTotal?.TotalPurchasePrice ?? 0m;
                decimal profit = sales - costs;
                decimal netProfit = profit - expences;

                finalResult.Add(new
                {
                    DayDate = currentDay.ToString("yyyy/MM/dd"),
                    Total = Math.Round(sales, 3),
                    TotalPurchases = Math.Round(costs, 3),
                    Profit = Math.Round(profit, 3),
                    TotalExpences = Math.Round(expences, 3),
                    ProfitAfterExpances = Math.Round(netProfit, 3)
                });

                totalSales += sales;
                totalCost += costs;
                totalExpences += expences;
                totalProfit += profit;
                totalNetProfit += netProfit;
            }

            return new ReportData
            {
                data = finalResult,
                pairs = new Dictionary<string, object>
                {
                    { "Sales", totalSales },
                    { "Cost", totalCost },
                    { "Profit", totalProfit },
                    { "Expences", totalExpences },
                    { "NetProfit", totalNetProfit }
                }
            };
        }
        private async Task<List<DailyExpenseVM>> GetDailyExpensesAsync(
            DateTime startDate,
            DateTime endDate,
            int? branchId)
        {
            var sql = @"
                        SELECT
                            CAST(Date_Time AS DATE) AS ExpenseDate,
                            SUM(Value) AS TotalExpense
                        FROM tbl_expences
                        WHERE
                            (IsDeleted <> 1 OR IsDeleted IS NULL)
                            AND Date_Time >= @p0
                            AND Date_Time < @p1
                            AND (@p2 IS NULL OR branchId = @p2)
                            AND SysK = @p3
                        GROUP BY CAST(Date_Time AS DATE)";

            return await Db.Database.SqlQuery<DailyExpenseVM>(
                sql,
                startDate.Date,
                endDate.Date.AddDays(1),
                (object)branchId ?? DBNull.Value,
                SysK)
                .ToListAsync();
        }

        public async Task<List<ItemProfitVM>> GetDailyTotalsAsync(DateTime startDate, DateTime endDate, string SessionId = null, string UserId = null, int? BranchId = null, string ClientId = null)
        {
            // جلب البيانات الأساسية مباشرة كـ List
            var data = await GetTrxsProfitsAsync(SessionId: null,
                                      UserId: UserId,
                                      BranchId: BranchId,
                                      ClientId: ClientId); // already a List

            // الطريقة الافتراضية
            foreach (var row in data.Where(x => x.BillType == "2" || x.BillType == "4"))
            {
                row.TotalPurchasePrice = row.TotalCost ?? 0m;

                row.Profit = (row.TotalPrice ?? 0m) - row.TotalPurchasePrice.Value;

                if (row.BillType == "4")
                    row.Profit = -row.Profit;
            }

            // 🔹 تجميع الإجماليات يومياً
            var dailyTotals = data
                                 .Where(x => x.BillType == "2" || x.BillType == "4")
                                 .GroupBy(x => (x.BillDate).Date)
                                 .Select(g => new ItemProfitVM
                                 {
                                     BillDate = g.Key,
                                     TotalPrice = g.Sum(x => Convert.ToDecimal(x.TotalPrice ?? 0)),
                                     TotalPurchasePrice = g.Sum(x => Convert.ToDecimal(x.TotalPurchasePrice ?? 0)),
                                     Profit = g.Sum(x => Convert.ToDecimal(x.Profit ?? 0))
                                 })
                                 .OrderBy(d => d.BillDate)
                                 .ToList();

            return dailyTotals;
        }

        private async Task<List<ViewSalesTransactionsProfit>> GetTrxsProfitsAsync(
            string SessionId = null, string UserId = null, int? BranchId = null,
            int? MainCategoryId = null, string CategoryId = null, DateTime? DateFrom = null,
            DateTime? DateTo = null, string ClientId = null, string ClientBranchId = null,
            string ItemBarcode = null,
            string ItemName = null, string ItemId = null,
            string billId = null, string vendorId = null, string storeId = null)
        {

            //var purchaseTrxs = Db.tbl_Purchase_Bill_Transactions
            //    .AsNoTracking()
            //    .Where(p => p.IsDeleted != true && p.tbl_purchase_bills.IsDeleted != true)
            //    .Select(x => new PurchaseTrx
            //    {
            //        Id = x.Id,
            //        BillTypeId = x.tbl_purchase_bills.Is_Refund == true ? "3" : "1",
            //        BillDate = x.tbl_purchase_bills.Date,
            //        StockIn = x.tbl_purchase_bills.Is_Refund == true ? x.Quantity : 0,
            //        TotalPrice = x.TotalPrice,
            //        QuantityFromParent = x.tbl_units.QuantityFromParent,
            //        ItemId = x.ItemId == null ? x.Component_Id : x.ItemId,
            //        UnitPrice = x.UnitPrice,
            //        StockOut = x.tbl_purchase_bills.Is_Refund == true ? 0 : x.Quantity
            //    })
            //    .ToList();


            var query = Db.ViewSalesTransactionsProfits.AsNoTracking().AsQueryable();
            query = query.Where(p => p.SysK == SysK);

            if (BranchId != null) query = query.Where(p => p.BranchId == BranchId);

            var data = await query.ToListAsync();
            var rows = data.ToArray(); // أسرع للوصول


            foreach (var row in rows)
            {
                if (row.BillType == "2" || row.BillType == "4")
                {
                    row.TotalPurchasePrice = row.TotalCost ?? 0m;

                    row.Profit =
                        (row.TotalPrice ?? 0m)
                        - row.TotalPurchasePrice.Value;
                }
            }

            return data;

        }

    }

}
