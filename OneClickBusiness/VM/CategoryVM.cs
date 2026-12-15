using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class CategoryVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
        public bool? IsAddition { get; set; }
        public string MenuName { get; set; }
        public string ImagePath { get; set; }
        public decimal? DiscountPercent { get; set; }
        public bool? IsVisable { get; set; }
        public int? MenuId { get; set; }
        public int? EMenuSubCategoryId { get; set; }

    }
}
