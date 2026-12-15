using System;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.SearchModel
{
    public class CaptainAccountsSM
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SessionId { get; set; }
        public int? BranchId { get; set; }

        [Required]
        public string CaptainId { get; set; }
    }
}
