namespace OneClickPOS.Data.EMenuData.Models
{
    public class EMenuUser
    {
        public string message { get; set; }
        public bool isAuthenticated { get; set; }
        public string fullName { get; set; }       // جديد
        public string username { get; set; }
        public string email { get; set; }
        public int userTypeId { get; set; }
        public int? uId { get; set; }
        public int? id { get; set; }
        public int? cityId { get; set; }           // جديد
        public int? governmentId { get; set; }     // جديد
        public int? cartMenuCount { get; set; }
        public string token { get; set; }
        public string defaultLang { get; set; }
        public bool? businessOwner { get; set; }
        public int? addressId { get; set; }        // جديد
        public bool? isFreeTrail { get; set; }     // جديد
        public bool? isSubscriber { get; set; }    // جديد
        public string address { get; set; }
    }
}
