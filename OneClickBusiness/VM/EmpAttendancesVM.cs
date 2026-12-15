using System;

namespace OneClickBusiness.VM
{
    public class EmpAttendancesVM
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public int No { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string AttendTime { get; set; }
        public string LeaveTime { get; set; }
        public string BranchName { get; set; }
        public string EmployeesName { get; set; }
        public string UserName { get; set; }
        public bool? IsLeaveInNextDay { get; set; }
        public int? BranchId { get; set; }
    }

    public class AttendanceDetailsVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public DateTime? Date { get; set; }

        public TimeSpan? AttendTime { get; set; }
        public TimeSpan? LeaveTime { get; set; }

        public bool? IsLeaveInNextDay { get; set; }
    }
}