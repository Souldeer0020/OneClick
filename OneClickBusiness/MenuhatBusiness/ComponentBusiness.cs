using OneClickBusiness.Business;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.MenuhatBusiness
{
    public class ComponentBusiness
    {
        string con;

        public ComponentBusiness(string con)
        {
            this.con = con;
        }

        public async Task<decimal> CalculateComponentCostAsync(string componentId, string sysk)
        {
            try
            {
                using (Entities db = new Entities(con))
                {
                    // جلب بيانات المكون مع الوحدة
                    var component = await db.tbl_component
                                            .Include("tbl_units")
                                            .FirstOrDefaultAsync(c => c.Id == componentId && c.SysK == sysk);

                    if (component == null)
                        return 0;

                    // جلب الرصيد الحالي من المخزن
                    decimal balance = GetComponentStockInfo(componentId, sysk,db).Balance;

                    // جلب الحركات الشرائية الخاصة بالمكون مع SysK
                    var qFromPurchases = await db.Database.SqlQuery<PurchaseDto>(@"
                        SELECT trx.No, trx.Quantity, 
                               u.QuantityFromParent AS UnitQtyFromParent, 
                               trx.UnitPrice, trx.TotalPrice
                        FROM tbl_Purchase_Bill_Transactions trx
                        INNER JOIN tbl_purchase_bills b ON trx.Bill_Id = b.Id And trx.SysK = b.SysK
                        INNER JOIN tbl_units u ON trx.UnitId = u.Id And trx.SysK = u.SysK
                        WHERE (trx.IsDeleted <> 1 or trx.IsDeleted is null) 
                        AND (b.IsDeleted <> 1 or b.IsDeleted is null) 
                        AND trx.Component_Id = @p0 AND b.SysK = @p1
                        ORDER BY b.Date DESC", componentId, sysk).ToListAsync();

                    decimal qua = 0;
                    decimal total = 0;

                    decimal componentQtyFromParent = component.tbl_units?.QuantityFromParent ?? 1;
                    if (componentQtyFromParent == 0) componentQtyFromParent = 1;

                    foreach (var trx in qFromPurchases)
                    {
                        if (balance >= qua)
                        {
                            qua += ((trx.Quantity ?? 0) * (trx.UnitQtyFromParent ?? 1) / componentQtyFromParent);
                            total += (trx.TotalPrice ?? 0);
                        }
                        else
                        {
                            break;
                        }
                    }

                    decimal cost = 0;
                    if (qua != 0 && total != 0)
                    {
                        cost = total / qua;
                    }
                    else
                    {
                        cost = component.PurchasePrice ?? 0;
                    }

                    return cost;
                }
            }
            catch (Exception ex)
            {
                string message = ex.Message;
                return 0;
            }
        }

        public info GetComponentStockInfo(string Id,string SysK, Entities Db, string StoreId = null, DateTime? beforeDate = null)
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
        public class info
        {
            public decimal Balance { get; set; }
            public decimal StockIn { get; set; }
            public decimal StockOut { get; set; }
            public decimal OpenBalance { get; set; }
        }
        // DTO مساعد لجلب بيانات SQL
        public class PurchaseDto
        {
            public int No { get; set; }
            public decimal? Quantity { get; set; }
            public decimal? UnitQtyFromParent { get; set; }
            public decimal? UnitPrice { get; set; }
            public decimal? TotalPrice { get; set; }
        }
        public class ComponentDto
        {
            public string Id { get; set; }
            public decimal PurchasePrice { get; set; }
            public decimal QuantityFromParent { get; set; }
        }

    }
}
