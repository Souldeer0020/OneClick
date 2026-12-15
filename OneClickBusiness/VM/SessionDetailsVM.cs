using OneClickData.Attributes;
using System;
using System.Data;

namespace OneClickBusiness.VM
{
    public class SessionDetailsVM
    {
        // Session Info
        public string SessionNo { get; set; }
        public string CasherName { get; set; }
        public string MachineName { get; set; }
        public string BranchName { get; set; }
        public string OpenBalance { get; set; }
        public string FinalTotal { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Diference { get; set; }
        public string CasherFinalValue { get; set; }
        public string Status { get; set; }

        // Sales
        public int SalesCount { get; set; }
        public decimal SaleFinalTotals { get; set; }
        public decimal SalePaidTotals { get; set; }
        public decimal SalePaidVisaTotals { get; set; }
        public decimal SaleRestTotals { get; set; }
        public decimal SaleTaxTotals { get; set; }

        // Sales Refund
        public int SalesRefundCount { get; set; }
        public decimal SalesRefundFinalTotals { get; set; }
        public decimal SalesRefundPaidTotals { get; set; }
        public decimal SalesRefundRestTotals { get; set; }
        public decimal SalesRefundTaxTotals { get; set; }

        // Purchases
        public int PurchasesCount { get; set; }
        public decimal PurchasesFinalTotals { get; set; }
        public decimal PurchasesPaidTotals { get; set; }
        public decimal PurchasesRestTotals { get; set; }
        public decimal PurchasesTaxTotals { get; set; }

        // Purchases Refund
        public int PurchasesRefundCount { get; set; }
        public decimal PurchasesRefundFinalTotals { get; set; }
        public decimal PurchasesRefundPaidTotals { get; set; }
        public decimal PurchasesRefundRestTotals { get; set; }
        public decimal PurchasesRefundTaxTotals { get; set; }

        // Expences
        public int ExpencesCount { get; set; }
        public decimal ExpencesTotal { get; set; }

        // Client Payments
        public int PaidCount { get; set; }
        public decimal ClientPaidTotal { get; set; }

        public int RecieveCount { get; set; }
        public decimal ClientRecieveTotal { get; set; }

        // Box In / Out
        public int BoxInCount { get; set; }
        public int BoxOutCount { get; set; }
        public decimal BoxInTotal { get; set; }
        public decimal BoxOutTotal { get; set; }

        // Employees
        public decimal EmpSalaries { get; set; }
        public decimal EmpAdvances { get; set; }
        public decimal EmpPayments { get; set; }
        public decimal EmpPrizes { get; set; }

        // Summary
        public string PaidCAsh { get; set; }
        public string PaidVis { get; set; }
        public string PersonCount { get; set; }


        public decimal ExpectedBalance { get; set; }
        public decimal ActualBalance { get; set; }
        public decimal TakenAmount { get; set; }
        public decimal SessionFinal { get; set; }

        public decimal PaidBank { get; set; }
        public decimal Discounts { get; set; }
        public decimal RefundSalesVisa { get; set; }
    }

    public class SessionDetailsRowVM
    {
        [ColumnName("Row#")]
        public int RowNumber { get; set; }

        public DateTime Date { get; set; }

        public int Serial { get; set; }

        [ColumnName("Discription")]
        public string Description { get; set; }

        public string Side { get; set; }

        public decimal Final { get; set; }

        public decimal Creditor { get; set; }

        public decimal Depitor { get; set; }

        public decimal Balance { get; set; }
    }

    public class SessionSalesReportVM
    {
        // Session
        public int SessionNo { get; set; }
        public string CasherName { get; set; }
        public DateTime? StartDate { get; set; }

        // Sales
        public decimal Sales { get; set; }
        public decimal DeliveryCost { get; set; }
        public decimal SalesDiscount { get; set; }
        public decimal BillsTotal { get; set; }

        // Refund
        public decimal Refund { get; set; }
        public decimal VisaRefund { get; set; }
        public decimal RefundDiscount { get; set; }

        // Net
        public decimal NetSalesCashVisa { get; set; }
        public decimal NetSales { get; set; }
        public decimal NetSalesVisa { get; set; }

        // Quantities
        public decimal SoldItems { get; set; }
        public decimal RefundItems { get; set; }
        public decimal NetQuantity { get; set; }

        // Payments
        public decimal PaidCash { get; set; }
        public decimal PaidVisa { get; set; }
        public decimal NonPaid { get; set; }

        // Purchases
        public decimal Purchases { get; set; }
        public decimal PurchasesPaid { get; set; }
        public decimal PurchasesRest { get; set; }

        public decimal RefundPurchases { get; set; }
        public decimal RefundPurchasesPaid { get; set; }
        public decimal RefundPurchasesRest { get; set; }

        // Expenses
        public decimal Expenses { get; set; }

        public decimal SupplierPayment { get; set; }
        public decimal ClientPayment { get; set; }

        public decimal BoxIn { get; set; }
        public decimal BoxOut { get; set; }

        public decimal EmployeeAdvance { get; set; }
        public decimal EmployeePayment { get; set; }

        // Session
        public decimal OpenBalance { get; set; }
        public decimal SessionTotal { get; set; }
        public decimal ActualBalance { get; set; }
        public decimal Difference { get; set; }

        public DataTable SoldItemsTable { get; set; }
    }
}
