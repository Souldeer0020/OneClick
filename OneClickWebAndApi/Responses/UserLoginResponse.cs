using static OneClickBusiness.Business.SessionBusiness;

namespace OneClickWebAndApi.Responses
{
    public class LoginUserResponse
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public bool? IsAdmin { get; set; }
    }
}
