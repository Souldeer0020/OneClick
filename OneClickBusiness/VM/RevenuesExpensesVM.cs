using OneClickBusiness.DTOS;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class RevenuesExpensesVM
    {
        public decimal? SaleBills { get; set; }
        public decimal? RefundSaleBills { get; set; }
        public decimal? EmployeePayments { get; set; }
        public decimal? BoxIn { get; set; }
        public decimal? EmployeeAdvance { get; set; }
        public decimal? TotalInput { get; set; }
        public decimal? PreBalance { get; set; }
        public decimal? FinalBalance { get; set; }
        public decimal? PurchaseBills { get; set; }
        public decimal? RefundPurchase { get; set; }
        public decimal? ClientPayments { get; set; }
        public decimal? VendorPayments { get; set; }
        public decimal? BoxOut { get; set; }
        public decimal? EmployeesAdvanceAndPrize { get; set; }
        public decimal? EmployeeSalaries { get; set; }
        public decimal? TotalOutput { get; set; }
        public decimal? Expenses { get; set; }
        public decimal? EmployeePrize { get; set; }
    }
}
