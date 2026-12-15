namespace OneClickPOS.Data.EMenuData.Models
{
    public class ProductRoot
    {
        public string status { get; set; }
        public Message message { get; set; }
        public ProductPrice result { get; set; }
        public int? totalCount { get; set; }
    }

    public class ProductPrice
    {
        public int? id { get; set; }
        public string title { get; set; }
        public string title_En { get; set; }
        public string oneClickParentId { get; set; }
        public string oneClickProductId { get; set; }
        public decimal price { get; set; }
    }
}
