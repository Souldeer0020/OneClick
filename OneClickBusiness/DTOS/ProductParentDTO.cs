using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class ProductParentDTO
    {
        public string Id { get; set; }
        public string CategoryId { get; set; }
        public string Name { get; set; }
        public int StockTypeIndex { get; set; }
        public string UnitId { get; set; }
        public List<ProductSizeDTO> Sizes { get; set; } = new List<ProductSizeDTO>();
    }

}
