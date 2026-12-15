using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickBusiness.Services;
using OneClickBusiness.Helpers;
using OneClickData.Extentions;
using System.Runtime.Remoting;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Data.SqlClient;
using OneClickBusiness.Sync;
using OneClickData.Models;
using OneClickBusiness.VM;
using System.Data.Entity;
using OneClickData;
using System.Linq;
using System.Data;
using System.Text;
using System;

namespace OneClickBusiness.Business
{
    public class InventoryBusiness : BaseService
    {
        SessionBusiness sessionBusiness;
        InventoryService inventoryService;

        Functions f;
        public InventoryBusiness(UnitOfWork uow) : base(uow)
        {
            f = new Functions(uow.CS);
            sessionBusiness = new SessionBusiness(uow);
            inventoryService = new InventoryService(uow);
        }

        public async Task<PagedResponse<StockItemVM, StockItemSummaryVM>> GetStockItemAsync(PaginationDTO dto, StockItemSM sm, SortingDto sortingDto = null)
        {
            if (dto == null) dto = new PaginationDTO();
            if (sm == null) sm = new StockItemSM();

            string storeName = Messages.AllStores;
            string branchName = Messages.AllBranches;

            int? effectiveBranchId = (sm.BranchId.HasValue && sm.BranchId.Value > 0) ? sm.BranchId : null;

            if (effectiveBranchId.HasValue)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(p => p.Id == effectiveBranchId.Value && p.SysK == SysK && p.IsDeleted != true);

                if (branch != null)
                    branchName = branch.branch_name;
            }

            if (!string.IsNullOrEmpty(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(p => p.Id == sm.StoreId && p.SysK == SysK && p.IsDeleted != true);

                if (store != null)
                    storeName = store.store_name;
            }

            string query = @"
    ;WITH OpenBalanceCTE AS (
        SELECT 
            ob.ProductId, 
            SUM(ob.Quantity) AS OpenQty
        FROM tbl_stock_open_balance ob
        LEFT JOIN tbl_stores st ON ob.StoreId = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
        WHERE ob.SysK = @SysK 
          AND ISNULL(ob.IsDeleted, 0) <> 1 
          AND (@StoreId IS NULL OR ob.StoreId = @StoreId)
          AND (@BranchId IS NULL OR st.branch_id = @BranchId)
        GROUP BY ob.ProductId
    )

    SELECT 
        p.Id,
        p.No,
        p.Barcode,
        p.Name AS ItemName,
        u.Name AS UnitName,
        ROUND(ISNULL(ob.OpenQty, 0), 3) AS OpenBalance,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_in ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 4) AS StockIn,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_out ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 4) AS StockOut,
        ROUND(ISNULL(ob.OpenQty, 0) + (
            ISNULL(SUM(CASE 
                WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                 AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                THEN spi.stock_in ELSE 0 END), 0) -
            ISNULL(SUM(CASE 
                WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                 AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                THEN spi.stock_out ELSE 0 END), 0)
        ) / NULLIF(u.QuantityFromParent, 0), 4) AS Balance
    FROM tbl_product AS p
    LEFT JOIN tbl_units AS u ON p.UnitId = u.Id AND u.SysK = @SysK AND ISNULL(u.IsDeleted, 0) <> 1
    LEFT JOIN OpenBalanceCTE ob ON ob.ProductId = p.Id
    LEFT JOIN tbl_stock_permissions_info AS spi ON spi.ItemId = p.Id AND spi.SysK = @SysK AND ISNULL(spi.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stock_permissions AS sp ON sp.Id = spi.stock_permission_id AND sp.SysK = @SysK AND ISNULL(sp.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stores AS st ON sp.store_id = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
    WHERE ISNULL(p.Deleted, 0) <> 1 
      AND p.StockTypeIndex = 0 
      AND p.SysK = @SysK
      AND (@FromNum IS NULL OR p.No >= @FromNum)
      AND (@ToNum IS NULL OR p.No <= @ToNum)
      AND (@Search IS NULL OR (p.Barcode LIKE '%' + @Search + '%' OR p.Name LIKE N'%' + @Search + '%'))
    GROUP BY p.Id, p.No, p.Barcode, p.Name, u.Name, u.QuantityFromParent, ob.OpenQty
    ";

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@SysK", SysK),
        new SqlParameter("@BranchId", effectiveBranchId.HasValue ? (object)effectiveBranchId.Value : DBNull.Value),
        new SqlParameter("@StoreId", string.IsNullOrEmpty(sm.StoreId) ? (object)DBNull.Value : sm.StoreId),
        new SqlParameter("@FromNum", sm.FromNum ?? (object)DBNull.Value),
        new SqlParameter("@ToNum", sm.ToNum ?? (object)DBNull.Value),
        new SqlParameter("@Search", string.IsNullOrEmpty(dto.Search) ? (object)DBNull.Value : dto.Search)
    };

            DataTable dDb = f.GetDataTable(query, parameters);

            List<StockItemVM> data = new List<StockItemVM>();
            foreach (DataRow item in dDb.Rows)
            {
                StockItemVM li = new StockItemVM()
                {
                    Id = item["Id"].ToString(),
                    No = item["No"].ToNullableInt(),
                    Barcode = item["Barcode"].ToNullableString(),
                    ProductName = item["ItemName"].ToNullableString(),
                    UnitName = item["UnitName"].ToNullableString(),
                    OpenBalance = item["OpenBalance"] == DBNull.Value ? 0 : Convert.ToDecimal(item["OpenBalance"].ToString()),
                    StockIn = item["StockIn"] == DBNull.Value ? 0 : Convert.ToDecimal(item["StockIn"].ToString()),
                    StockOut = item["StockOut"] == DBNull.Value ? 0 : Convert.ToDecimal(item["StockOut"].ToString()),
                    Balance = item["Balance"] == DBNull.Value ? 0 : Convert.ToDecimal(item["Balance"].ToString()),
                    StoreName = storeName,
                    BranchName = branchName
                };
                data.Add(li);
            }

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.No).ToList() : data.OrderByDescending(x => x.No).ToList();
                }
                else if (sortingDto.ColumnName.Equals("ProductName", StringComparison.OrdinalIgnoreCase))
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.ProductName).ToList() : data.OrderByDescending(x => x.ProductName).ToList();
                }
                else if (sortingDto.ColumnName.Equals("Balance", StringComparison.OrdinalIgnoreCase))
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.Balance).ToList() : data.OrderByDescending(x => x.Balance).ToList();
                }
                else
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.No).ToList() : data.OrderByDescending(x => x.No).ToList();
                }
            }
            else
            {
                data = data.OrderByDescending(x => x.No).ToList();
            }

            decimal totalBalance = data.Sum(x => x.Balance ?? 0);
            int totalCounts = data.Count;

            var pagedList = data
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var summary = new StockItemSummaryVM
            {
                TotalBalance = totalBalance
            };

            f.InsertIntoLog("tbl_product", " سجل رصيد الصنف", "عرض", "عرض سجل رصيد الصنف", null, null, null, UserId, SessionId, SysK);

            return PagedResponse<StockItemVM, StockItemSummaryVM>
                .Create(pagedList, dto.Page, dto.PageSize, totalCounts, summary);
        }

        public async Task<PagedResponse<StockComponentVM, StockItemSummaryVM>> GetStockComponentAsync(PaginationDTO dto, StockComponentSM sm, SortingDto sortingDto = null)
        {
            if (dto == null) dto = new PaginationDTO();
            if (sm == null) sm = new StockComponentSM();

            if (dto.Page <= 0) dto.Page = 1;
            if (dto.PageSize <= 0) dto.PageSize = 10;

            string storeName = Messages.AllStores;
            string branchName = Messages.AllBranches;

            int? effectiveBranchId = (sm.BranchId.HasValue && sm.BranchId.Value > 0) ? sm.BranchId : null;

            if (effectiveBranchId.HasValue && effectiveBranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(p => p.Id == effectiveBranchId.Value && p.SysK == SysK && p.IsDeleted != true);

                if (branch != null)
                    branchName = branch.branch_name;
            }

            if (!string.IsNullOrEmpty(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(p => p.Id == sm.StoreId && p.SysK == SysK && p.IsDeleted != true);

                if (store != null)
                    storeName = store.store_name;
            }

            string query = @"
    ;WITH OpenBalanceCTE AS (
        SELECT 
            ob.ComponentId,
            SUM(ob.Quantity) AS OpenQty
        FROM tbl_stock_open_balance ob
        LEFT JOIN tbl_stores st ON ob.StoreId = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
        WHERE ob.SysK = @SysK 
          AND ISNULL(ob.IsDeleted, 0) <> 1 
          AND (@StoreId IS NULL OR ob.StoreId = @StoreId)
          AND (@BranchId IS NULL OR st.branch_id = @BranchId)
        GROUP BY ob.ComponentId
    )

    SELECT 
        p.Id,
        p.Barcode,
        p.No,
        p.Name AS ItemName,
        u.Name AS UnitName,
        p.UnitId,
        cc.Name AS CategoryName,
        ROUND(ISNULL(ob.OpenQty, 0), 3) AS OpenBalance,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_in ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 3) AS StockIn,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_out ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 3) AS StockOut,
        ROUND(ISNULL(ob.OpenQty, 0) + (
            ISNULL(SUM(CASE 
                WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                 AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                THEN spi.stock_in ELSE 0 END), 0)
            - ISNULL(SUM(CASE 
                WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                 AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                THEN spi.stock_out ELSE 0 END), 0)
        ) / NULLIF(u.QuantityFromParent, 0), 3) AS Balance
    FROM tbl_component AS p
    LEFT JOIN tbl_units AS u ON p.UnitId = u.Id AND u.SysK = @SysK AND ISNULL(u.IsDeleted, 0) <> 1
    LEFT JOIN OpenBalanceCTE ob ON ob.ComponentId = p.Id
    LEFT JOIN tbl_ComponentCategories AS cc ON p.CategoryId = cc.Id AND cc.SysK = @SysK AND ISNULL(cc.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stock_permissions_info AS spi ON spi.component_Id = p.Id AND spi.SysK = @SysK AND ISNULL(spi.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stock_permissions AS sp ON sp.Id = spi.stock_permission_id AND sp.SysK = @SysK AND ISNULL(sp.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stores AS st ON sp.store_id = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
    WHERE ISNULL(p.IsDeleted, 0) <> 1 
      AND p.SysK = @SysK
      AND (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
      AND (@FromNum IS NULL OR p.No >= @FromNum)
      AND (@ToNum IS NULL OR p.No <= @ToNum)
      AND (@Search IS NULL OR (
          p.Barcode LIKE '%' + @Search + '%' 
          OR p.Name LIKE N'%' + @Search + '%' 
          OR cc.Name LIKE N'%' + @Search + '%'
      ))
    GROUP BY p.Id, p.Barcode, p.No, p.UnitId, p.Name, u.Name, u.QuantityFromParent, cc.Name, ob.OpenQty
    ";

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@SysK", SysK),
        new SqlParameter("@BranchId", (effectiveBranchId.HasValue && effectiveBranchId.Value > 0) ? (object)effectiveBranchId.Value : DBNull.Value),
        new SqlParameter("@StoreId", string.IsNullOrEmpty(sm.StoreId) ? (object)DBNull.Value : sm.StoreId),
        new SqlParameter("@CategoryId", string.IsNullOrEmpty(sm.ComponentCategoryId) ? (object)DBNull.Value : sm.ComponentCategoryId),
        new SqlParameter("@FromNum", sm.FromNum ?? (object)DBNull.Value),
        new SqlParameter("@ToNum", sm.ToNum ?? (object)DBNull.Value),
        new SqlParameter("@Search", string.IsNullOrEmpty(dto.Search) ? (object)DBNull.Value : dto.Search)
    };

            DataTable dDb = f.GetDataTable(query, parameters);
            List<StockComponentVM> list = new List<StockComponentVM>();

            foreach (DataRow item in dDb.Rows)
            {
                var li = new StockComponentVM()
                {
                    Id = item["Id"].ToNullableString(),
                    No = item["No"].ToNullableInt(),
                    Barcode = item["Barcode"].ToNullableString(),
                    ComponentName = item["ItemName"].ToNullableString(),
                    UnitName = item["UnitName"].ToNullableString(),
                    UnitId = item["UnitId"].ToNullableString(),
                    CategoryName = item["CategoryName"].ToNullableString(),
                    OpenBalance = item["OpenBalance"].ToDecimal(),
                    StockIn = item["StockIn"].ToDecimal(),
                    StockOut = item["StockOut"].ToDecimal(),
                    Balance = item["Balance"].ToDecimal(),
                    StoreName = storeName,
                    BranchName = branchName
                };
                list.Add(li);
            }

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    list = sortingDto.Dir ? list.OrderBy(x => x.No).ToList() : list.OrderByDescending(x => x.No).ToList();
                }
                else if (sortingDto.ColumnName.Equals("ComponentName", StringComparison.OrdinalIgnoreCase))
                {
                    list = sortingDto.Dir ? list.OrderBy(x => x.ComponentName).ToList() : list.OrderByDescending(x => x.ComponentName).ToList();
                }
                else if (sortingDto.ColumnName.Equals("CategoryName", StringComparison.OrdinalIgnoreCase))
                {
                    list = sortingDto.Dir ? list.OrderBy(x => x.CategoryName).ToList() : list.OrderByDescending(x => x.CategoryName).ToList();
                }
                else if (sortingDto.ColumnName.Equals("Balance", StringComparison.OrdinalIgnoreCase))
                {
                    list = sortingDto.Dir ? list.OrderBy(x => x.Balance).ToList() : list.OrderByDescending(x => x.Balance).ToList();
                }
                else
                {
                    list = sortingDto.Dir ? list.OrderBy(x => x.No).ToList() : list.OrderByDescending(x => x.No).ToList();
                }
            }
            else
            {
                list = list.OrderByDescending(x => x.No).ToList();
            }

            int totalCounts = list.Count;
            decimal totalBalance = list.Sum(x => x.Balance ?? 0);

            var pagedList = list
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var summary = new StockItemSummaryVM
            {
                TotalBalance = totalBalance
            };

            f.InsertIntoLog("tbl_component", " سجل رصيد خامة", "عرض", "عرض سجل رصيد خامة", null, null, null, UserId, SessionId, SysK);

            return PagedResponse<StockComponentVM, StockItemSummaryVM>
                .Create(pagedList, dto.Page, dto.PageSize, totalCounts, summary);
        }
        #region Stock Component Report
        public async Task<ReportDTO> GetStockComponentReportAsync(
            StockComponentSM sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new StockComponentSM();

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetStockComponentAsync(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<StockComponentVM>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(p => p.Id == sm.BranchId.Value && p.SysK == SysK && p.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string storeName = isArabic ? "كل المخازن" : "All Stores";
            if (!string.IsNullOrWhiteSpace(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(p => p.Id == sm.StoreId && p.SysK == SysK && p.IsDeleted != true);
                if (store != null)
                    storeName = store.store_name;
            }

            string categoryName = isArabic ? "كل الأقسام" : "All Categories";
            if (!string.IsNullOrWhiteSpace(sm.ComponentCategoryId))
            {
                var category = await Db.tbl_ComponentCategories
                    .FirstOrDefaultAsync(c => c.Id == sm.ComponentCategoryId && c.SysK == SysK && c.IsDeleted != true);
                if (category != null)
                    categoryName = category.Name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "CategoryName", categoryName },
        { "FromNum", sm.FromNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "ToNum", sm.ToNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalBalance", (result?.Summary?.TotalBalance ?? 0m).ToString("0.###") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "StockComponentReport_AR.rpt" : "StockComponentReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير رصيد الخامات" : "Stock Components Balance Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
        public async Task<PagedResponse<StoreBalanceVM, StoreBalanceSummaryVM>> GetStoreBalanceAsync(PaginationDTO dto, StoreBalanceSM sm, SortingDto sortingDto = null)
        {
            if (dto == null) dto = new PaginationDTO();
            if (sm == null) sm = new StoreBalanceSM();

            if (dto.Page <= 0) dto.Page = 1;
            if (dto.PageSize <= 0) dto.PageSize = 10;

            string storeName = Messages.AllStores;
            string branchName = Messages.AllBranches;

            int? effectiveBranchId = (sm.BranchId.HasValue && sm.BranchId.Value > 0) ? sm.BranchId : null;

            if (effectiveBranchId.HasValue)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(p => p.Id == effectiveBranchId.Value && p.SysK == SysK && p.IsDeleted != true);

                if (branch != null)
                    branchName = branch.branch_name;
            }

            if (!string.IsNullOrEmpty(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(p => p.Id == sm.StoreId && p.SysK == SysK && p.IsDeleted != true);

                if (store != null)
                    storeName = store.store_name;
            }

            string cte = @"
    ;WITH OpenBalanceCTE AS (
        SELECT 
            ob.ProductId AS EntityId, 
            SUM(ob.Quantity) AS OpenQty
        FROM tbl_stock_open_balance ob
        LEFT JOIN tbl_stores st ON ob.StoreId = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
        WHERE ob.SysK = @SysK 
          AND ISNULL(ob.IsDeleted, 0) <> 1 
          AND (@StoreId IS NULL OR ob.StoreId = @StoreId)
          AND (@BranchId IS NULL OR st.branch_id = @BranchId)
        GROUP BY ob.ProductId

        UNION ALL

        SELECT 
            ob.ComponentId AS EntityId, 
            SUM(ob.Quantity) AS OpenQty
        FROM tbl_stock_open_balance ob
        LEFT JOIN tbl_stores st ON ob.StoreId = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
        WHERE ob.SysK = @SysK 
          AND ISNULL(ob.IsDeleted, 0) <> 1 
          AND (@StoreId IS NULL OR ob.StoreId = @StoreId)
          AND (@BranchId IS NULL OR st.branch_id = @BranchId)
        GROUP BY ob.ComponentId
    )";

            string itemsQuery = @"
    SELECT 
        p.Id,
        p.No,
        p.Barcode,
        p.Name AS ItemName,
        NULL AS ComponentName,
        u.Id AS UnitId,
        u.ParentUnitId,
        u.QuantityFromParent,
        u.Name AS UnitName,
        p.MinQuantity,
        ROUND(ISNULL(ob.OpenQty, 0), 3) AS OpenBalance,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_in ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 3) AS StockIn,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_out ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 3) AS StockOut,
        ROUND(
            ISNULL(ob.OpenQty, 0) +
            (
                ISNULL(SUM(CASE 
                    WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                     AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                    THEN spi.stock_in ELSE 0 END), 0) 
                - ISNULL(SUM(CASE 
                    WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                     AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                    THEN spi.stock_out ELSE 0 END), 0)
            ) / NULLIF(u.QuantityFromParent, 0)
        , 3) AS Balance,
        0 AS TypeIndex
    FROM tbl_product p
    LEFT JOIN tbl_units u ON p.UnitId = u.Id AND u.SysK = p.SysK AND ISNULL(u.IsDeleted, 0) <> 1
    LEFT JOIN OpenBalanceCTE ob ON ob.EntityId = p.Id
    LEFT JOIN tbl_stock_permissions_info spi ON spi.ItemId = p.Id AND spi.SysK = p.SysK AND ISNULL(spi.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stock_permissions sp ON sp.Id = spi.stock_permission_id AND sp.SysK = p.SysK AND ISNULL(sp.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stores st ON sp.store_id = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
    WHERE ISNULL(p.Deleted, 0) <> 1 
      AND p.StockTypeIndex = 0 
      AND p.SysK = @SysK
      AND (@Search IS NULL OR (p.Barcode LIKE '%' + @Search + '%' OR p.Name LIKE N'%' + @Search + '%'))
    GROUP BY p.Id, p.No, p.Barcode, p.Name, u.Id, u.Name, u.ParentUnitId, u.QuantityFromParent, p.MinQuantity, ob.OpenQty
    ";

            string componentsQuery = @"
    SELECT 
        c.Id,
        c.No,
        c.Barcode,
        NULL AS ItemName,
        c.Name AS ComponentName,
        u.Id AS UnitId,
        u.ParentUnitId,
        u.QuantityFromParent,
        u.Name AS UnitName,
        c.MinQuantity,
        ROUND(ISNULL(ob.OpenQty, 0), 3) AS OpenBalance,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_in ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 3) AS StockIn,
        ROUND(ISNULL(SUM(CASE 
            WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
             AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
            THEN spi.stock_out ELSE 0 END), 0) / NULLIF(u.QuantityFromParent, 0), 3) AS StockOut,
        ROUND(
            ISNULL(ob.OpenQty, 0) +
            (
                ISNULL(SUM(CASE 
                    WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                     AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                    THEN spi.stock_in ELSE 0 END), 0)
                -
                ISNULL(SUM(CASE 
                    WHEN (@StoreId IS NULL OR sp.store_id = @StoreId) 
                     AND (@BranchId IS NULL OR st.branch_id = @BranchId) 
                    THEN spi.stock_out ELSE 0 END), 0)
            ) / NULLIF(u.QuantityFromParent, 0)
        , 3) AS Balance,
        1 AS TypeIndex
    FROM tbl_component c
    LEFT JOIN tbl_units u ON c.UnitId = u.Id AND u.SysK = @SysK AND ISNULL(u.IsDeleted, 0) <> 1
    LEFT JOIN OpenBalanceCTE ob ON ob.EntityId = c.Id
    LEFT JOIN tbl_stock_permissions_info spi ON spi.component_Id = c.Id AND spi.SysK = c.SysK AND ISNULL(spi.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stock_permissions sp ON sp.Id = spi.stock_permission_id AND sp.SysK = c.SysK AND ISNULL(sp.IsDeleted, 0) <> 1
    LEFT JOIN tbl_stores st ON sp.store_id = st.Id AND st.SysK = @SysK AND ISNULL(st.IsDeleted, 0) <> 1
    WHERE ISNULL(c.IsDeleted, 0) <> 1
      AND c.SysK = @SysK
      AND (@Search IS NULL OR (c.Barcode LIKE '%' + @Search + '%' OR c.Name LIKE N'%' + @Search + '%'))
    GROUP BY c.Id, c.No, c.Barcode, c.Name, u.Id, u.Name, u.ParentUnitId, u.QuantityFromParent, c.MinQuantity, ob.OpenQty
    ";

            string finalSql = "";
            if (sm.Type == 1)
            {
                finalSql = cte + itemsQuery;
            }
            else if (sm.Type == 2)
            {
                finalSql = cte + componentsQuery;
            }
            else
            {
                finalSql = cte + itemsQuery + " UNION ALL " + componentsQuery;
            }

            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@SysK", SysK),
        new SqlParameter("@BranchId", effectiveBranchId.HasValue ? (object)effectiveBranchId.Value : DBNull.Value),
        new SqlParameter("@StoreId", string.IsNullOrEmpty(sm.StoreId) ? (object)DBNull.Value : sm.StoreId),
        new SqlParameter("@Search", string.IsNullOrEmpty(dto.Search) ? (object)DBNull.Value : dto.Search)
    };

            DataTable dDb = f.GetDataTable(finalSql, parameters);
            List<StoreBalanceVM> data = new List<StoreBalanceVM>();

            foreach (DataRow item in dDb.Rows)
            {
                var li = new StoreBalanceVM
                {
                    Id = item["Id"].ToString(),
                    No = item["No"] == DBNull.Value ? (int?)null : Convert.ToInt32(item["No"]),
                    Barcode = item["Barcode"].ToString(),
                    ProductName = item["ItemName"]?.ToString(),
                    ComponentName = item["ComponentName"]?.ToString(),
                    UnitId = item["UnitId"]?.ToString(),
                    ParentUnitId = item["ParentUnitId"]?.ToString(),
                    QuantityFromParent = item["QuantityFromParent"] != DBNull.Value ? Convert.ToDecimal(item["QuantityFromParent"]) : 1,
                    UnitName = item["UnitName"]?.ToString(),
                    MinQuantity = item["MinQuantity"] != DBNull.Value ? Convert.ToDecimal(item["MinQuantity"]) : 0,
                    OpenBalance = item["OpenBalance"] != DBNull.Value ? Convert.ToDecimal(item["OpenBalance"]) : 0,
                    StockIn = item["StockIn"] != DBNull.Value ? Convert.ToDecimal(item["StockIn"]) : 0,
                    StockOut = item["StockOut"] != DBNull.Value ? Convert.ToDecimal(item["StockOut"]) : 0,
                    Balance = item["Balance"] != DBNull.Value ? Convert.ToDecimal(item["Balance"]) : 0,
                    StoreName = storeName,
                    BranchName = branchName
                };
                data.Add(li);
            }

            if (sm.ShowMinQuantityOnly)
            {
                data = data.Where(x => (x.Balance ?? 0) <= (x.MinQuantity ?? 0)).ToList();
            }
            if (!sm.ShowZeroBalance)
            {
                data = data.Where(x => (x.Balance ?? 0) > 0).ToList();
            }

            var units = Db.tbl_units.Where(u => u.IsDeleted != true && u.SysK == SysK).ToList();
            var unitsDict = units.ToDictionary(u => u.Id, u => new { u.Name, u.ParentUnitId, u.QuantityFromParent });

            foreach (var item in data)
            {
                if (item.Balance == null || string.IsNullOrEmpty(item.UnitId)) continue;
                if (!unitsDict.ContainsKey(item.UnitId)) continue;

                var unit = unitsDict[item.UnitId];
                decimal balance = item.Balance.Value;
                decimal quantityPerUnit = (unit.QuantityFromParent ?? 0) > 0 ? unit.QuantityFromParent.Value : 1;
                string mainUnitName = unit.Name;
                string subUnitName = mainUnitName;

                if (!string.IsNullOrEmpty(unit.ParentUnitId) && unitsDict.ContainsKey(unit.ParentUnitId))
                    subUnitName = unitsDict[unit.ParentUnitId].Name;

                decimal fullUnits = Math.Truncate(balance);
                decimal subUnits = Math.Round((balance - fullUnits) * quantityPerUnit, 0);

                if (Math.Abs(balance) < 1)
                {
                    fullUnits = 0;
                    subUnits = Math.Round(balance * quantityPerUnit, 0);
                }

                if (fullUnits != 0 && subUnits != 0)
                    item.FormattedBalance = $"{fullUnits} {mainUnitName} {Messages.Or} {subUnits:G29} {subUnitName}";
                else if (fullUnits != 0)
                    item.FormattedBalance = $"{fullUnits} {mainUnitName}";
                else
                    item.FormattedBalance = $"{subUnits:G29} {subUnitName}";
            }

            // 🌟 تطبيق الترتيب الديناميكي أو الافتراضي
            if (sortingDto != null && !string.IsNullOrWhiteSpace(sortingDto.ColumnName))
            {
                if (sortingDto.ColumnName.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.No).ToList() : data.OrderByDescending(x => x.No).ToList();
                }
                else if (sortingDto.ColumnName.Equals("ProductName", StringComparison.OrdinalIgnoreCase))
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.ProductName ?? x.ComponentName).ToList() : data.OrderByDescending(x => x.ProductName ?? x.ComponentName).ToList();
                }
                else if (sortingDto.ColumnName.Equals("Balance", StringComparison.OrdinalIgnoreCase))
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.Balance).ToList() : data.OrderByDescending(x => x.Balance).ToList();
                }
                else
                {
                    data = sortingDto.Dir ? data.OrderBy(x => x.No).ToList() : data.OrderByDescending(x => x.No).ToList();
                }
            }
            else
            {
                data = data.OrderByDescending(x => x.No).ToList();
            }

            decimal totalBalance = data.Sum(x => x.Balance ?? 0);
            int totalCounts = data.Count;

            var pagedList = data
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var summary = new StoreBalanceSummaryVM { CurrentBalance = totalBalance };

            f.InsertIntoLog("tbl_product", " سجل رصيد الصنف", "عرض", "عرض سجل رصيد الصنف", null, null, null, UserId, SessionId, SysK);

            return PagedResponse<StoreBalanceVM, StoreBalanceSummaryVM>.Create(pagedList, dto.Page, dto.PageSize, totalCounts, summary);
        }

        #region StoreValue

        //public async Task<PagedResponse<StoreValueVM, StoreValueSummaryVM>> GetStoreValue(PaginationDTO dto, StoreValueSM sm)
        //{
        //    if (dto == null)
        //        dto = new PaginationDTO();
        //    if (sm == null)
        //        sm = new StoreValueSM();

        //    sm.BeforeDate = sm.BeforeDate ?? DateTime.Now;
        //    List<StoreValueVM> storeValue = new List<StoreValueVM>();

        //    var storeName = await Db.tbl_stores?.Where(s => s.Id == sm.StoreId && s.SysK == SysK && s.IsDeleted != true).Select(p => p.store_name).FirstOrDefaultAsync();
        //    if (string.IsNullOrEmpty(storeName))
        //        throw new NotFoundException(Messages.StoreNotFound);

        //    decimal BegainTotal = 0;
        //    decimal EndTotal = 0;
        //    int Count = 0;

        //    #region Show Component

        //    if (sm.Type == 3 || sm.Type == 2)
        //    {

        //        var components = await Db.tbl_component
        //            .AsNoTracking()
        //            .Where(p => p.SysK == SysK && p.IsDeleted != true && (string.IsNullOrEmpty(dto.Search) || p.Name.Contains(dto.Search)))
        //            .OrderBy(p => p.No)
        //            .Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                Name = x.Name ?? "",
        //                x.UnitId,
        //                UnitFactor = x.tbl_units.QuantityFromParent ?? 1,
        //                DefaultPrice = x.PurchasePrice ?? 0

        //            })
        //            .ToListAsync();

        //        var compIds = components.Select(c => c.Id).ToList();

        //        // 🔹 reuse functions
        //        var openDict = await inventoryService.GetOpenBalancesAsync(compIds, false, sm.StoreId);
        //        var movDict = await inventoryService.GetMovementsAsync(compIds, (DateTime)sm.BeforeDate, false, sm.StoreId);
        //        var priceDict = await inventoryService.GetLastPricesAsync(compIds, (DateTime)sm.BeforeDate, null, false);

        //        // 🔹 الحساب
        //        var result = components.Select(c =>
        //        {

        //            var balance = (openDict.TryGetValue(c.Id, out var open) ? open : 0) + ((movDict.TryGetValue(c.Id, out var mov) ? mov.InQty - mov.OutQty : 0) / c.UnitFactor);

        //            var price = priceDict.ContainsKey(c.Id) && priceDict[c.Id] != null ? (priceDict[c.Id].UnitPrice ?? 0) : c.DefaultPrice;

        //            BegainTotal += balance * price;
        //            EndTotal += balance * price;

        //            storeValue.Add(new StoreValueVM
        //            {
        //                No = c.No,
        //                Name = c.Name,
        //                StoreName = storeName,
        //                Balance = balance,
        //                PurchasePrice = price,
        //                Total = balance * price,
        //                Type = Messages.Material
        //            });
        //            return new StoreValueVM
        //            {
        //                No = c.No,
        //                Name = c.Name,
        //                StoreName = storeName,
        //                Balance = balance,
        //                PurchasePrice = price,
        //                Total = balance * price,
        //                Type = Messages.Material
        //            };


        //        }).ToList();
        //        Count += result.Count;
        //    }

        //    #endregion

        //    #region Show Product

        //    if (sm.Type == 1 || sm.Type == 3)
        //    {

        //        var products = await Db.tbl_product
        //            .AsNoTracking()
        //            .Where(p => p.SysK == SysK && p.IsDeleted != true && p.Deleted != true && p.StockTypeIndex == 0 && (string.IsNullOrEmpty(dto.Search) || p.Name.Contains(dto.Search)))
        //            .OrderBy(p => p.No)
        //            .Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                Name = x.Name ?? "",
        //                x.UnitId,
        //                UnitFactor = x.tbl_units.QuantityFromParent ?? 1,
        //                DefaultPrice = x.PurchasePrice ?? 0
        //            })
        //            .ToListAsync();

        //        var prodIds = products.Select(c => c.Id).ToList();

        //        var openDict = await inventoryService.GetOpenBalancesAsync(prodIds, true, sm.StoreId);
        //        var movDict = await inventoryService.GetMovementsAsync(prodIds, (DateTime)sm.BeforeDate, true, sm.StoreId);
        //        var priceDict = await inventoryService.GetLastPricesAsync(prodIds, (DateTime)sm.BeforeDate, null, true);

        //        // 🔹 الحساب
        //        var result = products.Select(p =>
        //        {
        //            var balance =
        //                (openDict.TryGetValue(p.Id, out var open) ? open : 0)
        //                + ((movDict.TryGetValue(p.Id, out var mov) ? mov.InQty - mov.OutQty : 0) / p.UnitFactor);

        //            var price = priceDict.ContainsKey(p.Id)
        //                ? (priceDict[p.Id]?.UnitPrice ?? 0)
        //                : p.DefaultPrice;

        //            BegainTotal += balance * price;
        //            EndTotal += balance * price;
        //            storeValue.Add(new StoreValueVM
        //            {
        //                No = p.No,
        //                Name = p.Name,
        //                StoreName = storeName,
        //                Balance = balance,
        //                PurchasePrice = price,
        //                Total = balance * price,
        //                Type = Messages.Item
        //            });
        //            return new StoreValueVM
        //            {
        //                No = p.No,
        //                Name = p.Name,
        //                StoreName = storeName,
        //                Balance = balance,
        //                PurchasePrice = price,
        //                Total = balance * price,
        //                Type = Messages.Item
        //            };
        //        }).ToList();
        //        Count += result.Count;
        //    }
        //    #endregion

        //    var pagedData = storeValue
        //    .Skip((dto.Page - 1) * dto.PageSize)
        //    .Take(dto.PageSize)
        //    .ToList();
        //    var begainTotal = BegainTotal.removeZeros().ToString();
        //    var endTotal = EndTotal.removeZeros().ToString();
        //    var totalCounts = Count;

        //    var summary = new StoreValueSummaryVM
        //    {
        //        BegainTotal = begainTotal,
        //        EndTotal = endTotal,
        //        Count = totalCounts

        //    };

        //    return PagedResponse<StoreValueVM, StoreValueSummaryVM>.Create(pagedData, dto.Page, dto.PageSize, totalCounts, summary);
        //}

        public async Task<PagedResponse<StoreValueVM, StoreValueSummaryVM>> GetStoreValue(PaginationDTO dto, StoreValueSM sm)
        {
            if (dto == null) dto = new PaginationDTO();
            if (sm == null) sm = new StoreValueSM();

            DateTime beforeDate = sm.BeforeDate ?? DateTime.Now;
            List<StoreValueVM> storeValue = new List<StoreValueVM>();

            // 1. تحديد الفرع الفعال وسياسة التقييم المحاسبية الخاصة به
            int? effectiveBranchId = (sm.BranchId.HasValue && sm.BranchId.Value > 0) ? sm.BranchId : null;
            int policyBranchId = effectiveBranchId ?? (BranchId > 0 ? BranchId ?? 1 : 1);

            var branchInfo = await Db.tbl_branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == policyBranchId && b.SysK == SysK && b.IsDeleted != true);

            // 0 = آخر سعر شراء | 1 = المتوسط المرجح | 2 = FIFO | 3 = LIFO
            int costMethod = sm.UseLastPurchasePrice ? 0 : await GetBranchCostMethodAsync(policyBranchId);

            string branchName = Messages.AllBranches;
            if (effectiveBranchId.HasValue && branchInfo != null)
            {
                branchName = branchInfo.branch_name;
            }

            // 2. تحديد المخزن الفعال
            string effectiveStoreId = !string.IsNullOrEmpty(sm.StoreId) ? sm.StoreId : null;
            string storeName = Messages.AllStores;

            if (!string.IsNullOrEmpty(effectiveStoreId))
            {
                var store = await Db.tbl_stores
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == effectiveStoreId && s.SysK == SysK && s.IsDeleted != true);
                if (store != null)
                    storeName = store.store_name;
            }

            // 3. جلب كافة فواتير الشراء على مستوى الشركة (المخزن الرئيسي وكل الفروع) حتى تاريخ الجرد
            var allPurchases = await (from t in Db.tbl_Purchase_Bill_Transactions.AsNoTracking()
                                      join b in Db.tbl_purchase_bills.AsNoTracking() on t.Bill_Id equals b.Id
                                      join u in Db.tbl_units.AsNoTracking() on t.UnitId equals u.Id into uGroup
                                      from unit in uGroup.DefaultIfEmpty()
                                      where b.SysK == SysK
                                         && t.SysK == SysK
                                         && b.IsDeleted != true
                                         && t.IsDeleted != true
                                         && b.Is_Refund != true
                                         && b.Date <= beforeDate
                                      select new PurchaseBatchInfo
                                      {
                                          StockId = (t.Component_Id != null && t.Component_Id != "") ? t.Component_Id : t.ItemId,
                                          BillDate = b.Date,
                                          QtyInParentUnit = (t.Quantity ?? 0m) * (unit != null ? (unit.QuantityFromParent ?? 1m) : 1m),
                                          TotalCost = t.TotalPrice ?? 0m
                                      })
                                      .Where(x => x.QtyInParentUnit > 0)
                                      .ToListAsync();

            var purchasesLookup = allPurchases
                .GroupBy(x => x.StockId)
                .ToDictionary(g => g.Key, g => g.ToList());

            decimal BegainTotal = 0;
            decimal EndTotal = 0;
            int Count = 0;
            int itemCount = 0;
            int componentCount = 0;
            decimal itemsStoreTotal = 0;
            decimal componentsStoreTotal = 0;

            #region Show Component (خامات الريسبي والمخزن)
            if (sm.Type == 3 || sm.Type == 2)
            {
                var components = await Db.tbl_component
                    .AsNoTracking()
                    .Where(p => p.SysK == SysK && p.IsDeleted != true && (string.IsNullOrEmpty(dto.Search) || p.Name.Contains(dto.Search)))
                    .OrderBy(p => p.No)
                    .Select(x => new
                    {
                        x.Id,
                        x.No,
                        Name = x.Name ?? "",
                        UnitFactor = x.tbl_units.QuantityFromParent ?? 1m,
                        DefaultPrice = x.PurchasePrice ?? 0m
                    })
                    .ToListAsync();

                var compIds = components.Select(c => c.Id).ToList();
                componentCount = compIds.Count;

                var openDict = await inventoryService.GetOpenBalancesAsync(compIds, false, effectiveStoreId, effectiveBranchId);
                var movDict = await inventoryService.GetMovementsAsync(compIds, beforeDate, false, effectiveStoreId, effectiveBranchId);

                foreach (var c in components)
                {
                    decimal factor = c.UnitFactor <= 0 ? 1m : c.UnitFactor;
                    decimal open = openDict.TryGetValue(c.Id, out var o) ? o : 0m;
                    decimal inQty = movDict.TryGetValue(c.Id, out var m) ? m.InQty : 0m;
                    decimal outQty = movDict.TryGetValue(c.Id, out var mo) ? mo.OutQty : 0m;

                    decimal balance = open + ((inQty - outQty) / factor);
                    decimal balanceInParentUnit = balance * factor;

                    purchasesLookup.TryGetValue(c.Id, out var stockPurchases);

                    decimal total = CalculateRemainingStockValue(
                        balanceInParentUnit,
                        c.DefaultPrice / factor,
                        stockPurchases,
                        costMethod
                    );

                    decimal displayUnitPrice = balance != 0 ? Math.Round(total / balance, 4) : c.DefaultPrice;

                    BegainTotal += total;
                    EndTotal += total;
                    componentsStoreTotal += total;

                    storeValue.Add(new StoreValueVM
                    {
                        No = c.No,
                        Name = c.Name,
                        StoreName = storeName,
                        ComponentBranchName = branchName,
                        Balance = Math.Round(balance, 3),
                        PurchasePrice = Math.Round(displayUnitPrice, 2),
                        Total = Math.Round(total, 2),
                        Type = Messages.Material
                    });
                }
                Count += components.Count;
            }
            #endregion

            #region Show Product (الأصناف المباشرة فقط - لأن أصناف الريسبي رصيدها في الخامات)
            if (sm.Type == 1 || sm.Type == 3)
            {
                var products = await Db.tbl_product
                    .AsNoTracking()
                    .Where(p => p.SysK == SysK && p.IsDeleted != true && p.Deleted != true && p.StockTypeIndex == 0 && (string.IsNullOrEmpty(dto.Search) || p.Name.Contains(dto.Search)))
                    .OrderBy(p => p.No)
                    .Select(x => new
                    {
                        x.Id,
                        x.No,
                        Name = x.Name ?? "",
                        UnitFactor = x.tbl_units.QuantityFromParent ?? 1m,
                        DefaultPrice = x.PurchasePrice ?? 0m
                    })
                    .ToListAsync();

                var prodIds = products.Select(c => c.Id).ToList();
                itemCount = prodIds.Count;

                var openDict = await inventoryService.GetOpenBalancesAsync(prodIds, true, effectiveStoreId, effectiveBranchId);
                var movDict = await inventoryService.GetMovementsAsync(prodIds, beforeDate, true, effectiveStoreId, effectiveBranchId);

                foreach (var p in products)
                {
                    decimal factor = p.UnitFactor <= 0 ? 1m : p.UnitFactor;
                    decimal open = openDict.TryGetValue(p.Id, out var o) ? o : 0m;
                    decimal inQty = movDict.TryGetValue(p.Id, out var m) ? m.InQty : 0m;
                    decimal outQty = movDict.TryGetValue(p.Id, out var mo) ? mo.OutQty : 0m;

                    decimal balance = open + ((inQty - outQty) / factor);
                    decimal balanceInParentUnit = balance * factor;

                    purchasesLookup.TryGetValue(p.Id, out var stockPurchases);

                    decimal total = CalculateRemainingStockValue(
                        balanceInParentUnit,
                        p.DefaultPrice / factor,
                        stockPurchases,
                        costMethod
                    );

                    decimal displayUnitPrice = balance != 0 ? Math.Round(total / balance, 4) : p.DefaultPrice;

                    BegainTotal += total;
                    EndTotal += total;
                    itemsStoreTotal += total;

                    storeValue.Add(new StoreValueVM
                    {
                        No = p.No,
                        Name = p.Name,
                        StoreName = storeName,
                        ProductBranchName = branchName,
                        Balance = Math.Round(balance, 3),
                        PurchasePrice = Math.Round(displayUnitPrice, 2),
                        Total = Math.Round(total, 2),
                        Type = Messages.Item
                    });
                }
                Count += products.Count;
            }
            #endregion

            var pagedData = storeValue
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var summary = new StoreValueSummaryVM
            {
                BegainTotal = BegainTotal.removeZeros().ToString(),
                EndTotal = EndTotal.removeZeros().ToString(),
                Count = Count,
                ItemCount = itemCount,
                ComponentCount = componentCount,
                ItemsStoreTotal = itemsStoreTotal.removeZeros(),
                CompenentsStoreTotal = componentsStoreTotal.removeZeros()
            };

            return PagedResponse<StoreValueVM, StoreValueSummaryVM>.Create(pagedData, dto.Page, dto.PageSize, Count, summary);
        }
        public async Task<ReportDTO> GetStoreValueReportAsync(
    PaginationDTO dto,
    StoreValueSM sm,
    bool includeProducts,
    bool includeComponents,
    bool isArabic)
        {
            if (dto == null) dto = new PaginationDTO();
            if (sm == null) sm = new StoreValueSM();

            dto.Page = 1;
            dto.PageSize = int.MaxValue;
            dto.Search = dto.Search?.Trim();

            var reportRows = new List<object>();
            decimal grandTotal = 0m;
            int totalCount = 0;

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.Id == sm.BranchId.Value && b.SysK == SysK && b.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string storeName = isArabic ? "كل المخازن" : "All Stores";
            if (!string.IsNullOrWhiteSpace(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == sm.StoreId && s.SysK == SysK && s.IsDeleted != true);
                if (store != null)
                    storeName = store.store_name;
            }

            if (includeProducts)
            {
                var prodSm = new StoreValueSM
                {
                    BranchId = sm.BranchId,
                    StoreId = sm.StoreId,
                    BeforeDate = sm.BeforeDate,
                    UseLastPurchasePrice = sm.UseLastPurchasePrice,
                    Type = 1
                };

                var prodResult = await GetStoreValue(dto, prodSm);
                if (prodResult?.Data != null)
                {
                    foreach (var p in prodResult.Data)
                    {
                        reportRows.Add(new
                        {
                            p.No,
                            ItemType = isArabic ? "صنف" : "Item",
                            p.Name,
                            p.Balance,
                            p.PurchasePrice,
                            p.Total,
                            StoreName = p.StoreName,
                            BranchName = p.ProductBranchName
                        });
                    }
                }

                totalCount += prodResult?.Summary?.Count ?? 0;
                if (decimal.TryParse((prodResult?.Summary?.EndTotal ?? "0").Replace(",", "").Trim(), out decimal pTotal))
                    grandTotal += pTotal;
            }

            if (includeComponents)
            {
                var compSm = new StoreValueSM
                {
                    BranchId = sm.BranchId,
                    StoreId = sm.StoreId,
                    BeforeDate = sm.BeforeDate,
                    UseLastPurchasePrice = sm.UseLastPurchasePrice,
                    Type = 2
                };

             var compResult = await GetStoreValue(dto, compSm);
                if (compResult?.Data != null)
                {
                    foreach (var c in compResult.Data)
                    {
                        reportRows.Add(new
                        {
                            c.No,
                            ItemType = isArabic ? "خامة" : "Component",
                            c.Name,
                            c.Balance,
                            c.PurchasePrice,
                            c.Total,
                            StoreName = c.StoreName,
                            BranchName = c.ComponentBranchName
                        });
                    }
                }

                totalCount += compResult?.Summary?.Count ?? 0;
                if (decimal.TryParse((compResult?.Summary?.EndTotal ?? "0").Replace(",", "").Trim(), out decimal cTotal))
                    grandTotal += cTotal;
            }

            string typeLabel = isArabic ? "الكل" : "All";
            if (includeProducts && !includeComponents)
                typeLabel = isArabic ? "الأصناف فقط" : "Products Only";
            else if (!includeProducts && includeComponents)
                typeLabel = isArabic ? "الخامات فقط" : "Components Only";

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "BeforeDate", sm.BeforeDate.HasValue ? sm.BeforeDate.Value.ToString("dd/MM/yyyy") : (isArabic ? "الكل" : "All") },
        { "UseLastPurchasePrice", sm.UseLastPurchasePrice ? (isArabic ? "نعم" : "Yes") : (isArabic ? "لا" : "No") },
        { "TypeFilter", typeLabel },
        { "SearchText", string.IsNullOrWhiteSpace(dto.Search) ? (isArabic ? "الكل" : "All") : dto.Search },
        { "TotalCount", totalCount.ToString() },
        { "GrandTotal", grandTotal.ToString("N2") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "StoreValueReport_AR.rpt" : "StoreValueReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير قيمة المخزن" : "Store Value Report",
                DataTable = ReportsBusiness.ConvertToDataTable(reportRows, "Command"),
                Pairs = pairs
            };
        }
        private class PurchaseBatchInfo
        {
            public string StockId { get; set; }
            public DateTime BillDate { get; set; }
            public decimal QtyInParentUnit { get; set; }
            public decimal TotalCost { get; set; }
        }

        private async Task<int> GetBranchCostMethodAsync(int branchId)
        {
            try
            {
                var result = await Db.Database.SqlQuery<int?>(
                    "SELECT ISNULL(ProfitCostMethod, 1) FROM tbl_branches WHERE Id = @p0 AND SysK = @p1",
                    branchId, SysK).FirstOrDefaultAsync();
                return result ?? 1;
            }
            catch
            {
                return 1;
            }
        }

        private decimal CalculateRemainingStockValue(
            decimal remainingQtyInParentUnit,
            decimal defaultParentUnitPrice,
            List<PurchaseBatchInfo> purchases,
            int costMethod)
        {
            if (remainingQtyInParentUnit == 0)
                return 0m;

            if (purchases == null || purchases.Count == 0)
                return remainingQtyInParentUnit * defaultParentUnitPrice;

            // 0. آخر سعر شراء (Replacement Cost)
            if (costMethod == 0)
            {
                var lastBatch = purchases.OrderByDescending(x => x.BillDate).First();
                decimal lastUnitCost = lastBatch.QtyInParentUnit > 0 ? (lastBatch.TotalCost / lastBatch.QtyInParentUnit) : defaultParentUnitPrice;
                return remainingQtyInParentUnit * lastUnitCost;
            }

            // 1. المتوسط المرجح (Weighted Average Cost)
            if (costMethod == 1)
            {
                decimal totalPurchasedQty = purchases.Sum(x => x.QtyInParentUnit);
                decimal totalPurchasedCost = purchases.Sum(x => x.TotalCost);
                decimal avgParentCost = totalPurchasedQty > 0 ? (totalPurchasedCost / totalPurchasedQty) : defaultParentUnitPrice;
                return remainingQtyInParentUnit * avgParentCost;
            }

            // في حالة الرصيد السالب، نستخدم المتوسط المرجح
            if (remainingQtyInParentUnit < 0)
            {
                decimal totalPurchasedQty = purchases.Sum(x => x.QtyInParentUnit);
                decimal totalPurchasedCost = purchases.Sum(x => x.TotalCost);
                decimal fallbackCost = totalPurchasedQty > 0 ? (totalPurchasedCost / totalPurchasedQty) : defaultParentUnitPrice;
                return remainingQtyInParentUnit * fallbackCost;
            }

            // 2. FIFO (الرصيد المتبقي من أحدث الفواتير DESC)
            // 3. LIFO (الرصيد المتبقي من أقدم الفواتير ASC)
            var orderedBatches = (costMethod == 2)
                ? purchases.OrderByDescending(x => x.BillDate).ToList()
                : purchases.OrderBy(x => x.BillDate).ToList();

            decimal qtyToValue = remainingQtyInParentUnit;
            decimal accumulatedValue = 0m;

            foreach (var batch in orderedBatches)
            {
                if (qtyToValue <= 0) break;

                decimal batchUnitCost = batch.QtyInParentUnit > 0 ? (batch.TotalCost / batch.QtyInParentUnit) : defaultParentUnitPrice;
                decimal takenQty = Math.Min(qtyToValue, batch.QtyInParentUnit);

                accumulatedValue += takenQty * batchUnitCost;
                qtyToValue -= takenQty;
            }

            if (qtyToValue > 0)
            {
                accumulatedValue += qtyToValue * defaultParentUnitPrice;
            }

            return accumulatedValue;
        }

        public info GetComponentStockInfo(string Id, string StoreId = null, DateTime? beforeDate = null)
        {
            if (string.IsNullOrEmpty(Id))
                return new info
                {
                    Balance = 0,
                    StockIn = 0,
                    StockOut = 0,
                    OpenBalance = 0
                };

            // ==============================
            // Component + Unit
            // ==============================
            var component = Db.Database.SqlQuery<ComponentDto>(@"
    SELECT TOP 1 
        c.Id,
        ISNULL(u.QuantityFromParent,1) AS QuantityFromParent
    FROM tbl_component c
    INNER JOIN tbl_units u 
        ON c.UnitId = u.Id 
        AND u.SysK = c.SysK
        AND ISNULL(u.IsDeleted,0) <> 1
    WHERE c.Id = @p0
        AND c.SysK = @p1
        AND ISNULL(c.IsDeleted,0) <> 1",
                Id,
                SysK
            ).FirstOrDefault();

            if (component == null)
                return new info
                {
                    Balance = 0,
                    StockIn = 0,
                    StockOut = 0,
                    OpenBalance = 0
                };

            // ==============================
            // Open Balance
            // ==============================
            string openSql = @"
    SELECT ISNULL(SUM(CONVERT(decimal(18,3), Quantity)),0)
    FROM tbl_stock_open_balance
    WHERE ISNULL(IsDeleted,0) <> 1
        AND ComponentId = @p0
        AND SysK = @p1";

            if (!string.IsNullOrEmpty(StoreId))
                openSql += " AND StoreId = @p2";

            var openParams = new List<object>
    {
        Id,
        SysK
    };

            if (!string.IsNullOrEmpty(StoreId))
                openParams.Add(StoreId);

            decimal openBalance = Db.Database
                .SqlQuery<decimal>(openSql, openParams.ToArray())
                .FirstOrDefault();

            // ==============================
            // Stock In
            // ==============================
            string inSql = @"
    SELECT ISNULL(SUM(CONVERT(decimal(18,3), spi.stock_in)),0)
    FROM tbl_stock_permissions_info spi
    INNER JOIN tbl_stock_permissions sp
        ON spi.stock_permission_id = sp.Id
        AND spi.SysK = sp.SysK
    WHERE ISNULL(sp.IsDeleted,0) <> 1
        AND ISNULL(spi.IsDeleted,0) <> 1
        AND spi.component_Id = @p0
        AND spi.SysK = @p1
        AND sp.SysK = @p1";

            if (!string.IsNullOrEmpty(StoreId))
                inSql += " AND sp.store_id = @p2";

            if (beforeDate.HasValue)
                inSql += string.IsNullOrEmpty(StoreId)
                    ? " AND sp.date <= @p2"
                    : " AND sp.date <= @p3";

            var inParams = new List<object>
    {
        Id,
        SysK
    };

            if (!string.IsNullOrEmpty(StoreId))
                inParams.Add(StoreId);

            if (beforeDate.HasValue)
                inParams.Add(beforeDate.Value);

            decimal inQuantity = Db.Database
                .SqlQuery<decimal>(inSql, inParams.ToArray())
                .FirstOrDefault();

            // ==============================
            // Stock Out
            // ==============================
            string outSql = @"
    SELECT ISNULL(SUM(CONVERT(decimal(18,3), spi.stock_out)),0)
    FROM tbl_stock_permissions_info spi
    INNER JOIN tbl_stock_permissions sp
        ON spi.stock_permission_id = sp.Id
        AND spi.SysK = sp.SysK
    WHERE ISNULL(sp.IsDeleted,0) <> 1
        AND ISNULL(spi.IsDeleted,0) <> 1
        AND spi.component_Id = @p0
        AND spi.SysK = @p1
        AND sp.SysK = @p1";

            if (!string.IsNullOrEmpty(StoreId))
                outSql += " AND sp.store_id = @p2";

            if (beforeDate.HasValue)
                outSql += string.IsNullOrEmpty(StoreId)
                    ? " AND sp.date <= @p2"
                    : " AND sp.date <= @p3";

            var outParams = new List<object>
    {
        Id,
        SysK
    };

            if (!string.IsNullOrEmpty(StoreId))
                outParams.Add(StoreId);

            if (beforeDate.HasValue)
                outParams.Add(beforeDate.Value);

            decimal outQuantity = Db.Database
                .SqlQuery<decimal>(outSql, outParams.ToArray())
                .FirstOrDefault();

            // ==============================
            // Result
            // ==============================
            return new info
            {
                OpenBalance = openBalance,
                Balance = openBalance + ((inQuantity - outQuantity) / component.QuantityFromParent),
                StockIn = inQuantity / component.QuantityFromParent,
                StockOut = outQuantity / component.QuantityFromParent
            };
        }

        public info GetItemStockInfo(string Id, string StoreId = null, DateTime? beforeDate = null)
        {
            var item = Db.tbl_product
                .FirstOrDefault(p =>
                    p.Id == Id &&
                    p.SysK == SysK &&
                    p.IsDeleted != true &&
                    p.Deleted != true);

            if (item == null || item.StockTypeIndex != 0)
            {
                return new info
                {
                    Balance = 0,
                    OpenBalance = 0,
                    StockIn = 0,
                    StockOut = 0
                };
            }

            tbl_units unit = item.tbl_units;

            decimal factor = unit?.QuantityFromParent ?? 1;

            // ==============================
            // Open Balance
            // ==============================
            decimal openBalance = Db.tbl_stock_open_balance
                .Where(p =>
                    p.ProductId == item.Id &&
                    p.SysK == SysK &&
                    p.IsDeleted != true &&
                    (p.StoreId == StoreId || StoreId == null))
                .ToList()
                .Sum(p => Convert.ToDecimal(p.Quantity));

            // ==============================
            // Stock In
            // ==============================
            decimal inQuantity = Db.tbl_stock_permissions_info
                .Where(p =>
                    p.SysK == SysK &&
                    p.tbl_stock_permissions.SysK == SysK &&
                    p.tbl_stock_permissions.IsDeleted != true &&
                    p.IsDeleted != true &&
                    p.ItemId == Id &&
                    (p.tbl_stock_permissions.store_id == StoreId || StoreId == null) &&
                    (p.tbl_stock_permissions.date <= beforeDate || beforeDate == null))
                .Select(x => x.stock_in)
                .ToList()
                .Sum(x => Convert.ToDecimal(x));

            // ==============================
            // Stock Out
            // ==============================
            decimal outQuantity = Db.tbl_stock_permissions_info
                .Where(p =>
                    p.SysK == SysK &&
                    p.tbl_stock_permissions.SysK == SysK &&
                    p.tbl_stock_permissions.IsDeleted != true &&
                    p.IsDeleted != true &&
                    p.ItemId == Id &&
                    (p.tbl_stock_permissions.store_id == StoreId || StoreId == null) &&
                    (p.tbl_stock_permissions.date <= beforeDate || beforeDate == null))
                .Select(x => x.stock_out)
                .ToList()
                .Sum(x => Convert.ToDecimal(x));

            return new info
            {
                OpenBalance = openBalance,
                Balance = openBalance + ((inQuantity - outQuantity) / factor),
                StockIn = inQuantity / factor,
                StockOut = outQuantity / factor
            };
        }

        public class info
        {
            public decimal Balance { get; set; }
            public decimal StockIn { get; set; }
            public decimal StockOut { get; set; }
            public decimal OpenBalance { get; set; }
        }
        public class ComponentDto
        {
            public string Id { get; set; }
            public decimal PurchasePrice { get; set; }
            public decimal QuantityFromParent { get; set; }
        }

        #endregion

        public async Task<PagedResponse<ShortageVM>> GetShortages(PaginationDTO dto, ShortageSM sm)
        {
            if (dto == null)
                dto = new PaginationDTO();

            if (sm == null)
                sm = new ShortageSM();

            // 1. تحديد اسم المخزن للعرض
            string storeName = Messages.AllStores;
            if (!string.IsNullOrEmpty(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(p =>
                        p.Id == sm.StoreId &&
                        p.SysK == SysK &&
                        p.IsDeleted != true);

                if (store != null)
                    storeName = store.store_name;
            }

            List<SqlParameter> sqlParams = new List<SqlParameter>
    {
        new SqlParameter("@SysK", SysK)
    };

            // 2. فلترة البحث بالباركود والاسم
            string searchFilterItem = "";
            string searchFilterComp = "";
            if (!string.IsNullOrEmpty(dto.Search))
            {
                searchFilterItem = " AND (p.Barcode LIKE '%' + @SearchText + '%' OR p.Name LIKE '%' + @SearchText + '%')";
                searchFilterComp = " AND (c.Barcode LIKE '%' + @SearchText + '%' OR c.Name LIKE '%' + @SearchText + '%')";
                sqlParams.Add(new SqlParameter("@SearchText", dto.Search.Trim()));
            }

            // 3. فلترة الإذن المخزني في جملة الـ ON
            string spFilter = "";
            if (!string.IsNullOrEmpty(sm.StoreId))
            {
                spFilter += " AND sp.store_id = @StoreId";
                sqlParams.Add(new SqlParameter("@StoreId", sm.StoreId));
            }

            if (sm.BranchId.HasValue)
            {
                spFilter += " AND sp.branch_id = @BranchId";
                sqlParams.Add(new SqlParameter("@BranchId", sm.BranchId.Value));
            }

            // 4. فلترة الرصيد الافتتاحي بالمخزن أو مخازن الفرع
            string obFilter = "";
            if (!string.IsNullOrEmpty(sm.StoreId))
            {
                obFilter += " AND ob.StoreId = @StoreId";
            }
            else if (sm.BranchId.HasValue)
            {
                obFilter += " AND ob.StoreId IN (SELECT s.Id FROM tbl_stores s WHERE s.branch_id = @BranchId AND s.SysK = @SysK AND ISNULL(s.IsDeleted, 0) <> 1)";
            }

            #region Items Query

            string itemsQuery = $@"
        SELECT 
            p.Id,
            p.Barcode,
            p.Name AS ItemName,
            NULL AS ComponentName,
            u.Id AS UnitId,
            u.Name AS UnitName,
            u.QuantityFromParent,
            ISNULL(p.MinQuantity, 0) AS MinQuantity,

            ROUND(
                ISNULL((
                    SELECT SUM(ob.Quantity)
                    FROM tbl_stock_open_balance AS ob
                    WHERE ISNULL(ob.IsDeleted, 0) <> 1
                        AND ob.ProductId = p.Id
                        AND ob.SysK = @SysK
                        {obFilter}
                ), 0), 3
            ) AS OpenBalance,

            ROUND(
                ISNULL(SUM(spi.stock_in), 0)
                / ISNULL(u.QuantityFromParent, 1), 3
            ) AS StockIn,

            ROUND(
                ISNULL(SUM(spi.stock_out), 0)
                / ISNULL(u.QuantityFromParent, 1), 3
            ) AS StockOut,

            ROUND(
                ISNULL((
                    SELECT SUM(ob.Quantity)
                    FROM tbl_stock_open_balance AS ob
                    WHERE ISNULL(ob.IsDeleted, 0) <> 1
                        AND ob.ProductId = p.Id
                        AND ob.SysK = @SysK
                        {obFilter}
                ), 0)
                +
                (
                    (
                        ISNULL(SUM(spi.stock_in), 0)
                        - ISNULL(SUM(spi.stock_out), 0)
                    )
                    / ISNULL(u.QuantityFromParent, 1)
                ),
                3
            ) AS Balance,

            0 AS TypeIndex

        FROM tbl_product AS p

        LEFT JOIN tbl_units AS u
            ON p.UnitId = u.Id
            AND u.SysK = @SysK

        LEFT JOIN tbl_stock_permissions_info AS spi
            ON spi.ItemId = p.Id
            AND spi.SysK = @SysK
            AND ISNULL(spi.IsDeleted, 0) <> 1

        LEFT JOIN tbl_stock_permissions AS sp
            ON sp.Id = spi.stock_permission_id
            AND sp.SysK = @SysK
            AND ISNULL(sp.IsDeleted, 0) <> 1
            {spFilter}

        WHERE
            ISNULL(p.IsDeleted, 0) <> 1
            AND p.StockTypeIndex = 0
            AND p.SysK = @SysK
            {searchFilterItem}

        GROUP BY
            p.Id,
            p.Barcode,
            p.Name,
            u.Id,
            u.Name,
            u.QuantityFromParent,
            p.MinQuantity";

            #endregion

            #region Components Query

            string componentsQuery = $@"
        SELECT 
            c.Id,
            c.Barcode,
            NULL AS ItemName,
            c.Name AS ComponentName,
            u.Id AS UnitId,
            u.Name AS UnitName,
            u.QuantityFromParent,
            ISNULL(c.MinQuantity, 0) AS MinQuantity,

            ROUND(
                ISNULL((
                    SELECT SUM(ob.Quantity)
                    FROM tbl_stock_open_balance AS ob
                    WHERE ISNULL(ob.IsDeleted, 0) <> 1
                        AND ob.ComponentId = c.Id
                        AND ob.SysK = @SysK
                        {obFilter}
                ), 0), 3
            ) AS OpenBalance,

            ROUND(
                ISNULL(SUM(spi.stock_in), 0)
                / ISNULL(u.QuantityFromParent, 1), 3
            ) AS StockIn,

            ROUND(
                ISNULL(SUM(spi.stock_out), 0)
                / ISNULL(u.QuantityFromParent, 1), 3
            ) AS StockOut,

            ROUND(
                ISNULL((
                    SELECT SUM(ob.Quantity)
                    FROM tbl_stock_open_balance AS ob
                    WHERE ISNULL(ob.IsDeleted, 0) <> 1
                        AND ob.ComponentId = c.Id
                        AND ob.SysK = @SysK
                        {obFilter}
                ), 0)
                +
                (
                    (
                        ISNULL(SUM(spi.stock_in), 0)
                        - ISNULL(SUM(spi.stock_out), 0)
                    )
                    / ISNULL(u.QuantityFromParent, 1)
                ),
                3
            ) AS Balance,

            1 AS TypeIndex

        FROM tbl_component AS c

        LEFT JOIN tbl_units AS u
            ON c.UnitId = u.Id
            AND u.SysK = @SysK

        LEFT JOIN tbl_stock_permissions_info AS spi
            ON spi.component_Id = c.Id
            AND spi.SysK = @SysK
            AND ISNULL(spi.IsDeleted, 0) <> 1

        LEFT JOIN tbl_stock_permissions AS sp
            ON sp.Id = spi.stock_permission_id
            AND sp.SysK = @SysK
            AND ISNULL(sp.IsDeleted, 0) <> 1
            {spFilter}

        WHERE
            ISNULL(c.IsDeleted, 0) <> 1
            AND c.SysK = @SysK
            {searchFilterComp}

        GROUP BY
            c.Id,
            c.Barcode,
            c.Name,
            u.Id,
            u.Name,
            u.QuantityFromParent,
            c.MinQuantity";

            #endregion

            string unionSql =
                sm.Type == 1
                    ? itemsQuery
                    : sm.Type == 2
                        ? componentsQuery
                        : itemsQuery + " UNION ALL " + componentsQuery;

            // نفس شرط المقارنة المطابق مع اعتبار الـ NULL كـ 0
            string finalSql = $@"
        SELECT *
        FROM (
            {unionSql}
        ) F
        WHERE ISNULL(F.Balance, 0) <= ISNULL(F.MinQuantity, 0)
        ORDER BY F.Balance";

            DataTable dDb = f.GetDataTable(finalSql, sqlParams);

            List<ShortageVM> data = new List<ShortageVM>();

            foreach (DataRow item in dDb.Rows)
            {
                data.Add(new ShortageVM
                {
                    Barcode = item["Barcode"]?.ToString(),
                    ProductName = item["ItemName"]?.ToString(),
                    ComponentName = item["ComponentName"]?.ToString(),
                    UnitName = item["UnitName"]?.ToString(),
                    OpenBalance = item["OpenBalance"] != DBNull.Value ? Convert.ToDecimal(item["OpenBalance"]) : 0,
                    StockIn = item["StockIn"] != DBNull.Value ? Convert.ToDecimal(item["StockIn"]) : 0,
                    StockOut = item["StockOut"] != DBNull.Value ? Convert.ToDecimal(item["StockOut"]) : 0,
                    Balance = item["Balance"] != DBNull.Value ? Convert.ToDecimal(item["Balance"]) : 0,
                    MinQuantity = item["MinQuantity"] != DBNull.Value ? Convert.ToDecimal(item["MinQuantity"]) : 0,
                    StoreName = storeName
                });
            }

            int totalCounts = data.Count;

            data = data
                .OrderByDescending(x => x.Barcode)
                .Skip((dto.Page - 1) * dto.PageSize)
                .Take(dto.PageSize)
                .ToList();

            var response = PagedResponse<ShortageVM>.Create(data, dto.Page, dto.PageSize, totalCounts);

            f.InsertIntoLog(
                "tbl_items",
                "عرض كشكول النواقص",
                "عرض كشكول النواقص",
                "عرض كشكول النواقص",
                null,
                null,
                null,
                UserId,
                SessionId,
                SysK
            );

            return response;
        }

        public int GetNextInventoryNumber()
        {
            return (Db.tbl_Inventory_adjustment
                .Where(x => x.SysK == SysK)
                .Max(x => (int?)x.number) ?? 0) + 1;
        }

        private int GetNextStockPermissionNo()
        {
            return (Db.tbl_stock_permissions
                .Where(p => p.SysK == SysK)
                .Max(p => (int?)p.No) ?? 0) + 1;
        }

        public async Task<bool> AddInventoryAdjustmentAsync(InventoryAdjustmentDto dto)
        {
            if (dto == null || dto.Items == null || !dto.Items.Any())
                throw new BadRequestException(Messages.InventoryDataRequired);

            var serverChanges = new List<ServerChangeDTO>();

            // 🔹 جلب بيانات المخزن لاستخراج branch_id 
            var store = await Db.tbl_stores.FirstOrDefaultAsync(s => s.Id == dto.StoreId && s.SysK == SysK && s.IsDeleted != true);
            if (store == null)
                throw new BadRequestException(Messages.StoreNotFound);

            using (var tr = Db.Database.BeginTransaction())
            {
                try
                {

                    int branchId = store.branch_id;

                    #region 1️⃣ إنشاء الجرد

                    var inv = new tbl_Inventory_adjustment
                    {
                        Id = Guid.NewGuid().ToString(),
                        SysK = SysK,
                        number = GetNextInventoryNumber(),
                        ExternalNumber = dto.ExternalNumber,
                        storeId = dto.StoreId,
                        date = dto.RealDate,
                        storeManager = dto.StoreManager,
                        branchManager = dto.BranchManager,
                        firstWittness = dto.Witness1,
                        secondWitness = dto.Witness2,
                        user_id = UserId,
                        realDate = dto.RealDate,
                        CreatedDate = DateTime.Now,
                        CreatedUserId = UserId,
                        SyssLd = DateTime.Now,
                        IsDeleted = false
                    };
                    Db.tbl_Inventory_adjustment.Add(inv);

                    // ServerChange للجرد
                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = Uow.CS,
                        action = ServerAction.Insert,
                        tableName = "tbl_Inventory_adjustment",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", inv.Id) },
                        machineId = Uow.MachineId,
                        synchronization = Uow.sync,
                        pos = Uow.pos,
                        SysK = SysK
                    });

                    #endregion

                    #region 2️⃣ تجهيز أرقام الصفوف واذن الحركة

                    int rowNo = 1;
                    int nextPermNo = GetNextStockPermissionNo();

                    #endregion

                    #region 3️⃣ معالجة كل عنصر في الجرد

                    foreach (var item in dto.Items)
                    {
                        // 🔹 Inventory Details
                        var detail = new tbl_inventory_details
                        {
                            Id = Guid.NewGuid().ToString(),
                            SysK = SysK,
                            inventory_Id = inv.Id,
                            row_number = rowNo++,
                            current_balance = item.CurrentBalance,
                            real_balance = item.RealBalance,
                            increase = item.Increase,
                            decrease = item.Decrease,
                            ProductId = item.ProductId,
                            ComponentId = item.ComponentId,
                            CreatedDate = DateTime.Now,
                            CreatedUserId = UserId,
                            SyssLd = DateTime.Now,
                            IsDeleted = false
                        };
                        Db.tbl_inventory_details.Add(detail);

                        // ServerChange للتفاصيل
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Insert,
                            tableName = "tbl_inventory_details",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", detail.Id) },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = SysK
                        });

                        // 🔹 Stock Permission إذا في زيادة أو نقصان
                        if (item.Increase != 0 || item.Decrease != 0)
                        {
                            bool isIn = item.Increase > 0;

                            var perm = new tbl_stock_permissions
                            {
                                Id = Guid.NewGuid().ToString(),
                                branch_id = branchId, // 🔥 من المخزن
                                ConstraintTypeId = 9,
                                ConstraintRowId = inv.Id,
                                date = dto.RealDate,
                                store_id = dto.StoreId,
                                type = isIn ? "اذن استلام" : "اذن صرف",
                                No = nextPermNo++,
                                SessionId = SessionId,
                                CreatedUserId = UserId,
                                CreatedDate = DateTime.Now,
                                SysK = SysK,
                                IsDeleted = false
                            };
                            Db.tbl_stock_permissions.Add(perm);

                            // ServerChange للاذن
                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", perm.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });

                            // 🔹 Stock Permission Info
                            string baseUnitId;

                            if (!string.IsNullOrEmpty(item.ProductId))
                            {
                                baseUnitId = await Db.tbl_product
                                    .Where(p => p.Id == item.ProductId && p.SysK == SysK && p.IsDeleted != true && p.Deleted != true)
                                    .Select(p => p.UnitId)
                                    .FirstOrDefaultAsync();
                            }
                            else
                            {
                                baseUnitId = await Db.tbl_component
                                    .Where(c => c.Id == item.ComponentId && c.SysK == SysK && c.IsDeleted != true)
                                    .Select(c => c.UnitId)
                                    .FirstOrDefaultAsync();
                            }

                            var unit = await Db.tbl_units
                                .FirstOrDefaultAsync(u =>
                                    u.Id == baseUnitId &&
                                    u.SysK == SysK &&
                                    u.IsDeleted != true);

                            decimal factor = unit?.QuantityFromParent ?? 1;

                            var info = new tbl_stock_permissions_info
                            {
                                Id = Guid.NewGuid().ToString(),
                                component_Id = item.ComponentId,
                                ItemId = item.ProductId,
                                No = 1,
                                stock_in = (double)(item.Increase * factor),
                                stock_out = (double)(item.Decrease * factor),
                                stock_permission_id = perm.Id,
                                TrxUnitId = item.UnitId,
                                TransactionId = detail.Id,
                                SysK = SysK,
                                IsDeleted = false
                            };
                            Db.tbl_stock_permissions_info.Add(info);

                            // ServerChange للمعلومات
                            serverChanges.Add(new ServerChangeDTO
                            {
                                connectionStr = Uow.CS,
                                action = ServerAction.Insert,
                                tableName = "tbl_stock_permissions_info",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                                machineId = Uow.MachineId,
                                synchronization = Uow.sync,
                                pos = Uow.pos,
                                SysK = SysK
                            });
                        }
                    }

                    #endregion

                    #region 4️⃣ حفظ كل التغييرات وعمل Commit

                    await Db.SaveChangesAsync();
                    tr.Commit();

                    #endregion

                    #region 5️⃣ تنفيذ ServerChanges بعد Commit

                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    #endregion

                    #region 6️⃣ Logging

                    f.InsertIntoLog(
                        "tbl_Inventory_adjustment",
                        "شاشة تسوية الجرد",
                        "إضافة",
                        $"تم إضافة تسوية جرد رقم {inv.number}",
                        null,
                        null,
                        inv.Id,
                        UserId,
                        SessionId,
                        SysK
                    );

                    #endregion

                    return true;
                }
                catch (Exception ex)
                {
                    tr.Rollback();
                    throw new ServerException(Messages.ErrorWhileSaving, ex);
                }
            }
        }

        public async Task<bool> DeleteInventoryAdjustmentAsync(string inventoryId)
        {
            using (var transaction = Db.Database.BeginTransaction())
            {
                try
                {
                    var serverChanges = new List<ServerChangeDTO>();
                    var now = DateTime.Now;

                    // ==============================
                    // 1️⃣ Inventory Details
                    // ==============================
                    var details = await Db.tbl_inventory_details
                        .Where(p => p.inventory_Id == inventoryId && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var item in details)
                    {
                        item.IsDeleted = true;
                        item.LastActionUserId = UserId;
                        item.LastModifiedDate = now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_inventory_details",
                            keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", item.Id)
                    },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ==============================
                    // 2️⃣ Stock Permission Info
                    // ==============================
                    var permInfos = await Db.tbl_stock_permissions_info
                        .Where(p => p.tbl_stock_permissions.ConstraintRowId == inventoryId && p.tbl_stock_permissions.SysK == SysK && p.IsDeleted != true && p.tbl_stock_permissions.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var info in permInfos)
                    {
                        info.IsDeleted = true;
                        info.LastActionUserId = UserId;
                        info.LastModifiedDate = now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions_info",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", info.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ==============================
                    // 3️⃣ Stock Permissions
                    // ==============================
                    var permissions = await Db.tbl_stock_permissions
                        .Where(p => p.ConstraintRowId == inventoryId && p.IsDeleted != true && p.SysK == SysK)
                        .ToListAsync();

                    foreach (var perm in permissions)
                    {
                        perm.IsDeleted = true;
                        perm.LastActionUserId = UserId;
                        perm.LastModifiedDate = now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_stock_permissions",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", perm.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    // ==============================
                    // 4️⃣ Inventory Adjustment
                    // ==============================
                    var inventory = await Db.tbl_Inventory_adjustment
                        .FirstOrDefaultAsync(p => p.Id == inventoryId && p.IsDeleted != true && p.SysK == SysK);

                    if (inventory != null)
                    {
                        inventory.IsDeleted = true;
                        inventory.LastActionUserId = UserId;
                        inventory.LastModifiedDate = now;

                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = Uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_Inventory_adjustment",
                            keysValues = new List<KeyValuePair<string, string>>
                            {
                                new KeyValuePair<string, string>("Id", inventory.Id)
                            },
                            machineId = Uow.MachineId,
                            synchronization = Uow.sync,
                            pos = Uow.pos,
                            SysK = Uow.SysK
                        });
                    }

                    await Db.SaveChangesAsync();
                    transaction.Commit();

                    // 🔥 بعد الـ Commit فقط
                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    // Log
                    f.InsertIntoLog("tbl_Inventory_adjustment",
                                  "سجل ادارة الجرد",
                                  "حذف",
                                  "حذف بيان الجرد",
                                  null, null,
                                  inventoryId,
                                  UserId,
                                  SessionId,
                                  SysK
                    );

                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
        //بستخدمها في الجرد
        public async Task<List<StockBalanceVM>> GetStockBalance(string storeId, bool isProduct, string categoryId = null)
        {
            var query = "";
            var parameters = new List<SqlParameter>();

            var where = new StringBuilder();

            if (!string.IsNullOrEmpty(categoryId))
            {
                if (isProduct)
                    where.Append(" And p.Category_Id = @CategoryId");
                else
                    where.Append(" And p.CategoryId = @CategoryId");

                parameters.Add(new SqlParameter("@CategoryId", categoryId));
            }

            where.Append(" And p.SysK = @SysK ");

            parameters.Add(new SqlParameter("@StoreId", storeId));
            parameters.Add(new SqlParameter("@SysK", SysK));

            if (isProduct)
            {
                query += $@"SELECT 
                    p.Id,
                    p.Name,
                    p.Barcode,
                    p.UnitId,
                    u.Name AS UnitName,
                    ROUND(ISNULL((
                        SELECT SUM(ob.Quantity)
                        FROM tbl_stock_open_balance AS ob
                        WHERE ob.ProductId = p.Id And ob.SysK = @SysK
                                                  AND ob.StoreId = @StoreId
                     ), 0), 3) AS OpenBalance,
                    ROUND(ISNULL(SUM(spi.stock_in), 0) / ISNULL(NULLIF(u.QuantityFromParent, 0), 1), 3) AS StockIn,
                    ROUND(ISNULL(SUM(spi.stock_out), 0) / ISNULL(NULLIF(u.QuantityFromParent, 0), 1), 3) AS StockOut, 
                    ROUND(
                        ISNULL((
                            SELECT SUM(ob.Quantity)
                            FROM tbl_stock_open_balance AS ob
                            WHERE ob.ProductId = p.Id And ob.SysK = @SysK
                                                      AND ob.StoreId = @StoreId
                        ), 0) + 
                        ((ISNULL(SUM(spi.stock_in), 0) - ISNULL(SUM(spi.stock_out), 0)) / ISNULL(NULLIF(u.QuantityFromParent, 0), 1)), 3
                    ) AS Balance

                    FROM tbl_product AS p
                    LEFT JOIN tbl_units AS u ON p.UnitId = u.Id And u.SysK = p.SysK 
                    
                    LEFT JOIN tbl_stock_permissions_info AS spi 
                        INNER JOIN tbl_stock_permissions AS sp 
                            ON sp.Id = spi.stock_permission_id AND sp.IsDeleted <> 1 AND sp.SysK = spi.SysK AND sp.store_id = @StoreId
                        ON spi.ItemId = p.Id AND spi.IsDeleted <> 1 And spi.SysK = p.SysK 
                    
                    WHERE ISNULL(p.Deleted,0) <> 1 And ISNULL(p.IsDeleted,0) <> 1 AND p.StockTypeIndex = 0  {where} ";
            }
            else
            {
                query += $@"SELECT 
                    p.Id,
                    p.Name,
                    p.Barcode,
                    p.UnitId,
                    u.Name AS UnitName,
                    ROUND(ISNULL((
                        SELECT SUM(ob.Quantity)
                        FROM tbl_stock_open_balance AS ob
                        WHERE ob.ComponentId = p.Id And ob.SysK = @SysK
                                                  AND ob.StoreId = @StoreId
                     ), 0), 3) AS OpenBalance,
                    ROUND(ISNULL(SUM(spi.stock_in), 0) / ISNULL(NULLIF(u.QuantityFromParent, 0), 1), 3) AS StockIn,
                    ROUND(ISNULL(SUM(spi.stock_out), 0) / ISNULL(NULLIF(u.QuantityFromParent, 0), 1), 3) AS StockOut, 
                    ROUND(
                        ISNULL((
                            SELECT SUM(ob.Quantity)
                            FROM tbl_stock_open_balance AS ob
                            WHERE ob.ComponentId = p.Id And ob.SysK = @SysK
                                                      AND ob.StoreId = @StoreId
                        ), 0) + 
                        ((ISNULL(SUM(spi.stock_in), 0) - ISNULL(SUM(spi.stock_out), 0)) / ISNULL(NULLIF(u.QuantityFromParent, 0), 1)), 3
                    ) AS Balance

                    FROM tbl_component AS p
                    LEFT JOIN tbl_units AS u ON p.UnitId = u.Id AND u.SysK = p.SysK
                    LEFT JOIN tbl_ComponentCategories AS cc ON p.CategoryId = cc.Id AND cc.SysK = p.SysK
                    
                    LEFT JOIN tbl_stock_permissions_info AS spi 
                        INNER JOIN tbl_stock_permissions AS sp 
                            ON sp.Id = spi.stock_permission_id AND sp.IsDeleted <> 1 AND sp.SysK = spi.SysK AND sp.store_id = @StoreId
                        ON spi.component_Id = p.Id AND spi.IsDeleted <> 1 AND spi.SysK = p.SysK 
                    
                    WHERE ISNULL(p.IsDeleted,0) <> 1  {where} ";
            }

            query += " GROUP BY p.Id,p.Name,p.Barcode,p.UnitId,u.Name,u.QuantityFromParent ORDER BY ISNULL(u.QuantityFromParent, 0)";

            var data = await Db.Database
                .SqlQuery<StockBalanceVM>(query, parameters.ToArray())
                .ToListAsync();

            return data;
        }

        public ReportDTO GetInventoryDetailsReport(List<InventoryDetailsRowDTO> rows, string storeId, int? langIndex = 0)
        {
            Dictionary<string, object> pairs = new Dictionary<string, object>();

            if (!string.IsNullOrEmpty(storeId))
            {
                var store = Db.tbl_stores
                    .FirstOrDefault(p =>
                        p.Id == storeId &&
                        p.SysK == SysK &&
                        p.IsDeleted != true);

                pairs.Add("StoreName", store?.store_name ?? "");

                pairs.Add("BranchName",
                    store?.tbl_branches?.branch_name ?? "");
            }
            else
            {
                pairs.Add("StoreName", "");
                pairs.Add("BranchName", "");
            }

            // DTO → DataTable
            DataTable dt = new DataTable();

            dt.Columns.Add("i");
            dt.Columns.Add("Barcode");
            dt.Columns.Add("Name");
            dt.Columns.Add("Balance");
            dt.Columns.Add("ActalBalance");
            dt.Columns.Add("Increase");
            dt.Columns.Add("Decrease");
            dt.Columns.Add("Type");
            dt.Columns.Add("Expr1");

            foreach (var item in rows)
            {
                dt.Rows.Add(
                    item.RowNo,
                    item.Barcode,
                    item.Name,
                    item.Balance,
                    item.ActualBalance,
                    item.Increase,
                    item.Decrease,
                    item.Type,
                    item.UnitName
                );
            }

            var reportName = "InventoryDetails.rpt";
            var reportTitle = "قائمة الجرد";

            if (langIndex == 1)
            {
                reportName = "InventoryDetails_EN.rpt";
                reportTitle = "Inventory List";
            }

            return new ReportDTO
            {
                DataTable = dt,
                Pairs = pairs,
                ReportName = reportName,
                ReportTitle = reportTitle
            };
        }

        public List<InventoryDetailsRowDTO> GetInventoryDetails(string id)
        {
            var details = Db.tbl_inventory_details.Where(p => p.inventory_Id == id && p.IsDeleted != true && p.SysK == SysK).Select(x => new InventoryDetailsRowDTO
            {
                RowNo = x.row_number,
                Barcode = x.tbl_product != null ? x.tbl_product.Barcode : x.tbl_component.Barcode,
                Name = x.tbl_product != null ? x.tbl_product.Name : x.tbl_component.Name,
                Balance = x.current_balance ?? 0,
                ActualBalance = x.real_balance ?? 0,
                Increase = x.real_balance ?? 0,
                Type = x.tbl_product != null ? "صنف" : "خامة",
                UnitName = x.tbl_product != null ? x.tbl_product.tbl_units.Name ?? "" : x.tbl_component.tbl_units.Name ?? "",
            }).OrderBy(x => x.RowNo).ToList();

            return details;
            //var details = inventory.tbl_inventory_details.OrderBy(p => p.row_number).ToList();

            //foreach (var item in details)
            //{
            //    // تحديد المصدر (منتج أم خامة) مرة واحدة لتجنب تكرار الـ If
            //    bool isProduct = item.tbl_product != null;
            //    var source = isProduct ? (dynamic)item.tbl_product : (dynamic)item.tbl_component;

            //    if (source == null) continue; // تخطي السجل إذا كان هناك خطأ في البيانات

            //    dgvDetails.Rows.Add(
            //        isProduct ? item.ProductId : item.ComponentId,
            //        item.row_number,
            //        source.Barcode,
            //        source.Name,
            //        (item.current_balance ?? 0),
            //        (item.real_balance ?? 0),
            //        (item.increase ?? 0),
            //        (item.decrease ?? 0),
            //        isProduct ? "صنف" : "خامة",
            //        source.tbl_units?.Name ?? "",
            //        source.UnitId
            //    );
            //}
        }
        #region Stock Item Report
        public async Task<ReportDTO> GetStockItemReportAsync(
            StockItemSM sm,
            string search,
            SortingDto sortingDto,
            bool isArabic)
        {
            if (sm == null) sm = new StockItemSM();

            var dto = new PaginationDTO
            {
                Page = 1,
                PageSize = int.MaxValue,
                Search = search?.Trim()
            };

            var result = await GetStockItemAsync(dto, sm, sortingDto);
            var rows = result?.Data?.ToList() ?? new List<StockItemVM>();

            string branchName = isArabic ? "كل الفروع" : "All Branches";
            if (sm.BranchId.HasValue && sm.BranchId.Value > 0)
            {
                var branch = await Db.tbl_branches
                    .FirstOrDefaultAsync(p => p.Id == sm.BranchId.Value && p.SysK == SysK && p.IsDeleted != true);
                if (branch != null)
                    branchName = branch.branch_name;
            }

            string storeName = isArabic ? "كل المخازن" : "All Stores";
            if (!string.IsNullOrWhiteSpace(sm.StoreId))
            {
                var store = await Db.tbl_stores
                    .FirstOrDefaultAsync(p => p.Id == sm.StoreId && p.SysK == SysK && p.IsDeleted != true);
                if (store != null)
                    storeName = store.store_name;
            }

            var pairs = new Dictionary<string, object>
    {
        { "BranchName", branchName },
        { "StoreName", storeName },
        { "FromNum", sm.FromNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "ToNum", sm.ToNum?.ToString() ?? (isArabic ? "الكل" : "All") },
        { "SearchText", string.IsNullOrWhiteSpace(search) ? (isArabic ? "الكل" : "All") : search.Trim() },
        { "TotalBalance", (result?.Summary?.TotalBalance ?? 0m).ToString("0.####") }
    };

            return new ReportDTO
            {
                ReportName = isArabic ? "StockItemReport_AR.rpt" : "StockItemReport_EN.rpt",
                ReportTitle = isArabic ? "تقرير رصيد الأصناف" : "Stock Items Balance Report",
                DataTable = ReportsBusiness.ConvertToDataTable(rows, "Command"),
                Pairs = pairs
            };
        }
        #endregion
    }
}