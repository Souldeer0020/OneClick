using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class EmployeeSalaryVM
    {
        public string Id { get; set; }

        public int No { get; set; }

        public string EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public DateTime? DueDate { get; set; }

        public decimal NetSalary { get; set; }

        public decimal RecievedSalary { get; set; }

        public decimal StandardValue { get; set; }

        public decimal ExtraValue { get; set; }

        public decimal DiscountValue { get; set; }

        public string SalaryTypeName { get; set; }

        public string RecivedDate { get; set; }

        public string BranchName { get; set; }
    }

    public class SalaryDetailsVM
    {
        public string EmployeeName { get; set; }
        public string SalaryType { get; set; }

        public decimal StandardValue { get; set; }

        public int DaysCount { get; set; }
        public decimal TotalWorkHours { get; set; }

        public decimal OvertimeHours { get; set; }
        public decimal LateHours { get; set; }

        public decimal AbsenceDays { get; set; }

        public decimal Prizes { get; set; }
        public decimal Punishments { get; set; }

        public decimal Advances { get; set; }

        public decimal NetSalary { get; set; }
        public decimal ReceivedSalary { get; set; }

        public int No { get; set; }
        public DateTime? DueDate { get; set; }

        public decimal AbsencePrice { get; set; }
        public decimal LatePrice { get; set; }
        public decimal OvertimePrice { get; set; }

        public decimal AbsenceResult { get; set; }
        public decimal LateResult { get; set; }
        public decimal OvertimeResult { get; set; }

        public int Vacations { get; set; }

        public decimal RealWorkHours { get; set; }

        public List<AttendanceDetailsVM> Details { get; set; }
    }

    public class SalaryCalculationVM
    {
        public decimal AbsenceResult { get; set; }
        public decimal LateResult { get; set; }
        public decimal OvertimeResult { get; set; }
        public decimal NetSalary { get; set; }     
        public decimal ReceivedSalary { get; set; }
    }

    public class SalaryStatusCalculationVM : SalaryCalculationVM
    {
        public int DaysCount { get; set; }
        public decimal TotalWorkHours { get; set; }
        public decimal RealWorkHours { get; set; }
        public decimal LateHours { get; set; }
        public decimal OvertimeHours { get; set; }
    }
}
