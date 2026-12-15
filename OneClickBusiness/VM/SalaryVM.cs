using OneClickBusiness.DTOS;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class SalaryVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? StandardValue { get; set; }
        public decimal? ExtraValue { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? NetSalary { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int? SalaryTypeId { get; set; }
    }
}