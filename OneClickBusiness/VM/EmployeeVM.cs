using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class EmployeeVM
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public string EmpName { get; set; }
        public string BranchName { get; set; }
        public Nullable<System.DateTime> BirthDate { get; set; }
        public string BirthPlace { get; set; }
        public string Religion { get; set; }
        public string SocialState { get; set; }
        public string IDNumber { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public decimal UnAttendDayPrice { get; set; }
        public decimal UnAttendHourPrice { get; set; }
        public decimal HourOverPrice { get; set; }
        public int WeeklyVacationCount { get; set; }
        public int WorkHoursPerDay { get; set; }
        public string Notes { get; set; }
        public int SalaryDayInMonth { get; set; }
        public int SalaryDayInWeek { get; set; }
        public int Salary_Type_id { get; set; }
        public byte[] EmployeeImage { get; set; }
        public Nullable<decimal> SalaryValue { get; set; }
        public int? BranchId { get; set; }
        public bool? NotActive { get; set; }
        public string StatusText => (NotActive == true) ? "غير نشط" : "نشط";
    }
    public class PrizesPunishmentsVM
    {
        public string Id { get; set; }
        public Nullable<decimal> Value { get; set; }
        public string Notes { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public Nullable<int> No { get; set; }
        public string Reason { get; set; }
        public string Type { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeId { get; set; }
        public string UserName { get; set; }
        public string BranchName { get; set; }
        public int? BranchId { get; set; }
    }
    public class PrizesPunishmentsSummary
    {
        public string TotalPrizes {  get; set; }
        public string TotalIncentive {  get; set; }
        public string TotalPunishments {  get; set; }
    }

    public class EmployeeStatmentRaw
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public int? OperationNo { get; set; }
        public string Statement { get; set; }
        public string UnitName { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Depitor { get; set; }
        public decimal? Creditor { get; set; }
        public decimal? Balance { get; set; }
    }

    public class EmployeeAccountVM
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }
        public decimal Depitor { get; set; }
        public decimal Creditor { get; set; }
        public decimal Balance { get; set; }
    }

    public class EmployeeStatementResultVM
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalDepits { get; set; }
        public decimal TotalCredits { get; set; }
        public decimal FinalBalance { get; set; }
        public List<EmployeeAccountVM> Transactions { get; set; } = new List<EmployeeAccountVM>();
    }

    public class EmployeeReportFilterDTO
    {
        public int? BranchId { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class EmployeeSearchVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string BranchName { get; set; }
    }
}