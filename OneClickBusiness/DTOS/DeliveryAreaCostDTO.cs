using System.ComponentModel.DataAnnotations;

namespace OneClickBusiness.DTOS
{
    public class DeliveryAreaCostDTO
    {
       
        [Display(Name = "مسلسل", AutoGenerateField = false)]
        public string Id { get; set; }

        [Display(Name = "مسلسل")]
        public int No { get; set; }

        [Display(Name = "اسم المنطقة")]
        public string AreaName { get; set; }

        [Display(Name = "التكلفة")]
        public decimal DeliveryCost { get; set; }
    }
}
