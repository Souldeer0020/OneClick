namespace OneClickPOS.Data.EMenuData.Models
{
    //public class SubCategoryRoot
    //{
    //    public string status { get; set; }
    //    public Message message { get; set; }
    //    public MenuSubCategory result { get; set; }
    //    public int? totalCount { get; set; }
    //}

    public class MenuSubCategory
    {
        public int? id { get; set; }
        public int no { get; set; }
        public string name { get; set; }
        public string name_En { get; set; }
        public int menuId { get; set; }
        public int menuCategoryId { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
        public string photoURL { get; set; }
        public bool? isDeleted { get; set; }
    }

    public class MenuSubCategoryView
    {
        public int? id { get; set; }
        public int rowNo { get; set; }
        public int no { get; set; }
        public string menuSubCategoryName { get; set; }
        public string menuSubCategoryName_En { get; set; }
        public int menuId { get; set; }
        public int menuCategoryId { get; set; }
        public string menuCategoryName { get; set; }
        public string menuCategoryName_En { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string description { get; set; }
        public string description_En { get; set; }
        public int catOrder { get; set; }
        public string photoURL { get; set; }

    }
}
