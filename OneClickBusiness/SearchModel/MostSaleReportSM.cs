using System;

namespace OneClickBusiness.SearchModel
{
    public class MostSaleReportSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? BranchId { get; set; }
        public string CategoryId { get; set; }
    }
}
