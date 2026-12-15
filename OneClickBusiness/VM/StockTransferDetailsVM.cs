using OneClickBusiness.Common.Enums;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class StockTransferDetailsVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public DateTime Date { get; set; }
        public string StoreFromId { get; set; }
        public string StoreToId { get; set; }
        public string StoreFromName { get; set; }
        public string StoreToName { get; set; }
        public string ManagerFrom { get; set; }
        public string ManagerTo { get; set; }

        public int FromBranchId { get; set; }
        public int ToBranchId { get; set; }
        public string Notes { get; set; }

        public decimal? Total { get; set; }
        public int ProductsCount { get; set; }
        public int ComponentsCount { get; set; }

        public List<StockTransferItemDetailsVM> Items { get; set; }
    }
    public class StockTransferItemDetailsVM
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string Barcode { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal? UnitPrice { get; set; }
        public double? Quantity { get; set; }
        public string ItemType { get; set; }
        public decimal? QuantityFromParent { get; set; }
        public decimal? TotalPrice { get; set; }
    }
}