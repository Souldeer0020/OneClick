using Extension;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickWebAndApi.Services;
using OneClickWebAndApi.Services.Interfaces;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
namespace OneClickWebAndApi.Filters
{
    public class ApiPermissionFilter : ActionFilterAttribute
    {
        private readonly int _permissionId;
        private readonly IUserPermissionService _permissionService;

        public ApiPermissionFilter(int permissionId)
        {
            _permissionId = permissionId;
            _permissionService = new UserPermissionService();
        }
        public override async Task OnActionExecutingAsync(
             HttpActionContext actionContext,
             CancellationToken cancellationToken)
        {
            var currentUser = (HttpContext.Current?.User as ClaimsPrincipal)?.GetCurrentUser();

            if (string.IsNullOrEmpty(currentUser.UserId))
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Unauthorized,
                    new { message = Messages.UnauthorizedAccess });

                return;
            }

            if (await _permissionService.HasPermissionAsync(currentUser, _permissionId, cancellationToken))
                return;

            actionContext.Response = actionContext.Request.CreateResponse(
                HttpStatusCode.Forbidden,
                new { message = Messages.PermissionDenied });
        }
    }
}
