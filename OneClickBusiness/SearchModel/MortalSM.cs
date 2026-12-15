using System;

namespace OneClickBusiness.SearchModel
{
    public class MortalSM
    {
        public string CashierId { get; set; }
        public string StoreId { get; set; }
        public int? BranchId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
