using System;

namespace OneClickBusiness.VM
{
    public class ItemProfitVM
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string MainCategoryName { get; set; }
        public string CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string ItemUnitId { get; set; }
        public string itemUnitName { get; set; }
        public decimal Quantity { get; set; }
        public decimal PurchaseQuantity { get; set; }
        public decimal AvgUPrice { get; set; }
        public decimal AvgPurchasePrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalPurchasePrice { get; set; }
        public decimal Profit { get; set; }
        public DateTime BillDate { get; set; }
    }
}