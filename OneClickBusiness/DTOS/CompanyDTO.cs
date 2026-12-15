using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class CompanyDTO
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public string Email { get; set; }
        public string Manager { get; set; }
        public byte[] Logo { get; set; }
        public string LogoUrl { get; set; }

        // أضف هذه الخاصية
        public string HeaderSlideUrl { get; set; }

        public string DefaultCategoryId { get; set; }
    }
}
