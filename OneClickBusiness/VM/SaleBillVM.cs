using OneClickData.Models;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class SaleBillVM
    {
        public string BillId { get; set; }
        public int No { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string ClientPhone { get; set; }
        public string ClientName { get; set; }
        public string ClientAddress { get; set; }
        public string CasherName { get; set; }
        public string DeliveryId { get; set; }
        public string DeliveryManName { get; set; }
        public string TableNo { get; set; }
        public string TimeDuration { get; set; }
        public string CaptainName { get; set; }
        public string Type { get; set; }
        public string BillType { get; set; }
        public string PaymentType { get; set; }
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
        public Nullable<decimal> CashPaid { get; set; }
        public Nullable<decimal> VisaPaid { get; set; }
        public Nullable<decimal> BillRest { get; set; }

        public Nullable<decimal> BillPaid { get; set; }
      

        public Nullable<decimal> Rest { get; set; }
        public string SafeNames { get; set; }
        public int? CountPerSession { get; set; }
    }
    public class SaleBillSummary
    {
        public decimal TotalFinal { get; set; }
        public decimal TotalPaidCash { get; set; }
        public decimal TotalPaidVisa { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalService { get; set; }
        public decimal TotalDisValue { get; set; }
        public decimal TotalTaxValue { get; set; }
        public decimal TotalChargingCost { get; set; }
        public string SalaCaptinCount { get; set; }
        public string DeliveryCount { get; set; }
        public string TakeAwayCount { get; set; }
    }
  
    public class SplitOrderDataVM
    {
        public tbl_SaleBills OldBill { get; set; }
        public List<tbl_sale_bill_transactions> OldBillTransactions { get; set; }
        public List<tbl_sale_bill_transactions> NewBillTransactions { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal VatPercent { get; set; }
        public decimal ChargingCost { get; set; }
        public decimal ServicePercent { get; set; }
    }

    public class EditOldBillVM
    {
        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal Service { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal ChargingCost { get; set; }
    }

    public class EditNewBillVM
    {
        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal Service { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal FinalValue { get; set; }
        public decimal CashPaid { get; set; }
        public decimal VisaPaid { get; set; }
        public bool IsCash { get; set; }
        public bool TransferItem { get; set; }
        public string TableId { get; set; }
        public bool? UseBillTypeInDailyCounts { get; set; }
    }

}
