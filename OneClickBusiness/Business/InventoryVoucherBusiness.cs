using OneClickBusiness.SearchModel;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Helpers;
using System.Threading.Tasks;
using System.Data.SqlClient;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Globalization;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System.Data;
using System;

namespace OneClickBusiness.Business
{
    public class InventoryVoucherBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        Functions f;
        List<ServerChangeDTO> serverChangeDTOs = new List<ServerChangeDTO>();

        public InventoryVoucherBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            sessionBusiness = new SessionBusiness(uow);
        }

        public async Task<PagedResponse<VoucherVM>> GetVouchers(PaginationDTO dto, VoucherSM sm, SortingDto sortingDto = null)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new VoucherSM();

            var culture = new CultureInfo("ar-EG");

            #region Filter

            string baseWhere;

            if (sm.Type == VoucherType.Exchange)
                baseWhere = $" WHERE ISNULL(p.IsDeleted,0) <> 1 AND p.type LIKE N'%صرف%' AND (@branchId IS NULL OR p.branch_id = @branchId) And p.SysK = @SysK ";
            else
                baseWhere = $" WHERE ISNULL(p.IsDeleted,0) <> 1 AND p.type LIKE N'%استلام%' AND (@branchId IS NULL OR p.branch_id = @branchId) And p.SysK = @SysK ";

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@branchId", sm.BranchId == null ? (object)DBNull.Value : sm.BranchId),
        new SqlParameter("@SysK", SysK)
    };

            if (!string.IsNullOrWhiteSpace(dto.Search))
            {
                string filter = dto.Search.Trim();
                int no;
                int.TryParse(filter, out no);

                baseWhere += @" AND (
                s.store_name LIKE @filter
                OR ct.Name LIKE @filter
                OR p.type LIKE @filter
                OR p.No = @no
            )";

                parameters.Add(new SqlParameter("@filter", "%" + filter + "%"));
                parameters.Add(new SqlParameter("@no", no));
            }

            if (sm.FromDate.HasValue)
            {
                sm.FromDate = DateFilterHelper.NormalizeFrom(sm.FromDate);
                baseWhere += " AND CAST(p.date AS date) >= @dateFrom";
                parameters.Add(new SqlParameter("@dateFrom", sm.FromDate.Value.Date));
            }

            if (sm.ToDate.HasValue)
            {
                sm.ToDate = DateFilterHelper.NormalizeTo(sm.ToDate);
                baseWhere += " AND CAST(p.date AS date) <= @dateTo";
                parameters.Add(new SqlParameter("@dateTo", sm.ToDate.Value.Date));
            }

            if (sm.StoreId != null)
            {
                baseWhere += " AND p.store_id = @storeId";
                parameters.Add(new SqlParameter("@storeId", sm.StoreId));
            }

            #endregion

            #region query
            string countSql = @"SELECT COUNT(*) 
                        FROM tbl_stock_permissions AS p 
                            INNER JOIN tbl_stores AS s
                            ON p.store_id = s.Id
                            AND p.SysK = s.SysK
                            AND ISNULL(s.IsDeleted,0) <> 1
                            
                            INNER JOIN tbl_branches AS b
                            ON p.branch_id = b.Id
                            AND p.SysK = b.SysK
                            AND ISNULL(b.IsDeleted,0) <> 1
                            
                            LEFT JOIN tbl_constraint_types AS ct
                            ON p.ConstraintTypeId = ct.Id
                            AND p.SysK = ct.SysK
                            AND ISNULL(ct.IsDeleted,0) <> 1" + baseWhere;

            var countParams = parameters.Select(p => new SqlParameter(p.ParameterName, p.Value)).ToArray();
            int totalCounts = await Db.Database.SqlQuery<int>(countSql, countParams).FirstOrDefaultAsync();

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            string orderBy = " ORDER BY p.No DESC ";
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                string dir = sortingDto.Dir ? "ASC" : "DESC";
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY p.No {dir} ";
                else if (sortingDto.ColumnName.Equals("Way", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY ct.Name {dir} ";
                else if (sortingDto.ColumnName.Equals("Type", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY p.type {dir} ";
                else if (sortingDto.ColumnName.Equals("Date", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY p.date {dir} ";
                else if (sortingDto.ColumnName.Equals("StoreName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY s.store_name {dir} ";
                else if (sortingDto.ColumnName.Equals("BranchName", StringComparison.OrdinalIgnoreCase))
                    orderBy = $" ORDER BY b.branch_name {dir} ";
            }

            string sql = @"SELECT 
                            p.id,
                            ISNULL(p.No, 0) AS No,
                            p.type,
                            ct.Name AS Way,
                            ct.NameEn AS WayEn,
                            p.ConstraintTypeId,
                            p.ConstraintRowId,
                            CASE WHEN p.ConstraintTypeId IN (2, 8) THEN p.ConstraintRowId ELSE NULL END AS sale_bill_id,
                            CASE WHEN p.ConstraintTypeId IN (1, 7) THEN p.ConstraintRowId ELSE NULL END AS purchase_bill_id,
                            p.date,
                            p.store_id,
                            s.store_name,
                            s.store_resident,
                            b.branch_name,
                            p.branch_id

                        FROM tbl_stock_permissions AS p
                            INNER JOIN tbl_stores AS s
                            ON p.store_id = s.Id
                            AND p.SysK = s.SysK
                            AND ISNULL(s.IsDeleted,0) <> 1
                            
                            INNER JOIN tbl_branches AS b
                            ON p.branch_id = b.Id
                            AND p.SysK = b.SysK
                            AND ISNULL(b.IsDeleted,0) <> 1
                            
                            LEFT JOIN tbl_constraint_types AS ct
                            ON p.ConstraintTypeId = ct.Id
                            AND p.SysK = ct.SysK
                            AND ISNULL(ct.IsDeleted,0) <> 1
                        " + baseWhere + orderBy + " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY";

            #endregion

            int offset = (dto.Page - 1) * dto.PageSize;

            var listParams = parameters.Select(p => new SqlParameter(p.ParameterName, p.Value)).ToList();
            listParams.Add(new SqlParameter("@offset", offset));
            listParams.Add(new SqlParameter("@pageSize", dto.PageSize));

            var lst = await Db.Database.SqlQuery<StockPermissionQueryDto>(sql, listParams.ToArray()).ToListAsync();

            var data = lst.Select(p => new VoucherVM
            {
                PermId = p.id,
                No = p.No,
                Type = p.type == "اذن صرف" ? p.type.GetLocalized(Messages.ExchangePermission) : p.type.GetLocalized(Messages.ReceiptPermission),
                Way = p.Way.GetLocalized(p.WayEn),
                Date = p.date ?? DateTime.Now,
                StoreName = p.store_name,
                StoreResident = p.store_resident,
                BranchName = p.branch_name
            }).ToList();

            return PagedResponse<VoucherVM>.Create(data, dto.Page, dto.PageSize, totalCounts);
        }

        public async Task<VoucherDetailsVM> GetVoucherDetails(string voucherId)
        {
            var permission = await Db.tbl_stock_permissions
                .FirstOrDefaultAsync(p => p.Id == voucherId &&
                                          p.SysK == SysK &&
                                          p.IsDeleted != true);

            if (permission == null)
                throw new Exception(Messages.PermissionNotFound);

            var typeId = permission.ConstraintTypeId;
            List<ViewDetails> details;

            if (typeId == 12) // استهلاك
            {
                details = await Db.tbl_manufactoring_used_components
                    .Include(x => x.tbl_component)
                    .Where(p =>
                           p.ManufactoringId == permission.ConstraintRowId &&
                           p.SysK == SysK &&
                           p.IsDeleted != true &&
                           p.tbl_component.IsDeleted != true &&
                           p.tbl_component.SysK == SysK)
                    .Select(item => new ViewDetails
                    {
                        Barcode = item.tbl_component.Barcode,
                        ProductName = item.tbl_component.Name,
                        StockIn = 0,
                        StockOut = (double)item.Quantity
                    })
                    .ToListAsync();
            }
            else if (typeId == 13) // إنتاج
            {
                details = await Db.tbl_manufactoring_produced_components
                    .Include(x => x.tbl_component)
                    .Where(p =>
                           p.ManufactoringId == permission.ConstraintRowId &&
                           p.SysK == SysK &&
                           p.IsDeleted != true &&
                           p.tbl_component.IsDeleted != true &&
                           p.tbl_component.SysK == SysK)
                    .Select(item => new ViewDetails
                    {
                        Barcode = item.tbl_component.Barcode,
                        ProductName = item.tbl_component.Name,
                        StockIn = (double)item.Quantity,
                        StockOut = 0
                    })
                    .ToListAsync();
            }
            else
            {
                details = await Db.tbl_stock_permissions_info
                                  .Include("tbl_component.tbl_units")
                                  .Include("tbl_product.tbl_units")
                                  .Where(p =>
                                    p.stock_permission_id == voucherId &&
                                    p.SysK == SysK &&
                                    p.IsDeleted != true &&
                                    (
                                        (p.ItemId != null &&
                                         p.tbl_product.SysK == SysK &&
                                         p.tbl_product.IsDeleted != true &&
                                         p.tbl_product.tbl_units.SysK == SysK &&
                                         p.tbl_product.tbl_units.IsDeleted != true)

                                        ||

                                        (p.component_Id != null &&
                                         p.tbl_component.SysK == SysK &&
                                         p.tbl_component.IsDeleted != true &&
                                         p.tbl_component.tbl_units.SysK == SysK &&
                                         p.tbl_component.tbl_units.IsDeleted != true)
                                    ))
                                  .Select(item => new ViewDetails
                                  {
                                      Barcode = item.ItemId == null
                                          ? item.tbl_component.Barcode
                                          : item.tbl_product.Barcode,

                                      ProductName = item.ItemId == null
                                          ? item.tbl_component.Name
                                          : item.tbl_product.Name,

                                      StockIn = item.ItemId == null
                                          ? (item.stock_in ?? 0) /
                                            (double)item.tbl_component.tbl_units.QuantityFromParent.Value
                                          : (item.stock_in ?? 0) /
                                            (double)item.tbl_product.tbl_units.QuantityFromParent.Value,

                                      StockOut = item.ItemId == null
                                          ? (item.stock_out ?? 0) /
                                            (double)item.tbl_component.tbl_units.QuantityFromParent.Value
                                          : (item.stock_out ?? 0) /
                                            (double)item.tbl_product.tbl_units.QuantityFromParent.Value
                                  })
                                  .ToListAsync();
            }

            return new VoucherDetailsVM
            {
                Data = new StockPermissionsVM
                {
                    Date = permission.date?.ToLongDateString() ?? "",
                    Time = permission.date?.ToShortTimeString() ?? "",
                    No = permission.No ?? 0,
                    Type = permission.type,
                    Customer = permission.tbl_stores.store_resident,
                },
                Details = details
            };
        }
        #region Vouchers Report (Exchange & Receipt)
        public async Task<ReportDTO> GetVouchersReportAsync(
            VoucherSM sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new VoucherSM();

            bool isReceipt = sm.Type == VoucherType.Receipt;

            var fromDateText = sm.FromDate?.ToString("yyyy-MM-dd HH:mm") ?? (isArabic ? "الكل" : "All");
            var toDateText = sm.ToDate?.ToString("yyyy-MM-dd HH:mm") ?? (isArabic ? "الكل" : "All");

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var prevCulture = System.Threading.Thread.CurrentThread.CurrentUICulture;
            var targetCulture = new CultureInfo(isArabic ? "ar-EG" : "en-US");
            System.Threading.Thread.CurrentThread.CurrentUICulture = targetCulture;

            PagedResponse<VoucherVM> result;
            try
            {
                result = await GetVouchers(dto, sm, sortingDto);
            }
            finally
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = prevCulture;
            }

            var rows = result?.Data?.Select(x => new
            {
                x.No,
                x.Way,
                x.Type,
                Date = x.Date.ToString("dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture),
                x.StoreName,
                x.StoreResident,
                x.BranchName
            }).ToList();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string storeName = isArabic ? "كل المخازن" : "All Stores";
            if (!string.IsNullOrWhiteSpace(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(s => s.Id == sm.StoreId && s.SysK == SysK && s.IsDeleted != true);
                if (store != null)
                    storeName = store.store_name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "FromDate", fromDateText },
        { "ToDate", toDateText },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalCount", (rows?.Count ?? 0).ToString() }
    };

            string reportName = isReceipt
                ? (isArabic ? "ReceiptPermissionsReport_AR.rpt" : "ReceiptPermissionsReport_EN.rpt")
                : (isArabic ? "ExchangePermissionsReport_AR.rpt" : "ExchangePermissionsReport_EN.rpt");

            string reportTitle = isReceipt
                ? (isArabic ? "تقرير أذون الاستلام" : "Receipt Permissions Report")
                : (isArabic ? "تقرير أذون الصرف" : "Exchange Permissions Report");

            return new ReportDTO
            {
                ReportName = reportName,
                ReportTitle = reportTitle,
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
    }
}