namespace OneClickBusiness.VM
{
    public sealed class MonthlyReportVM
    {
        public string Month { get; set; }

        public decimal TotalSales { get; set; }
        public decimal TotalSalesCash { get; set; }
        public decimal TotalSalesAgel { get; set; }
        public decimal TotalPaidFromSalesAgel { get; set; }
        public decimal TotalPaidFromClients { get; set; }

        public decimal TotalRefundSales { get; set; }
        public decimal TotalPaidFromRefundSales { get; set; }

        public decimal TotalPurchaseBills { get; set; }
        public decimal TotalPaidForPurchaseBills { get; set; }
        public decimal TotalPaidToVendors { get; set; }

        public decimal TotalRefundPurchaseBills { get; set; }
        public decimal TotalPaidForRefundPurchaseBills { get; set; }

        public decimal Expenses { get; set; }

        public decimal TotalBoxIn { get; set; }
        public decimal TotalBoxOut { get; set; }

        public decimal TotalEmpAdvences { get; set; }
        public decimal TotalEmpPayments { get; set; }

        public decimal TotalSalaries { get; set; }

        //public decimal TotalInstallmentPrePaid { get; set; }
        //public decimal TotalInstallmentsPayments { get; set; }

        //public decimal TotalFixingRecevied { get; set; }
        //public decimal TotalFixed { get; set; }

        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal FinalTotal { get; set; }

        public decimal Sales { get; set; }
        public decimal Costs { get; set; }
        public decimal Profit { get; set; }
        public decimal ProfitPercentage { get; set; }
    }
}