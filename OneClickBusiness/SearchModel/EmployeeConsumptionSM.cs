using System;

namespace OneClickBusiness.SearchModel
{
    public class EmployeeConsumptionSM
    {
        public string userId { get; set; }
        public string EmployeeId { get; set; }
        public string SessionId { get; set; }
        public int? BranchId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
