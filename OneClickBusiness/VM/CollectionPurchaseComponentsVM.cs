using System;

namespace OneClickBusiness.VM
{
    public class CollectionPurchaseComponentsVM
    {
        public Nullable<int> No { get; set; }
        public string ComponentName { get; set; }
        public string CategoryName { get; set; }
        public string UnitName { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<decimal> PurchasePrice { get; set; }
        public string Barcode { get; set; }
        public float? TotalQ { get; set; }
        public float? TotalP { get; set; }
        public double? AvgPrice { get; set; }
        public decimal? DiscountValue { get; set; }
    }
    public class CollectionPurchaseComponentsSummary
    {
        public string InTotal { get; set; }
        public string TotalQ { get; set; }

    }
}
