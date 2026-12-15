using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.DTOS
{
    public class FirstInstallDTO
    {
        public CompanyDTO CompanyDTO { get; set; }
        public BranchDTO BranchDTO { get; set; }
        public StoreDTO StoreDTO { get; set; }
        public UserDTO UserDTO { get; set; }
    }
}
