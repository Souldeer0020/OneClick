using OneClickBusiness.Business;
using OneClickData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class MoveBillItemDto
    {
        public string SourceBillId { get; set; }
        public string DestinationBillId { get; set; }

        public string TransactionId { get; set; }

        public decimal SourceDiscountPercent { get; set; }
        public decimal DestinationDiscountPercent { get; set; }

        public List<tbl_sale_bill_transactions> SourceTransactions { get; set; }
        public List<tbl_sale_bill_transactions> DestinationTransactions { get; set; }
        public List<MoveAdditionDto> SelectedAdditions { get; set; } = new List<MoveAdditionDto>();
    }

    public class BillVersionListItemDto
    {
        public long VersionId { get; set; }
        public int VersionNo { get; set; }
        public DateTime CreatedAt { get; set; }
        public string ActionType { get; set; }
        public string DisplayText { get; set; }

        public override string ToString()
        {
            return DisplayText ?? $"نسخة {VersionNo} - {ActionType} ({CreatedAt:yyyy/MM/dd hh:mm tt})";
        }
    }

    public class BillVersionItemDto
    {
        public long VersionLineId { get; set; }
        public long VersionId { get; set; }
        public string TransactionId { get; set; }
        public string ProductId { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalPrice { get; set; }
        public string Notes { get; set; }
        public int? No { get; set; }
    }

    public class BillVersionDetailsDto
    {
        public long VersionId { get; set; }
        public string BillId { get; set; }
        public int VersionNo { get; set; }
        public string ActionType { get; set; }
        public DateTime CreatedAt { get; set; }
        public string VersionUserId { get; set; }
        public string VersionMachineId { get; set; }

        // Invoice Header
        public DateTime Date { get; set; }
        public int BillNo { get; set; }
        public string BillDateFormatted { get; set; }
        public string BillTimeFormatted { get; set; }
        public string Type { get; set; }
        public bool IsRefund { get; set; }
        public string StateText { get; set; }

        // Branch & Store
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string StoreName { get; set; }

        // Client
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientAddress { get; set; }
        public int? ClientNo { get; set; }

        // Staff & Table
        public string TableId { get; set; }
        public string TableName { get; set; }
        public string SalaCaptainId { get; set; }
        public string CaptainName { get; set; }
        public string DeliveryManId { get; set; }
        public string DeliveryManName { get; set; }
        public string CashierId { get; set; }
        public string CashierName { get; set; }

        // Financials
        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalAfterDiscount { get; set; }
        public decimal Service { get; set; }
        public decimal TotalAfterService { get; set; }
        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAfterVat { get; set; }
        public decimal ChargingCost { get; set; }
        public decimal FinalValue { get; set; }
        public decimal Paid { get; set; }
        public decimal Rest { get; set; }

        // Payments
        public decimal CashPaid { get; set; }
        public decimal VisaPaid { get; set; }
        public int? PaymentTypeId { get; set; }
        public bool? IsVisa { get; set; }
        public bool? IsCashVisa { get; set; }
        public string PaymentType { get; set; }
        public string PaymentMethod { get; set; }

        // Items
        public List<BillVersionItemDto> Items { get; set; } = new List<BillVersionItemDto>();
    }
}
