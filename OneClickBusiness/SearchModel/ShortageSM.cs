namespace OneClickBusiness.SearchModel
{
    public class ShortageSM
    {
        public string StoreId { get; set; }
        public int Type { get; set; } = 1;
        public string StoreName { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string Search { get; set; }
    }
}
