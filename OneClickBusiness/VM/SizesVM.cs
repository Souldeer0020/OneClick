using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class SizesVM
    {
        [Display(Name = "مسلسل", AutoGenerateField = false) ]
        public string Id { get; set; }
        
        [Display(Name = "اسم الاضافة")]
        public string Name { get; set; }

        [Display(Name = "ترتيب")]
        public int? OrderNo { get; set; }
    }
}
