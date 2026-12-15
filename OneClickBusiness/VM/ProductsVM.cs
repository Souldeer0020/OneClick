using OneClickBusiness.Resources;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class ProductsVM
    {
        [Display(Name = "Serial", ResourceType = typeof(Messages), AutoGenerateField = false)]
        public string Id { get; set; }

        [Display(Name = "Serial", ResourceType = typeof(Messages))]
        public int Index { get; set; }

        [Display(Name = "Barcode", ResourceType = typeof(Messages), AutoGenerateField = false)]
        public string Barcode { get; set; }

        [Display(Name = "ItemName", ResourceType = typeof(Messages))]
        public string Name { get; set; }

        [Display(Name = "SellingPrice", ResourceType = typeof(Messages))]
        public decimal Price { get; set; }

        [Display(Name = "UnitId", AutoGenerateField = false)] 
        public string UnitId { get; set; }

        [Display(Name = "SaleUnit", ResourceType = typeof(Messages))]
        public string UnitName { get; set; }

        [Display(Name = "CategoryName", ResourceType = typeof(Messages))]
        public string CategoryName { get; set; }

        [Display(Name = "ItemCost", ResourceType = typeof(Messages))]
        public decimal? ItemCost { get; set; }

        [Display(Name = "MenuName", ResourceType = typeof(Messages))]
        public string Menu { get; set; }

        [Display(Name = "Order", ResourceType = typeof(Messages))]
        public int? No { get; set; }

        [Display(Name = "ParentId", AutoGenerateField = false)]
        public string  ParentId { get; set; }

    }

}
