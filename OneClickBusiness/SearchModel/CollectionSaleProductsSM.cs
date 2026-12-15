using System;

namespace OneClickBusiness.SearchModel
{
    public class CollectionSaleProductsSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? BranchId { get; set; }
        public string StoreId { get; set; }
        public DateTime? SessionDate { get; set; }
        public string SessionId { get; set; }
        public string CategoryId { get; set; }
        public int? MenuId { get; set; }
        public string BillType { get; set; }
        public string CaptainId { get; set; }
        public int LangIndex { get; set; }
    }
}
