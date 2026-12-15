using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OneClickBusiness.DTOS
{
    public class EmployeeAdvanceDTO
    {
        public string Id { get; set; }  // موجود لو تعديل
        public int No { get; set; }
        public string EmployeeId { get; set; }
        public decimal Value { get; set; }
        public int BranchId { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }
        public DateTime DueDate { get; set; }
        public string UserId { get; set; }
        public string SessionId { get; set; }

        public List<SafesDTO> safes { get; set; }
    }

    public class AttendanceDTO
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string EmployeeId { get; set; }
        public int BranchId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan AttendTime { get; set; }
        public TimeSpan? LeaveTime { get; set; }
        public bool IsLeaveInNextDay { get; set; }
    }

    public class EmployeeDto
    {
        public string ID { get; set; }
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
        public decimal Salary_Value { get; set; }
        public decimal UnAttendDayPrice { get; set; }
        public decimal UnAttendHourPrice { get; set; }
        public decimal HourOverPrice { get; set; }
        public int WeeklyVacationCount { get; set; }
        public int Salary_Type_id { get; set; }
        public int BranchId { get; set; }
        public int No { get; set; }
        public byte[] EmployeeImage { get; set; }
        public string Notes { get; set; }
        public int SalaryDayInMonth { get; set; }
        public int SalaryDayInWeek { get; set; }
        public bool? NotActive { get; set; }
    }

    public class EmployeePaymentDto
    {
        public string ID { get; set; }
        public string EmployeeId { get; set; }
        public string SessionId { get; set; }
        public string UserId { get; set; }
        public decimal Value { get; set; }
        public int No { get; set; }
        public int? BranchId { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }

        public List<SafesDTO> safes { get; set; }
  
    }

    public class EmployeeDeleteDto
    {
        public string ID { get; set; }
        public string Reason { get; set; } // لو عايز تحفظ سبب الحذف
    }

    public class GiveSalaryDto
    {
        public string SalaryId { get; set; }
        public string UserId { get; set; }
        public int? BranchId { get; set; }
        public DateTime ReceiveDate { get; set; }
        public decimal ReceiveValue { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal ExtraValue { get; set; }
        public decimal NetSalary { get; set; }
        public decimal DisAmount { get; set; } // مبلغ السداد أثناء استلام الراتب

        public List<SafesDTO> safes { get; set; }
    }

    public class SalaryCalculationDto
    {
        public decimal StandardValue { get; set; }
        public decimal AbsencePrice { get; set; }
        public decimal AbsenceDays { get; set; }
        public bool UseAbsentDays { get; set; }
        public decimal LatePrice { get; set; }
        public decimal LateHours { get; set; }
        public bool UseLateDays { get; set; }
        public decimal OvertimePrice { get; set; }
        public decimal OvertimeHours { get; set; }
        public bool UseOverTime { get; set; }
        public decimal Prizes { get; set; }
        public decimal Punishments { get; set; }
        public decimal DisAmount { get; set; }
    }

    public class SalaryStatusCalculationDto : SalaryCalculationDto
    {
        public TimeSpan WorkTimeFrom { get; set; }
        public TimeSpan WorkTimeTo { get; set; }
        public List<AttendanceDTO> Details { get; set; }
    }

    public class PrizePunishmentDto
    {
        public string Id { get; set; } // موجود لو تعديل
        public int No { get; set; }
        public string EmployeeId { get; set; }
        public decimal Value { get; set; }
        public string Notes { get; set; }
        public DateTime Date { get; set; }
        public string Reason { get; set; }
        public bool IsPrize { get; set; }
        public int? BranchId { get; set; }
    }    

    // =================== Function ===================
    public class EmployeeConsumptionDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public int BranchId { get; set; }
        public int No { get; set; }
        public string Notes { get; set; }
        public string SessionId { get; set; }
        public string StoreId { get; set; } // Store من DTO
        public List<EmployeeConsumptionDetailDTO> Details { get; set; }
    }

    public class EmployeeConsumptionDetailDTO
    {
        public string Id { get; set; } // ProductId أو ComponentId
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public string UnitId { get; set; }
        public decimal Price { get; set; }
        public int RowNo { get; set; }
        public bool IsItem { get; set; }
        public string ItemId { get; set; }
        public string ComponentId { get; set; }
    }

    public class ReportDTO
    {
        public string Query { get; set; }
        public string ReportName { get; set; }
        public string ReportTitle { get; set; }

        public Dictionary<string, object> Pairs { get; set; }
        public List<SqlParameter> SqlParameters { get; set; }
        public DataTable DataTable { get; set; }
    }

}
