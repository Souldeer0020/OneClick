using System;

namespace OneClickBusiness.SearchModel
{
    public class AdvanceSM
    {
        public string EmployeeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? BranchId { get; set; }
    }
}
