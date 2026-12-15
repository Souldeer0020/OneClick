using System;

namespace OneClickWebAndApi.WebDTO
{
    public class SalaCaptainWebDTO
    {
        public string HallId { get; set; }
        public string SalaCaptainName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }
        public string IdNumber { get; set; }
        public string WarrantyIdNumber { get; set; }
        public bool? Default { get; set; }
        public int? BranchId { get; set; }

    }
}
