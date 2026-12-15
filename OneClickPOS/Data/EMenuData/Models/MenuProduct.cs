using System.Collections.Generic;

namespace OneClickPOS.Data.EMenuData.Models
{
    public class MenuProduct
    {
        public int? id { get; set; }
        public int no { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public int menuCategoryId { get; set; }
        public int menuSubCategoryId { get; set; }
        public decimal? price { get; set; }
        public string photoURL { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public bool haveMoreInfo { get; set; }
        public List<ProductPrice> details { get; set; }
    }
}
