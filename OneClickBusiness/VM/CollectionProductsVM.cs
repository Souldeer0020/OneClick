using System;

namespace OneClickBusiness.VM
{
    public class CollectionProductsVM 
    {
        public decimal DiscountValue { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalCost { get; set; }
        public Nullable<int> No { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public decimal PriceList { get; set; }
        public Nullable<decimal> Quantity { get; set; }
        public Nullable<decimal> TotalPBeforeDis { get; set; }
        public double AvgPrice { get; set; }
        public string ProductUnitName { get; set; }
        public string Type { get; set; }
    }

    public class CollectionProductsSummary
    { 
        public string InTotal { get; set; }
        public string TotalQ { get; set; }
        public string Cost { get; set; }
        public string TotalDiscount { get; set; }
        public string Profit { get; set; }
    }

    public class SessionCollectionSummaryVM
    {
        public string CasherName { get; set; }

        public decimal TotalItems { get; set; }
        public decimal ItemsCount { get; set; }
        public decimal TotalDis { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalService { get; set; }
        public decimal TotalDeliveryService { get; set; }
        public decimal NetValue { get; set; }
        public decimal CashPaid { get; set; }
        public decimal VisaPaid { get; set; }

        public decimal RefundCount { get; set; }
        public decimal TotalRefundItems { get; set; }
    }
}
