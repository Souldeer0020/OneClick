using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class SalaCaptainVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string SalaCaptainName { get; set; }
        public string HallId { get; set; }
        public string HallName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public string WarrantyIdNumber { get; set; }
        public string IdNumber { get; set; }
        public byte[] IdImage { get; set; }
        public byte[] Image { get; set; }
        public string BirthDate { get; set; }
        public bool? Available { get; set; }
        public bool? Default { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
    }
}