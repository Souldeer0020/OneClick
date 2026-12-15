using System;

namespace OneClickBusiness.VM
{
    public class EmployeeAdvanceVM
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public Nullable<decimal> Value { get; set; }
        public Nullable<System.DateTime> DueDate { get; set; }
        public string Notes { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string UserName { get; set; }
        public string BranchName { get; set; }
        public int? SessionNo { get; set; }
        public string SafeId { get; set; }
        public int? BranchId { get; set; }
    }
    public class EmployeeAdvanceSummary
    {
        public decimal? Final { get; set; }
    }
}