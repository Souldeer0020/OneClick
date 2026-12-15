using System;

namespace OneClickBusiness.VM
{
    public class ClientsDiscountVM
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public System.DateTime Date { get; set; }
        public decimal Value { get; set; }
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string UserName { get; set; }
        public string DateString { get; set; }
        public string TimeString { get; set; }
        public string BranchName { get; set; }
        public string Notes { get; set; }
    }
}
