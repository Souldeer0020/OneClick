using System;

namespace OneClickBusiness.VM
{
    public class StockItemVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public string UnitName { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public Nullable<decimal> StockIn { get; set; }
        public Nullable<decimal> StockOut { get; set; }
        public Nullable<decimal> Balance { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }
    }

    public class StockItemSummaryVM
    {
        public decimal? TotalBalance { get; set; }
    }
}