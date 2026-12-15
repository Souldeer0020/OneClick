using System;

namespace OneClickBusiness.SearchModel
{
    public class ExpencesSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string UserId { get; set; }
        public int? FromNum { get; set; }
        public int? ToNum { get; set; }
        public string ExpencesSideId { get; set; }
        public string CasherId { get; set; }
        public int? BranchId { get; set; }
    }
}
