using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class MortalItemsFilterDto
    {
        public string StoreId { get; set; }
        public MortalItemLoadType LoadType { get; set; }
        public string CategoryId { get; set; }
        public string ComponentCategoryId { get; set; }
        public string BarcodeFrom { get; set; }
        public string BarcodeTo { get; set; }
        public int Count { get; set; }
    }

    public enum MortalItemLoadType
    {
        AllProducts,
        AllComponents,
        ProductCategory,
        ComponentCategory,
        BarcodeRange,
        NameOrdered
    }
}
