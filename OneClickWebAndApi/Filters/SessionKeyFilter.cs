using Extension;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Configuration;
using System.Data.Entity;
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
    public class SessionKeyFilter : AuthorizationFilterAttribute
    {
        Entities db = new Entities(ConfigurationManager.ConnectionStrings["Entities"].ConnectionString);

        public override async Task OnAuthorizationAsync(
            HttpActionContext actionContext,
            CancellationToken cancellationToken)
        {

            var currentUser = (HttpContext.Current?.User as ClaimsPrincipal)?.GetCurrentUser();

            if (string.IsNullOrEmpty(currentUser.UserId))
            {
                actionContext.Response = actionContext.Request
                    .CreateResponse(HttpStatusCode.Unauthorized, new { message = Messages.UnauthorizedAccess });
                return;
            }

            var loginType = currentUser.LoginType;

            if (loginType == "Local")
            {
                await base.OnAuthorizationAsync(actionContext, cancellationToken);
                return;
            }
            //var sessionKey = currentUser.SessionKey;

            //if (string.IsNullOrWhiteSpace(sessionKey))
            //{
            //    actionContext.Response = actionContext.Request
            //         .CreateResponse(HttpStatusCode.Unauthorized,
            //             new { message = Messages.UnauthorizedAccess });
            //    return;

            //}

            //var isValid = await db.tbl_Company.AnyAsync(x =>
            //    x.SysK == currentUser.SysK &&
            //    x.SessionKey == sessionKey &&
            //    x.IsDeleted != true, cancellationToken);

            //if (!isValid)
            //{
            //    actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new
            //    {
            //        message = Messages.LoggedOutDueToAnotherLogin,
            //        code = "SESSION_REPLACED",
            //        anotherDeviceLoginDetected = true
            //    });
            //    return;
            //}
            //await base.OnAuthorizationAsync(actionContext, cancellationToken);

        }
    }
}
