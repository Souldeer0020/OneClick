using static OneClickData.Extentions.DataTableExtensions;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickData.ModelsMenue;
using System.Data.SqlClient;
using OneClickData.Models;
using OneClickData;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Helpers;

namespace OneClickBusiness.MenuhatBusiness
{
    public class ComponentCycleBusiness
    {
        Entities db = null;
        Functions d = null;
        string con = null;

        public ComponentCycleBusiness(string con)
        {
            this.con = con;
            d = new Functions(this.con);
            db = new Entities(this.con);
        }
        public List<StockInfoDTO> GetComponentStockInfoForAllStores(string componentId, string sysk, DateTime? beforeDate = null)
        {
            if (string.IsNullOrEmpty(sysk))
                throw new ArgumentException("SysK is required", nameof(sysk));

            using (Entities db = new Entities(con))
            {
                var compParam = new SqlParameter("@CompId", componentId);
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
            WHERE ComponentId = @CompId
            AND SysK = @SysK AND ISNULL(IsDeleted,0) <> 1
            GROUP BY StoreId
        ) ob ON ob.StoreId = s.Id

        LEFT JOIN (
            SELECT p.store_id, SUM(CAST(i.stock_in AS decimal(18,4))) AS StockIn
            FROM tbl_stock_permissions_info i
            INNER JOIN tbl_stock_permissions p 
                ON i.Stock_Permission_id = p.Id AND i.SysK = p.SysK
            WHERE i.component_Id = @CompId
            AND p.IsDeleted <> 1 AND i.IsDeleted <> 1
            AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
            AND p.SysK = @SysK
            GROUP BY p.store_id
        ) si ON si.store_id = s.Id

        LEFT JOIN (
            SELECT p.store_id, SUM(CAST(i.stock_out AS decimal(18,4))) AS StockOut
            FROM tbl_stock_permissions_info i
            INNER JOIN tbl_stock_permissions p 
                ON i.Stock_Permission_id = p.Id AND i.SysK = p.SysK
            WHERE i.component_Id = @CompId
            AND p.IsDeleted <> 1 AND i.IsDeleted <> 1
            AND (@BeforeDate IS NULL OR p.date <= @BeforeDate)
            AND p.SysK = @SysK
            GROUP BY p.store_id
        ) so ON so.store_id = s.Id

        WHERE s.SysK = @SysK
        AND ISNULL(s.IsDeleted,0) <> 1
        ";

                var rawData = db.Database
                    .SqlQuery<StockInfoDTO>(sql, compParam, dateParam, syskParam)
                    .ToList();

                var component = db.tbl_component
                    .Include("tbl_units")
                    .FirstOrDefault(x => x.Id == componentId && x.SysK == sysk);

                decimal unitQty = component?.tbl_units?.QuantityFromParent ?? 1;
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

        public ComponentCycleVM GetComponentCycle(string componentId, string barcode, string sysk, string storeId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            tbl_component component = null;

            if (!string.IsNullOrEmpty(barcode))
            {
                component = db.tbl_component
                    .FirstOrDefault(p =>
                        p.SysK == sysk &&
                        p.Barcode == barcode &&
                        (p.IsDeleted == null || p.IsDeleted != true));
            }
            else if (!string.IsNullOrEmpty(componentId))
            {
                component = db.tbl_component
                    .FirstOrDefault(p =>
                        p.SysK == sysk &&
                        p.Id == componentId &&
                        (p.IsDeleted == null || p.IsDeleted != true));
            }

            if (component == null)
                throw new Exception(Messages.ItemNotFound);

            List<StockInfoDTO> stockInfoList =
                GetComponentStockInfoForAllStores(component?.Id, sysk);
            string where = "";

            if (storeId != null)
                where += $"and perm.store_id = @StoreId ";

            if (fromDate != null)
                where += $" and perm.date >= @FromDate ";
            if (toDate != null)
                where += $" and perm.date <= @ToDate ";

            string operationNameColumn = LocalizationHelper.IsEnglish ? "type.NameEN" : "type.Name";
            string query = $@"WITH AllOperations AS (
        Select 
            (ISNULL(saleBill.Count, ISNULL(purBill.No, ISNULL(transfer.No, ISNULL(inventory.number, ISNULL(empConsumption.No, ISNULL(manufactor.No, ISNULL(mortal.number, 0)))))))) as BillCount, 
            store.store_name as StoreName, 
            tbl_users.user_name as UserName,
            (component.Barcode) as barcode,
            type.Id as Type,
            {operationNameColumn} AS TypeName,
            (Cast(info.stock_out AS float)) as OutQuantity,
            (Cast(info.stock_in AS float)) as InQuantity,
            (Format(perm.date, 'yyyy-MM-dd hh:mm tt')) as Date,
            (trxUnit.Name) as UnitName,
            (client.client_name) as ClientName,
            (ISNULL(trxUnit.QuantityFromParent, 1)) as trxQuantityFromParent,
            (ISNULL(componentUnit.QuantityFromParent, 1)) as componentQuantityFromParent
        From tbl_stock_permissions_info AS info 
        Inner Join tbl_component AS component ON component.Id = info.component_Id And component.SysK = info.SysK 
        Left Join tbl_units AS trxUnit ON trxUnit.Id = info.TrxUnitId And trxUnit.SysK = info.SysK 
        Inner Join tbl_units AS componentUnit ON componentUnit.Id = component.UnitId And componentUnit.SysK = component.SysK 
        Inner Join tbl_stock_permissions AS perm ON info.stock_permission_id = perm.id And info.SysK = perm.SysK 
        Inner Join tbl_stores AS store ON store.Id = perm.store_id And store.SysK = perm.SysK 
        Inner Join tbl_constraint_types AS type ON type.Id = perm.ConstraintTypeId And type.SysK = perm.SysK 
        
        Left Outer Join tbl_SaleBills AS saleBill ON perm.ConstraintRowId = saleBill.Id And perm.SysK = saleBill.SysK 
        Left Outer Join tbl_purchase_bills AS purBill ON perm.ConstraintRowId = purBill.Id And perm.SysK = purBill.SysK 
        Left Outer Join tble_stock_transfers AS transfer ON perm.ConstraintRowId = transfer.Id And perm.SysK = transfer.SysK 
        Left Outer Join tbl_Inventory_adjustment AS inventory ON perm.ConstraintRowId = inventory.Id And perm.SysK = inventory.SysK 
        Left Outer Join tbl_employees_consumptions AS empConsumption ON perm.ConstraintRowId = empConsumption.Id And perm.SysK = empConsumption.SysK 
        Left Outer Join tbl_manufactoring AS manufactor ON perm.ConstraintRowId = manufactor.Id And perm.SysK = manufactor.SysK 
        
        Left Outer Join Mortals AS mortal ON perm.ConstraintRowId = mortal.Id And perm.SysK = mortal.SysK 
        LEFT JOIN tbl_clients AS client ON client.Id = ISNULL(saleBill.Client_Id, purBill.Client_Id) AND client.SysK = ISNULL(saleBill.SysK, purBill.SysK) 
        left Join tbl_users ON tbl_users.Id = ISNULL(saleBill.User_Id, ISNULL(purBill.casher_Id, ISNULL(transfer.user_id, ISNULL(inventory.user_id, ISNULL(empConsumption.CasherId, ISNULL(manufactor.UserId, mortal.user_id))))))
        And tbl_users.SysK = ISNULL(saleBill.SysK, ISNULL(purBill.SysK, ISNULL(transfer.SysK, ISNULL(inventory.SysK, ISNULL(empConsumption.SysK, ISNULL(manufactor.SysK, mortal.SysK))))))
        
        Where (ISNULL(info.IsDeleted, 0) <> 1) and info.SysK = @SysK and (info.component_Id = @ItemId) {where}
    )
    select BillCount, Type, TypeName, 
           (OutQuantity / trxQuantityFromParent) as OutQuantity, 
           (InQuantity / trxQuantityFromParent) as InQuantity, 
           Date, UnitName, ClientName, trxQuantityFromParent, componentQuantityFromParent, UserName, StoreName,
           CAST(
               SUM(((InQuantity/ trxQuantityFromParent) - (OutQuantity/ trxQuantityFromParent)) * (trxQuantityFromParent / componentQuantityFromParent)) 
               OVER (ORDER BY COALESCE(Date, GETDATE()), BillCount ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) 
               AS FLOAT
           ) AS Balance
    from AllOperations
    ORDER BY COALESCE(Date, GETDATE()), BillCount;";

            DataTable dt = d.GetDataTable(query, CreateBaseParams(sysk, componentId, storeId, fromDate, toDate));

            var purchases = dt.Rows.Cast<DataRow>().Where(row => row["Type"].ToString() == "1" || row["Type"].ToString() == "3");
            var purchasesList = purchases.Select(x => new SaleAndPurchaseBillVM
            {
                BillNo = x["BillCount"].ToString(),
                Date = x["Date"].ToString(),
                Name = x["ClientName"].ToString(),
                OperationType = x["TypeName"].ToString(),
                Quantity = x["InQuantity"].ToString(),
                ReturnQuantity = x["OutQuantity"].ToString(),
                UnitName = x["UnitName"].ToString(),
            }).ToList();

            var sales = dt.Rows.Cast<DataRow>().Where(row => row["Type"].ToString() == "2" || row["Type"].ToString() == "4");
            var salesList = sales.Select(x => new SaleAndPurchaseBillVM
            {
                BillNo = x["BillCount"].ToString(),
                Date = x["Date"].ToString(),
                Name = x["ClientName"].ToString(),
                OperationType = x["TypeName"].ToString(),
                Quantity = x["OutQuantity"].ToString(),
                ReturnQuantity = x["InQuantity"].ToString(),
                UnitName = x["UnitName"].ToString(),
            }).ToList();

            var inventorySettlements = dt.Rows.Cast<DataRow>().Where(row => row["Type"].ToString() == "9");
            var inventoryList = inventorySettlements.Select(x => new InventorySettlementsVM
            {
                No = x["BillCount"].ToString(),
                Date = x["Date"].ToString(),
                StoreName = x["StoreName"].ToString(),
                Type = x["TypeName"].ToString(),
                StockIn = x["InQuantity"].ToString(),
                StockOut = x["OutQuantity"].ToString(),
                UnitName = x["UnitName"].ToString(),
                CasherName = x["UserName"].ToString(),
            }).ToList();

            var transfers = dt.Rows.Cast<DataRow>().Where(row => row["Type"].ToString() == "7" || row["Type"].ToString() == "8");
            var transferList = transfers.Select(x => new TransfersVM
            {
                No = x["BillCount"].ToString(),
                Date = x["Date"].ToString(),
                StoreName = x["StoreName"].ToString(),
                Type = x["TypeName"].ToString(),
                StockIn = x["InQuantity"].ToString(),
                StockOut = x["OutQuantity"].ToString(),
                UnitName = x["UnitName"].ToString(),
                CasherName = x["UserName"].ToString(),
            }).ToList();

            var manufacturing = dt.Rows.Cast<DataRow>().Where(row => row["Type"].ToString() == "12" || row["Type"].ToString() == "13");
            var manufacturingList = manufacturing.Select(x => new Manufacturing
            {
                No = x["BillCount"].ToString(),
                Date = x["Date"].ToString(),
                StoreName = x["StoreName"].ToString(),
                Import = x["InQuantity"].ToString(),
                Export = x["OutQuantity"].ToString(),
                UnitName = x["UnitName"].ToString(),
                UserName = x["UserName"].ToString(),
            }).ToList();

            var mortals = dt.Rows.Cast<DataRow>().Where(row => row["Type"].ToString() == "6");
            var mortalsList = mortals.Select(x => new Mortals
            {
                No = x["BillCount"].ToString(),
                Date = x["Date"].ToString(),
                StoreName = x["StoreName"].ToString(),
                UnitName = x["UnitName"].ToString(),
                MortalQuantity = x["OutQuantity"].ToString(),
                MortalUserName = x["UserName"].ToString()
            }).ToList();

            var reports = GetComponentReport(componentId, storeId, sysk, fromDate, toDate);
            var componentInfo = new ComponentInfo
            {
                Id = component.Id,
                Name = component?.Name ?? Messages.ComponentCard,
                Barcode = component.Barcode,
                UnitName = component?.tbl_units?.Name ?? "",
                CategoryName = component?.tbl_ComponentCategories?.Name ?? "",
                SalePrice = component?.Price ?? 0,
                PurchasePrice = component.PurchasePrice ?? 0,
            };

            return new ComponentCycleVM
            {
                ItemInfo = componentInfo,
                StockInfo = stockInfoList,
                Purchases = purchasesList,
                Sales = salesList,
                InventorySettlement = inventoryList,
                Manufacturing = manufacturingList,
                StockTransfers = transferList,
                Mortals = mortalsList,
                Reporting = reports
            };
        }

        private List<StockCardReportDTO> GetComponentReport(string itemId, string storeId, string sysK, DateTime? fromDate = null, DateTime? toDate = null)
        {
            string where = "";
            string openingBalance = LocalizationHelper.IsEnglish  ? "Opening Balance" : "رصيد أول المدة";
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
        ISNULL(manufactor.No, 0)))))) AS OperationNo,
        store.store_name AS StoreName,
        tbl_users.user_name AS UserName,
        component.Barcode AS Barcode,
        type.Id AS TypeId,
        {operationNameColumn} AS OperationName,
        CAST(info.stock_out AS FLOAT) AS Outgoing,
        CAST(info.stock_in AS FLOAT) AS Incoming,
        perm.date AS Date,
        trxUnit.Name AS UnitName,
        client.client_name AS ClientName,
        ISNULL(trxUnit.QuantityFromParent, 1) AS trxQtyFromParent,
        ISNULL(componentUnit.QuantityFromParent, 1) AS componentQtyFromParent,
        0 AS IsOpenBalance
    FROM tbl_stock_permissions_info AS info
    INNER JOIN tbl_component AS component ON component.Id = info.component_Id AND component.SysK = info.SysK
    INNER JOIN tbl_units AS trxUnit ON trxUnit.Id = info.TrxUnitId And info.SysK = trxUnit.SysK
    INNER JOIN tbl_units AS componentUnit ON componentUnit.Id = component.UnitId And componentUnit.SysK = component.SysK
    INNER JOIN tbl_stock_permissions AS perm ON info.stock_permission_id = perm.id And info.SysK = perm.SysK
    INNER JOIN tbl_stores AS store ON store.Id = perm.store_id And store.SysK = perm.SysK
    INNER JOIN tbl_constraint_types AS type ON type.Id = perm.ConstraintTypeId And type.SysK = perm.SysK

    LEFT JOIN tbl_SaleBills AS saleBill ON perm.ConstraintRowId = saleBill.Id And perm.SysK = saleBill.SysK
    LEFT JOIN tbl_purchase_bills AS purBill ON perm.ConstraintRowId = purBill.Id And perm.SysK = purBill.SysK
    LEFT JOIN tble_stock_transfers AS transfer ON perm.ConstraintRowId = transfer.Id And perm.SysK = transfer.SysK
    LEFT JOIN tbl_Inventory_adjustment AS inventory ON perm.ConstraintRowId = inventory.Id And perm.SysK = inventory.SysK
    LEFT JOIN tbl_employees_consumptions AS empConsumption ON perm.ConstraintRowId = empConsumption.Id And perm.SysK = empConsumption.SysK
    LEFT JOIN tbl_manufactoring AS manufactor ON perm.ConstraintRowId = manufactor.Id And perm.SysK = manufactor.SysK
    LEFT JOIN tbl_clients AS client ON client.Id = ISNULL(saleBill.Client_Id, purBill.Client_Id) And client.SysK = ISNULL(saleBill.SysK, purBill.SysK)
    LEFT JOIN tbl_users ON tbl_users.Id = ISNULL(saleBill.User_Id, 
        ISNULL(purBill.casher_Id, 
        ISNULL(transfer.user_id, 
        ISNULL(inventory.user_id, 
        ISNULL(empConsumption.CasherId, manufactor.UserId))))) AND tbl_users.IsDeleted <> 1

    And 
        tbl_users.SysK = ISNULL(saleBill.SysK, 
        ISNULL(purBill.SysK, 
        ISNULL(transfer.SysK, 
        ISNULL(inventory.SysK, 
        ISNULL(empConsumption.SysK, manufactor.SysK)))))


    WHERE (ISNULL(info.IsDeleted, 0) <> 1)
      And info.SysK = @SysK
      AND info.component_Id = @ItemId
        {where}
                

),

OpenBalance AS (
    SELECT
        openBal.No AS OperationNo,
        store.store_name AS StoreName,
        users.user_name AS UserName,
        comp.Barcode AS Barcode,
        CAST(NULL AS INT) AS TypeId,
        N'{openingBalance}' AS OperationName,
        CAST(0 AS FLOAT) AS Outgoing,
        CAST(openBal.Quantity AS FLOAT) AS Incoming,
        openBal.CreatedDate AS Date,
        unit.Name AS UnitName,
        NULL AS ClientName,
        -- هنا نجيب معاملات الوحدة الحقيقية للـ open balance ووحدة الصنف الأساسية
        ISNULL(unit.QuantityFromParent, 1) AS trxQtyFromParent,
        ISNULL(compUnit.QuantityFromParent, 1) AS componentQtyFromParent,
        1 AS IsOpenBalance
    FROM tbl_stock_open_balance AS openBal
    LEFT JOIN tbl_component AS comp ON comp.Id = openBal.ComponentId And comp.SysK = openBal.SysK
    INNER JOIN tbl_stores AS store ON store.Id = openBal.StoreId And store.SysK = openBal.SysK
    LEFT JOIN tbl_units AS unit ON unit.Id = openBal.UnitId And unit.SysK = openBal.SysK
    LEFT JOIN tbl_units AS compUnit ON compUnit.Id = comp.UnitId And compUnit.SysK = comp.SysK
    LEFT JOIN tbl_users AS users ON users.Id = openBal.CreatedUserId And users.SysK = openBal.SysK
    WHERE (ISNULL(openBal.IsDeleted, 0) <> 1)
      And openBal.SysK = @SysK
      AND openBal.ComponentId = @ItemId
      AND (@StoreId IS NULL OR openBal.StoreId = @StoreId)
)

SELECT 
    OperationNo,
    OperationName,
    FORMAT(Date, 'yyyy-MM-dd hh:mm tt') AS Date,
    UnitName,
    ClientName,
    StoreName,
    -- نعرض القيم بعد تحويلها لوحدة الصنف الأساسية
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
                        / NULLIF(componentQtyFromParent,0)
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

        public tbl_component GetComponent(string componentId, string sysK)
        {
            return db.tbl_component
                .Include("tbl_ComponentCategories")
                .Include("tbl_units")
                .FirstOrDefault(p =>
                    p.Id == componentId &&
                    p.SysK == sysK &&
                    p.IsDeleted != true);
        }
    }
}

