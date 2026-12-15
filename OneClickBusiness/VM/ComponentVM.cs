using OneClickBusiness.DTOS;
using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class ComponentVM
    {
        public string Id { get; set; }
        public Nullable<int> No { get; set; }
        public string ComponentName { get; set; }
        public string CategoryName { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<decimal> PurchasePrice { get; set; }
        public decimal? MinQuantity { get; set; }
        public string Barcode { get; set; }
        public string ImagePath { get; set; }
        public string CategoryId { get; set; }
        public List<OpenBalancesVM> addOpenBalances = new List<OpenBalancesVM>();
    }
    public class OpenBalancesVM
    {
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public decimal? OpenBalance { get; set; }
    }
}
