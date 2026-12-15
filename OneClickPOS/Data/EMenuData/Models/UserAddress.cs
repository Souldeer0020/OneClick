using System;
using System.Collections.Generic;

namespace OneClickPOS.Data.EMenuData.Models
{
    public class UserAddressRoot
    {
        public List<UserAddress> result { get; set; }
        public int? totalCount { get; set; }
    }
    
    public class UserAddress
    {
        public int id { get; set; }
        public int rowNo { get; set; }
        public int userId { get; set; }
        public string fullName { get; set; }
        public int governmentId { get; set; }
        public string govenmentName_Ar { get; set; }
        public string govenmentName_En { get; set; }
        public int cityId { get; set; }
        public string cityName_Ar { get; set; }
        public string cityName_En { get; set; }
        public string address { get; set; }
    }
}
