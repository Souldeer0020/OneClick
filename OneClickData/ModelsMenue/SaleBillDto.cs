using System;
using System.Collections.Generic;

namespace OneClickData.ModelsMenue
{
    public class SaleBillDto
    {
        public string Id { get; set; }
        public DateTime BillDate { get; set; }
        public string Client_Id { get; set; }
        public string Client_Name { get; set; }
        public string Client_Address { get; set; }
        public string Client_Phone { get; set; }
        public string Session_Id { get; set; }
        public string User_Id { get; set; }
        public bool? Is_Cash { get; set; }
        public bool? IsVisa { get; set; }
        public bool? IsCashVisa { get; set; }
        public int type { get; set; }
        public string SalaCaptinId { get; set; }
        public bool? IsDone { get; set; }
        public bool? IsRefund { get; set; }
        public int BranchId { get; set; }
        public string TableId { get; set; }
        public decimal? Total { get; set; }
        public decimal? DiscountPercent { get; set; }
        public decimal? DiscountValue { get; set; }
        public decimal? Service { get; set; }
        public decimal? VatPercent { get; set; }
        public decimal? VatValue { get; set; }
        public decimal? EntertainmentValue { get; set; }
        public decimal? ChargingCost { get; set; }
        public decimal? FinalValue { get; set; }
        public decimal? Paid { get; set; }
        public decimal? Rest { get; set; }
        public bool? Printed { get; set; }
        public decimal? CashPaid { get; set; }
        public decimal? VisaPaid { get; set; }
        public int? PersonsCount { get; set; }
        public string TableTime { get; set; }
        public string RoomId { get; set; }
        public string DeviceId { get; set; }
        public string StoreId { get; set; }
        public int? EMenuBillId { get; set; }
        public int? paymentTypeId { get; set; }
        public decimal? RestPaid { get; set; }
        public string DeliveryAreaCostId { get; set; }
        public string Notes { get; set; }
        public bool? InKitchen { get; set; }
        public string CarType { get; set; }
        public string CarColor { get; set; }
        public string CarPlateNo { get; set; }
        public bool? kitchenprinted { get; set; }
        public bool? UseBillTypeInDailyCounts { get; set; }
        public bool? CountIsSessionNotTimes { get; set; }
        public decimal? Bill_Paid { get; set; }
        public decimal? Bill_Rest { get; set; }
        public List<SaleBillTransactionDto> Transactions { set; get; }
        public List<SaleBillTransactionDto> Additions { set; get; }

        public string TreasuryId { get; set; }
        public bool? IsMethodsOfPayment { get; set; } //اكثر من خزينة 
        public List<BillSafesDTO> safes { get; set; }

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastActionUserId { get; set; }
        public string CreatedUserId { get; set; }

    }

    public class BillSafesDTO
    {
        public string SafeId { set; get; }
        public decimal Value { set; get; }
    }

}
