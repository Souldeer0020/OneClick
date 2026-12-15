using System.Collections.Generic;

namespace OneClickWebAndApi.WebDTO
{
    public class ProductOfferWebDTO
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<string> SupportedCategories { get; set; }
    }

}
