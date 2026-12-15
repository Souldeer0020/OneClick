using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class CategoriesGroupVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PrinterName { get; set; }
        public int? KitchenScreenIndex { get; set; }
        public int? CategoriesCount { get; set; }
    }
    public class CategoryGroupVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PrinterName { get; set; }
        public int? KitchenScreenIndex { get; set; }
        public List<string> CategoryIds { get; set; }
    }

}
