using OneClickData.Models;
using OneClickWebAndApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Data
{
    public class PermissionFilterAttribute : System.Web.Mvc.ActionFilterAttribute
    {
        private readonly int _permissionId;

        public PermissionFilterAttribute(int permissionId)
        {
            _permissionId = permissionId;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var user = HttpContext.Current.User as CustomPrincipal;

            if (user == null)
            {
                filterContext.Result = new RedirectResult("/Login/Index");
                return;
            }

            if (user.IsAdmin == true)
                return;

            string actionKey = $"{filterContext.ActionDescriptor.ControllerDescriptor.ControllerName}_{filterContext.ActionDescriptor.ActionName}_{_permissionId}";
            string sessionKey = $"CommandAuth_{actionKey}";

            if (HttpContext.Current.Session[sessionKey] != null &&
                (bool)HttpContext.Current.Session[sessionKey] == true)
            {
                HttpContext.Current.Session[sessionKey] = null;
                return; 
            }

            if (!user.Permissions.Contains(_permissionId))
            {
                string originalUrl = filterContext.HttpContext.Request.RawUrl;

                HttpContext.Current.Session["OriginalUrl"] = originalUrl;
                HttpContext.Current.Session["RequiredActionKey"] = actionKey;
                HttpContext.Current.Session["RequiredPermissionId"] = _permissionId;

                if (filterContext.HttpContext.Request.IsAjaxRequest())
                    filterContext.Result = new HttpStatusCodeResult(403);
                else
                    filterContext.Result = new RedirectResult("/Home/UnAccessPermission");

                return;
            }
        }
    }
}
