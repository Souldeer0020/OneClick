using OneClickData.Models;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class MortalVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public int? ExternalNumber { get; set; }

        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public string BranchName { get; set; }

        public string CashierId { get; set; }
        public string UserName { get; set; }

        public string Date { get; set; }
        public string Time { get; set; }

        public string StoreManager { get; set; }
        public string BranchManager { get; set; }
        public string FirstWittness { get; set; }
        public string SecondWitness { get; set; }
        public List<MortalDetailVM> Details { get; set; } = new List<MortalDetailVM>();
    }

    public class MortalDetailVM
    {
        public string Id { get; set; }

        public int No { get; set; }

        public string ProductId { get; set; }
        public string ComponentId { get; set; }

        public string ProductName { get; set; }
        public string Barcode { get; set; }
        public string UnitName { get; set; }
        public string Type { get; set; }

        public decimal? CurrentBalance { get; set; }
        public decimal? MortalCount { get; set; }

        public decimal? ItemPrice { get; set; }
        public decimal? TotalPrice { get; set; }

        public decimal? LastBalance { get; set; }
    }

    public class MortalItemVM
    {
        public string Id { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public decimal PurchasePrice { get; set; }
        public string Type { get; set; }
        public string UnitName { get; set; }
    }
}