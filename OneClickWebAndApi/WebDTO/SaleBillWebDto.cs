using OneClickData.ModelsMenue;
using System;
using System.Collections.Generic;

namespace OneClickWebAndApi.WebDTO
{
    public class SaleBillWebDto
    {
        public int TypeId { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsRefund { get; set; }
        public DateTime BillDate { get; set; }
        public string SessionId { get; set; }

        // تشغيل
        public string RoomId { get; set; }
        public string DeviceId { get; set; }
        public string StoreId { get; set; }
        public string CaptainId { get; set; }
        public int? PersonsCount { get; set; }
        public string TableId { get; set; }
        public string TableTime { get; set; }

        // العميل
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientAddress { get; set; }

        // الحسابات
        public decimal? Total { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? Service { get; set; }
        public decimal? TaxPercent { get; set; }
        public decimal? TaxValue { get; set; }
        public decimal? ChargingCost { get; set; }

        public decimal? CashPaid { get; set; }
        public decimal? VisaPaid { get; set; }
        public decimal? RestPaid { get; set; }
        public decimal? Paid { get; set; }
        public decimal? Rest { get; set; }
        public bool? IsCash { get; set; }
        public int? PaymentTypeId { get; set; }

        public int? EMenuBillId { get; set; }
        public string DeliveryAreaCostId { get; set; }

        public string Notes { get; set; }
        public bool? InKitchen { get; set; }

        public string CarType { get; set; }
        public string CarColor { get; set; }
        public string CarPlateNo { get; set; }
        public bool? UseBillTypeInDailyCounts { get; set; }
        public bool? CountIsSessionNotTimes { get; set; }

        // Added Later
        public string TreasuryId { get; set; }
        public bool? IsMethodsOfPayment { get; set; }
        public List<BillSafesDTO> safes { get; set; }

        public List<SaleBillTransactionWebDto> Transactions { set; get; }
        public List<SaleBillTransactionWebDto> Additions { set; get; }
    }
    public class SaleBillTransactionWebDto
    {
        // ===== Identity =====
        public string Id { get; set; }          // null = إضافة | value = تعديل

        // ===== Item =====
        public string ItemId { get; set; }       // لو صنف
        public string ComponentID { get; set; }  // لو كومبوننت
        public string UnitId { get; set; }
        public string Name { get; set; }

        // ===== Quantities & Price =====
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }

        // ===== Additions =====
        public string RelatedTrxID { get; set; }
        public string RelatedItemId { get; set; }

        // ===== UI behavior =====
        public string Notes { get; set; }
        public bool TimeStop { get; set; }
        public DateTime? AddedDate { get; set; }

    }
}
