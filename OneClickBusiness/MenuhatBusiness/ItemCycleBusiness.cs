using OneClickData;
using OneClickData.Models;
using OneClickData.ModelsMenue;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Collections.Generic;
using static OneClickData.Extentions.DataTableExtensions;
using System.Data.Entity;
using OneClickBusiness.Helpers;
using OneClickBusiness.Resources;

namespace OneClickBusiness.MenuhatBusiness
{
    public class ItemCycleBusiness
    {
        Entities db = null;
        Functions d = null;
        string con = null;

        public ItemCycleBusiness(string con)
        {
            this.con = con;
            d = new Functions(this.con);
            db = new Entities(this.con);
        }
        public List<StockInfoDTO> GetItemStockInfoForAllStores(string itemId, string sysk, DateTime? beforeDate = null)
        {
            if (string.IsNullOrEmpty(sysk))
                throw new ArgumentException("SysK is required", nameof(sysk));

            using (Entities db = new Entities(con))
            {
                var itemParam = new SqlParameter("@ItemId", itemId);
                var dateParam = new SqlParameter("@BeforeDate", (object)beforeDate ?? DBNull.Value);
                var syskParam = new SqlParameter("@SysK", sysk);

                string sql = @"
        SELECT 
            s.Id AS StoreId,
            s.store_name AS StoreName,

            ISNULL(ob.OpenBalance,0) AS OpenBalance,
            ISNULL(si.StockIn,0) AS StockIn,
            ISNULL(so.StockOut,0) AS StockOut

        FROM tbl_stores s

        LEFT JOIN (
            SELECT StoreId, SUM(CAST(Quantity AS decimal(18,4))) AS OpenBalance
            FROM tbl_stock_open_balance
            WHERE ProductId = @ItemId
            AND SysK = @SysK
            AND ISNULL(IsDeleted,0) <> 1
            GROUP BY StoreId
        ) ob ON ob.StoreId = s.Id

        LEFT JOIN (
            SELECT p.store_id, SUM(CAST(i.stock_in AS decimal(18,4))) AS StockIn
            FROM tbl_stock_permissions_info i
            INNER JOIN tbl_stock_permissions p 
                ON i.Stock_Permission_id = p.Id AND i.SysK = p.SysK
            WHERE i.ItemId = @ItemId
            AND p.IsDeleted <> 1
            AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
            AND p.SysK = @SysK
            GROUP BY p.store_id
        ) si ON si.store_id = s.Id

        LEFT JOIN (
            SELECT p.store_id, SUM(CAST(i.stock_out AS decimal(18,4))) AS StockOut
            FROM tbl_stock_permissions_info i
            INNER JOIN tbl_stock_permissions p 
                ON i.Stock_Permission_id = p.Id AND i.SysK = p.SysK
            WHERE i.ItemId = @ItemId
            AND p.IsDeleted <> 1
            AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
            AND p.SysK = @SysK
            GROUP BY p.store_id
        ) so ON so.store_id = s.Id

        WHERE s.SysK = @SysK
        AND ISNULL(s.IsDeleted,0) <> 1

        ";

                var rawData = db.Database
                    .SqlQuery<StockInfoDTO>(sql, itemParam, dateParam, syskParam)
                    .ToList();

                var product = db.tbl_product
                    .Include("tbl_units")
                    .FirstOrDefault(x => x.Id == itemId && x.SysK == sysk);

                decimal unitQty = product?.tbl_units?.QuantityFromParent ?? 1;
                if (unitQty == 0) unitQty = 1;

                return rawData.Select(x => new StockInfoDTO
                {
                    StoreId = x.StoreId,
                    StoreName = x.StoreName,
                    OpenBalance = x.OpenBalance,
                    StockIn = x.StockIn / unitQty,
                    StockOut = x.StockOut / unitQty,
                    Balance = x.OpenBalance + ((x.StockIn - x.StockOut) / unitQty)
                }).ToList();
            }
        }

        public BalanceInfo GetComponentStockInfo(string Id, string sysk, string StoreId = null, DateTime? beforeDate = null)
        {
            if (string.IsNullOrEmpty(sysk))
                throw new ArgumentException("SysK is required", nameof(sysk));

            try
            {
                using (Entities db = new Entities(con))
                {
                    var component = db.tbl_component.FirstOrDefault(p => p.Id == Id && p.SysK == sysk);
                    if (component == null)
                    {
                        return new BalanceInfo
                        {
                            Balance = 0,
                            StockIn = 0,
                            StockOut = 0,
                            OpenBalance = 0,
                            UnitId = null,
                        };
                    }

                    // نجهز الباراميترات
                    var storeParam = new SqlParameter("@StoreId", (object)StoreId ?? DBNull.Value);
                    var compParam = new SqlParameter("@CompId", Id);
                    var dateParam = new SqlParameter("@BeforeDate", (object)beforeDate ?? DBNull.Value);
                    var syskParam = new SqlParameter("@SysK", sysk);

                    string sql = @"
                SELECT 
	                ISNULL((
		                SELECT SUM(CAST(Quantity AS decimal(18,4))) 
		                FROM tbl_stock_open_balance 
		                WHERE ComponentId = @CompId
		                AND (@StoreId IS NULL OR StoreId = @StoreId)
		                AND SysK = @SysK
	                ),0) AS OpenBalance,
	                ISNULL((
		                SELECT SUM(CAST(i.stock_in AS decimal(18,4))) 
		                FROM tbl_stock_permissions_info i
		                INNER JOIN tbl_stock_permissions p ON i.Stock_Permission_id = p.Id AND i.SysK = p.SysK
		                WHERE i.component_Id = @CompId
                        AND p.IsDeleted <> 1 AND i.IsDeleted <> 1
		                AND (@StoreId IS NULL OR p.store_id = @StoreId)
		                AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
		                AND p.SysK = @SysK
	                ),0) AS StockIn,
	                ISNULL((
		                SELECT SUM(CAST(i.stock_out AS decimal(18,4))) 
		                FROM tbl_stock_permissions_info i
		                INNER JOIN tbl_stock_permissions p ON i.Stock_Permission_id = p.Id AND i.SysK = p.SysK
		                WHERE i.component_Id = @CompId
                        AND p.IsDeleted <> 1 AND i.IsDeleted <> 1
		                AND (@StoreId IS NULL OR p.store_id = @StoreId)
		                AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
		                AND p.SysK = @SysK
	                ),0) AS StockOut
            ";

                    var result = db.Database.SqlQuery<TempBalanceResult>(sql, compParam, storeParam, dateParam, syskParam).FirstOrDefault();

                    decimal unitQty = component.tbl_units?.QuantityFromParent ?? 1;
                    if (unitQty == 0) unitQty = 1;

                    return new BalanceInfo
                    {
                        OpenBalance = result.OpenBalance,
                        Balance = result.OpenBalance + ((result.StockIn - result.StockOut) / unitQty),
                        StockIn = result.StockIn / unitQty,
                        StockOut = result.StockOut / unitQty,
                        UnitId = component.UnitId
                    };
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return null;
            }
        }
        public BalanceInfo GetItemStockInfo(string Id, string sysk, string StoreId = null, DateTime? beforeDate = null)
        {
            if (string.IsNullOrEmpty(sysk))
                throw new ArgumentException("SysK is required", nameof(sysk));

            try
            {
                using (Entities db = new Entities(con))
                {
                    var product = db.tbl_product.FirstOrDefault(p => p.Id == Id && p.SysK == sysk);
                    if (product == null)
                    {
                        return new BalanceInfo
                        {
                            Balance = 0,
                            StockIn = 0,
                            StockOut = 0,
                            OpenBalance = 0,
                            UnitId = null
                        };
                    }

                    // نجهز الباراميترات
                    var storeParam = new SqlParameter("@StoreId", (object)StoreId ?? DBNull.Value);
                    var compParam = new SqlParameter("@ItemId", Id);
                    var dateParam = new SqlParameter("@BeforeDate", (object)beforeDate ?? DBNull.Value);
                    var syskParam = new SqlParameter("@SysK", sysk);

                    string sql = @"
                SELECT 
	                ISNULL((
		                SELECT SUM(CAST(Quantity AS decimal(18,4))) 
		                FROM tbl_stock_open_balance 
		                WHERE ProductId = @ItemId
		                AND (@StoreId IS NULL OR StoreId = @StoreId)
		                AND SysK = @SysK
	                ),0) AS OpenBalance,
	                ISNULL((
		                SELECT SUM(CAST(i.stock_in AS decimal(18,4))) 
		                FROM tbl_stock_permissions_info i
		                INNER JOIN tbl_stock_permissions p ON i.Stock_Permission_id = p.Id And i.SysK = p.SysK
		                WHERE i.ItemId = @ItemId
		                AND p.IsDeleted <> 1
		                AND (@StoreId IS NULL OR p.store_id = @StoreId)
		                AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
		                AND p.SysK = @SysK
	                ),0) AS StockIn,
	                ISNULL((
		                SELECT SUM(CAST(i.stock_out AS decimal(18,4))) 
		                FROM tbl_stock_permissions_info i
		                INNER JOIN tbl_stock_permissions p ON i.Stock_Permission_id = p.Id And i.SysK = p.SysK
		                WHERE i.ItemId = @ItemId
		                AND p.IsDeleted <> 1
		                AND (@StoreId IS NULL OR p.store_id = @StoreId)
		                AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
		                AND p.SysK = @SysK
	                ),0) AS StockOut
            ";

                    var result = db.Database.SqlQuery<TempBalanceResult>(sql, compParam, storeParam, dateParam, syskParam).FirstOrDefault();

                    decimal unitQty = product.tbl_units?.QuantityFromParent ?? 1;
                    if (unitQty == 0) unitQty = 1;

                    return new BalanceInfo
                    {
                        OpenBalance = result.OpenBalance,
                        Balance = result.OpenBalance + ((result.StockIn - result.StockOut) / unitQty),
                        StockIn = result.StockIn / unitQty,
                        StockOut = result.StockOut / unitQty,
                        UnitId = product.UnitId
                    };
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return null;
            }
        }


        private class TempBalanceResult
        {
            public decimal OpenBalance { get; set; }
            public decimal StockIn { get; set; }
            public decimal StockOut { get; set; }
        }


        private List<SqlParameter> CreateBaseParams(
        string sysk,
        string itemId,
        string storeId = null,
        DateTime? fromDate = null,
        DateTime? toDate = null)
        {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@SysK", sysk),
                new SqlParameter("@ItemId", itemId)
            };

            if (!string.IsNullOrEmpty(storeId))
                parameters.Add(new SqlParameter("@StoreId", storeId));

            if (fromDate.HasValue)
                parameters.Add(new SqlParameter("@FromDate", fromDate.Value));

            if (toDate.HasValue)
                parameters.Add(new SqlParameter("@ToDate", toDate.Value));

            return parameters;
        }

        public ItemCycleVM GetItemCycle(string itemId, string barcode, string sysk, string storeId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            tbl_product item = null;

            if (!string.IsNullOrEmpty(barcode))
            {
                item = db.tbl_product
                    .FirstOrDefault(p =>
                        p.SysK == sysk &&
                        p.Barcode == barcode &&
                        (p.IsDeleted == null || p.IsDeleted != true));
            }
            else if (!string.IsNullOrEmpty(itemId))
            {
                item = db.tbl_product
                    .FirstOrDefault(p =>
                        p.SysK == sysk &&
                        p.Id == itemId &&
                        (p.IsDeleted == null || p.IsDeleted != true));
            }

            if (item == null)
                throw new Exception(Messages.ItemNotFound);

            string searchWithStore = "";
            var stockInfoList = GetItemStockInfoForAllStores(item.Id, sysk);

            if (!string.IsNullOrEmpty(storeId))
            {
                searchWithStore = " AND tbl_stock_permissions.store_id = @StoreId";
            }

            string searchWithDatePurchases = "";
            if (fromDate != null)
                searchWithDatePurchases += $" and tbl_purchase_bills.Date >= @FromDate ";
            if (toDate != null)
                searchWithDatePurchases += $" and tbl_purchase_bills.Date <= @ToDate ";


            #region get purchases Details
            string purchaseInvoice = LocalizationHelper.IsEnglish ? "Purchase Invoice" : "فاتورة شراء";
            string purchaseReturn = LocalizationHelper.IsEnglish ? "Purchase Return" : "مرتجع شراء";

            string Query = $@"SELECT
                                BillCount,
                                Barcode,
                                TypeName,

                                CAST(SUM(PurchasedQuantity) AS FLOAT) AS PurchasedQuantity,
                                CAST(SUM(RefundQuantity) AS FLOAT) AS RefundQuantity,

                                FORMAT([Date], 'yyyy-MM-dd hh:mm tt') AS [Date],

                                CAST(SUM(Quantity) AS FLOAT) AS Quantity,

                                trxUnitName AS UnitName,

                                CAST(
                                    CASE
                                        WHEN Quantity = 0 THEN 0
                                        ELSE (TotalPrice / ABS(Quantity))
                                    END AS FLOAT
                                ) AS Price,

                                TotalPrice AS Total,
                                Client_Name AS ClientName

                            FROM
                            (
                                SELECT
                                    t.Id,

                                    b.No AS BillCount,

                                    p.Barcode,

                                    (
                                        CASE
                                            WHEN b.Is_Refund = 0 THEN t.Quantity
                                            ELSE 0
                                        END
                                        -
                                        CASE
                                            WHEN b.Is_Refund = 1 THEN t.Quantity
                                            ELSE 0
                                        END
                                    ) AS Quantity,

                                    t.TotalPrice,

                                    u.Name AS trxUnitName,

                                    b.[Date],

                                    c.Client_Name,

                                    -------------------------------------------------------------------
                                    -- Purchased Quantity (converted to Product Selling Unit)
                                    -------------------------------------------------------------------
                                    CASE
                                        WHEN b.Is_Refund = 0 THEN
                                            (
                                                t.Quantity
                                                * ISNULL(u.QuantityFromParent, 1)
                                            )
                                            / ISNULL(itemUnit.QuantityFromParent, 1)
                                        ELSE 0
                                    END AS PurchasedQuantity,

                                    -------------------------------------------------------------------
                                    -- Refund Quantity (converted to Product Selling Unit)
                                    -------------------------------------------------------------------
                                    CASE
                                        WHEN b.Is_Refund = 1 THEN
                                            (
                                                t.Quantity
                                                * ISNULL(u.QuantityFromParent, 1)
                                            )
                                            / ISNULL(itemUnit.QuantityFromParent, 1)
                                        ELSE 0
                                    END AS RefundQuantity,

                                    CASE
                                        WHEN b.Is_Refund = 1
                                            THEN N'{purchaseReturn}'
                                        ELSE N'{purchaseInvoice}'
                                    END AS TypeName

                                FROM tbl_Purchase_Bill_Transactions t

                                    INNER JOIN tbl_purchase_bills b
                                        ON t.Bill_Id = b.Id
                                        AND t.SysK = b.SysK

                                    LEFT JOIN tbl_clients c
                                        ON b.Client_Id = c.Id
                                        AND c.SysK = b.SysK

                                    INNER JOIN tbl_units u 
                                        ON t.UnitId = u.Id
                                        AND u.SysK = t.SysK

                                    INNER JOIN tbl_product p
                                        ON t.ItemId = p.Id
                                        AND p.SysK = t.SysK

                                    -- Product Selling Unit
                                    INNER JOIN tbl_units itemUnit
                                        ON itemUnit.Id = p.UnitId
                                        AND itemUnit.SysK = p.SysK

                                    INNER JOIN tbl_stores s
                                        ON b.Store_Id = s.Id
                                        AND s.SysK = b.SysK

                                    INNER JOIN tbl_stock_permissions 
                                        ON b.Id = tbl_stock_permissions.ConstraintRowId
                                        AND tbl_stock_permissions.SysK = b.SysK

                                WHERE
                                    (b.IsDeleted IS NULL OR b.IsDeleted <> 1)
                                    AND t.SysK = @SysK
                                    AND t.ItemId = @ItemId
                                    {searchWithStore}
                                    {searchWithDatePurchases}

                            ) x

                            GROUP BY
                                BillCount,
                                Barcode,
                                TypeName,
                                [Date],
                                Quantity,
                                trxUnitName,
                                TotalPrice,
                                Client_Name;";

            DataTable purchasesDT = d.GetDataTable(Query, CreateBaseParams(sysk, item.Id, storeId, fromDate, toDate));

            decimal purchasedQ = purchasesDT.AsEnumerable()
                .Sum(r => Convert.ToDecimal(r["PurchasedQuantity"]));

            decimal refundedQ = purchasesDT.AsEnumerable()
                .Sum(r => Convert.ToDecimal(r["RefundQuantity"]));

            decimal netPurchasedQ = purchasedQ - refundedQ;
            #endregion

            string searchWithDateSales = "";
            if (fromDate != null)
                searchWithDateSales += $" and tbl_SaleBills.Date >= @FromDate ";
            if (toDate != null)
                searchWithDateSales += $" and tbl_SaleBills.Date <= @ToDate ";



            #region get Sales Details

            string salesInvoice = LocalizationHelper.IsEnglish ? "Sales Invoice" : "فاتورة بيع";
            string salesReturn = LocalizationHelper.IsEnglish ? "Sales Return" : "مرتجع مبيع";

            string Query2 = $@"SELECT
                                    BillCount,
                                    Barcode,
                                    TypeName,

                                    CAST(SUM(SoldQuantity) AS FLOAT) AS SoldQuantity,
                                    CAST(SUM(RefundedQuantity) AS FLOAT) AS RefundedQuantity,

                                    FORMAT(BillDate, 'yyyy-MM-dd hh:mm tt') AS [Date],

                                    CAST(SUM(Quantity) AS FLOAT) AS Quantity,

                                    trxUnitName AS UnitName,

                                    CAST(
                                        CASE
                                            WHEN Quantity = 0 THEN 0
                                            ELSE (TotalPrice / ABS(Quantity))
                                        END AS FLOAT
                                    ) AS Price,

                                    TotalPrice AS Total,

                                    Client_Name AS ClientName

                                FROM
                                (
                                    SELECT
                                        t.Id,

                                        b.Count AS BillCount,

                                        p.Barcode,

                                        CASE
                                            WHEN b.Is_Refund = 1
                                                THEN -1 * t.Quantity
                                            ELSE t.Quantity
                                        END AS Quantity,

                                        t.TotalPrice,

                                        u.Name AS trxUnitName,

                                        b.[Date] AS BillDate,

                                        c.Client_Name,

                                        ------------------------------------------------------------------
                                        -- Refunded Quantity (Product Selling Unit)
                                        ------------------------------------------------------------------
                                        CASE
                                            WHEN b.Is_Refund = 1 THEN
                                                (
                                                    t.Quantity
                                                    * ISNULL(u.QuantityFromParent, 1)
                                                )
                                                / ISNULL(itemUnit.QuantityFromParent, 1)
                                            ELSE 0
                                        END AS RefundedQuantity,

                                        ------------------------------------------------------------------
                                        -- Sold Quantity (Product Selling Unit)
                                        ------------------------------------------------------------------
                                        CASE
                                            WHEN b.Is_Refund = 0 THEN
                                                (
                                                    t.Quantity
                                                    * ISNULL(u.QuantityFromParent, 1)
                                                )
                                                / ISNULL(itemUnit.QuantityFromParent, 1)
                                            ELSE 0
                                        END AS SoldQuantity,

                                        CASE
                                            WHEN b.Is_Refund = 1
                                                THEN N'{salesReturn}'
                                            ELSE N'{salesInvoice}'
                                        END AS TypeName

                                    FROM tbl_sale_bill_transactions t

                                        INNER JOIN tbl_SaleBills b
                                            ON t.sale_bill_Id = b.Id
                                           AND t.SysK = b.SysK

                                        LEFT JOIN tbl_clients c
                                            ON b.Client_Id = c.Id
                                           AND c.SysK = b.SysK

                                        INNER JOIN tbl_units u
                                            ON t.UnitId = u.Id
                                           AND u.SysK = t.SysK

                                        INNER JOIN tbl_product p
                                            ON t.Product_Id = p.Id
                                           AND p.SysK = t.SysK

                                        -- وحدة بيع الصنف
                                        INNER JOIN tbl_units itemUnit
                                            ON itemUnit.Id = p.UnitId
                                           AND itemUnit.SysK = p.SysK

                                        INNER JOIN tbl_stock_permissions 
                                            ON b.Id = tbl_stock_permissions.ConstraintRowId
                                           AND tbl_stock_permissions.SysK = b.SysK

                                    WHERE
                                        (t.IsDeleted = 0 OR t.IsDeleted IS NULL)
                                        AND (b.IsDeleted IS NULL OR b.IsDeleted <> 1)
                                        AND t.SysK = @SysK
                                        AND t.Product_Id = @ItemId
                                        {searchWithStore}
                                        {searchWithDateSales}

                                ) x

                                GROUP BY
                                    BillCount,
                                    Barcode,
                                    TypeName,
                                    BillDate,
                                    Quantity,
                                    trxUnitName,
                                    TotalPrice,
                                    Client_Name;";

            DataTable salesDT = d.GetDataTable(Query2, CreateBaseParams(sysk, item.Id, storeId, fromDate, toDate));
            decimal salesQ = salesDT.AsEnumerable()
                .Sum(r => Convert.ToDecimal(r["SoldQuantity"]));

            decimal refundedsalesQ = Math.Abs(
                salesDT.AsEnumerable()
                .Sum(r => Convert.ToDecimal(r["RefundedQuantity"]))
            );

            decimal netSalesQ = salesQ - refundedsalesQ;
            #endregion

            string searchWithDateInventory = "";
            if (fromDate != null)
                searchWithDateInventory += $" and tbl_Inventory_adjustment.Date >= @FromDate ";
            if (toDate != null)
                searchWithDateInventory += $" and tbl_Inventory_adjustment.Date <= @ToDate ";

            #region get Inventory Details
            string searchWithStore2 = "";

            if (!string.IsNullOrEmpty(storeId))
            {
                searchWithStore2 = " AND tbl_Inventory_adjustment.storeId = @StoreId";
            }

            string Query3 = $@"SELECT   (tbl_stock_permissions_info.stock_in - tbl_stock_permissions_info.stock_out)/tbl_units.QuantityFromParent as quantity, tbl_users.user_name, tbl_Inventory_adjustment.number, tbl_Inventory_adjustment.date, tbl_units.Name as unitName
                               FROM tbl_stock_permissions_info INNER JOIN 
                                    tbl_stock_permissions ON tbl_stock_permissions_info.stock_permission_id = tbl_stock_permissions.id
                                AND tbl_stock_permissions_info.SysK = tbl_stock_permissions.SysK INNER JOIN 
                                    tbl_Inventory_adjustment ON tbl_stock_permissions.ConstraintRowId = tbl_Inventory_adjustment.Id
                                AND tbl_Inventory_adjustment.SysK = tbl_stock_permissions.SysK INNER JOIN 
                                    tbl_users ON tbl_Inventory_adjustment.user_id = tbl_users.Id
                                AND tbl_users.SysK = tbl_Inventory_adjustment.SysK INNER JOIN 
                                    tbl_product ON tbl_stock_permissions_info.ItemId = tbl_product.Id
                                AND tbl_product.SysK = tbl_stock_permissions_info.SysK INNER JOIN 
                                    tbl_units ON tbl_product.UnitId = tbl_units.Id
                                AND tbl_units.SysK = tbl_product.SysK
                                
                               WHERE    (tbl_stock_permissions_info.IsDeleted IS NULL OR tbl_stock_permissions_info.IsDeleted <> 1) 
                                        And tbl_stock_permissions_info.SysK= @SysK
                                        and (tbl_stock_permissions_info.ItemId = @ItemId)
                                        {searchWithStore2} {searchWithDateInventory}";
            DataTable inventoryDT = d.GetDataTable(Query3, CreateBaseParams(sysk, item.Id, storeId, fromDate, toDate));
            #endregion

            string searchWithDateTransfer = "";
            if (fromDate != null)
                searchWithDateTransfer += $" and tble_stock_transfers.Date_Time >= @FromDate ";
            if (toDate != null)
                searchWithDateTransfer += $" and tble_stock_transfers.Date_Time <= @ToDate ";

            #region get Stock Transfer Details
            string Query4 = $@"SELECT        tbl_stores.Id AS StoreId, tble_stock_transfers.No AS NoTransfer, tble_stock_transfers.Date_Time AS Date, tbl_stores.store_name, tbl_units.Name AS UnitName, Convert(float,tbl_stock_permissions_info.stock_in)/tbl_units.QuantityFromParent AS stock_in, 
                                            Convert(float,tbl_stock_permissions_info.stock_out)/tbl_units.QuantityFromParent AS stock_out, tbl_users.user_name, tbl_units_1.QuantityFromParent AS ItemQuaFromParent, tbl_units.QuantityFromParent AS InfoQuaFromParent , (tbl_stock_permissions_info.stock_in *  tbl_units.QuantityFromParent / tbl_units_1.QuantityFromParent) AS StockIN , (tbl_stock_permissions_info.stock_out *  tbl_units.QuantityFromParent / tbl_units_1.QuantityFromParent) AS StockOUT
                               FROM tble_stock_transfers INNER JOIN 
                                    tbl_users ON tble_stock_transfers.user_id = tbl_users.Id
                                AND tbl_users.SysK = tble_stock_transfers.SysK INNER JOIN 
                                    tbl_stock_permissions ON tble_stock_transfers.Id = tbl_stock_permissions.ConstraintRowId
                                AND tbl_stock_permissions.SysK = tble_stock_transfers.SysK INNER JOIN 
                                    tbl_stores ON tbl_stock_permissions.store_id = tbl_stores.Id
                                AND tbl_stores.SysK = tbl_stock_permissions.SysK INNER JOIN
                                    tbl_stock_permissions_info ON tbl_stock_permissions.id = tbl_stock_permissions_info.stock_permission_id
                                AND tbl_stock_permissions_info.SysK = tbl_stock_permissions.SysK INNER JOIN
                                    tbl_product ON tbl_stock_permissions_info.ItemId = tbl_product.Id
                                AND tbl_product.SysK = tbl_stock_permissions_info.SysK INNER JOIN 
                                    tbl_units ON tbl_stock_permissions_info.TrxUnitId = tbl_units.Id
                                AND tbl_units.SysK = tbl_stock_permissions_info.SysK INNER JOIN
                                    tbl_units AS tbl_units_1 ON tbl_product.unitId = tbl_units_1.Id
                                AND tbl_units_1.SysK = tbl_product.SysK
                               WHERE (tbl_stock_permissions.IsDeleted IS NULL OR tbl_stock_permissions.IsDeleted <> 1) 										
                                        and (tbl_stock_permissions_info.SysK = @SysK)
                                        and (tbl_stock_permissions_info.ItemId = @ItemId)
                                        {searchWithStore} {searchWithDateTransfer}";
            DataTable transferDT = d.GetDataTable(Query4, CreateBaseParams(sysk, item.Id, storeId, fromDate, toDate));

            decimal StockIN = 0;
            decimal StockOUT = 0;

            var stockinList = transferDT.Rows.Cast<DataRow>().ToList().Select(p => Convert.ToDecimal(p["stock_in"])).Where(p => p > 0).ToList();
            if (stockinList.Count > 0)
                StockIN = stockinList.Sum();

            var stockoutList = transferDT.Rows.Cast<DataRow>().ToList().Select(p => Convert.ToDecimal(p["stock_out"])).Where(p => p > 0).ToList();
            if (stockoutList.Count > 0)
                StockOUT = stockoutList.Sum();
            #endregion

            #region get Mortals
            string Query5 = $@"SELECT        m.storeId AS StoreId, m.number AS No, m.date AS Date, tbl_stores.store_name, tbl_units.Name AS UnitName, CAST(MortalCount AS FLOAT) AS MortalQuantity, tbl_users.user_name AS MortalUserName
                               FROM Mortals as m
							        INNER JOIN MortalDetails ON m.Id = MortalDetails.MortalId 
							        INNER JOIN tbl_stock_permissions ON m.Id = tbl_stock_permissions.ConstraintRowId AND tbl_stock_permissions.SysK = m.SysK
							        INNER JOIN tbl_stock_permissions_info ON tbl_stock_permissions.id = tbl_stock_permissions_info.stock_permission_id AND tbl_stock_permissions_info.SysK = tbl_stock_permissions.SysK
							        INNER JOIN tbl_users ON m.user_id = tbl_users.Id AND tbl_users.SysK = m.SysK
							        INNER JOIN tbl_stores ON m.storeId = tbl_stores.Id AND tbl_stores.SysK = m.SysK
							        INNER JOIN tbl_product ON MortalDetails.ProductId = tbl_product.Id AND tbl_product.SysK = m.SysK
							        INNER JOIN tbl_units ON tbl_product.unitId = tbl_units.Id AND tbl_units.SysK = m.SysK

                               WHERE (tbl_stock_permissions.IsDeleted IS NULL OR tbl_stock_permissions.IsDeleted <> 1) 										
                                        and (tbl_stock_permissions_info.SysK = @SysK)
                                        and (tbl_stock_permissions_info.ItemId = @ItemId)
                                        {searchWithStore} {searchWithDateTransfer}";

            DataTable mortalDT = d.GetDataTable(Query5, CreateBaseParams(sysk, item.Id, storeId, fromDate, toDate));

            #endregion

            decimal priceList = item.PriceList;
            decimal purchasePrice = item.PurchasePrice ?? 0;

            decimal totalGain = 0;

            if (purchasePrice != 0)
            {
                decimal s = priceList - purchasePrice;
                totalGain = Math.Round(Convert.ToDecimal(((s / purchasePrice) * 100).ToString("G29")), 2);
            }
            else
            {
                totalGain = 100;
            }

            var purchasesList = DataTableToList<ItemPurchaseCycleDTO>(purchasesDT);
            var salesesList = DataTableToList<ItemSalesCycleDTO>(salesDT);
            var inventoryList = DataTableToList<ItemInventoryCycleDTO>(inventoryDT);
            var transferList = DataTableToList<ItemStockTransferDTO>(transferDT);
            var mortalsList = DataTableToList<MortalsDTO>(mortalDT);

            var reports = GetItemReport(itemId, storeId, sysk, fromDate, toDate);

            var itemInfo = new ItemInfo
            {
                ItemId = item.Id,
                ItemName = item.Name,
                ItemBarcode = item.Barcode,
                UnitName = item.tbl_units.Name ?? "",
                CategoryName = item.tbl_categories.category_name,
                SalePrice = item.PriceList,
                PurchasePrice = item.PurchasePrice ?? 0,
            };
            var totals = new Totals
            {
                TotalPurchasesQuantity = purchasedQ,
                TotalRefundPurchasesQuantity = refundedQ,
                NetPurchasesQuantity = netPurchasedQ,
                TotalSalesQuantity = salesQ,
                TotalRefundSalesQuantity = refundedsalesQ,
                NetSalesQuantity = netSalesQ,
                TotalTransferInQuantity = StockIN,
                TotalTransferOutQuantity = StockOUT,
            };

            return new ItemCycleVM
            {
                ItemInfo = itemInfo,
                Totals = totals,
                StockInfo = stockInfoList,
                Purchases = purchasesList,
                Sales = salesesList,
                InventorySettlement = inventoryList,
                StockTransfers = transferList,
                Mortals = mortalsList,
                Reporting = reports
            };
        }

        private List<StockCardReportDTO> GetItemReport(string itemId, string storeId, string sysK, DateTime? fromDate = null, DateTime? toDate = null)
        {
            string where = "";
            string openingBalance = LocalizationHelper.IsEnglish ? "Opening Balance" : "رصيد أول المدة";
            string operationNameColumn = LocalizationHelper.IsEnglish ? "type.NameEN" : "type.Name";
            if (fromDate != null)
                where += $"and perm.date >= @FromDate ";

            if (toDate != null)
                where += $"and perm.date <= @ToDate ";

            if (storeId != null)
                where += $"and perm.store_id = @StoreId ";

            string query = $@"
            WITH AllOperations AS (
                SELECT 
                    ISNULL(saleBill.Count, 
                    ISNULL(purBill.No, 
                    ISNULL(transfer.No, 
                    ISNULL(inventory.number, 
                    ISNULL(empConsumption.No, 
					ISNULL(manufactor.No,
					ISNULL(mortal.number,0))))))) AS OperationNo,

                    store.store_name AS StoreName,
                    tbl_users.user_name AS UserName,
                    item.Barcode AS Barcode,
                    type.Id AS TypeId,
                    {operationNameColumn} AS OperationName,
                    CAST(info.stock_out AS FLOAT) AS Outgoing,
                    CAST(info.stock_in AS FLOAT) AS Incoming,
                    perm.date AS Date,
                    trxUnit.Name AS UnitName,
                    client.client_name AS ClientName,
                    ISNULL(trxUnit.QuantityFromParent, 1) AS trxQtyFromParent,
                    ISNULL(itemUnit.QuantityFromParent, 1) AS itemQtyFromParent,
			        0 AS IsOpenBalance
                FROM tbl_stock_permissions_info AS info
                INNER JOIN tbl_product AS item ON item.Id = info.ItemId And item.SysK = info.SysK  
                INNER JOIN tbl_units AS trxUnit ON trxUnit.Id = info.TrxUnitId And trxUnit.SysK = info.SysK
                INNER JOIN tbl_units AS itemUnit ON itemUnit.Id = item.UnitId And itemUnit.SysK = item.SysK 
                INNER JOIN tbl_stock_permissions AS perm ON info.stock_permission_id = perm.id And info.SysK = perm.SysK 
                INNER JOIN tbl_stores AS store ON store.Id = perm.store_id And store.SysK = perm.SysK
                INNER JOIN tbl_constraint_types AS type ON type.Id = perm.ConstraintTypeId And type.SysK = perm.SysK

                LEFT JOIN tbl_SaleBills AS saleBill ON perm.ConstraintRowId = saleBill.Id And saleBill.SysK = perm.SysK
                LEFT JOIN tbl_purchase_bills AS purBill ON perm.ConstraintRowId = purBill.Id And purBill.SysK = perm.SysK
                LEFT JOIN tble_stock_transfers AS transfer ON perm.ConstraintRowId = transfer.Id And transfer.SysK = perm.SysK
                LEFT JOIN tbl_Inventory_adjustment AS inventory ON perm.ConstraintRowId = inventory.Id And inventory.SysK = perm.SysK
                LEFT JOIN tbl_employees_consumptions AS empConsumption ON perm.ConstraintRowId = empConsumption.Id And empConsumption.SysK = perm.SysK
                LEFT JOIN tbl_manufactoring AS manufactor ON perm.ConstraintRowId = manufactor.Id And manufactor.SysK = perm.SysK
                LEFT JOIN tbl_clients AS client ON client.Id = ISNULL(saleBill.Client_Id, purBill.Client_Id) And client.SysK = ISNULL(saleBill.SysK, purBill.SysK)
				LEFT JOIN Mortals AS mortal ON perm.ConstraintRowId = mortal.Id AND mortal.SysK = perm.SysK
                INNER JOIN tbl_users ON tbl_users.Id = ISNULL(saleBill.User_Id, 
                    ISNULL(purBill.casher_Id, 
                    ISNULL(transfer.user_id, 
                    ISNULL(inventory.user_id, 
                    ISNULL(empConsumption.CasherId,
				    ISNULL(manufactor.UserId, mortal.user_id)))))) 
                And
                    tbl_users.SysK = ISNULL(saleBill.SysK, 
                    ISNULL(purBill.SysK, 
                    ISNULL(transfer.SysK, 
                    ISNULL(inventory.SysK, 
                    ISNULL(empConsumption.SysK,       
				    ISNULL(manufactor.SysK,mortal.SysK))))))


                WHERE (ISNULL(info.IsDeleted, 0) <> 1)
                  AND info.ItemId = @ItemId
                  And info.SysK = @SysK
                  {where}
            ),

            OpenBalance AS (
                SELECT
                    openBal.No AS OperationNo,
                    store.store_name AS StoreName,
                    users.user_name AS UserName,
                    item.Barcode AS Barcode,
                    CAST(NULL AS INT) AS TypeId,
                    N'{openingBalance}' AS OperationName,
                    CAST(0 AS FLOAT) AS Outgoing,
                    CAST(openBal.Quantity AS FLOAT) AS Incoming,
                    openBal.CreatedDate AS Date,
                    unit.Name AS UnitName,
                    NULL AS ClientName,
                    ISNULL(unit.QuantityFromParent, 1) AS trxQtyFromParent,
                    ISNULL(itemUnit.QuantityFromParent, 1) AS itemQtyFromParent,
			        1 AS IsOpenBalance
                FROM tbl_stock_open_balance AS openBal
                INNER JOIN tbl_product AS item ON item.Id = openBal.ProductId And item.SysK = openBal.SysK
                INNER JOIN tbl_stores AS store ON store.Id = openBal.StoreId And store.SysK = openBal.SysK
                INNER JOIN tbl_units AS unit ON unit.Id = openBal.UnitId And unit.SysK = openBal.SysK
                INNER JOIN tbl_units AS itemUnit ON itemUnit.Id = item.UnitId And itemUnit.SysK = item.SysK
                LEFT JOIN tbl_users AS users ON users.Id = openBal.CreatedUserId And users.SysK = openBal.SysK
                WHERE (ISNULL(openBal.IsDeleted, 0) <> 1)
                  AND openBal.ProductId =  @ItemId
                  And openBal.SysK = @SysK
                  {(storeId != null ? $"AND openBal.StoreId = @StoreId" : "")}
            )

            SELECT 
                OperationNo,
                OperationName,
                Date AS Date,
                UnitName,
                ClientName,
                StoreName,
                CAST(
                    CASE
                        WHEN IsOpenBalance = 1
                            THEN Incoming
                        ELSE
                            Incoming / NULLIF(trxQtyFromParent,0)
                    END
                AS DECIMAL(18,2)) AS Incoming,
                CAST(Outgoing / NULLIF(trxQtyFromParent,0) AS DECIMAL(18,2)) AS Outgoing,
                ROUND(
                    CAST(
                        SUM(
                            CASE
                                WHEN IsOpenBalance = 1
                                    THEN (Incoming - Outgoing)
                                ELSE
                                    (Incoming - Outgoing)
                                    / NULLIF(itemQtyFromParent,0)
                            END
                        )
                        OVER (
                            ORDER BY
                                CASE WHEN OperationName = N'{openingBalance}' THEN 0 ELSE 1 END,
                                COALESCE(Date, GETDATE()),
                                OperationNo
                            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
                        )
                        AS DECIMAL(18,3)
                    ),
                    3
                ) AS Balance,
                UserName
            FROM (
                SELECT * FROM AllOperations
                UNION ALL
                SELECT * FROM OpenBalance
            ) AS Combined
            ORDER BY 
                CASE WHEN OperationName = N'{openingBalance}' THEN 0 ELSE 1 END,
                COALESCE(Date, GETDATE()), 
                OperationNo;
            ";
            DataTable repotsDT = d.GetDataTable(query, CreateBaseParams(sysK, itemId, storeId, fromDate, toDate));

            return DataTableToList<StockCardReportDTO>(repotsDT);
        }

        public tbl_product GetItem(string itemId, string sysK)
        {
            return db.tbl_product
                .Include("tbl_categories")
                .Include("tbl_units")
                .FirstOrDefault(p =>
                    p.Id == itemId &&
                    p.SysK == sysK &&
                    (p.IsDeleted == null || p.IsDeleted != true) &&
                    (p.Deleted == null || p.Deleted != true));
        }

        public tbl_product GetItemByBarcodeOrName(string barcode, string name, string sysK)
        {
            var query = db.tbl_product.Where(p =>
                p.SysK == sysK &&
                (p.IsDeleted == null || p.IsDeleted != true) &&
                (p.Deleted == null || p.Deleted != true));

            if (!string.IsNullOrWhiteSpace(barcode))
                query = query.Where(p => p.Barcode == barcode);
            else
                query = query.Where(p => p.Name == name);

            return query
                .Include("tbl_categories")
                .Include("tbl_units")
                .FirstOrDefault();
        }

    }
}

