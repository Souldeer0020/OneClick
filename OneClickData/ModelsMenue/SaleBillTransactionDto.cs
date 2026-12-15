
using System;

namespace OneClickData.ModelsMenue
{
    public class SaleBillTransactionDto
    {
        public string Id { get; set; }
        public string BillId { get; set; }
        public int BillCount { get; set; }
        public string UserId { get; set; }
        public string SessionId { get; set; }
        public string ComponentID { get; set; }
        public string ItemId { get; set; }
        public string name { get; set; }
        public string UnitId { get; set; }
        public string notes { get; set; }
        public string relatedTrxID { get; set; }  // For   Additions Component 
        public int RowNo { get; set; }
        public int? RelatedRowNo { get; set; } // For Additions
        public string RelatedItemId { get; set; } // For Additions Item
        public bool KitchenPrinded { get; set; }
        public decimal Quantity { get; set; }
        public decimal Quantitytoprint { get; set; }
        public decimal QuantityPrinted { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public bool TimeStop { get; set; }
        public DateTime? AddedDate { get; set; }
 

        public DateTime? CreatedDate { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string LastActionUserId { get; set; }
        public string CreatedUserId { get; set; }
    }
}
