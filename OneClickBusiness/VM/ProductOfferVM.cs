using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class ProductOfferVM 
    {
        public int? No { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<string> Categories { get; set; }
        public string CategoryName { get; set; }
        public string Barcode { get; set; }
    }
}
