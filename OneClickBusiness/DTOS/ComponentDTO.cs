using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ComponentDTO
    {
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public decimal? PurchasePrice { get; set; }
        public string UnitId { get; set; }
        public string CategoryId { get; set; }
        public string Barcode { get; set; }
        public decimal? MinQuantity { get; set; }
        public string ImagePath { get; set; }
        public List<OpenBalances> OpenBalances { get; set; } = new List<OpenBalances>();
    }
    public class OpenBalances
    {
        public string StoreId { get; set; }
        public decimal? OpenBalance { get; set; }
    }
   
}
