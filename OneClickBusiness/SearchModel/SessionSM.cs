using System;

namespace OneClickBusiness.SearchModel
{
    public class SessionSM 
    {
        public string CashierId { get; set; }
        public int? BranchId { get; set; }
        public int? FromNum { get; set; }
        public int? ToNum { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
