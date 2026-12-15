using Newtonsoft.Json;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickData.Models;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickWebAndApi.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private static string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();
        Entities db = new Entities(CS); 

        [HttpGet]
        public ActionResult Index()
        {
            if (AdminController.IsAdminAuthenticated(Session))
            {
                return RedirectToAction("Index", "Admin");
            }

            if (User.Identity.IsAuthenticated)
            { 
                return RedirectToAction("Index", "Home");
            }
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("ar-EG");
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("ar-EG");
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> Index(Models.UserWIthAnnotations user)
        {
            if (user != null && AdminController.IsSuperAdminCredentials(user.CompanyPhone, user.Username, user.Password))
            {
                FormsAuthentication.SignOut();
                Session[AdminController.AdminSessionKey] = true;
                Session["UserCulture"] = "ar";
                return RedirectToAction("Index", "Admin");
            }

            string message = string.Empty;
            string encryptedPassword = Helper.Encrypt(user.Password);
            string entityCs = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();

            using (var uow = new UnitOfWork(entityCs, sysK: null, machineId: -1, sync: true, pos: false))
            {
                tbl_users currentUser = null;
                tbl_Company currentCompany = null;

                var companies = uow.db.tbl_Company.Where(p => p.branch_mobile == user.CompanyPhone).ToList();

                foreach (var company in companies)
                {
                    var obj = await uow.db.tbl_users
                                .Where(p =>
                                    p.SysK == company.SysK &&
                                    p.Authourized == true &&
                                    p.IsDeleted != true &&
                                    p.user_username == user.Username &&
                                    p.user_password == encryptedPassword
                                )
                                .FirstOrDefaultAsync();

                    if (obj != null)
                    {
                        currentUser = obj;
                        currentCompany = company;
                        break;
                    }
                }

                if (currentUser == null)
                {
                    message = Messages.InvalidUsernameOrPassword;
                    ViewBag.Message = message;
                    return View(user);
                }

                if (!string.IsNullOrEmpty(currentCompany.SessionKey) && !user.ForceLogin)
                {
                    ViewBag.Message = "true";
                    return View(user);
                }

                if (user.ForceLogin || string.IsNullOrEmpty(currentCompany.SessionKey))
                {
                    currentCompany.SessionKey = Guid.NewGuid().ToString();
                    uow.db.SaveChanges();
                }

                //var userPermissionsIds = await uow.db.UsersPermissions
                //                        .Where(x => x.UserId == currentUser.Id &&
                //                                    x.SysK == currentCompany.SysK &&
                //                                    x.IsDeleted != true)
                //                        .Select(x => x.PermissionID)
                //                        .ToArrayAsync();

                var MachineId = await OneClickWebAndApi.Data.ImportantFunctions.Functions.GetMachineIdOfServerMachine(currentUser.SysK, "Web-Machine");
                if (MachineId == 0 || MachineId == null) 
                {
                    tbl_cashier_machines model = new tbl_cashier_machines()
                    {
                        Id = (uow.db.tbl_cashier_machines.Where(s => s.SysK == currentUser.SysK).Max(n => (int?)n.Id) ?? 0) + 1,
                        SysK = currentUser.SysK,
                        BranchId = currentUser.branch_id,
                        Name = "Web-Machine",
                        BillCopies = 1,
                        CreatedDate = DateTime.Now,
                        CreatedUserId = currentUser.Id
                    };
                    uow.db.tbl_cashier_machines.Add(model);
                    uow.db.SaveChanges();

                    MachineId = model.Id;

                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        tableName = "tbl_cashier_machines",
                        action = ServerAction.Insert,
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", MachineId.ToString()) },
                        machineId = uow.MachineId, 
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = currentUser.SysK
                    });
                }

                var Branch = db.tbl_branches.Find(currentUser.branch_id, currentUser.SysK);

                string userLang = "ar";
                if (Branch != null && !string.IsNullOrEmpty(Branch.Locale) && Branch.Locale == "English")
                {
                    userLang = "en";
                }
                Session["UserCulture"] = userLang;

                HttpCookie langCookie = new HttpCookie("UserCulture", userLang);
                langCookie.Expires = DateTime.Now.AddYears(50);
                Response.Cookies.Add(langCookie);

                var serializeModel = new CustomPrincipalSerializeModel
                {
                    UserId = currentUser.Id,
                    Username = currentUser.user_name,
                    SK = currentCompany.SysK,
                    IsAdmin = currentUser.Is_Admin ?? false,
                    CompanyId = currentCompany.Id,
                    CompanyName = currentCompany.branch_name,
                    MachineId = MachineId,
                    BranchId = Branch.Id,
                    BranchName = Branch.branch_name,
                   // Permissions = userPermissionsIds,
                    SessionKey = currentCompany.SessionKey
                };

                string userData = JsonConvert.SerializeObject(serializeModel);

                var authTicket = new FormsAuthenticationTicket(
                    1,
                    currentUser.Id.ToString(),
                    DateTime.Now,
                    DateTime.Now.AddYears(50),
                    user.RememberMe,
                    userData,
                    FormsAuthentication.FormsCookiePath
                );

                string encTicket = FormsAuthentication.Encrypt(authTicket);
                HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encTicket)
                {
                    HttpOnly = true,
                    Path = FormsAuthentication.FormsCookiePath,
                    Expires = DateTime.Now.AddYears(50)
                };

                if (user.RememberMe)
                {
                    authCookie.Expires = authTicket.Expiration;
                }
                Response.Cookies.Add(authCookie);

                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Logout()
        {
            var user = User as CustomPrincipal;

            if (user != null)
            {
                string entityCs = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();

                using (var uow = new UnitOfWork(entityCs, null, -1, true, true))
                {
                    var company = await uow.db.tbl_Company
                        .FirstOrDefaultAsync(x => x.SysK == user.SK && x.IsDeleted != true);

                    if (company != null)
                    {
                        company.SessionKey = null;
                        uow.db.SaveChanges();
                    }
                }
            }

            FormsAuthentication.SignOut();

            Session.Clear();
            Session.Abandon();

            if (Request.Cookies[FormsAuthentication.FormsCookieName] != null)
            {
                var cookie = new HttpCookie(FormsAuthentication.FormsCookieName)
                {
                    Expires = DateTime.Now.AddDays(-1)
                };

                Response.Cookies.Add(cookie);
            }
            if (Request.Cookies["UserCulture"] != null)
            {
                var langCookie = new HttpCookie("UserCulture")
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(langCookie);
            }

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetNoStore();

            return RedirectToAction("Index", "Login");
        }
    }
}
public class CustomPrincipalSerializeModel
{
    public string UserId { get; set; }
    public string Username { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; }
    public string SK { get; set; }
    public bool IsAdmin { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; }
    public int MachineId { get; set; }
    public string SessionKey { get; set; }
   // public int[] Permissions { get; set; }
}