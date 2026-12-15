using System.Collections.Generic;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Helpers;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Exceptions;
using System.Data.SqlClient;

namespace OneClickBusiness.Business
{
    public class AccountsBusiness : BaseService
    {
        Functions f;

        public AccountsBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
        }

        public async Task<PagedResponse<CaptainAccountsVM, CaptainAccountSummaryVM>> GetCaptainAccountsAsync(PaginationDTO dto, CaptainAccountsSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new CaptainAccountsSM();

            sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
            sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);

            if (string.IsNullOrEmpty(sm.CaptainId))
            {
                return PagedResponse<CaptainAccountsVM, CaptainAccountSummaryVM>.Create(null, dto.Page, dto.PageSize, 0, null);
            }

            var query = Db.tbl_SaleBills
                .AsNoTracking()
                .Where(u => u.IsDeleted != true && u.SalaCaptinId == sm.CaptainId && u.is_refund == false && u.SysK == SysK);

            if (sm.FromDate != null)
            {
                query = query.Where(p => p.Date >= sm.FromDate);
            }

            if (sm.ToDate != null)
            {
                query = query.Where(p => p.Date <= sm.ToDate);
            }

            if (sm.BranchId != null && sm.BranchId > 0)
            {
                query = query.Where(x => x.BranchId == sm.BranchId);
            }

            if (!string.IsNullOrWhiteSpace(sm.SessionId))
                query = query.Where(x => x.Session_Id == sm.SessionId);

            var totalCounts = await query.CountAsync();

            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                query = query.OrderByDynamic(sortingDto.ColumnName, sortingDto.Dir);
            }
            else
            {
                query = query.OrderBy(p => p.Count);
            }

            var rawData = await query
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToListAsync();

            decimal TotalFinal = await query.SumAsync(p => (decimal?)p.FinalValue) ?? 0;
            decimal TotalService = await query.SumAsync(p => (decimal?)p.Service) ?? 0;

            var data = rawData.Select((p, index) => new CaptainAccountsVM
            {
                Count = p.Count,
                Date = p.Date.ToString("yyyy-MM-dd"),
                BillTime = p.Date.ToString("hh:mm tt"),
                TableNumber = p.tbl_Tables != null ? p.tbl_Tables.Name : "",
                FinalValue = Math.Round(p.FinalValue ?? 0, 2),
                Service = Math.Round(p.Service ?? 0, 2),
                CashPaid = Math.Round(p.CashPaid ?? 0, 2),
                VisaPaid = Math.Round(p.VisaPaid ?? 0, 2),
                BranchName = p.tbl_branches.branch_name ?? ""
            }).ToList();

            var summary = new CaptainAccountSummaryVM
            {
                BillTotal = TotalFinal.removeZeros().ToString(),
                ServiceValue = TotalService.removeZeros().ToString(),
            };

            return PagedResponse<CaptainAccountsVM, CaptainAccountSummaryVM>.Create(data, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public PagedResponse<DueVM, DueSummaryVM> GetDues(PaginationDTO dto, NumberSm sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new NumberSm();

            string where = " AND ISNULL(tbl_clients.IsDeleted, 0) <> 1 AND tbl_clients.Is_customer = 1 AND tbl_clients.SysK = N'" + SysK + "' ";

            if (sm.BranchId != null)
            {
                where += $" AND (tbl_clients.branch_id = {sm.BranchId} OR tbl_clients.branch_id IS NULL) ";
            }

            if (sm.FromNum != null)
            {
                where += $" AND tbl_clients.client_no >= {sm.FromNum} ";
            }

            if (sm.ToNum != null)
            {
                where += $" AND tbl_clients.client_no <= {sm.ToNum} ";
            }

            if (dto != null && !string.IsNullOrEmpty(dto.Search))
            {
                string search = dto.Search.Trim().Replace("'", "''");
                where += $" AND tbl_clients.client_name LIKE N'%{search}%' ";
            }

            // 1. استعلام العد الكلي للنتائج المطابقة (Total Count)
            string countQuery = $@"
        SELECT COUNT(1) FROM (
            SELECT tbl_clients.Id, 
                (ISNULL(OpenBalance, 0.00) + ISNULL((
                    SELECT SUM(value)
                    FROM (
                        SELECT Bill_Rest AS value
                        FROM tbl_SaleBills
                        WHERE Is_Refund <> 1 AND (IsDeleted <> 1 OR IsDeleted IS NULL) AND Bill_Rest > 0 AND paymenttypeid = 2 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT -Bill_Rest AS value
                        FROM tbl_SaleBills
                        WHERE Is_Refund = 1 AND (IsDeleted <> 1 OR IsDeleted IS NULL) AND paymenttypeid = 2 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT -RecievedFrom AS value
                        FROM tbl_client_payments
                        WHERE IsDeleted <> 1 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT -Value AS value
                        FROM ClientsDiscounts
                        WHERE (IsDeleted <> 1 OR IsDeleted IS NULL) AND ClientId = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT Paidto AS value
                        FROM tbl_client_payments
                        WHERE IsDeleted <> 1 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    ) x
                ), 0)) AS depit
            FROM tbl_clients
            WHERE 1=1 {where}
        ) y WHERE depit <> 0";

            // 2. استعلام إجمالي المديونيات لكل النتائج المطابقة للـ Summary
            string summaryQuery = $@"
        SELECT ISNULL(SUM(depit), 0) FROM (
            SELECT (ISNULL(OpenBalance, 0.00) + ISNULL((
                SELECT SUM(value)
                FROM (
                    SELECT Bill_Rest AS value
                    FROM tbl_SaleBills
                    WHERE Is_Refund <> 1 AND (IsDeleted <> 1 OR IsDeleted IS NULL) AND Bill_Rest > 0 AND paymenttypeid = 2 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Bill_Rest AS value
                    FROM tbl_SaleBills
                    WHERE Is_Refund = 1 AND (IsDeleted <> 1 OR IsDeleted IS NULL) AND paymenttypeid = 2 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -RecievedFrom AS value
                    FROM tbl_client_payments
                    WHERE IsDeleted <> 1 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Value AS value
                    FROM ClientsDiscounts
                    WHERE (IsDeleted <> 1 OR IsDeleted IS NULL) AND ClientId = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT Paidto AS value
                    FROM tbl_client_payments
                    WHERE IsDeleted <> 1 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                ) x
            ), 0)) AS depit
            FROM tbl_clients
            WHERE 1=1 {where}
        ) y WHERE depit <> 0";

            // 3. الترتيب الديناميكي
            string orderBy = " ORDER BY client_no DESC ";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY client_no {dir} ";
                else if (sortingDto.ColumnName.Equals("ClientName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY client_name {dir} ";
                else if (sortingDto.ColumnName.Equals("ClientPhone", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY client_phone {dir} ";
                else if (sortingDto.ColumnName.Equals("Debit", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY depit {dir} ";
            }

            // 4. استعلام البيانات مع الـ Paging (OFFSET / FETCH)
            int skip = (dto.Page - 1) * dto.PageSize;
            string dataQuery = $@"
        SELECT * FROM (
            SELECT 
                Id,
                client_name,
                client_no,
                client_phone,
                ISNULL(OpenBalance, 0.00) + ISNULL((
                    SELECT SUM(value)
                    FROM (
                        SELECT Bill_Rest AS value
                        FROM tbl_SaleBills
                        WHERE Is_Refund <> 1 AND (IsDeleted <> 1 OR IsDeleted IS NULL) AND Bill_Rest > 0 AND paymenttypeid = 2 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT -Bill_Rest AS value
                        FROM tbl_SaleBills
                        WHERE Is_Refund = 1 AND (IsDeleted <> 1 OR IsDeleted IS NULL) AND paymenttypeid = 2 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT -RecievedFrom AS value
                        FROM tbl_client_payments
                        WHERE IsDeleted <> 1 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT -Value AS value
                        FROM ClientsDiscounts
                        WHERE (IsDeleted <> 1 OR IsDeleted IS NULL) AND ClientId = tbl_clients.Id AND SysK = N'{SysK}'
                        UNION ALL
                        SELECT Paidto AS value
                        FROM tbl_client_payments
                        WHERE IsDeleted <> 1 AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    ) x
                ), 0) AS depit
            FROM tbl_clients
            WHERE 1=1 {where}
        ) y
        WHERE depit <> 0
        {orderBy}
        OFFSET {skip} ROWS FETCH NEXT {dto.PageSize} ROWS ONLY";

            // تنفيذ الاستعلامات باستخدام الـ Extension Method
            int totalCounts = Convert.ToInt32(countQuery.ExecuteScalar(Uow.CS));
            decimal totalDebts = Convert.ToDecimal(summaryQuery.ExecuteScalar(Uow.CS));

            DataTable data = f.GetDataTable(dataQuery);
            List<DueVM> list = new List<DueVM>();

            foreach (DataRow item in data.Rows)
            {
                decimal depit = item["depit"] == DBNull.Value ? 0 : Convert.ToDecimal(item["depit"]).removeZeros();
                DueVM li = new DueVM()
                {
                    No = item["client_no"] == DBNull.Value ? 0 : Convert.ToInt32(item["client_no"]),
                    ClientName = item["client_name"]?.ToString() ?? string.Empty,
                    ClientPhone = item["client_phone"]?.ToString() ?? string.Empty,
                    Debit = depit,
                };
                list.Add(li);
            }

            var summary = new DueSummaryVM
            {
                TotalDebts = totalDebts
            };

            return PagedResponse<DueVM, DueSummaryVM>.Create(list, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public PagedResponse<DebtVM, DebtSummaryVM> GetDebts(PaginationDTO dto, NumberSm sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();
            if (sm == null)
                sm = new NumberSm();

            string where = $" AND ISNULL(tbl_clients.IsDeleted, 0) <> 1 AND tbl_clients.Is_vendor = 1 AND tbl_clients.SysK = N'{SysK}' ";

            if (sm.BranchId != null)
            {
                where += $" AND (tbl_clients.branch_id = {sm.BranchId} OR tbl_clients.branch_id IS NULL) ";
            }

            if (sm.FromNum != null)
            {
                where += $" AND tbl_clients.client_no >= {sm.FromNum} ";
            }

            if (sm.ToNum != null)
            {
                where += $" AND tbl_clients.client_no <= {sm.ToNum} ";
            }

            if (dto != null && !string.IsNullOrEmpty(dto.Search))
            {
                string search = dto.Search.Trim().Replace("'", "''");
                where += $" AND tbl_clients.client_name LIKE N'%{search}%' ";
            }

            // 1. استعلام العد الكلي (Total Count)
            string countQuery = $@"
        SELECT COUNT(1) FROM (
            SELECT tbl_clients.Id, (ISNULL(OpenBalance, 0) + ISNULL((
                SELECT SUM(value) FROM (
                    SELECT Rest AS value FROM tbl_purchase_bills WHERE Is_Refund <> 1 AND (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Rest AS value FROM tbl_purchase_bills WHERE Is_Refund = 1 AND (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Paidto AS value FROM tbl_client_payments WHERE (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT RecievedFrom AS value FROM tbl_client_payments WHERE (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Value AS value FROM VendorsDiscounts WHERE (IsDeleted <> 1 or IsDeleted is null) AND VendorId = tbl_clients.Id AND SysK = N'{SysK}'
                ) x), 0)) AS credit
            FROM tbl_clients
            WHERE 1=1 {where}
        ) y WHERE credit <> 0";

            // 2. استعلام إجمالي المديونيات للـ Summary
            string summaryQuery = $@"
        SELECT ISNULL(SUM(credit), 0) FROM (
            SELECT (ISNULL(OpenBalance, 0) + ISNULL((
                SELECT SUM(value) FROM (
                    SELECT Rest AS value FROM tbl_purchase_bills WHERE Is_Refund <> 1 AND (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Rest AS value FROM tbl_purchase_bills WHERE Is_Refund = 1 AND (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Paidto AS value FROM tbl_client_payments WHERE (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT RecievedFrom AS value FROM tbl_client_payments WHERE (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Value AS value FROM VendorsDiscounts WHERE (IsDeleted <> 1 or IsDeleted is null) AND VendorId = tbl_clients.Id AND SysK = N'{SysK}'
                ) x), 0)) AS credit
            FROM tbl_clients
            WHERE 1=1 {where}
        ) y WHERE credit <> 0";

            // 3. الترتيب الديناميكي
            string orderBy = " ORDER BY client_no DESC ";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY client_no {dir} ";
                else if (sortingDto.ColumnName.Equals("ClientName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY client_name {dir} ";
                else if (sortingDto.ColumnName.Equals("ClientPhone", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY client_phone {dir} ";
                else if (sortingDto.ColumnName.Equals("Debit", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY credit {dir} ";
            }

            // 4. استعلام البيانات مع الـ Paging (OFFSET / FETCH)
            int skip = (dto.Page - 1) * dto.PageSize;
            string dataQuery = $@"
        SELECT * FROM (
            SELECT Id, client_name, client_no, client_phone, (ISNULL(OpenBalance, 0) + ISNULL((
                SELECT SUM(value) FROM (
                    SELECT Rest AS value FROM tbl_purchase_bills WHERE Is_Refund <> 1 AND (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Rest AS value FROM tbl_purchase_bills WHERE Is_Refund = 1 AND (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Paidto AS value FROM tbl_client_payments WHERE (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT RecievedFrom AS value FROM tbl_client_payments WHERE (IsDeleted <> 1 or IsDeleted is null) AND Client_Id = tbl_clients.Id AND SysK = N'{SysK}'
                    UNION ALL
                    SELECT -Value AS value FROM VendorsDiscounts WHERE (IsDeleted <> 1 or IsDeleted is null) AND VendorId = tbl_clients.Id AND SysK = N'{SysK}'
                ) x), 0)) AS credit
            FROM tbl_clients
            WHERE 1=1 {where}
        ) y 
        WHERE credit <> 0
        {orderBy}
        OFFSET {skip} ROWS FETCH NEXT {dto.PageSize} ROWS ONLY";

            // التنفيذ باستخدام الـ Extension Method بالطريقة الصحيحة (string.ExecuteScalar(Uow.CS))
            int totalCounts = Convert.ToInt32(countQuery.ExecuteScalar(Uow.CS));
            decimal totalDebts = Convert.ToDecimal(summaryQuery.ExecuteScalar(Uow.CS));

            DataTable data = f.GetDataTable(dataQuery);
            List<DebtVM> list = new List<DebtVM>();

            foreach (DataRow item in data.Rows)
            {
                decimal credit = item["credit"] == DBNull.Value ? 0 : Convert.ToDecimal(item["credit"]).removeZeros();
                DebtVM li = new DebtVM()
                {
                    No = item["client_no"] == DBNull.Value ? 0 : Convert.ToInt32(item["client_no"]),
                    ClientName = item["client_name"]?.ToString() ?? string.Empty,
                    ClientPhone = item["client_phone"]?.ToString() ?? string.Empty,
                    Credit = credit,
                };
                list.Add(li);
            }

            var summary = new DebtSummaryVM
            {
                TotalDebts = totalDebts
            };

            return PagedResponse<DebtVM, DebtSummaryVM>.Create(list, dto.Page, dto.PageSize, totalCounts, summary);
        }

        #region Customer Depitor Report
        public ReportDTO GetCustomerDepitorReport(
            NumberSm sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new NumberSm();

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = GetDues(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<DueVM>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = Db.tbl_branches
                    .FirstOrDefault(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            var pairs = new Dictionary<string, object>
            {
                { "BranchName", branchName },
                { "FromNum", sm.FromNum?.ToString() ?? (isArabic ? "الكل" : "All") },
                { "ToNum", sm.ToNum?.ToString() ?? (isArabic ? "الكل" : "All") },
                { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
                { "TotalDebts", (result?.Summary?.TotalDebts ?? 0m).ToString("0.##") }
            };

            return new ReportDTO
            {
                ReportName = isArabic ? "CustomerDepitor_AR.rpt" : "CustomerDepitor_EN.rpt",
                ReportTitle = isArabic ? "تقرير مستحقات العملاء" : "Customer Dues Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
        #region Vendor Depitor Report
        public ReportDTO GetVendorDepitorReport(
            NumberSm sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new NumberSm();

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = GetDebts(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<DebtVM>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = Db.tbl_branches
                    .FirstOrDefault(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            var pairs = new Dictionary<string, object>
        {
        { "BranchName", branchName },
        { "FromNum", sm.FromNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "ToNum", sm.ToNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalDebts", (result?.Summary?.TotalDebts ?? 0m).ToString("0.##") }
        };
 
            return new ReportDTO
            {
                ReportName = isArabic ? "VendorDepitor_AR.rpt" : "VendorDepitor_EN.rpt",
                ReportTitle = isArabic ? "تقرير مستحقات الموردين" : "Vendor Payables Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
    }

}