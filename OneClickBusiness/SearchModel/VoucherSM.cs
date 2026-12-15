using OneClickBusiness.Common.Enums;
using System;

namespace OneClickBusiness.SearchModel
{
    public class VoucherSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string StoreId { get; set; }
        public int? BranchId { get; set; }
        public VoucherType Type { get; set; }

    }
}
