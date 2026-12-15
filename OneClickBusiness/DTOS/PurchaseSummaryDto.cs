namespace OneClickBusiness.DTOS
{
    class PurchaseSummaryDto
    {
        public int? PurchasesCount { get; set; }
        public decimal? PurchasesFinalTotals { get; set; }
        public decimal? PurchasesPaidTotals { get; set; }
        public decimal? PurchasesRestTotals { get; set; }
        public decimal? PurchasesTaxTotals { get; set; }
        public int? PurchasesRefundCount { get; set; }
        public decimal? PurchasesRefundFinalTotals { get; set; }
        public decimal? PurchasesRefundPaidTotals { get; set; }
        public decimal? PurchasesRefundRestTotals { get; set; }
        public decimal? PurchasesRefundTaxTotals { get; set; }
    }
}
