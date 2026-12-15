using OneClickBusiness.DTOS;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Responses
{
    public class LoginResponse
    {
        public string JwtToken { get; set; }
        public LoginUserResponse User { get; set; }
        public LoginBranchResponse Branch { get; set; }
        public LoginMachineResponse Machine { get; set; }
    }
}
