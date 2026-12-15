using System;

namespace OneClickBusiness.SearchModel
{
    public class AttendanceSM
    {
        public string EmployeeId { get; set; }
        public int? BranchId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
