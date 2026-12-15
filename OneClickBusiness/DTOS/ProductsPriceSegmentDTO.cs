using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class ProductPriceSegmentDTO
    {
        public string Id { get; set; }
        public string UnitId { get; set; }
        public decimal MinQ { get; set; }
        public decimal MaxQ { get; set; }
        public decimal Price { get; set; }
    }

}
