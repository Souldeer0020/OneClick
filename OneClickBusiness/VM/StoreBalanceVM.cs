using System;

namespace OneClickBusiness.VM
{
    public class StoreBalanceVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public string ComponentName { get; set; }
        public string UnitName { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public Nullable<decimal> StockIn { get; set; }
        public Nullable<decimal> StockOut { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public Nullable<decimal> MinQuantity { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }
        public string UnitId { get; set; }
        public string ParentUnitId { get; set; }
        public decimal QuantityFromParent { get; set; }

        public string FormattedBalance { get; set; }

    }
    public class StoreBalanceSummaryVM
    {
        public decimal? CurrentBalance { get; set; }
    }
}