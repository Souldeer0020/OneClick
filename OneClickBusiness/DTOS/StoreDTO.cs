using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class StoreDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string StoreResident { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int branch_id { get; set; }
    }
}
