using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.VM
{
    public class DeliveryAreaCostVM
    {
        [Display(Name = "مسلسل", AutoGenerateField = false)]
        public string Id { get; set; }

        [Display(Name = "مسلسل")]
        public int? No { get; set; }

        [Display(Name = "اسم المنطقة")]
        public string Name { get; set; }

        [Display(Name = "التكلفة")]
        public decimal? Cost { get; set; }
    }
}
