using OneClickBusiness.Base;
using OneClickBusiness.VM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Business
{
    public class MonthlyReportBusiness : BaseService
    {
        public MonthlyReportBusiness(UnitOfWork uow) : base(uow) { }

        public async Task<ReportData> GetMonthlyReportAsync(
        DateTime startDate,
        DateTime endDate,
        int? branchId)
        {
            var result = await GetMonthlyData(startDate, endDate, branchId);

            await CalculateProfitColumnsAsync(result, startDate, endDate, branchId);

            var totalSales = result.Sum(x => x.Sales);
            var totalCosts = result.Sum(x => x.Costs);
            var totalExpenses = result.Sum(x => x.TotalExpenses);
            var totalProfit = result.Sum(x => x.Profit);
            var profitPercentage = totalCosts == 0 ? 0 : Math.Round((totalProfit / totalCosts) * 100, 2);
            return new ReportData
            {
                data = result,
                pairs = new Dictionary<string, object>
                {
                    { "Sales", totalSales },
                    { "Cost", totalCosts },
                    { "Expenses", totalExpenses },
                    { "Profit", totalProfit },
                    { "ProfitPercentage",profitPercentage  }
                }
            };
        }

        private async Task<List<MonthlyReportVM>> GetMonthlyData(
            DateTime startDate,
            DateTime endDate,
            int? branchId)
        {
            string query = BuildMonthlyReportQuery(startDate, endDate, branchId);

            return await Db.Database
                .SqlQuery<MonthlyReportVM>(query)
                .ToListAsync();
        }

        private string BuildMonthlyReportQuery(
        DateTime startDate,
        DateTime endDate,
        int? branchId)
        {
            return $@"
                DECLARE @StartDate DATE = '{startDate:yyyy-MM-dd}';
                DECLARE @EndDate DATE = '{endDate:yyyy-MM-dd}';
                DECLARE @BranchID INT = {(branchId.HasValue ? branchId.Value.ToString() : "NULL")};
                DECLARE @SysK NVARCHAR(50) = '{SysK}';
                     -- Generate list of months between StartDate and EndDate
                WITH Months AS (
                    SELECT FORMAT(DATEADD(MONTH, n, @StartDate), 'yyyy-MM') AS [Month]
                    FROM (SELECT TOP (DATEDIFF(MONTH, @StartDate, @EndDate) + 1)
                                 ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1 AS n
                          FROM master..spt_values) AS x
                ), 
		          -- CTEs for various financial categories
		        Bills AS
		        (
			        -- Sales Bills
			        SELECT
				        FORMAT([date],'yyyy-MM') AS [Month],
				        CASE
					        WHEN Is_Refund = 1 THEN 4   -- مرتجع بيع
					        ELSE 2                      -- بيع
				        END AS bill_type_Id,
				        paymentTypeId,
				        FinalValue,
				        bill_paid
			        FROM tbl_SaleBills
			        WHERE
				        (IsDeleted <> 1 OR IsDeleted IS NULL)
				        AND SysK = @SysK
				        AND Date >= @StartDate
				        AND Date < DATEADD(DAY,1,@EndDate)
				        AND (BranchId = @BranchID OR @BranchID IS NULL)

			        UNION ALL

			        -- Purchase Bills
			        SELECT
				        FORMAT([date],'yyyy-MM') AS [Month],
				        CASE
					        WHEN Is_Refund = 1 THEN 3   -- مرتجع شراء
					        ELSE 1                      -- شراء
				        END AS bill_type_Id,
				        paymentTypeId,
				        FinalValue,
				        Paid AS bill_paid
			        FROM tbl_purchase_bills
			        WHERE
				        (IsDeleted <> 1 OR IsDeleted IS NULL)
				        AND SysK = @SysK
				        AND [Date] >= @StartDate
				        AND [Date] < DATEADD(DAY,1,@EndDate)
				        AND (branch_id = @BranchID OR @BranchID IS NULL)
		        ),	
		        Sales AS
		        (
			        SELECT
				        Month,
				        SUM(CASE WHEN bill_type_Id='2' THEN FinalValue ELSE 0 END) AS TotalSales,
				        SUM(CASE WHEN bill_type_Id='2' AND paymentTypeId=0 THEN FinalValue ELSE 0 END) AS TotalSalesCash,
				        SUM(CASE WHEN bill_type_Id='2' AND paymentTypeId=1 THEN FinalValue ELSE 0 END) AS TotalSalesAgel,
				        SUM(CASE WHEN bill_type_Id='2' AND paymentTypeId=1 THEN bill_paid ELSE 0 END) AS TotalPaidFromSalesAgel,

				        SUM(CASE WHEN bill_type_Id='4' THEN FinalValue ELSE 0 END) AS TotalRefundSales,
				        SUM(CASE WHEN bill_type_Id='4' THEN bill_paid ELSE 0 END) AS TotalPaidFromRefundSales,

				        SUM(CASE WHEN bill_type_Id='1' THEN FinalValue ELSE 0 END) AS TotalPurchaseBills,
				        SUM(CASE WHEN bill_type_Id='1' THEN bill_paid ELSE 0 END) AS TotalPaidForPurchaseBills,

				        SUM(CASE WHEN bill_type_Id='3' THEN FinalValue ELSE 0 END) AS TotalRefundPurchaseBills,
				        SUM(CASE WHEN bill_type_Id='3' THEN bill_paid ELSE 0 END) AS TotalPaidForRefundPurchaseBills
			        FROM Bills
			        GROUP BY Month
		        ),

		        ClientPayments AS
		        (
			        SELECT
				        CONVERT(char(7), cp.Date_Time, 120) AS Month,


				        SUM(cp.RecievedFrom) AS TotalPaidFromClients,

				        SUM(cp.PaidTo) AS TotalPaidToVendors

			        FROM tbl_client_payments cp
			        INNER JOIN tbl_casher_sessions cs
				        ON cs.Id = cp.Session_Id AND cs.SysK = cp.SysK

			        WHERE
				        (cp.IsDeleted <> 1 OR cp.IsDeleted IS NULL)
				        AND cp.SysK = @SysK
				        AND cp.Date_Time >= @StartDate
				        AND cp.Date_Time < DATEADD(DAY,1,@EndDate)
				        AND (@BranchID IS NULL OR cs.branch_id=@BranchID)

			        GROUP BY CONVERT(char(7), cp.Date_Time, 120)
		        ),
                Expenses AS (
                    SELECT FORMAT(Date_Time, 'yyyy-MM') AS [Month], SUM(Value) AS TotalExpenses
                    FROM tbl_expences
                    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL) -- AND ISNULL(IsExpenses, 1) = 1
			          AND SysK = @SysK
                      AND Date_Time >= @StartDate AND Date_Time < DATEADD(DAY, 1, @EndDate) 
                      AND (tbl_expences.BranchId = @BranchID OR @BranchID IS NULL)
                    GROUP BY FORMAT(Date_Time, 'yyyy-MM')
                ),
		        Box AS
		        (
			        SELECT

				        CONVERT(char(7),Date,120) AS Month,

				        SUM(CASE
						        WHEN Is_In=1
							         AND SafeTrxID IS NULL
						        THEN Value
						        ELSE 0
					        END) AS TotalBOXIN,

				        SUM(CASE
						        WHEN Is_In<>1
							         AND SafeTrxID IS NULL
						        THEN Value
						        ELSE 0
					        END) AS TotalBOXOUT

			        FROM tbl_box_inout

			        WHERE
				        (IsDeleted<>1 OR IsDeleted IS NULL)
				        AND SysK = @SysK
				        AND Date>=@StartDate
				        AND Date<DATEADD(DAY,1,@EndDate)
			        --	AND (@BranchID IS NULL OR BranchId=@BranchID)

			        GROUP BY CONVERT(char(7),Date,120)
		        ),
		        SafeBox AS
		        (
			        SELECT

				        CONVERT(char(7),mst.Date,120) AS Month,

				        SUM(CASE
						        WHEN ConstraintId=6
						        THEN MoneyIn
						        ELSE 0
					        END) AS TotalSAFEBOXIN,

				        SUM(CASE
						        WHEN ConstraintId=5
						        THEN MoneyOut
						        ELSE 0
					        END) AS TotalSAFEBOXOUT

			        FROM tbl_MoneySafeTrxs mst

			        INNER JOIN tbl_casher_sessions cs
				        ON cs.Id=mst.SessionId AND cs.SysK = mst.SysK

			        WHERE
				        (mst.IsDeleted<>1 OR mst.IsDeleted IS NULL)
				        AND mst.SysK = @SysK
				        AND mst.Date>=@StartDate
				        AND mst.Date<DATEADD(DAY,1,@EndDate)
				        AND (@BranchID IS NULL OR cs.Branch_Id=@BranchID)

			        GROUP BY CONVERT(char(7),mst.Date,120)
		        ),
                EmpAdvences AS (
                    SELECT FORMAT(Date, 'yyyy-MM') AS [Month], SUM(Value) AS TotalEmpAdvences
                    FROM tbl_employee_advences
                    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL)
                      AND SysK = @SysK
			          AND Date >= @StartDate AND Date < DATEADD(DAY, 1, @EndDate)
                      AND (tbl_employee_advences.BranchId = @BranchID OR @BranchID IS NULL)
                    GROUP BY FORMAT(Date, 'yyyy-MM')
                ),
                EmpPayments AS (
                    SELECT FORMAT(Date, 'yyyy-MM') AS [Month], SUM(Value) AS TotalEmpPayments
                    FROM tbl_employees_payments
                    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL)
                      AND SysK = @SysK
                      AND Date >= @StartDate AND Date < DATEADD(DAY, 1, @EndDate)
                      AND (tbl_employees_payments.BranchId = @BranchID OR @BranchID IS NULL)
                    GROUP BY FORMAT(Date, 'yyyy-MM')
                ),
                GivenSalaris AS (
                    SELECT FORMAT(Date, 'yyyy-MM') AS [Month], SUM(Value) AS TotalSalaries
                    FROM tbl_given_salaries
                    WHERE (tbl_given_salaries.IsDeleted <> 1 OR tbl_given_salaries.IsDeleted IS NULL)
                      AND SysK = @SysK
                      AND Date >= @StartDate AND Date < DATEADD(DAY, 1, @EndDate)
                      AND (tbl_given_salaries.BranchId = @BranchID OR @BranchID IS NULL)
                    GROUP BY FORMAT(Date, 'yyyy-MM')
                )

                -- Final SELECT with all monthly metrics including Net Profit calculation
                SELECT
                    m.Month,
                    CONVERT(decimal(18,2), ISNULL(S.TotalSales, 0)) AS TotalSales,
                   CONVERT(decimal(18,2), ISNULL(s.TotalSalesCash, 0)) AS TotalSalesCash,
                    CONVERT(decimal(18,2), ISNULL(s.TotalSalesAgel, 0)) AS TotalSalesAgel,
                    CONVERT(decimal(18,2), ISNULL(s.TotalPaidFromSalesAgel, 0)) AS TotalPaidFromSalesAgel,
                    CONVERT(decimal(18,2), ISNULL(CP.TotalPaidFromClients, 0)) AS TotalPaidFromClients,
                    CONVERT(decimal(18,2), ISNULL(s.TotalRefundSales, 0)) AS TotalRefundSales,
                    CONVERT(decimal(18,2), ISNULL(s.TotalPaidFromRefundSales, 0)) AS TotalPaidFromRefundSales,
                    CONVERT(decimal(18,2), ISNULL(s.TotalPurchaseBills, 0)) AS TotalPurchaseBills,
                    CONVERT(decimal(18,2), ISNULL(s.TotalPaidForPurchaseBills, 0)) AS TotalPaidForPurchaseBills,
                    CONVERT(decimal(18,2), ISNULL(CP.TotalPaidToVendors, 0)) AS TotalPaidToVendors,
                    CONVERT(decimal(18,2), ISNULL(s.TotalRefundPurchaseBills, 0)) AS TotalRefundPurchaseBills,
                    CONVERT(decimal(18,2), ISNULL(s.TotalPaidForRefundPurchaseBills, 0)) AS TotalPaidForRefundPurchaseBills,
                    CONVERT(decimal(18,2), ISNULL(E.TotalExpenses, 0)) AS Expenses,
                    (CONVERT(decimal(18,2), ISNULL(TotalSAFEBOXIN, 0)) + CONVERT(decimal(18,2), ISNULL(TotalBOXIN, 0))) AS TotalBoxIn,
                    (CONVERT(decimal(18,2), ISNULL(TotalSAFEBOXOUT, 0)) + CONVERT(decimal(18,2), ISNULL(TotalBOXOUT, 0))) AS TotalBoxOut,
                    CONVERT(decimal(18,2), ISNULL(EA.TotalEmpAdvences, 0)) AS TotalEmpAdvences,
                    CONVERT(decimal(18,2), ISNULL(EP.TotalEmpPayments, 0)) AS TotalEmpPayments,
                    CONVERT(decimal(18,2), ISNULL(GS.TotalSalaries, 0)) AS TotalSalaries,

                    -- Total Income
                    ROUND(
                        ISNULL(s.TotalSalesCash, 0) + ISNULL(s.TotalPaidFromSalesAgel, 0) + ISNULL(CP.TotalPaidFromClients, 0)
                        + ISNULL(TotalBOXIN, 0) + ISNULL(TotalSAFEBOXIN, 0)
                        + ISNULL(s.TotalPaidForRefundPurchaseBills, 0) + ISNULL(EP.TotalEmpPayments, 0)
                    ,2) AS TotalIncome,

                    -- Total Expenses
                    ROUND(
                        ISNULL(s.TotalPaidFromRefundSales, 0) + ISNULL(s.TotalPaidForPurchaseBills, 0)
                        + ISNULL(CP.TotalPaidToVendors, 0) + ISNULL(E.TotalExpenses, 0)
                        + ISNULL(TotalBOXOUT, 0) + ISNULL(TotalSAFEBOXOUT, 0)
                        + ISNULL(EA.TotalEmpAdvences, 0) + ISNULL(GS.TotalSalaries, 0)
                    ,2) AS TotalExpenses,

                    -- Final Total
                    ROUND(
                        (ISNULL(s.TotalSalesCash, 0) + ISNULL(s.TotalPaidFromSalesAgel, 0) + ISNULL(CP.TotalPaidFromClients, 0)
				        + ISNULL(TotalBOXIN, 0) + ISNULL(TotalSAFEBOXIN, 0)
                        + ISNULL(s.TotalPaidForRefundPurchaseBills, 0) + ISNULL(EP.TotalEmpPayments, 0))
                        -
                        (ISNULL(s.TotalPaidFromRefundSales, 0) + ISNULL(s.TotalPaidForPurchaseBills, 0)
                        + ISNULL(CP.TotalPaidToVendors, 0) + ISNULL(E.TotalExpenses, 0)
                        + ISNULL(TotalBOXOUT, 0) + ISNULL(TotalSAFEBOXOUT, 0)
                        + ISNULL(EA.TotalEmpAdvences, 0) + ISNULL(GS.TotalSalaries, 0))
                    ,2) AS FinalTotal

                FROM Months m
                LEFT JOIN Sales S ON S.Month = m.Month
		        LEFT JOIN ClientPayments CP ON CP.Month=M.Month
                LEFT JOIN Expenses E ON E.Month = m.Month
                LEFT JOIN Box box ON box.Month = m.Month
                LEFT JOIN SAFEBOX sb ON sb.Month = m.Month
                LEFT JOIN EmpAdvences EA ON EA.Month = m.Month
                LEFT JOIN EmpPayments EP ON EP.Month = m.Month
                LEFT JOIN GivenSalaris GS ON GS.Month = m.Month

                ORDER BY m.Month";
        }
        private async Task CalculateProfitColumnsAsync(
         List<MonthlyReportVM> report,
         DateTime startDate,
         DateTime endDate,
         int? branchId)
        {

            var profitBusiness = new ProfitBusiness(Uow);

            var dailyTotals = await profitBusiness.GetDailyTotalsAsync(
                startDate,
                endDate.AddDays(1),
                BranchId: branchId);

            foreach (var item in report)
            {
                if (!DateTime.TryParseExact(
                        item.Month + "-01",
                        "yyyy-MM-dd",
                        null,
                        System.Globalization.DateTimeStyles.None,
                        out DateTime monthStart))
                    continue;

                DateTime monthEnd = monthStart.AddMonths(1);

                decimal sales = dailyTotals
                    .Where(x => x.BillDate >= monthStart && x.BillDate < monthEnd)
                    .Sum(x => x.TotalPrice);

                decimal costs = dailyTotals
                    .Where(x => x.BillDate >= monthStart && x.BillDate < monthEnd)
                    .Sum(x => x.TotalPurchasePrice);

                decimal expenses = Db.tbl_expences
                    .Where(x =>
                        x.IsDeleted != true &&
                        x.Date_Time >= monthStart &&
                        x.Date_Time < monthEnd &&
                        (!branchId.HasValue || x.BranchId == branchId))
                    .Sum(x => (decimal?)x.Value) ?? 0;

                decimal profit = (sales - costs) - expenses;

                decimal profitPercentage =
                    costs == 0
                        ? 0
                        : (profit / costs) * 100;

                item.Sales = Math.Round(sales, 2);
                item.Costs = Math.Round(costs, 2);
                item.Profit = Math.Round(profit, 2);
                item.ProfitPercentage = Math.Round(profitPercentage, 2);
            }
        }
    }

}
