using System;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.SearchModel
{
    public class ProfitAndLossSM
    {
       public DateTime? dateFrom { get; set; }
       public DateTime? dateTo { get; set; }
       public int? BranchId { get; set; }
    }
}
