namespace OneClickBusiness.VM
{
    public class StoreValueVM
    {
        public int? No { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal Total { get; set; }
        public string StoreName { get; set; }
        public string ComponentBranchName { get; set; }
        public string ProductBranchName { get; set; }
        public string Type { get; set; }
    }
    public class StoreValueSummaryVM
    {
        public string BegainTotal { get; set; }
        public string EndTotal { get; set; }
        public int Count { get; set; }
        public int ItemCount { get; set; }
        public int ComponentCount { get; set; }
        public decimal ItemsStoreTotal { get; set; }
        public decimal CompenentsStoreTotal { get; set; }
    }
}