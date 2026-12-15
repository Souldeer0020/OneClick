using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class ProductMultiSizeVM
    {
        public string ParentId { get; set; }
        public string Name { get; set; }
        public string CategoryId { get; set; }
        public string UnitId { get; set; }
        public int? StockTypeIndex { get; set; }

        public List<ProductMultiSize> Sizes { get; set; }
    }
    public class ProductMultiSize
    {
        public string SizeId { get; set; }
        public string SizeName { get; set; }
        public decimal? Price { get; set; }
        public string Barcode { get; set; }
    }

}
