using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class LoginDTO
    {
        [Required(ErrorMessage = ".هذا الحقل مطلوب")]
        public string CompanyPhone { get; set; }

        [Required(ErrorMessage = ".هذا الحقل مطلوب")]
        public string Username { get; set; }

        [Required(ErrorMessage = ".هذا الحقل مطلوب")]
        public string Password { get; set; }
        public bool? LogoutOtherSessions { get; set; }
    }
}
