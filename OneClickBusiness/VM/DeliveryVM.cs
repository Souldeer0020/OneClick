using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class DeliveryVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string DeliverName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public string BirthDate {  get; set; }
        public bool? Available {  get; set; }
        public bool? Default {  get; set; }
        public string IdNumber { get; set; }
        public string WarrantyIdNumber { get; set; }
        public byte[] Image { get; set; }
        public byte[] IdImage { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
    }

    public class DeliveryDetailsVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string DeliverName { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }
        public string BirthDate { get; set; }
        public bool? Available { get; set; }
        public bool? Default { get; set; }
        public string IdNumber { get; set; }
        public string WarrantyIdNumber { get; set; }
        public byte Image { get; set; }
        public byte IdImage { get; set; }
        public int? BranchId { get; set; }
    }
}
