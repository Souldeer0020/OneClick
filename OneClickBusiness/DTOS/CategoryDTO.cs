using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class CategoryDTO
    {
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }
        public bool IsVisable { get; set; }
        [Required]
        public int? MenuId { get; set; }
        public decimal? DiscountPer { get; set; }
        public string ImagePath { get; set; }
        public string KitchenPrinterName { get; set; }
        public bool UseMainPrinter { get; set; }
    }
}
