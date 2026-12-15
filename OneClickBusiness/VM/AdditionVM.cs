
using OneClickBusiness.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.VM
{
    public class AdditionVM
    {
        public string Id { get; set; }
        [Display(Name = "Serial", ResourceType = typeof(Messages))]
        public int? No { get; set; }

        [Display(Name = "AdditionName", ResourceType = typeof(Messages))]
        public string Name { get; set; }

        [Display(Name = "Price", ResourceType = typeof(Messages))]
        public decimal? Price { get; set; }

        [Display(Name = "IsBasic", ResourceType = typeof(Messages))]
        public bool IsBasic { get; set; }

    }
    public class AdditionParentsVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public decimal? Price { get; set; }
        public List<string> ParentIds { get; set; }
        public bool IsBasic { get; set; }

    }
}
