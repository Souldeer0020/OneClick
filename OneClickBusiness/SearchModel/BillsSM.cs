using System;

namespace OneClickBusiness.SearchModel
{
    public class SaleBillsSM
    {
        public int? OrderTypeId { get; set; }

        public bool? IsVisaPayment { get; set; }

        public bool? IsRefund { get; set; }

        public bool? IsCash { get; set; }

        public int? PaymentType { get; set; }

        public string PaidType { get; set; }

        public int? BranchId { get; set; }

        public string CasherId { get; set; }

        public string ClientId { get; set; }

        public string SessionId { get; set; }

        public string DeliveryId { get; set; }

        public string SalaCaptainId { get; set; }

        public string StoreId { get; set; }

        public bool? ShowEMenuBillsOnly { get; set; } = false;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? FromNum { get; set; }
        public int? ToNum { get; set; }
        public bool? IsCurrentSession { get; set; } = false;

    }
}
