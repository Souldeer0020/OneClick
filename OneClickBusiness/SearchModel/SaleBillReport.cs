using System;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.SearchModel
{
    public class SaleBillReport
    {

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int? FromNo { get; set; }
        public int? ToNo { get; set; }

        public string ClientId { get; set; } 
        public string DeliveryId { get; set; }

        public int? TypeIndex { get; set; }

        public bool? IsCash { get; set; }
        public bool? IsRefund { get; set; }

        public string SessionId { get; set; }

        public int LangIndex { get; set; }
    }
}
