using System;

namespace OneClickBusiness.SearchModel
{
    public class VendorSM
    {
        public int? FromNum { get; set; }
        public int? ToNum { get; set; }
        public string Phone { get; set; }
        public int? BranchId { get; set; }
    }

    public class SuppliersPaymentsSM
    {
        public int? FromNo { get; set; }
        public int? ToNo { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SupplierId { get; set; }
    }
}
