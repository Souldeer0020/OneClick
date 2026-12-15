using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class BranchDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Manager { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public int? companyId { get; set; }
        public bool UseEMenu { get; set; }
        public string Locale { get; set; }
    }
}
