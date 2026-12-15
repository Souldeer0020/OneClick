using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class PartnerDTO
    {
        public string Id { get; set; }
        public string PartnerCode { get; set; }
        public string PartnerName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public decimal SharePercentage { get; set; }
        public decimal OpenBalance { get; set; }
        public string Notes { get; set; }
        public string UserId { get; set; }
    }

    public class PartnerTrxDTO
    {
        public string Id { get; set; }
        public string PartnerId { get; set; }
        public int No { get; set; }
        public DateTime TrxDate { get; set; }
        public int TrxType { get; set; } // 1: إيداع رأس مال، 2: مسحوبات، 3: أرباح
        public decimal Amount { get; set; }
        public string Notes { get; set; }
        public string SafeId { get; set; } // لمعرفة الخزينة في حال التأثير المالي المباشر
        public string UserId { get; set; }
        public string Session_Id { get; set; }
        public List<SafesDTO> safes { get; set; }
    }
}