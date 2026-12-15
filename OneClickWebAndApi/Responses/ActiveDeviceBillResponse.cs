using System;
using System.Collections.Generic;

namespace OneClickWebAndApi.Responses
{
    public class ActiveDeviceBillResponse
    {
        public string BillId { get; set; }
        public int BillNo { get; set; }

        public string RoomId { get; set; }
        public string DeviceId { get; set; }

        public DateTime Date { get; set; }

        public decimal Total { get; set; }
        public decimal Final { get; set; }

        public List<ActiveDeviceBillItemVM> Items { get; set; } = new List<ActiveDeviceBillItemVM>();
    }
    public class ActiveDeviceBillItemVM
    {
        public string TransactionId { get; set; }

        public bool IsDevice { get; set; }

        public string ItemId { get; set; }
        public string ItemName { get; set; }

        public decimal Quantity { get; set; }

        public string UnitId { get; set; }
        public string UnitName { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total { get; set; }

        public string RelatedTransactionId { get; set; }
    }


}
