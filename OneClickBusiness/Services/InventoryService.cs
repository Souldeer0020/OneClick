using OneClickBusiness.Base;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Services
{
    public class InventoryService : BaseService
    {
        public InventoryService(UnitOfWork uow) : base(uow)
        {
        }

        public decimal CalculateItemValue(
        string id,
        decimal unitFactor,
        decimal defaultPrice,
        string unitId,
        Dictionary<string, decimal> openDict,
        Dictionary<string, (decimal InQty, decimal OutQty)> movDict,
        Dictionary<string, tbl_Purchase_Bill_Transactions> priceDict)
        {
            decimal open = openDict.ContainsKey(id) ? openDict[id] : 0;

            decimal balance = open;

            if (movDict.TryGetValue(id, out var mov))
            {
                balance += (mov.InQty - mov.OutQty) / unitFactor;
            }

            decimal price = defaultPrice;

            if (priceDict.TryGetValue(id, out var pur) && pur != null)
            {
                if (pur.UnitId == unitId)
                {
                    price = pur.UnitPrice ?? 0;
                }
                else
                {
                    decimal parentQty = (pur.Quantity ?? 0) * (pur.tbl_units.QuantityFromParent ?? 1);

                    if (parentQty != 0)

                    {
                        decimal parentPrice = (pur.TotalBeforeDiscont ?? 0) / parentQty;
                        price = parentPrice * unitFactor;
                    }
                }
            }

            return balance * price;
        }

        public async Task<Dictionary<string, tbl_Purchase_Bill_Transactions>> GetLastPricesAsync(List<string> ids, DateTime dateFrom, int? branchId, bool isProduct)
        {
            if (ids == null || !ids.Any())
                return new Dictionary<string, tbl_Purchase_Bill_Transactions>();

            var query = Db.tbl_Purchase_Bill_Transactions
                .AsNoTracking()
                .Where(p =>
                    p.SysK == SysK &&
                    p.tbl_purchase_bills.Date <= dateFrom &&
                    p.tbl_purchase_bills.IsDeleted != true &&
                    (branchId == null || p.tbl_purchase_bills.Branch_Id == branchId)
                );

            if (isProduct)
                query = query.Where(p => p.ItemId != null && ids.Contains(p.ItemId));
            else
                query = query.Where(p => p.Component_Id != null && ids.Contains(p.Component_Id));

            return await query
                .GroupBy(p => isProduct ? p.ItemId : p.Component_Id)
                .Select(g => g.OrderByDescending(x => x.tbl_purchase_bills.Date).FirstOrDefault())
                .ToDictionaryAsync(
                    x => isProduct ? x.ItemId : x.Component_Id,
                    x => x);
        }

        //public async Task<Dictionary<string, tbl_Purchase_Bill_Transactions>> GetLastPricesAsync(
        //List<string> ids,
        //DateTime dateFrom,
        //int? branchId,
        //bool isProduct)
        //{
        //    var query = Db.tbl_Purchase_Bill_Transactions
        //        .Where(p =>
        //            p.SysK == SysK &&
        //            p.tbl_purchase_bills.Date <= dateFrom &&
        //            p.tbl_purchase_bills.IsDeleted != true &&
        //            (branchId == null || p.tbl_purchase_bills.Branch_Id == branchId)
        //            );

        //    if (isProduct)
        //        query = query.Where(p => p.ItemId != null && ids.Contains(p.ItemId));
        //    else
        //        query = query.Where(p => p.Component_Id != null && ids.Contains(p.Component_Id));

        //    return await query
        //        .GroupBy(p => isProduct ? p.ItemId : p.Component_Id)
        //        .Select(g => g.OrderByDescending(x => x.tbl_purchase_bills.Date).FirstOrDefault())
        //        .ToDictionaryAsync(
        //            x => isProduct ? x.ItemId : x.Component_Id,
        //            x => x);
        //}

        public async Task<Dictionary<string, decimal>> GetOpenBalancesAsync(
        List<string> ids,
        bool isProduct,
        string storeId = null,
        int? branchId = null)
        {
            return isProduct
                ? await Db.tbl_stock_open_balance
                    .Where(x => ids.Contains(x.ProductId) && x.IsDeleted != true && x.SysK == SysK && (storeId == null || x.StoreId == storeId) && (branchId == null || x.tbl_stores.branch_id == branchId))
                    .GroupBy(x => x.ProductId)
                    .Select(g => new { Id = g.Key, Qty = g.Sum(x => x.Quantity ?? 0) })
                    .ToDictionaryAsync(x => x.Id, x => x.Qty)

                : await Db.tbl_stock_open_balance
                    .Where(x => ids.Contains(x.ComponentId) && x.IsDeleted != true && x.SysK == SysK && (storeId == null || x.StoreId == storeId) && (branchId == null || x.tbl_stores.branch_id == branchId))
                    .GroupBy(x => x.ComponentId)
                    .Select(g => new { Id = g.Key, Qty = g.Sum(x => x.Quantity ?? 0) })
                    .ToDictionaryAsync(x => x.Id, x => x.Qty);
        }

        public async Task<Dictionary<string, (decimal InQty, decimal OutQty)>> GetMovementsAsync(
            List<string> ids,
            DateTime dateFrom,
            bool isProduct,
            string storeId = null,
            int? branchId = null)
        {
            var query = Db.tbl_stock_permissions_info
                .Where(p =>
                    p.SysK == SysK &&
                    p.tbl_stock_permissions.IsDeleted != true &&
                    p.tbl_stock_permissions.date <= dateFrom &&
                    p.IsDeleted != true);

            if (storeId != null)
            {
                query = query.Where(p =>
                    p.tbl_stock_permissions.store_id == storeId);
            }

            if (branchId.HasValue)
            {
                query = query.Where(p =>
                    p.tbl_stock_permissions.branch_id == branchId.Value);
            }

            if (isProduct)
            {
                query = query.Where(p =>
                    p.ItemId != null &&
                    ids.Contains(p.ItemId));

                var data = await query
                    .GroupBy(p => p.ItemId)
                    .Select(g => new
                    {
                        Id = g.Key,
                        InQty = g.Sum(x => x.stock_in),
                        OutQty = g.Sum(x => x.stock_out)
                    })
                    .ToListAsync();

                return data.ToDictionary(
                    x => x.Id,
                    x => (
                        (decimal)(x.InQty ?? 0),
                        (decimal)(x.OutQty ?? 0)
                    ));
            }
            else
            {
                query = query.Where(p =>
                    p.component_Id != null &&
                    ids.Contains(p.component_Id));

                var data = await query
                    .GroupBy(p => p.component_Id)
                    .Select(g => new
                    {
                        Id = g.Key,
                        InQty = g.Sum(x => x.stock_in),
                        OutQty = g.Sum(x => x.stock_out)
                    })
                    .ToListAsync();

                return data.ToDictionary(
                    x => x.Id,
                    x => (
                        (decimal)(x.InQty ?? 0),
                        (decimal)(x.OutQty ?? 0)
                    ));
            }
        }

    }
}
