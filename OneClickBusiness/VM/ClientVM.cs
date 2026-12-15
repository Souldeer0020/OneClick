using System;

namespace OneClickBusiness.VM
{
    public class ClientVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }
        public Nullable<decimal> OpenBalance { get; set; }
        public DateTime AddDate { get; set; }
        public string LastBillDate { get; set; }
        public string Notes { get; set; }
        public string BranchName { get; set; }
    }

    public class ClientSearchVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string BranchName { get; set; }
    }
}
