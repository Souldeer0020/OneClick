using System;

namespace OneClickBusiness.VM
{
    public class PurchaseBillsVM
    {
        public string BillId { get; set; }
        public int? BillNo { get; set; }
        public string ExternalBillNo { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string SupplierName { get; set; }
        public string BillType { get; set; }
        public Nullable<decimal> Total { get; set; }
        public Nullable<decimal> DiscountPercent { get; set; }
        public Nullable<decimal> DiscountValue { get; set; }
        public Nullable<decimal> TotalAfterDiscount { get; set; }
        public Nullable<decimal> TaxPercent { get; set; }
        public Nullable<decimal> TaxValue { get; set; }
        public Nullable<decimal> TotalAfterTax { get; set; }
        public Nullable<decimal> FinalValue { get; set; }
        public Nullable<decimal> Paid { get; set; }
        public Nullable<decimal> Rest { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }
        public string Notes { get; set; }
    }

    public class PurchaseSummary
    {
        public string TotalFinal { get; set; }
        public string TotalPaid { get; set; }
        public string TotalReset { get; set; }
    }
}
