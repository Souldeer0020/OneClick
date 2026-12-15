namespace OneClickBusiness.VM
{
    public class IncomeExpensesSummaryVM
    {
        public IncomeModel Income { get; set; }
        public ExpenseModel Expense { get; set; }
        public decimal PreviousBalance { get; set; }
        public decimal FinalBalance => (PreviousBalance + (Income?.TotalInput ?? 0) - (Expense?.TotalOutput ?? 0));
    }
    public class IncomeModel
    {
        public decimal SaleBills { get; set; }
        public decimal RefundPurchase { get; set; }
        public decimal CustomerPayments { get; set; }
        public decimal BoxIn { get; set; }
        public decimal EmployeePayments { get; set; }

        public decimal TotalInput => SaleBills + RefundPurchase + CustomerPayments + BoxIn + EmployeePayments;
    }
    public class ExpenseModel
    {
        public decimal PurchaseBills { get; set; }
        public decimal RefundSaleBills { get; set; }
        public decimal VendorPayments { get; set; }
        public decimal BoxOut { get; set; }
        public decimal Expenses { get; set; }
        public decimal EmployeeSalaries { get; set; }
        public decimal EmployeeAdvance { get; set; }
        public decimal EmployeePrize { get; set; }
        public decimal EmploeesAdvanceAndPrize => EmployeeAdvance + EmployeePrize;
        public decimal TotalOutput => PurchaseBills + RefundSaleBills + VendorPayments + BoxOut +
                                     Expenses + EmployeeSalaries; //+ EmployeeAdvance + EmployeePrize;
    }
}
