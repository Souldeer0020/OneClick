using System;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.SearchModel
{
    public class ItemCycleSM
    {
        [Required]
        public string ItemId { get; set; } = null;
        public string Barcode { get; set; } = null;
        [Required]
        public string StoreId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
