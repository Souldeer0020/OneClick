using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace OneClickWebAndApi.Filters
{
    public class SubscriptionFilter : ActionFilterAttribute
    {
        #region «·‘«‘«  «··Ì „‘ ·«“„ «ﬂÊ‰ ⁄«„· „‘ —ﬂ ⁄·‘«‰ «› ÕÂ«
        private static readonly string[] ExcludedControllers =
        {
            "Admin",
            "Login",
            "FirstInstall",
            "Subscription"
        };
        #endregion


        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region Ì √ﬂœ ≈‰ «·ÿ·» œÂ ·’›Õ… —∆Ì”Ì… „‘ Ã“¡ ›—⁄Ì „œ„Ã ÃÊÂ ’›Õ…  «‰Ì…
           if (filterContext == null || filterContext.IsChildAction)
            {
                base.OnActionExecuting(filterContext);
                return;
            }
            #endregion

            #region ·Ê «·«ﬂ‘‰ «Ê «·ﬂ‰ —Ê·— ‰›”Â Ê«Œœ Œ«’ÌÂ [AllowAnonymous] => ›«·›Ì· — Ì”Ì»Â Ìﬂ„· Ê„Ì›Õ’‘ «·«‘ —«ﬂ.
            if (filterContext.ActionDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true) || filterContext.ActionDescriptor.ControllerDescriptor.IsDefined(typeof(AllowAnonymousAttribute), true))
            {
                base.OnActionExecuting(filterContext);
                return;
            }
            #endregion

            #region ›· —Â «·‘«‘«  «··Ì „‘ ·«“„ «ﬂÊ‰ ⁄«„· „‘ —ﬂ ⁄·‘«‰ «› ÕÂ«
            string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            foreach (var excluded in ExcludedControllers)
            {
                if (string.Equals(controllerName, excluded, StringComparison.OrdinalIgnoreCase))
                {
                    base.OnActionExecuting(filterContext);
                    return;
                }
            }
            #endregion

            #region «· Õﬁﬁ „‰ ÊÃÊœ «·„” Œœ„ Ê ”ÃÌ· œŒÊ·Â
            var user = filterContext.HttpContext?.User as CustomPrincipal;
            if (user == null || filterContext.HttpContext?.User?.Identity?.IsAuthenticated != true)
            {
                base.OnActionExecuting(filterContext);
                return;
            }
            #endregion

            // «” Œœ«„ ConfigureAwait(false).GetAwaiter().GetResult() =>  Ì‰ Ÿ— «·‰ ÌÃ… »œÊ‰ «· ﬁ«ÿ ”Ì«ﬁ «·„“«„‰… (SynchronizationContext) => · ﬁ·Ì· Œÿ— ÕœÊÀ Deadlock
            var access = SubscriptionHelper.GetUserAccessStatusAsync(user).ConfigureAwait(false).GetAwaiter().GetResult();
            if (!access.HasAccess)
            {
                bool goToRequestInfo = access.IsPendingRequest || access.IsBlocked;
                string targetAction = goToRequestInfo ? "GetRequestInfo" : "Index";

                if (filterContext.HttpContext.Request.IsAjaxRequest())
                {
                    var urlHelper = new UrlHelper(filterContext.RequestContext);
                    string redirectUrl = goToRequestInfo
                        ? urlHelper.Action("GetRequestInfo", "Subscription")
                        : urlHelper.Action("Index", "Subscription", new { IsTrialEnded = access.IsTrialEnded });

                    filterContext.HttpContext.Response.StatusCode = 403;
                    filterContext.Result = new JsonResult
                    {
                        Data = new
                        {
                            success = false,
                            subscriptionRequired = true,
                            isTrialEnded = access.IsTrialEnded,
                            isPendingRequest = access.IsPendingRequest,
                            isBlocked = access.IsBlocked,
                            redirectUrl = redirectUrl
                        },
                        JsonRequestBehavior = JsonRequestBehavior.AllowGet
                    };
                    return;
                }

                filterContext.Result = new RedirectToRouteResult(
                    goToRequestInfo ? new RouteValueDictionary(new
                        {
                            controller = "Subscription",
                            action = targetAction
                        })
                        : new RouteValueDictionary(new
                        {
                            controller = "Subscription",
                            action = targetAction,
                            IsTrialEnded = access.IsTrialEnded
                        }));
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
