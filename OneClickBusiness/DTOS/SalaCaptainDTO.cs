using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class SalaCaptainDTO
    {
        public string SalaCaptainName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public DateTime BirthDate { get; set; }
        public string IdNumber { get; set; }
        public string TableCategoryId { get; set; }
        public string WarrantyIdNumber { get; set; }
        public byte[] Image { get; set; }
        public byte[] IdImage { get; set; }
        public bool? Default { get; set; }
        public int? BranchId { get; set; }

    }

}
