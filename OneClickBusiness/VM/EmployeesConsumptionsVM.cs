using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class EmployeesConsumptionsVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public Nullable<System.DateTime> Date { get; set; }
        public string Notes { get; set; }
        public string EmployeeName { get; set; }
        public string CasherName { get; set; }
        public string BranchName { get; set; }
        public decimal? TotalConsumption { get; set; }
    }
    public class EmployeeConsumptionInfoVM
    {
        public int No { get; set; }
        public string EmployeeName { get; set; }
        public string BranchName { get; set; }
        public string Notes { get; set; }
        public string Time { get; set; }
        public string Date { get; set; }
        public string StoreName { get; set; } // Store من DTO
        public string CasherName { get; set; }
        public List<EmployeeConsumptionDetailVM> Details { get; set; }
    }

    public class EmployeeConsumptionDetailVM
    {
        public int RowNo { get; set; }
        public decimal Quantity { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Price { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public bool IsItem { get; set; }
        public decimal TotalPrice => (int)Quantity * Price;
    }
}