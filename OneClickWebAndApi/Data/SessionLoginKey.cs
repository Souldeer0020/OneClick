using OneClickBusiness.Base;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;

namespace OneClickWebAndApi.Data
{
    public class SessionLoginKeyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //var user = HttpContext.Current.User as CustomPrincipal;

            //if (user == null)
            //{
            //    base.OnActionExecuting(filterContext);
            //    return;
            //}

            //string entityCs = ImportantFunctions.Functions.GetEntitiesConnectionString();

            //using (var uow = new UnitOfWork(entityCs, null, -1, true, true))
            //{
            //    var company = uow.db.tbl_Company
            //        .FirstOrDefault(x =>
            //            x.SysK == user.SK &&
            //            x.IsDeleted != true);

            //    if (company == null ||
            //        company.SessionKey != user.SessionKey)
            //    {
            //        FormsAuthentication.SignOut();

            //        filterContext.Result =
            //            new RedirectToRouteResult(
            //                new RouteValueDictionary(
            //                    new
            //                    {
            //                        controller = "Login",
            //                        action = "Index"
            //                    }));

            //        return;
            //    }
            //}

            //base.OnActionExecuting(filterContext);
        }
    }
}