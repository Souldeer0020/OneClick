using System;

namespace OneClickWebAndApi.WebDTO
{
    public class SalaryDTO
    {

        public string EmployeeId { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReceveDate { get; set; }

        public decimal StandardValue { get; set; }

        public decimal ExtraValue { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal NetSalary { get; set; }

        public decimal? ReceveValue { get; set; }

        public int SalaryTypeId { get; set; } // 0=يومي, 1=أسبوعي, 2=شهري

        public int? Month { get; set; }

        public int Year { get; set; }

    }
}
