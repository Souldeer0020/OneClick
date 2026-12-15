using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class UnitVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ParentUnitId { get; set; }
        public string ParentUnitName { get; set; }
        public bool? IsMainUnit { get; set; }
        public decimal? QuantityFromParent { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
