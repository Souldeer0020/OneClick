using System;

namespace OneClickWebAndApi.WebDTO
{
    public class EmployeeWebDto
    {
        public int BranchId { get; set; }
        public string EmpName { get; set; }
        public string IDNumber { get; set; }
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }
        public string BirthPlace { get; set; }
        public string Mobile { get; set; }
        public string Phone { get; set; }
        public string Religion { get; set; }
        public string SocialState { get; set; }
        public int WorkHoursPerDay { get; set; }
        public decimal SalaryValue { get; set; }
        public decimal UnAttendDayPrice { get; set; }
        public decimal UnAttendHourPrice { get; set; }
        public decimal HourOverPrice { get; set; }
        public int WeeklyVacationCount { get; set; }
        public int SalaryTypeId { get; set; }
        public string EmployeeImage { get; set; }
        public string Notes { get; set; }
        public int SalaryDayInMonth { get; set; }
        public int SalaryDayInWeek { get; set; }
        public bool? NotActive { get; set; }

    }
}
