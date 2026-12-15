using System.Collections.Generic;

namespace OneClickWebAndApi.WebDTO
{
    public class PurchaseBillWebDto
    {
        public string SupplierId { get; set; }         // بدل Client_Id
        public int BranchId { get; set; }
        public string StoreId { get; set; }
        public string SafeId { get; set; }

        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalAfterDiscount { get; set; }

        public decimal TaxPercent { get; set; }
        public decimal TaxValue { get; set; }
        public decimal TotalAfterTax { get; set; }

        public decimal ChargingCost { get; set; }
        public decimal FinalValue { get; set; }

        public decimal Paid { get; set; }
        public decimal Rest { get; set; }

        public string ExternalBillNo { get; set; }
        public bool IsRefund { get; set; }

        public List<PurchaseTransactionWebDto> Transactions { get; set; }  = new List<PurchaseTransactionWebDto>();
    }
    public class PurchaseTransactionWebDto
    {
        public string Id { get; set; }        // null = new row

        public string ComponentId { get; set; }   // لو شراء مكون
        public string ItemId { get; set; }        // لو شراء صنف

        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalPrice { get; set; }

        public string UnitId { get; set; }
    }
}
