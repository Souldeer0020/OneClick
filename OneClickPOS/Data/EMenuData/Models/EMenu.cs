using System;

namespace OneClickPOS.Data.EMenuData.Models
{
    //public class EMenuRoot
    //{
    //    public string status { get; set; }
    //    public Message message { get; set; }
    //    public EMenu result { get; set; }
    //    public int? totalCount { get; set; }
    //}
    
    public class EMenu
    {
        public int? id { get; set; }
        public int rowNo { get; set; }
        public int no { get; set; }
        public int userId { get; set; }
        public string fullName { get; set; }
        public string clientName { get; set; }
        public string clientName_En { get; set; }
        public string serial { get; set; }
        public int governmentId { get; set; }
        public string government_Ar { get; set; }
        public string government_En { get; set; }
        public int cityId { get; set; }
        public string city_Ar { get; set; }
        public string city_En { get; set; }
        public string address { get; set; }
        public string address_En { get; set; }
        public int fieldId { get; set; }
        public string field_Ar { get; set; }
        public string field_En { get; set; }
        public string fieldImageUrl { get; set; }
        public DateTime createdDate { get; set; }
        public DateTime expireDate { get; set; }
        public string notes { get; set; }
        public string logoURL { get; set; }
        public string pdfURL { get; set; }
        public string qrCodePath { get; set; }
        public bool? hasNoImage { get; set; }
        public string latitude { get; set; }
        public string longitude { get; set; }
        public int? orderConditionId { get; set; }
        public string orderConditions_Ar { get; set; }
        public string orderConditions_En { get; set; }
        public decimal? rate { get; set; }
        public int? visitsCount { get; set; }
        public bool? isSponser { get; set; }
        public string fromTime { get; set; }
        public string toTime { get; set; }
        public bool? isOpen { get; set; }
        public bool? isVisable { get; set; }
        public int? statusOpen { get; set; }
    }
}
