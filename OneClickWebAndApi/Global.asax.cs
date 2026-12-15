using OneClickBusiness.Auto_Mapper;
using OneClickWebAndApi.App_Start;
using System;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Newtonsoft.Json;
using System.Web.Security;
using OneClickWebAndApi.Handlers;
using OneClickBusiness.Base;
using System.Linq;

namespace OneClickWebAndApi
{
    public class WebApiApplication : System.Web.HttpApplication
    {

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            UnityConfig.RegisterComponents();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            AutoMapperConfig.Register();
        }
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string lang = null;

            // من الكوكي
            var cookie = HttpContext.Current.Request.Cookies["lang"];
            if (cookie != null)
                lang = cookie.Value;

            // من الهيدر
            if (string.IsNullOrEmpty(lang))
                lang = HttpContext.Current.Request.Headers["Accept-Language"];

            CultureHelper.SetCulture(lang);
        }
        //protected void Application_AuthenticateRequest(object sender, EventArgs e)
        //{
        //    if (HttpContext.Current?.User?.Identity == null)
        //        return;

        //    if (!HttpContext.Current.User.Identity.IsAuthenticated)
        //        return;

        //    var identity = HttpContext.Current.User.Identity as FormsIdentity;
        //    if (identity == null)
        //        return;

        //    var ticket = identity.Ticket;
        //    if (string.IsNullOrEmpty(ticket.UserData))
        //        return;

        //    var model = JsonConvert.DeserializeObject<CustomPrincipalSerializeModel>(ticket.UserData);

        //    var customPrincipal = new CustomPrincipal(identity)
        //    {
        //        UserId = model.UserId,
        //        Username = model.Username,
        //        CompanyId = model.CompanyId,
        //        CompanyName = model.CompanyName,
        //        SK = model.SK,
        //        IsAdmin = model.IsAdmin,
        //        Permissions = model.Permissions,
        //        BranchId = model.BranchId,
        //        MachineId = model.MachineId,
        //        SessionKey = model.SessionKey
        //    };

        //    HttpContext.Current.User = customPrincipal;
        //}

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            if (HttpContext.Current?.User?.Identity == null)
                return;

            if (!HttpContext.Current.User.Identity.IsAuthenticated)
                return;

            var identity = HttpContext.Current.User.Identity as FormsIdentity;
            if (identity == null)
                return;

            var ticket = identity.Ticket;
            if (string.IsNullOrEmpty(ticket.UserData))
                return;

            var model = JsonConvert.DeserializeObject<CustomPrincipalSerializeModel>(
                ticket.UserData
            );

            if (model == null)
                return;

            var customPrincipal = new CustomPrincipal(identity)
            {
                UserId = model.UserId,
                Username = model.Username,
                CompanyId = model.CompanyId,
                CompanyName = model.CompanyName,
                SK = model.SK,
                IsAdmin = model.IsAdmin,
                BranchId = model.BranchId,
                MachineId = model.MachineId,
                SessionKey = model.SessionKey
            };

            // Load user permissions
            using (var uow = new UnitOfWork(
                Data.ImportantFunctions.Functions.GetEntitiesConnectionString(),
                sysK: model.SK,
                machineId: -1,
                sync: true,
                pos: false))
            {
                customPrincipal.Permissions = uow.db.UsersPermissions
                    .Where(x => x.UserId == model.UserId &&
                                x.SysK == model.SK &&
                                x.IsDeleted != true)
                    .Select(x => x.PermissionID)
                    .ToArray();
            }

            HttpContext.Current.User = customPrincipal;
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            if (HttpContext.Current != null)
            {
                string cultureName = null;

                if (HttpContext.Current.Session != null && HttpContext.Current.Session["UserCulture"] != null)
                {
                    cultureName = HttpContext.Current.Session["UserCulture"] as string;
                }

                if (string.IsNullOrEmpty(cultureName) && HttpContext.Current.Request.Cookies["UserCulture"] != null)
                {
                    cultureName = HttpContext.Current.Request.Cookies["UserCulture"].Value;

                    if (HttpContext.Current.Session != null)
                    {
                        HttpContext.Current.Session["UserCulture"] = cultureName;
                    }
                }

                // Keeping your exact original logic here
                if (string.IsNullOrEmpty(cultureName))
                {
                    cultureName = "ar-EG";
                }

                // Create the culture
                var culture = new System.Globalization.CultureInfo(cultureName);

                // 1. Force Gregorian Calendar
                culture.DateTimeFormat.Calendar = new System.Globalization.GregorianCalendar();

                // 2. Force Standard Numbers (0, 1, 2, 3) instead of (١, ٢, ٣)
                culture.NumberFormat.NativeDigits = new string[] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };

                // Apply it to the thread
                System.Threading.Thread.CurrentThread.CurrentCulture = culture;
                System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            }
        }
    }
}
