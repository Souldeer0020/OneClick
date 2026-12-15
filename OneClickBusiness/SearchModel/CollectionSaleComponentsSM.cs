using System;

namespace OneClickBusiness.SearchModel
{
    public class CollectionSaleComponentsSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? BranchId { get; set; }
        public string SessionId { get; set; }
        public string StoreId { get; set; }
    }
}
