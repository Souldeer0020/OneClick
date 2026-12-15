using OneClickData.ModelsMenue;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class SaleBillDetailsVM
    {
        public string ClientNo { get; set; }

        public string TotalAfterVat { get; set; }
        public string DisValue { get; set; }
        public string DisPercent { get; set; }

        public string VatValue { get; set; }
        public string VatPercent { get; set; }

        public string TotalAfterDiscount { get; set; }

        public string lPaid { get; set; }
        public string Rest { get; set; }
        public string RestPaid { get; set; }

        public string Bill_Paid { get; set; }
        public string Bill_Rest { get; set; }
        
        public string CashPaid { get; set; }
        public string VisaPaid { get; set; }

        public string BillTotal { get; set; }
        public string Final { get; set; }

        public string DeliveryService { get; set; }
        public string Service { get; set; }
        public string TotalAfterService { get; set; }

        public DateTime Date { get; set; }
        public string BillNo { get; set; }
     
        public string StoreId { get; set; }
        public string StoreName { get; set; }

        public string SessionId { get; set; }
        public string CashierId { get; set; }
        public string Casher { get; set; }
      

        public string ClientPhone { get; set; }
        public string ClientId { get; set; }
        public string Client { get; set; }
        public string Addresse { get; set; }
     
        public string RoomId { get; set; }
        public string DeviceId { get; set; }

        public string DeliveryId { get; set; }
        public string DeliveryMan { get; set; }
        public string HallId { get; set; }
        public string TableId { get; set; }
        public string TableNo { get; set; }

        public string TypeId { get; set; }
        public string Type { get; set; }
        public string CaptinId { get; set; }
        public string Captin { get; set; }
       
        public string PaymentTypeId { get; set; }
        public string PaymentType { get; set; }

        public string PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public string TreasuryId { get; set; }
        public bool? IsManyMoneySafes { get; set; }
        public List<BillSafesDTO> Safes { get; set; }

    }

}
