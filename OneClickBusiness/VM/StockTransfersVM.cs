using OneClickBusiness.Common.Enums;
using System;

namespace OneClickBusiness.VM
{
    public class StockTransfersVM
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public string TransferFrom { get; set; }
        public string TransferTo { get; set; }
        public string ManagerFrom { get; set; }
        public string ManagerTo { get; set; }
        public DateTime Date { get; set; }
        public string SystemUser { get; set; }

    }
}