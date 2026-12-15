using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class InventorySettlementVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public int? ExternalNumber { get; set; }
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }

        public string StoreManager { get; set; }
        public string BranchManager { get; set; }
        public string FirstWittness { get; set; }
        public string SecondWitness { get; set; }

        public string UserName { get; set; }

        public List<InventoryDetailsVM> Details { get; set; }
    }
    public class InventoryDetailsVM
    {
        public int No { get; set; }
        public string ProductId { get; set; }
        public string ComponentId { get; set; }
        public string ProductName { get; set; }
        public string Barcode { get; set; }

        public decimal? CurrentBalance { get; set; }
        public decimal? RealBalance { get; set; }

        public decimal? Increase { get; set; }
        public decimal? Decrease { get; set; }

        public string Type { get; set; }
    }

}