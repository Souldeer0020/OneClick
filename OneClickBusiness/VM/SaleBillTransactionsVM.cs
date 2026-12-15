using System;

namespace OneClickBusiness.VM
{
    public class SaleBillTransactionsVM
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string RelatedTransactionId { get; set; }
        public bool IsItem { get; set; }
        public Nullable<int> No { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public Nullable<decimal> UnitPrice { get; set; }
        public Nullable<decimal> DiscountPercent { get; set; }
        public Nullable<decimal> DiscountValue { get; set; }
        public Nullable<decimal> TotalPrice { get; set; }
        public Nullable<decimal> Quantity { get; set; }
        public string ProductName { get; set; }
        public Nullable<decimal> TotalBeforeDiscont { get; set; }
        public string Notes { get; set; }
    }

}
