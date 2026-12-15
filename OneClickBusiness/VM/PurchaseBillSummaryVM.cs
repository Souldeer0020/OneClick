using System;

namespace OneClickBusiness.VM
{
    public class PurchaseBillSummaryVM
    {
        public string VendorNo { get; set; }

        public string VatValue { get; set; }
        public string VatPercent { get; set; }

        public string TotalAfterVat { get; set; }

        public string DisValue { get; set; }
        public string DisPercent { get; set; }

        public string TotalAfterDiscount { get; set; }

        public string Paid { get; set; }
        public string Rest { get; set; }

        public string BillTotal { get; set; }
        public string Final { get; set; }

        public string DeliveryService { get; set; }

        public string BillDate { get; set; }
        public string BillTime { get; set; }

        public string Casher { get; set; }
        public string BillNo { get; set; }

        public string VendorId { get; set; }
        public string VendorPhone { get; set; }
        public string VendorName { get; set; }

        public string StoreId { get; set; }
        public string StoreName { get; set; }

        public string SafeId { get; set; }

        public string Notes { get; set; }
    }
}
