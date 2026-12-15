using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ProductOfferCategoryDto
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public string Barcode { get; set; }
        public List<OfferCategoryDto> SupportedCategories { get; set; }
    }
    public class OfferCategoryDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
