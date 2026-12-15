using Extension;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Common;
using OneClickWebAndApi.Services;
using OneClickWebAndApi.Services.Interfaces;
using System.Linq;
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
    public class BranchPermissionFilter : ActionFilterAttribute
    {
        private readonly int _permissionId;
        private readonly IUserPermissionService _permissionService;
        private readonly IBranchRequestService _branchRequestService;
        public BranchPermissionFilter(int permissionId)
        {
            _permissionId = permissionId;
            _permissionService = new UserPermissionService();
            _branchRequestService = new BranchRequestService();
        }

        public override async Task OnActionExecutingAsync(
        HttpActionContext actionContext,
        CancellationToken cancellationToken)
        {
            var currentUser =
                (HttpContext.Current?.User as ClaimsPrincipal)
                ?.GetCurrentUser();


            if (currentUser == null ||
                string.IsNullOrEmpty(currentUser.UserId))
            {
                actionContext.Response =
                    actionContext.Request.CreateResponse(
                        HttpStatusCode.Unauthorized,
                        new
                        {
                            message = Messages.UnauthorizedAccess
                        });

                return;
            }


            //--------------------------------------
            // 1- Screen Permission
            //--------------------------------------

            bool hasPermission =
                await _permissionService
                .HasPermissionAsync(
                    currentUser,
                    _permissionId,
                    cancellationToken);


            if (!hasPermission)
            {
                actionContext.Response =
                    actionContext.Request.CreateResponse(
                        HttpStatusCode.Forbidden,
                        new
                        {
                            message = Messages.PermissionDenied
                        });

                return;
            }


            //--------------------------------------
            // 2- Branch Access
            //--------------------------------------

            bool hasAllBranches =
                await _permissionService
                .HasPermissionAsync(
                    currentUser,
                    Permissions.AccessAllBranches,
                    cancellationToken);


            if (hasAllBranches || currentUser.IsAdmin)
                return;


            foreach (var arg in actionContext.ActionArguments.ToList())
            {
                if (_branchRequestService.IsBranchParameter(arg.Key))
                {
                    _branchRequestService.ValidateBranchParameter(
                        actionContext,
                        arg.Key,
                        arg.Value,
                        currentUser.BranchId);

                    if (actionContext.Response != null)
                        return;

                    continue;
                }

                if (arg.Value == null)
                {
                    if (_branchRequestService.InjectBranchToNullArgument(
                        actionContext,
                        arg.Key,
                        currentUser.BranchId))
                    {
                        continue;
                    }
                }

                _branchRequestService.ValidateObject(
                    arg.Key,
                    actionContext.ActionArguments[arg.Key],
                    currentUser.BranchId,
                    actionContext);

                if (actionContext.Response != null)
                    return;
            }
        }
    }
}
