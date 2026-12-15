namespace OneClickBusiness.VM
{
    public class CollectionPurchaseProductsVM
    {
        public int? No { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public decimal? PurchasePrice { get; set; }
        public float? TotalQ { get; set; }
        public float? TotalP { get; set; }
        public string UnitName { get; set; }
        public decimal? DiscountValue { get; set; }
        public double? AvgPrice { get; set; }

    }
    public class CollectionPurchaseProductsSummary
    {
        public string InTotal { get; set; }
        public string TotalQ { get; set; }
        public string TotalDiscount { get; set; }
    }
}
