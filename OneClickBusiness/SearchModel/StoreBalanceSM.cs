namespace OneClickBusiness.SearchModel
{
    public class StoreBalanceSM
    {
        public string StoreId { get; set; }
        public int? BranchId { get; set; }
        public int Type { get; set; } = 0;
        public bool ShowMinQuantityOnly { get; set; } = false;
        public bool ShowZeroBalance { get; set; } = false;
    }
}
