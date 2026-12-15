namespace OneClickBusiness.VM
{
    public class PurchaseBillTransactionsVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string ItemId { get; set; }
        public string ComponentId { get; set; }
        public string ProductName { get; set; }
        public decimal? Quantity { get; set; }
        public string UnitId { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? TotalAfterVat { get; set; }
        public string Type { get; set; }
    }
}
