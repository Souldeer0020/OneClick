namespace OneClickBusiness.VM
{
    public class ProfitAndLossVM
    {
        public decimal TotalSales { get; set; }
        public decimal TotalSalesRefund { get; set; }
        public decimal salesBalance { get; set; }

        public decimal StockBeforCost { get; set; }
        public decimal TotalPurchases { get; set; }
        public decimal TotalPurchasesRefund { get; set; }
        public decimal PurchasesBalance { get; set; }

        public decimal AllStockCost { get; set; }
        public decimal StockCostAfter { get; set; }

        public decimal SalesCost { get; set; }
        public decimal Profet { get; set; }


        public decimal TotalInput { get; set; }
        public decimal TotalOutput { get; set; }

        public decimal FinalBalanec { get; set; }
    }
}