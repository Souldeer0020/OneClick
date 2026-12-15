using System;

namespace OneClickBusiness.VM
{
    public class VoucherVM
    {
        public string PermId { get; set; }

        public int? No { get; set; }

        public string Type { get; set; }

        public string Way { get; set; }

        public DateTime Date { get; set; }

        public string StoreName { get; set; }

        public string StoreResident { get; set; }

        public string BranchName { get; set; }
    }
}