using OneClickBusiness.Base;
using OneClickBusiness.DTOs;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Helpers;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Services;
using OneClickBusiness.VM;
using OneClickData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.Business
{
    public class ReportsBusiness : BaseService
    {
        private readonly UnitOfWork _uow;
        Functions f;
        MenuhatBusiness.ItemCycleBusiness storeBusiness;
        InventoryService inventoryService;

        public ReportsBusiness(UnitOfWork uow) : base(uow)
        {
            _uow = uow;
            f = new Functions(uow.CS);
            storeBusiness = new MenuhatBusiness.ItemCycleBusiness(uow.CS);
        }

        public async Task<IncomeExpensesSummaryVM> GetIncomeExpensesSummary(DateSM sm)
        {
            if (sm == null)
                sm = new DateSM();

            sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
            sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);

            var result = new IncomeExpensesSummaryVM();

            var income = new IncomeModel
            {
                SaleBills = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.Date >= sm.FromDate.Value && p.Date <= sm.ToDate.Value && p.IsDeleted != true && p.is_refund != true && p.IsDone == true).SumAsync(p => p.FinalValue) ?? 0,
                RefundPurchase = await Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.Date >= sm.FromDate.Value && p.Date <= sm.ToDate.Value && p.IsDeleted != true && p.Is_Refund == true).SumAsync(p => p.FinalValue) ?? 0,
                CustomerPayments = await Db.tbl_client_payments.Where(p => p.SysK == SysK && p.Date_Time >= sm.FromDate.Value && p.Date_Time <= sm.ToDate.Value && p.IsDeleted != true && p.tbl_clients.Is_customer == true).SumAsync(p => (decimal?)p.RecievedFrom) ?? 0,
                BoxIn = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.Date >= sm.FromDate.Value && p.Date <= sm.ToDate.Value && p.IsDeleted != true && p.Is_In == true).SumAsync(p => (decimal?)p.Value) ?? 0,
                EmployeePayments = await Db.tbl_employees_payments.Where(p => p.SysK == SysK && p.Date.Value >= sm.FromDate.Value && p.Date.Value <= sm.ToDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.Value) ?? 0,
            };
            var expense = new ExpenseModel
            {
                PurchaseBills = await Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.Date >= sm.FromDate.Value && p.Date <= sm.ToDate.Value && p.IsDeleted != true && p.Is_Refund != true).SumAsync(p => p.Paid) ?? 0,
                RefundSaleBills = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.Date >= sm.FromDate.Value && p.Date <= sm.ToDate.Value && p.IsDeleted != true && p.is_refund == true && p.IsDone == true).SumAsync(p => p.FinalValue) ?? 0,
                VendorPayments = await Db.tbl_client_payments.Where(p => p.SysK == SysK && p.Date_Time >= sm.FromDate.Value && p.Date_Time <= sm.ToDate.Value && p.IsDeleted != true && p.tbl_clients.Is_vendor == true).SumAsync(p => (decimal?)p.Paidto) ?? 0,
                BoxOut = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.Date >= sm.FromDate.Value && p.Date <= sm.ToDate.Value && p.IsDeleted != true && p.Is_In == false).SumAsync(p => (decimal?)p.Value) ?? 0,
                Expenses = await Db.tbl_expences.Where(p => p.SysK == SysK && p.Date_Time >= sm.FromDate.Value && p.Date_Time <= sm.ToDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.Value) ?? 0,
                EmployeeSalaries = await Db.tbl_salary.Where(p => p.SysK == SysK && p.ReceveDate.Value >= sm.FromDate.Value && p.ReceveDate.Value <= sm.ToDate.Value && p.IsDeleted != true).SumAsync(p => p.ReceveValue) ?? 0,
                EmployeeAdvance = await Db.tbl_employee_advences.Where(p => p.SysK == SysK && p.Date.Value >= sm.FromDate.Value && p.Date.Value <= sm.ToDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.Value) ?? 0,
                EmployeePrize = await Db.tbl_prizes_punishments.Where(p => p.SysK == SysK && p.Date.Value >= sm.FromDate.Value && p.Date.Value <= sm.ToDate.Value && p.IsDeleted != true && p.IsPrize == true).SumAsync(p => (decimal?)p.Value) ?? 0
            };

            var preBalance = await GetPreBalance(sm);

            result.Income = income;
            result.Expense = expense;
            result.PreviousBalance = preBalance;

            f.InsertIntoLog(null, " فتح شاشة الخزينة", "فتح", "فتح شاشة الخزينة", null, null, null, UserId, SessionId, SysK);

            return result;
        }

        private async Task<decimal> GetPreBalance(DateSM sm)
        {
            var saleBills = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.Date <= sm.FromDate.Value && p.IsDeleted != true && p.is_refund != true && p.IsDone == true).SumAsync(p => p.FinalValue) ?? 0;
            var refundPurchase = await Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.Date <= sm.FromDate.Value && p.IsDeleted != true && p.Is_Refund == true).SumAsync(p => p.FinalValue) ?? 0;
            var clientPayments = await Db.tbl_client_payments.Where(p => p.SysK == SysK && p.Date_Time <= sm.FromDate.Value && p.IsDeleted != true && p.tbl_clients.Is_customer == true).SumAsync(p => (decimal?)p.RecievedFrom) ?? 0;
            var boxIn = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.Date <= sm.FromDate.Value && p.IsDeleted != true && p.Is_In == true).SumAsync(p => (decimal?)p.Value) ?? 0;
            var employeePayments = await Db.tbl_employees_payments.Where(p => p.SysK == SysK && p.Date.Value <= sm.FromDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.Value) ?? 0;

            var purchaseBills = await Db.tbl_purchase_bills.Where(p => p.SysK == SysK && p.Date <= sm.FromDate.Value && p.IsDeleted != true && p.Is_Refund != true).SumAsync(p => p.FinalValue) ?? 0;
            var refundSale = await Db.tbl_SaleBills.Where(p => p.SysK == SysK && p.Date <= sm.FromDate.Value && p.IsDeleted != true && p.is_refund == true && p.IsDone == true).SumAsync(p => p.FinalValue) ?? 0;
            var vendorPayments = await Db.tbl_client_payments.Where(p => p.SysK == SysK && p.Date_Time <= sm.FromDate.Value && p.IsDeleted != true && p.tbl_clients.Is_vendor == true).SumAsync(p => (decimal?)p.Paidto) ?? 0;
            var boxOut = await Db.tbl_box_inout.Where(p => p.SysK == SysK && p.Date <= sm.FromDate.Value && p.IsDeleted != true && p.Is_In == false).SumAsync(p => (decimal?)p.Value) ?? 0;
            var expenses = await Db.tbl_expences.Where(p => p.SysK == SysK && p.Date_Time <= sm.FromDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.Value) ?? 0;
            var employeeAdvance = await Db.tbl_employee_advences.Where(p => p.SysK == SysK && p.Date.Value <= sm.FromDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.Value) ?? 0;
            var employeeSalaries = await Db.tbl_salary.Where(p => p.SysK == SysK && p.ReceveDate.Value <= sm.FromDate.Value && p.IsDeleted != true).SumAsync(p => (decimal?)p.ReceveValue) ?? 0;

            var PreBalance = (saleBills + refundPurchase + clientPayments + boxIn + employeePayments) - (purchaseBills + refundSale + vendorPayments + boxOut + expenses + employeeAdvance + employeeSalaries);
            return PreBalance;
        }

        private SqlQueryDefinition BuildMostSaleQuery(MostSaleReportSM sm)
        {
            if (sm == null)
                sm = new MostSaleReportSM();

            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            var where = new StringBuilder();

            if (sm.FromDate != null)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                where.Append(" AND Date >= @FromDate ");
                sqlParameters.Add(new SqlParameter("@FromDate", sm.FromDate.Value.ToString("yyyy/MM/dd")));
            }

            if (sm.ToDate != null)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                where.Append(" AND Date <= @ToDate ");
                sqlParameters.Add(new SqlParameter("@ToDate", sm.ToDate.Value.ToString("yyyy/MM/dd")));
            }

            if (!string.IsNullOrEmpty(sm.CategoryId))
            {
                where.Append(" AND Category_Id = @CategoryId ");
                sqlParameters.Add(new SqlParameter("@CategoryId", sm.CategoryId));
            }

            if (sm.BranchId != null)
            {
                where.Append(" AND BranchId = @BranchId ");
                sqlParameters.Add(new SqlParameter("@BranchId", sm.BranchId));
            }

            where.Append("AND SysK = @SysK ");
            sqlParameters.Add(new SqlParameter("@SysK", SysK));

            string query = $@"SELECT
                                    Barcode,
                                    Name,
                                    item_UnitName As UnitName,
                                    CONVERT(float, Quantity) AS Quantity,
                                    CONVERT(float, total) AS Total,
                                    CONVERT(float, total / NULLIF(Quantity, 0)) AS AvgPrice
                                FROM
                                (
                                    SELECT
                                        Barcode,
                                        Name,
                                        item_UnitName,
                                        SUM(Quantity) AS Quantity,
                                        SUM(TotalPrice) AS total
                                    FROM
                                        transactionsView
                                    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL) {where}
                                    GROUP BY Barcode, Name, item_UnitName
                                ) x
                                WHERE Quantity > 0
                                ORDER BY Quantity DESC;";
            return new SqlQueryDefinition { Query = query, Parameters = sqlParameters };
        }

        public async Task<List<MostSaleReportDTO>> GetMostSale(MostSaleReportSM sm)
        {
            var queryDefinition = BuildMostSaleQuery(sm);

            var data = await Db.Database
                .SqlQuery<MostSaleReportDTO>(queryDefinition.Query, queryDefinition.Parameters.ToArray())
                .ToListAsync();

            return data;
        }

        public ReportDTO GetMostSaleReport(MostSaleReportSM sm)
        {
            var queryDefinition = BuildMostSaleQuery(sm);

            string reportName = "MostSales_AR.rpt";
            string reportTitle = "الأكثر مبيعاً";

            return new ReportDTO
            {
                Query = queryDefinition.Query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = null,
                SqlParameters = queryDefinition.Parameters
            };
        }

        private SqlQueryDefinition BuildNotSalesItemsQuery(NotSalesItemsReportSM sm)
        {
            if (sm == null)
                sm = new NotSalesItemsReportSM();

            List<SqlParameter> sqlParameters = new List<SqlParameter>();

            string itemWhere = "";
            string billWhere = "";
            string billDateCondition = "";

            if (sm.BeforeDate == null)
            {
                sm.BeforeDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            }

            billDateCondition = " AND bill.Date >= @BeforeDate";
            sqlParameters.Add(new SqlParameter("@BeforeDate", sm.BeforeDate.Value.ToString("yyyy/MM/dd")));

            if (!string.IsNullOrEmpty(sm.CategoryId))
            {
                itemWhere += " AND item.Category_Id = @CategoryId";
                sqlParameters.Add(new SqlParameter("@CategoryId", sm.CategoryId));
            }

            billWhere += " AND bill.BranchId = @BranchId";
            sqlParameters.Add(new SqlParameter("@BranchId", sm.BranchId));

            sqlParameters.Add(new SqlParameter("@StoreId", (object)sm.StoreId ?? DBNull.Value));
            sqlParameters.Add(new SqlParameter("@SysK", SysK));

            string query = $@"
                            SELECT
                                item.Id,
                                item.Barcode,
                                item.Name AS ItemName,
                                unit.Name AS UnitName,
                                item.PriceList,

                                CAST(
                                    ISNULL(ob.OpenBalance,0)
                                    +
                                    (
                                        ISNULL(st.StockIn,0)
                                        - ISNULL(st.StockOut,0)
                                    ) /
                                    CASE
                                        WHEN ISNULL(unit.QuantityFromParent,0) = 0 THEN 1
                                        ELSE unit.QuantityFromParent
                                    END
                                AS DECIMAL(18,4)) AS CurrentBalance

                            FROM tbl_product item

                            INNER JOIN tbl_units unit
                                ON item.UnitId = unit.Id And item.SysK = unit.SysK

                            LEFT JOIN
                            (
                                SELECT
                                    ProductId,
                                    SUM(CAST(Quantity AS DECIMAL(18,4))) AS OpenBalance
                                FROM tbl_stock_open_balance
                                WHERE SysK = @SysK
                                  AND (@StoreId IS NULL OR StoreId = @StoreId)
                                GROUP BY ProductId
                            ) ob
                            ON item.Id = ob.ProductId

                            LEFT JOIN
                            (
                                SELECT
                                    i.ItemId,
                                    SUM(CAST(i.stock_in AS DECIMAL(18,4))) AS StockIn,
                                    SUM(CAST(i.stock_out AS DECIMAL(18,4))) AS StockOut
                                FROM tbl_stock_permissions_info i
                                INNER JOIN tbl_stock_permissions p
                                    ON i.Stock_Permission_id = p.Id
                                   AND i.SysK = p.SysK

                                WHERE p.SysK = @SysK
                                  AND (p.IsDeleted <> 1 OR p.IsDeleted IS NULL)
                                  AND (@StoreId IS NULL OR p.store_id = @StoreId)

                                GROUP BY i.ItemId
                            ) st
                            ON item.Id = st.ItemId

                            WHERE
                                (item.IsDeleted <> 1 OR item.IsDeleted IS NULL)
                                AND item.SysK = @SysK
                                {itemWhere}

                                AND item.Id NOT IN
                                (
                                    SELECT tr.Product_Id
                                    FROM tbl_sale_bill_transactions tr
                                    INNER JOIN tbl_SaleBills bill
                                        ON tr.sale_bill_Id = bill.Id
                                       AND tr.SysK = bill.SysK

                                    WHERE
                                        (bill.is_refund = 0 OR bill.is_refund IS NULL)
                                        AND bill.SysK = @SysK
                                        AND (bill.IsDeleted <> 1 OR bill.IsDeleted IS NULL)
                                        {billWhere}
                                        {billDateCondition}
                                )

                                AND item.Id IN
                                (
                                    SELECT tr.Product_Id
                                    FROM tbl_sale_bill_transactions tr
                                    WHERE tr.SysK = @SysK AND (tr.IsDeleted <> 1 OR tr.IsDeleted IS NULL)
                                )";

            return new SqlQueryDefinition { Query = query, Parameters = sqlParameters };
        }

        public async Task<List<NotSalesItemsReportDTO>> GetNotSalesItems(NotSalesItemsReportSM sm)
        {
            var queryDefinition = BuildNotSalesItemsQuery(sm);

            var data = await Db.Database.SqlQuery<NotSalesItemsReportDTO>(queryDefinition.Query, queryDefinition.Parameters.ToArray()).ToListAsync();

            return data;
        }

        public ReportDTO GetNotSalesItemsReport(NotSalesItemsReportSM sm)
        {
            var queryDefinition = BuildNotSalesItemsQuery(sm);

            string reportName = "NotSales_AR.rpt";
            string reportTitle = "الأصناف الراكدة";

            return new ReportDTO
            {
                Query = queryDefinition.Query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = null,
                SqlParameters = queryDefinition.Parameters
            };
        }

        #region تقارير هامش الربح (مشترك بين الديسكتوب والويب)

        public async Task<ReportDTO> GetDailyProfitMarginReportAsync(
            DateTime fromDate,
            DateTime toDate,
            int? branchId,
            string sortColumn,
            bool isAscending,
            bool isArabic)
        {
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;

            var profitMarginBusiness = new ProfitMarginBusiness(_uow);
            var result = await profitMarginBusiness.GetDailyProfitAnalysisAsync(start, end, branchId, sortColumn, isAscending);

            string branchName = ResolveBranchName(branchId, isArabic);
            string policyText = FormatCostMethodText(result.CostMethod, isArabic);

            var pairs = new Dictionary<string, object>
            {
                { "BranchName", branchName },
                { "FromDate", start.ToString("yyyy/MM/dd") },
                { "ToDate", end.ToString("yyyy/MM/dd") },
                { "Policy", policyText },
                { "TotalSales", result.TotalSales.ToString("0.##") },
                { "TotalCost", result.TotalCost.ToString("0.##") },
                { "GrossProfit", result.TotalGrossProfit.ToString("0.##") },
                { "TotalSalaries", result.TotalSalaries.ToString("0.##") },
                { "TotalExpenses", result.TotalExpenses.ToString("0.##") },
                { "NetProfit", result.TotalNetProfit.ToString("0.##") }
            };

            return new ReportDTO
            {
                ReportName = isArabic ? "DailyProfitAnalysis_AR.rpt" : "DailyProfitAnalysis_EN.rpt",
                ReportTitle = isArabic ? "تقرير تحليل الأرباح اليومي" : "Daily Profit Analysis Report",
                DataTable = ConvertToDataTable(result.Rows, "Command"),
                Pairs = pairs
            };
        }

        public async Task<ReportDTO> GetDetailedProfitMarginReportAsync(
            DateTime fromDate,
            DateTime toDate,
            int? branchId,
            string searchText,
            string sortColumn,
            bool isAscending,
            bool isArabic)
        {
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;

            var profitMarginBusiness = new ProfitMarginBusiness(_uow);
            var result = await profitMarginBusiness.GetDetailedProfitMarginAsync(start, end, branchId, searchText, sortColumn, isAscending);

            string branchName = ResolveBranchName(branchId, isArabic);
            string policyText = FormatCostMethodText(result.CostMethod, isArabic);
            string searchFilter = string.IsNullOrWhiteSpace(searchText)
                ? (isArabic ? "الكل" : "All")
                : searchText.Trim();

            decimal totalSales = result.Rows.Sum(r => r.TotalSales);
            decimal totalCost = result.Rows.Sum(r => r.TotalCost);
            decimal totalProfit = result.Rows.Sum(r => r.NetProfit);
            decimal avgMargin = totalSales > 0 ? Math.Round((totalProfit / totalSales) * 100m, 2) : 0m;

            var pairs = new Dictionary<string, object>
            {
                { "BranchName", branchName },
                { "FromDate", start.ToString("yyyy/MM/dd") },
                { "ToDate", end.ToString("yyyy/MM/dd") },
                { "Policy", policyText },
                { "SearchText", searchFilter },
                { "TotalSales", totalSales.ToString("0.##") },
                { "TotalCost", totalCost.ToString("0.##") },
                { "TotalProfit", totalProfit.ToString("0.##") },
                { "AvgMargin", avgMargin.ToString("0.##") + " %" }
            };

            return new ReportDTO
            {
                ReportName = isArabic ? "ItemsProfitMargin_AR.rpt" : "ItemsProfitMargin_EN.rpt",
                ReportTitle = isArabic ? "تقرير هامش ربح الأصناف" : "Items Profit Margin Report",
                DataTable = ConvertToDataTable(result.Rows, "Command"),
                Pairs = pairs
            };
        }
        public async Task<ReportDTO> GetEmployeeConsumptionReportAsync(string id, bool isArabic)
        {
            // استبدل EmployeeConsumptionBusiness باسم الكلاس الفعلي اللي جواه GetEmployeeConsumptionByIdAsync
            var empBusiness = new EmployeesBusiness(_uow);
            var data = await empBusiness.GetEmployeeConsumptionByIdAsync(id);

            if (data == null)
                throw new NotFoundException(Messages.EmployeeConsumptionNotFound);

            decimal grandTotal = data.Details?.Sum(x => x.TotalPrice) ?? 0m;

            var pairs = new Dictionary<string, object>
    {
        { "No", data.No.ToString() },
        { "EmployeeName", data.EmployeeName ?? "" },
        { "BranchName", data.BranchName ?? "" },
        { "CasherName", data.CasherName ?? "" },
        { "Date", data.Date ?? "" },
        { "Time", data.Time ?? "" },
        { "Notes", data.Notes ?? "" },
        { "GrandTotal", grandTotal.ToString("0.##") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "EmployeeConsumption_AR.rpt" : "EmployeeConsumption_EN.rpt",
                ReportTitle = isArabic ? "بيان استهلاك موظف" : "Employee Consumption Statement",
                DataTable = ConvertToDataTable(data.Details, "Command"),
                Pairs = pairs
            };
        }
        public async Task<ReportDTO> GetStoreBalanceReportAsync(StoreBalanceSM sm, string search,SortingDto sortingDto, bool isArabic)
        {
            if (sm == null) sm = new StoreBalanceSM();

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue, // لجلب كل الصفوف وليس أول 10 فقط
                Search = search?.Trim()
            };

            var inventoryBusiness = new InventoryBusiness(_uow);
            var result = await inventoryBusiness.GetStoreBalanceAsync(dto, sm, sortingDto);

            var rows = result?.Data?.ToList() ?? new List<StoreBalanceVM>();

            string branchName = rows.FirstOrDefault()?.BranchName ?? ResolveBranchName(sm.BranchId, isArabic);
            string storeName = rows.FirstOrDefault()?.StoreName ?? (isArabic ? "كل المخازن" : "All Stores");

            string typeName = sm.Type == 1 ? (isArabic ? "أصناف" : "Items")
                            : sm.Type == 2 ? (isArabic ? "خامات / مكونات" : "Components")
                            : (isArabic ? "الكل" : "All");

            var pairs = new Dictionary<string, object>
                        {
                        { "BranchName", branchName },
                        { "StoreName", storeName },
                        { "TypeName", typeName },
                        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
                        { "ShortagesOnly", sm.ShowMinQuantityOnly ? (isArabic ? "نعم" : "Yes") : (isArabic ? "لا" : "No") },
                        { "ShowZeroBalance", sm.ShowZeroBalance ? (isArabic ? "نعم" : "Yes") : (isArabic ? "لا" : "No") },
                        { "TotalBalance", (result?.Summary?.CurrentBalance ?? 0m).ToString("0.###") }
                        };

            return new ReportDTO
            {
                ReportName = isArabic ? "StoreBalance_AR.rpt" : "StoreBalance_EN.rpt",
                ReportTitle = isArabic ? "تقرير رصيد المخزن" : "Store Balance Report",
                DataTable = ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        public async Task<ReportDTO> GetStoreValueReportAsync(
                                                                StoreValueSM sm,
                                                                string search,
                                                                bool isArabic)
        {   
            if (sm == null) sm = new StoreValueSM();
            if (sm.Type != 1 && sm.Type != 2) sm.Type = 1; // 1 = أصناف | 2 = خامات

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var inventoryBusiness = new InventoryBusiness(_uow);
            var result = await inventoryBusiness.GetStoreValue(dto, sm);

            var rows = result?.Data?.ToList() ?? new List<StoreValueVM>();
            bool isItems = sm.Type == 1;

            string branchName = isItems
                ? (rows.FirstOrDefault()?.ProductBranchName ?? ResolveBranchName(sm.BranchId, isArabic))
                : (rows.FirstOrDefault()?.ComponentBranchName ?? ResolveBranchName(sm.BranchId, isArabic));

            string storeName = rows.FirstOrDefault()?.StoreName ?? (isArabic ? "كل المخازن" : "All Stores");
            string beforeDateStr = (sm.BeforeDate ?? DateTime.Now).ToString("yyyy/MM/dd HH:mm");

            int totalCount = isItems ? (result?.Summary?.ItemCount ?? 0) : (result?.Summary?.ComponentCount ?? 0);
            decimal totalValue = isItems ? (result?.Summary?.ItemsStoreTotal ?? 0m) : (result?.Summary?.CompenentsStoreTotal ?? 0m);

            var pairs = new Dictionary<string, object>
            {
                { "BranchName", branchName },
                { "StoreName", storeName },
                { "BeforeDate", beforeDateStr },
                { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
                { "TotalCount", totalCount.ToString() },
                { "TotalValue", totalValue.ToString("0.##") }
            };

            string reportName = isItems
                ? (isArabic ? "StoreValueItems_AR.rpt" : "StoreValueItems_EN.rpt")
                : (isArabic ? "StoreValueComponents_AR.rpt" : "StoreValueComponents_EN.rpt");

            string reportTitle = isItems
                ? (isArabic ? "تقرير قيمة الأصناف بالمخزن" : "Store Items Value Report")
                : (isArabic ? "تقرير قيمة الخامات بالمخزن" : "Store Components Value Report");

            return new ReportDTO
            {
                ReportName = reportName,
                ReportTitle = reportTitle,
                DataTable = ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        private string ResolveBranchName(int? branchId, bool isArabic)
        {
            if (!branchId.HasValue)
                return isArabic ? "كل الفروع" : "All Branches";

            var dropDownBusiness = new DropDownBusiness(_uow);
            var branch = dropDownBusiness.LoadBranches().FirstOrDefault(b => b.Id == branchId.Value);
            return branch != null ? branch.Name : (isArabic ? "كل الفروع" : "All Branches");
        }

        private string FormatCostMethodText(int costMethod, bool isArabic)
        {
            string methodName = costMethod == 2 ? (isArabic ? "الوارد أولاً صادر أولاً (FIFO)" : "FIFO")
                              : costMethod == 3 ? (isArabic ? "الوارد أخيراً صادر أولاً (LIFO)" : "LIFO")
                              : (isArabic ? "المتوسط المرجح (WAC)" : "Weighted Average");

            return (isArabic ? "السياسة: " : "Policy: ") + methodName;
        }
        #region Top Selling Items Report
        public async Task<ReportDTO> GetTopSellingItemsReportAsync(
            MostSaleReportSM sm,
            bool isArabic)
        {
            if (sm == null) sm = new MostSaleReportSM();

            var fromDateText = sm.FromDate?.ToString("yyyy-MM-dd") ?? (isArabic ? "الكل" : "All");
            var toDateText = sm.ToDate?.ToString("yyyy-MM-dd") ?? (isArabic ? "الكل" : "All");

            var rows = await GetMostSale(sm) ?? new List<MostSaleReportDTO>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string categoryName = isArabic ? "كل التصنيفات" : "All Categories";
            if (!string.IsNullOrWhiteSpace(sm.CategoryId))
            {
                var dropDownBusiness = new DropDownBusiness(Uow);
                var category = dropDownBusiness.LoadCategories().FirstOrDefault(c => c.Id == sm.CategoryId);
                if (category != null)
                    categoryName = category.Name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "CategoryName", categoryName },
        { "FromDate", fromDateText },
        { "ToDate", toDateText },
        { "TotalQuantity", rows.Sum(x => x.Quantity).ToString("0.##") },
        { "TotalSales", rows.Sum(x => x.Total).ToString("0.##") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "TopSellingItems_AR.rpt" : "TopSellingItems_EN.rpt",
                ReportTitle = isArabic ? "تقرير الأصناف الأكثر مبيعاً" : "Top Selling Items Report",
                DataTable = ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
        #region Not Sales Items Report
        public async Task<ReportDTO> GetNotSalesItemsReportAsync(
            NotSalesItemsReportSM sm,
            bool isArabic)
        {
            if (sm == null) sm = new NotSalesItemsReportSM();

            var beforeDateText = sm.BeforeDate != null && !string.IsNullOrWhiteSpace(sm.BeforeDate.ToString())
                ? string.Format("{0:yyyy-MM-dd}", sm.BeforeDate)
                : (isArabic ? "الكل" : "All");

            var rows = await GetNotSalesItems(sm) ?? new List<NotSalesItemsReportDTO>();

            var dropDownBusiness = new DropDownBusiness(Uow);

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId > 0)
            {
                var branch = dropDownBusiness.LoadBranches().FirstOrDefault(b => b.Id == sm.BranchId);
                if (branch != null)
                    branchName = branch.Name;
            }

            string storeName = isArabic ? "كل المخازن" : "All Stores";
            if (sm.StoreId != null && !string.IsNullOrWhiteSpace(sm.StoreId.ToString()))
            {
                var store = dropDownBusiness.LoadStores()
                    .FirstOrDefault(s => s.Id.ToString() == sm.StoreId.ToString());
                if (store != null)
                    storeName = store.Name;
            }

            string categoryName = isArabic ? "كل التصنيفات" : "All Categories";
            if (sm.CategoryId != null && !string.IsNullOrWhiteSpace(sm.CategoryId.ToString()))
            {
                var category = dropDownBusiness.LoadCategories()
                    .FirstOrDefault(c => c.Id.ToString() == sm.CategoryId.ToString());
                if (category != null)
                    categoryName = category.Name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "CategoryName", categoryName },
        { "BeforeDate", beforeDateText },
        { "TotalBalance", rows.Sum(x => x.CurrentBalance).ToString("0.##") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "NotSalesItems_AR.rpt" : "NotSalesItems_EN.rpt",
                ReportTitle = isArabic ? "تقرير الأصناف التي لم تُباع" : "Not Sales Items Report",
                DataTable = ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
        public static DataTable ConvertToDataTable<T>(List<T> items, string tableName)
        {
            DataTable dt = new DataTable(tableName);
            PropertyInfo[] props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in props)
            {
                Type colType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                dt.Columns.Add(prop.Name, colType);
            }
            if (items == null) return dt;

            foreach (T item in items)
            {
                var values = new object[props.Length];
                for (int i = 0; i < props.Length; i++)
                {
                    values[i] = props[i].GetValue(item, null) ?? DBNull.Value;
                }
                dt.Rows.Add(values);
            }
            return dt;
        }

        #endregion

    }
}