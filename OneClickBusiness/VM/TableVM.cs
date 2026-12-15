using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class TableVM
    {
        public string Id { get; set; }
        public int? No {  get; set; } 
        public string Name { get; set; }
        public int? ChairsCount { get; set; }
        public bool IsAvailable { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }
        public string TableCategoryId { get; set; }
        public string HallName { get; set; }

    }
    public class TablesDashboardVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string Name { get; set; }
        public string HallId { get; set; }
        public int? ChairsCount { get; set; }
        public bool IsAvailable { get; set; }
        public string BillId { get; set; }
        public DateTime? BillDate { get; set; }
    }
}
