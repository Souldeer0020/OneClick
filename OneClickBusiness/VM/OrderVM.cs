using System;
namespace OneClickBusiness.VM
{
    public class OrderVM
    {
        public string Id { get; set; }

        public DateTime Date { get; set; }

        public int Count { get; set; }

        public int? CountPerSession { get; set; }

        public int? DailyCount { get; set; }

        public int? YearCount { get; set; }

        public string ClientId { get; set; }

        public string ClientName { get; set; }

        public string ClientAddress { get; set; }

        public string ClientPhone { get; set; }

        public string SessionId { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public bool? IsCash { get; set; }

        public bool? IsRefund { get; set; }

        public string Type { get; set; }

        public string SalaCaptinId { get; set; }

        public string SalaCaptinName { get; set; }

        public bool? IsDone { get; set; }

        public string DeliveryManId { get; set; }

        public string DeliveryManName { get; set; }

        public string TableId { get; set; }

        public int? TableNo { get; set; }

        public string TableName { get; set; }

        public string TableCategoryId { get; set; }

        public string TableCategoryName { get; set; }

        public decimal? Total { get; set; }

        public decimal? DiscountPercent { get; set; }

        public decimal? DiscountValue { get; set; }

        public decimal? TotalAfterDiscount { get; set; }

        public decimal? Service { get; set; }

        public decimal? TotalAfterService { get; set; }

        public decimal? VatPercent { get; set; }

        public decimal? VatValue { get; set; }

        public decimal? TotalAfterVat { get; set; }

        public decimal? ChargingCost { get; set; }

        public decimal? FinalValue { get; set; }

        public decimal? Paid { get; set; }

        public decimal? Rest { get; set; }

        public bool? Printed { get; set; }

        public bool? KitchenPrinted { get; set; }

        public decimal? CashPaid { get; set; }

        public bool? CollectedFromDeliver { get; set; }

        public bool? KitchenDone { get; set; }

        public int? BranchId { get; set; }

        public string BranchName { get; set; }
    }
}