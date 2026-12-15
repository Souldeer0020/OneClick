using System;

namespace OneClickBusiness.SearchModel
{
    public class StoreTransferSM
    {
        public int? FromNum { get; set; }
        public int? ToNum { get; set; }
        public int? BranchId { get; set; }
        public string StoreFrom { get; set; }
        public string StoreTo { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
