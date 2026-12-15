using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ProductOfferDTO
    {
        public string Id { get; set; }                  // موجود إذا تعديل
        public int No { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Barcode { get; set; }
        public string CategoryId { get; set; }
        public string UnitId { get; set; }
        public List<string> SupportedCategories { get; set; }
    }
}
