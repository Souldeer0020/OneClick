using System;

namespace OneClickBusiness.VM
{
    public class StockComponentVM
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public string Barcode { get; set; }
        public string ComponentName { get; set; }
        public string CategoryName { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public decimal? StockIn { get; set; }
        public decimal? StockOut { get; set; }
        public string UnitName { get; set; }
        public string UnitId { get; set; }
        public decimal? Balance { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }
    }
}