using System;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.SearchModel
{
    public class NotSalesItemsReportSM
    {
        public DateTime? BeforeDate { get; set; }
        [Required]
        public int BranchId { get; set; }
        public string CategoryId { get; set; }
        public string StoreId { get; set; }
    }
}
