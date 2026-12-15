using System;

namespace OneClickBusiness.VM
{
    public class DeActiveClientVM
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public Nullable<int> ClientNo { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public decimal? Credit { get; set; }
        public DateTime? LastBillDate { get; set; }
    }
}