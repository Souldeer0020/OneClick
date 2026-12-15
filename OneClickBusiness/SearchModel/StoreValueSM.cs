using System;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.SearchModel
{
    public class StoreValueSM
    {
        //[Required]
        public string StoreId { get; set; }
        public int? BranchId { get; set; }
        public int Type { get; set; } = 1;
        public DateTime? BeforeDate { get; set; }
        public bool UseLastPurchasePrice { get; set; }
    }
}
