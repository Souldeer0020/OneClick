namespace OneClickPOS.Data.EMenuData.Models
{
    public class MainCategoryRoot
    {
        public string status { get; set; }
        public string message { get; set; }
        public MenuMainCategory result { get; set; }
        public int? totalCount { get; set; }
    }

    public class MenuMainCategory
    {
        public int? id { get; set; }
        public int no { get; set; }
        public int menuId { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public string photoURL { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
        public bool? isDeleted { get; set; }
    }
    
    public class MenuMainCategoryView
    {
        public int? id { get; set; }
        public int rowNo { get; set; }
        public int no { get; set; }
        public int menuId { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string menuMainCategoryName { get; set; }
        public string menuMainCategoryName_En { get; set; }
        public string photoURL { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
    }
}
