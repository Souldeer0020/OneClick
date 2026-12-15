using System;
using System.Collections.Generic;

namespace OneClickPOS.Data.EMenuData.Models
{
    public class OrderItemsRoot
    {
        public List<OrderItem> result { get; set; }
    }

    public class OrderItem
    {
        public int id { get; set; }
        public int rowNo { get; set; }
        public int userId { get; set; }
        public int itemId { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public string photoURL { get; set; }
        public int menuOrderId { get; set; }
        public decimal quantity { get; set; }
        public int? productPriceId { get; set; }
        public string title { get; set; }
        public string title_En { get; set; }
        public decimal price { get; set; }
        public decimal total { get; set; }
        public bool? isRecieved { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string serial { get; set; }
        public int menuCategoryId { get; set; }
        public int menuSubCategoryId { get; set; }
        public decimal? productPrice { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public bool haveMoreInfo { get; set; }
        public int menuId { get; set; }
        public decimal orderTotal { get; set; }
        public DateTime orderDate { get; set; }
    }
}
