using OneClickData.Models;
using System;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using static OneClickBusiness.MenuhatBusiness.ComponentBusiness;

namespace OneClickBusiness.MenuhatBusiness
{
    public class ItemBusiness
    {
        string con;
        ComponentBusiness componentBusiness;
        public ItemBusiness(string con)
        {
            this.con = con;
            componentBusiness = new ComponentBusiness(con);
        }

        private class PurchaseTotals
        {
            public decimal? TotalQFromParent { get; set; }
            public decimal? TotalPrice { get; set; }
        }

        public async Task<decimal> CalculateItemCost(string itemId, string sysk)
        {
            try
            {
                using (var db = new Entities(con))
                {
                    var Item = db.tbl_product.FirstOrDefault(p => p.Id == itemId && p.SysK == sysk);
                    if (Item != null)
                    {
                        if (Item.StockTypeIndex == 0)
                        {

                            // نجيب بيانات المشتريات
                            var purchases = await db.Database.SqlQuery<PurchaseDto>(@"
                                                                          SELECT 
                                                                              t.No,
                                                                              t.Quantity,
                                                                              ISNULL(u.QuantityFromParent,1) AS UnitQtyFromParent,
                                                                              t.UnitPrice,
                                                                              t.TotalPrice
                                                                          FROM tbl_Purchase_Bill_Transactions t
                                                                          INNER JOIN tbl_purchase_bills b ON t.Bill_Id = b.Id And t.SysK = b.SysK
                                                                          INNER JOIN tbl_units u ON t.UnitId = u.Id And t.SysK = u.SysK
                                                                          WHERE  (t.IsDeleted <> 1 or t.IsDeleted is null) AND (b.IsDeleted <> 1 or b.IsDeleted is null) AND t.ItemId = @p0 And t.SysK = @p1
                                                                          ORDER BY t.No DESC", itemId, sysk).ToListAsync();

                            if (purchases.Count > 0)
                            {
                                var totalQFromParent = purchases.Sum(x => x.Quantity * x.UnitQtyFromParent);
                                var totalTotalPrice = purchases.Sum(x => x.TotalPrice);

                                if (totalQFromParent == 0) return Item.PurchasePrice ?? 0;

                                var costForParentUnit = totalTotalPrice / totalQFromParent;

                                return Item.tbl_units.QuantityFromParent * costForParentUnit ?? 0;
                            }
                            else
                            {
                                return Item.PurchasePrice ?? 0;
                            }

                        }
                        else if (Item.StockTypeIndex == 1)
                        {
                            var itemComponents = Item.tbl_product_components.Where(p => p.IsDeleted != true).ToList();
                            if (itemComponents.Count > 0)
                            {
                                decimal Cost = 0;
                                foreach (var com in itemComponents)
                                {
                                    decimal QFP = (com.Quantity ?? 0) * (com.tbl_units.QuantityFromParent ?? 0);
                                    decimal ComponentCostForParentUnit = (await componentBusiness.CalculateComponentCostAsync(com.Component_Id, sysk)) / (com.tbl_component.tbl_units.QuantityFromParent ?? 0);
                                    decimal FinalCost = QFP * ComponentCostForParentUnit;
                                    Cost += Math.Round(FinalCost, 2); ;
                                }
                                return Cost;
                            }
                            else
                                return Item.PurchasePrice ?? 0;
                        }
                        else
                        {
                            return Item.PurchasePrice ?? 0;
                        }
                    }
                    return 0;
                }
            }
            catch
            {
                return 0;
            }
        }



    }
}
