using System;

namespace OneClickBusiness.VM
{
    public class ExpencesVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public System.DateTime Date_Time { get; set; }
        public Nullable<int> No { get; set; }
        public string SideId { get; set; }
        public string SideName { get; set; }
        public string UserName { get; set; }
        public string BranchName { get; set; }
        public string SafeId { get; set; }
        public int? BranchId { get; set; }

    }
    public class ExpencesSummaryVM
    {
        public decimal TotalExpences { get; set; }
    }
}
