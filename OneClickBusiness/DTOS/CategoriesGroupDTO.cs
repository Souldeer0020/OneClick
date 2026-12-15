using System.Collections.Generic;

namespace OneClickBusiness.DTOS
{
    public class CategoriesGroupDTO
    {
        public string Name { get; set; }
        public string PrinterName { get; set; }
        public int? KitchenScreenIndex { get; set; }
        public List<string> CategoryIds { get; set; } = new List<string>();

    }
}
