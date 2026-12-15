using Extension;
using OneClickWebAndApi.Models;
using System.Security.Claims;
using System.Web.Http;

namespace OneClickWebAndApi.ApiControllers
{
    public abstract class BaseApiController : ApiController
    {
        private CurrentUserInfo _currentUser;

        protected CurrentUserInfo CurrentUser =>
            _currentUser ?? (_currentUser = (User as ClaimsPrincipal).GetCurrentUser());
    }
}