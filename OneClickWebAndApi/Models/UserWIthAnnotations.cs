using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace OneClickWebAndApi.Models
{
    public class UserWIthAnnotations
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = ".هذا الحقل مطلوب")]
        public string CompanyPhone { get; set; }


        [Required(ErrorMessage = ".هذا الحقل مطلوب")]
        public string Username { get; set; }

        [Required(ErrorMessage = ".هذا الحقل مطلوب")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
        public bool ForceLogin { get; set; }
    }
}