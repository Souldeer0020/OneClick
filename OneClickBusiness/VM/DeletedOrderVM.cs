using System;

namespace OneClickBusiness.VM
{
    public class DeletedOrderVM
    {
        public string BillId { get; set; }
        public int No { get; set; }
        public int? CountPerSession { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string ClientPhone { get; set; }
        public string ClientName { get; set; }
        public string CashierName { get; set; }
        public string DeliveryManName { get; set; }
        public string CaptainName { get; set; }
        public string Type { get; set; }
        public string BillType { get; set; }
        public Nullable<decimal> Total { get; set; }
        public Nullable<decimal> DiscountPercent { get; set; }
        public Nullable<decimal> DiscountValue { get; set; }
        public Nullable<decimal> TotalAfterDiscount { get; set; }
        public Nullable<decimal> Service { get; set; }
        public Nullable<decimal> TotalAfterService { get; set; }
        public Nullable<decimal> TaxPercent { get; set; }
        public Nullable<decimal> TaxValue { get; set; }
        public Nullable<decimal> TotalAfterTax { get; set; }
        public Nullable<decimal> ChargingCost { get; set; }
        public Nullable<decimal> FinalValue { get; set; }
        public Nullable<decimal> RestPaid { get; set; }
        public Nullable<decimal> Rest { get; set; }
        public Nullable<decimal> Paid { get; set; }
        public string DeletedDate { get; set; }
        public string LastUserDeletedBill { get; set; }
    }

    public class DeletedOrdersSummary
    {
        public string TotalFinal { get; set; }
        public int TotalRows { get; set; }
    }
}
