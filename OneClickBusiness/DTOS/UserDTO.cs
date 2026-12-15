using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class UserDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string username { get; set; }
        public string Pass { get; set; }
        public string Email { get; set; }
        public int BranchId { get; set; }
        public bool IsNewPassword { get; set; } = false;
    }
}