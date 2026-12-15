using OneClickData.Models;
using OneClickWebAndApi.Data.ImportantFunctions;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Helpers
{
    public class PermissionFilterAttribute : System.Web.Mvc.ActionFilterAttribute
    {
        Entities db = new Entities(Functions.GetEntitiesConnectionString());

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
            var CurrentUser = db.tbl_users.FirstOrDefault(u => u.Id == user.UserId);

            if (CurrentUser.Is_Admin == true)
                return;

            if (!user.Permissions.Contains(_permissionId))
            {
                filterContext.Result = new RedirectResult("/Home/UnAccessPermission");
                return;
            }
        }
    }
}