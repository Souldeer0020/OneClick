using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class TableCategoriesVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public string BranchName { get; set; }
        public int? BranchId { get; set; }
    }
}
