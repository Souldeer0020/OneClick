using System;

namespace OneClickBusiness.SearchModel
{
    public class PurchaseBillsSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? FromNum { get; set; }
        public int? ToNum { get; set; }
        public bool? IsRefund { get; set; }
        public string VendorId { get; set; }
        public string StoreId { get; set; }
        public int? BranchId { get; set; }
    }
}
