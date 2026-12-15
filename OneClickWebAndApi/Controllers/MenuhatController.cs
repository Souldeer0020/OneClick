using System.Web;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OneClickBusiness.Base;
using OneClickBusiness.MenuhatBusiness.Menuhat;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using static OneClickBusiness.Business.DropDownBusiness;
using OneClickData;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class MenuhatController : Controller
    {        
        //public static string baseUrl = "http://zits.ddns.net:500/api";
        //public static string baseUrl = "https://api.zahran4it.com/api";
        public string baseUrl = "http://192.168.1.150:500/api";

        private static readonly HttpClient client = new HttpClient();

        static MenuhatController()
        {
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            client.Timeout = TimeSpan.FromSeconds(5);
        }

        [HttpGet]
        public async Task<ActionResult> UpdateEMenu()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var CurrentCompany = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK).tbl_Company;

                if (CurrentCompany != null && (CurrentCompany.EMenuId == null || CurrentCompany.EMenuUserId == null))
                {
                    return RedirectToAction(nameof(EMuneInstallitionWelcome));
                }

                await EnsureEMenuAuthenticated(uow);
                ViewBag.AllGovernments = await LoadGovernments();

                EMenuServices eMenuServices = new EMenuServices(uow);
                EMenu menu = null;
                if (!string.IsNullOrEmpty(CurrentCompany?.EMenuId))
                {
                    menu = await eMenuServices.GetMenu(CurrentCompany.EMenuId);
                }

                return View("AddEditEMenu", menu);
            }
        }

        private async Task<bool> EnsureEMenuAuthenticated(UnitOfWork uow)
        {
            try
            {
                var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK) ?? uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK);
                if (branch != null && !string.IsNullOrEmpty(branch.EMenuUsername) && !string.IsNullOrEmpty(branch.EMenuPassword))
                {
                    AuthServices auth = new AuthServices(uow);
                    string mobileOrEmail = OneClickData.Functions.Decrypt(branch.EMenuUsername);
                    string pass = OneClickData.Functions.Decrypt(branch.EMenuPassword);
                    var loginUser = await auth.Login(mobileOrEmail, pass);
                    if (loginUser != null)
                    {
                        try
                        {
                            string userJson = JsonConvert.SerializeObject(loginUser);
                            HttpCookie emenuUserCookie = new HttpCookie("EMenuUser", HttpUtility.UrlEncode(userJson))
                            {
                                Expires = DateTime.Now.AddMonths(1),
                                Path = "/"
                            };
                            Response.Cookies.Add(emenuUserCookie);
                        }
                        catch { }
                        return true;
                    }
                }

                string cookieToken = GetTokenFromCookie();
                if (!string.IsNullOrEmpty(cookieToken))
                {
                    ApiService service = new ApiService(uow);
                    service.setToken(cookieToken);
                    return true;
                }
            }
            catch { }
            return false;
        }

        private string GetTokenFromCookie()
        {
            var cookie = Request.Cookies["EMenuUser"];
            if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
            {
                try
                {
                    string decodedJson = HttpUtility.UrlDecode(cookie.Value);
                    var user = JsonConvert.DeserializeObject<EMenuUser>(decodedJson);
                    return user?.token;
                }
                catch { }
            }
            return null;
        }

        private void ClearMenuhatCookies()
        {
            try
            {
                string[] menuCookieNames = new[] { "EMenuUser", "EMenuUserId", "MenuId", "MenuSerial" };
                foreach (var name in menuCookieNames)
                {
                    HttpCookie expiredCookie = new HttpCookie(name, "")
                    {
                        Expires = DateTime.Now.AddDays(-1),
                        Path = "/"
                    };
                    Response.Cookies.Set(expiredCookie);

                    if (Request.Cookies[name] != null)
                    {
                        Request.Cookies.Remove(name);
                    }
                }

                if (Request.Cookies != null)
                {
                    foreach (string key in Request.Cookies.AllKeys)
                    {
                        if (!string.IsNullOrEmpty(key) &&
                            (key.StartsWith("EMenu", StringComparison.OrdinalIgnoreCase) ||
                             key.StartsWith("Menu", StringComparison.OrdinalIgnoreCase)))
                        {
                            HttpCookie expiredCookie = new HttpCookie(key, "")
                            {
                                Expires = DateTime.Now.AddDays(-1),
                                Path = "/"
                            };
                            Response.Cookies.Set(expiredCookie);
                        }
                    }
                }
            }
            catch { }
        }

        #region Quick Init From Header
        [HttpPost]
        public async Task<ActionResult> InitMenuhatFromBranch(string username = null, string password = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK) ?? uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK);

                    if (branch == null)
                    {
                        return Json(new { success = false, message = "لم يتم العثور على بيانات الفرع." });
                    }

                    string mobileOrEmail = username;
                    string pass = password;
                    bool isManualLogin = !string.IsNullOrWhiteSpace(mobileOrEmail) && !string.IsNullOrWhiteSpace(pass);

                    if (!isManualLogin)
                    {
                        if (string.IsNullOrWhiteSpace(branch.EMenuUsername) || string.IsNullOrWhiteSpace(branch.EMenuPassword))
                        {
                            return Json(new
                            {
                                success = false,
                                promptLogin = true,
                                message = "لم يتم العثور على بيانات حساب المنيو لهذا الفرع، يرجى تسجيل الدخول لربط الفرع وتهيئة المنيو."
                            });
                        }

                        mobileOrEmail = OneClickData.Functions.Decrypt(branch.EMenuUsername);
                        pass = OneClickData.Functions.Decrypt(branch.EMenuPassword);
                    }

                    AuthServices auth = new AuthServices(uow);
                    var loginUser = await auth.Login(mobileOrEmail, pass);

                    if (loginUser != null && !string.IsNullOrEmpty(loginUser.token))
                    {
                        if (isManualLogin)
                        {
                            branch.EMenuUsername = OneClickData.Functions.Encrypt(mobileOrEmail.Trim());
                            branch.EMenuPassword = OneClickData.Functions.Encrypt(pass);
                            await uow.db.SaveChangesAsync();
                        }

                        try
                        {
                            ClearMenuhatCookies();

                            string userJson = JsonConvert.SerializeObject(loginUser);
                            HttpCookie emenuUserCookie = new HttpCookie("EMenuUser", HttpUtility.UrlEncode(userJson))
                            {
                                Expires = DateTime.Now.AddMonths(1),
                                Path = "/"
                            };
                            Response.Cookies.Set(emenuUserCookie);

                            string userId = loginUser.uId?.ToString() ?? loginUser.id?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(userId))
                            {
                                Response.Cookies.Set(new HttpCookie("EMenuUserId", userId) { Expires = DateTime.Now.AddMonths(1), Path = "/" });
                            }

                            var company = branch.tbl_Company;
                            if (company != null)
                            {
                                if (company.EMenuUserId == null && loginUser.uId.HasValue)
                                {
                                    company.EMenuUserId = loginUser.uId;
                                    await uow.db.SaveChangesAsync();
                                }

                                if (!string.IsNullOrEmpty(company.EMenuId))
                                {
                                    Response.Cookies.Set(new HttpCookie("MenuId", company.EMenuId) { Expires = DateTime.Now.AddMonths(1), Path = "/" });

                                    try
                                    {
                                        EMenuServices eMenuServices = new EMenuServices(uow);
                                        var menuObj = await eMenuServices.GetMenu(company.EMenuId);
                                        if (menuObj != null && !string.IsNullOrEmpty(menuObj.serial))
                                        {
                                            Response.Cookies.Set(new HttpCookie("MenuSerial", menuObj.serial) { Expires = DateTime.Now.AddMonths(1), Path = "/" });
                                        }
                                    }
                                    catch { }
                                }
                            }
                        }
                        catch { }

                        return Json(new { success = true, message = "تم تهيئة المنيو بنجاح" });
                    }

                    return Json(new { success = false, message = "أسم المستخدم او كلمه المرور خطأ" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ أثناء تهيئة المنيو: " + ex.Message });
            }
        }
        #endregion

        #region Sync / Update Menu Products
        [HttpPost]
        public async Task<ActionResult> UpdateMenuProducts(string serial = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK) ?? uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK);
                    var company = branch?.tbl_Company;

                    string menuSerial = serial;
                    if (string.IsNullOrEmpty(menuSerial))
                    {
                        var cookieSerial = Request.Cookies["MenuSerial"];
                        if (cookieSerial != null && !string.IsNullOrEmpty(cookieSerial.Value))
                        {
                            menuSerial = cookieSerial.Value;
                        }
                    }

                    EMenuServices menuService = new EMenuServices(uow);

                    if (string.IsNullOrEmpty(menuSerial) && company != null && !string.IsNullOrEmpty(company.EMenuId))
                    {
                        var eMenu = await menuService.GetMenu(company.EMenuId);
                        menuSerial = eMenu?.serial;
                    }

                    if (string.IsNullOrEmpty(menuSerial))
                    {
                        return Json(new { success = false, message = "لم يتم العثور على السيريال الخاص بالمنيو، يرجى حفظ المنيو أولاً أو إعادة تهيئته." });
                    }

                    await EnsureEMenuAuthenticated(uow);

                    await menuService.UpdateMyMenu(menuSerial);

                    return Json(new { success = true, message = "تم تحديث أصناف المنيو بنجاح" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ أثناء تحديث أصناف المنيو: " + ex.Message });
            }
        }
        #endregion

        #region Welcome Screen
        [HttpGet]
        public ActionResult EMuneInstallitionWelcome()
        {
            return View();
        }
        #endregion

        #region EMune Installition For User
        [HttpGet]
        public async Task<ActionResult> EMuneInstallitionUser()
        {
            ViewBag.AllGovernments = await LoadGovernments();
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> EMuneInstallitionUser(EMenuUserDTO model)
        {
            if (model == null)
            {
                return Json(new { success = false, message = "لم يتم استلام أي بيانات." });
            }

            if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 8)
            {
                return Json(new { success = false, message = "كلمة المرور يجب أن لا تقل عن 8 خانات (Password must be longer than 8 characters)." });
            }

            if (string.IsNullOrWhiteSpace(model.Email) || !model.Email.Contains("@"))
            {
                return Json(new { success = false, message = "يرجى إدخال بريد إلكتروني صحيح." });
            }

            var result = await AddUser(model);
            if (result.IsSuccess)
            {
                return Json(new { success = true, message = "تم تسجيل بيانات العميل بنجاح", redirectUrl = Url.Action("EMuneInstallition", "Menuhat") });
            }

            string errorMessage = !string.IsNullOrEmpty(result.Message) ? result.Message : "فشل تسجيل المستخدم في السيرفر الخارجي، يرجى التأكد من صحة البيانات أو تكرار المحاولة.";

            return Json(new { success = false, message = errorMessage });
        }
        #endregion

        #region EMune Installition
        [HttpGet]
        public async Task<ActionResult> EMuneInstallition()
        {
            ViewBag.AllGovernments = await LoadGovernments();
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> EMuneInstallition(EMenuFormDTO model)
        {
            if (model == null)
            {
                if (Request.IsAjaxRequest() || (Request.ContentType != null && Request.ContentType.Contains("application/json")))
                {
                    return Json(new { success = false, message = "لم يتم استلام أي بيانات." });
                }
                return RedirectToAction(nameof(EMuneInstallition));
            }

            if (Request.IsAjaxRequest() && !(model.Latitude >= -180 && model.Latitude <= 180) || !(model.Longitude >= -90 && model.Longitude <= 90))
            {
                return Json(new { success = false, message = "احداثيات الموقع غير صحيحه", data = model });
            }

            var eMenu = await AddEMenu(model);
            if (eMenu != null)
            {
                return Json(new { success = true, message = "تم إنشاء المنيو بنجاح", data = eMenu });
            }

            return Json(new { success = false, message = "فشل إنشاء المنيو في السيرفر الخارجي، يرجى المحاولة مرة أخرى." });
        }
        #endregion

       
        #region Edit Menu
        [HttpGet]
        public async Task<ActionResult> AddEditEMenu()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK) ?? uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK);
                var CurrentCompany = branch?.tbl_Company;

                if (CurrentCompany != null && (CurrentCompany.EMenuId == null || CurrentCompany.EMenuUserId == null))
                {
                    return RedirectToAction(nameof(EMuneInstallitionWelcome));
                }

                await EnsureEMenuAuthenticated(uow);
                ViewBag.AllGovernments = await LoadGovernments();

                EMenuServices eMenuServices = new EMenuServices(uow);
                EMenu menu = null;
                if (!string.IsNullOrEmpty(CurrentCompany?.EMenuId))
                {
                    menu = await eMenuServices.GetMenu(CurrentCompany.EMenuId);
                }

                return View(menu);
            }
        }

        [HttpPost]
        public async Task<ActionResult> EditEMenu(EMenuFormDTO dto)
        {
            if (dto == null)
            {
                return Json(new { success = false, message = "لم يتم استلام أي بيانات." });
            }

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                await EnsureEMenuAuthenticated(uow);

                var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK);
                var company = branch?.tbl_Company;
                int menuId = 0;
                if (company != null && !string.IsNullOrEmpty(company.EMenuId))
                {
                    int.TryParse(company.EMenuId, out menuId);
                }

                if (menuId == 0)
                {
                    return Json(new { success = false, message = "لم يتم العثور على معرّف المنيو للشركة الحالية." });
                }

                EMenuServices menuSer = new EMenuServices(uow);

                var res = await menuSer.EditMenu(
                    menuId: menuId,
                    MenuName: dto.ActivityName ?? string.Empty,
                    GovernmentId: dto.GovernorateId ?? 0,
                    CityId: dto.CityId ?? 0,
                    FieldId: 1,
                    start: dto.FromTime ?? TimeSpan.Zero,
                    end: dto.ToTime ?? TimeSpan.Zero,
                    Address: dto.Address ?? string.Empty,
                    lat: dto.Latitude ?? 0,
                    lng: dto.Longitude ?? 0);

                if (res != null)
                {
                    return Json(new { success = true, message = "تم حفظ تعديل المنيو بنجاح", data = res });
                }

                return Json(new { success = false, message = "فشل تعديل بيانات المنيو على السيرفر الخارجي." });
            }
        }
        #endregion


        #region LoadGovernments
        public async Task<List<EMenuDropDownItem>> LoadGovernments()
        {
            try
            {
                var url = $"{baseUrl}/CommonData/FillGovernmentsDropdown";
                var responseString = await GetDataAsync(url);

                if (!string.IsNullOrEmpty(responseString))
                {
                    List<EMenuDropDownItem> Governments = JsonConvert.DeserializeObject<List<EMenuDropDownItem>>(responseString);
                    return Governments ?? new List<EMenuDropDownItem>();
                }
            }
            catch (Exception ex)
            {
            }
            return new List<EMenuDropDownItem>();      
        }
        #endregion


        #region LoadCities
        [HttpGet]
        public async Task<JsonResult> LoadCities(int id)
        {
            try
            {
                var url = $"{baseUrl}/CommonData/FillCitiesDropdown/{id}";
                var responseString = await GetDataAsync(url);

                if (!string.IsNullOrEmpty(responseString))
                {
                    List<EMenuDropDownItem> cities = JsonConvert.DeserializeObject<List<EMenuDropDownItem>>(responseString);
                    return Json(new { success = true, data = cities }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { success = false, data = new List<EMenuDropDownItem>() }, JsonRequestBehavior.AllowGet);
        }
        #endregion


        #region Important Function
        private async Task<EMenu> AddEMenu(EMenuFormDTO model)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    await EnsureEMenuAuthenticated(uow);

                    EMenuServices menu = new EMenuServices(uow);

                    EMenu e_Menu = await menu.AddMenu(
                        MenuName: model.ActivityName ?? string.Empty,
                        GovernmentId: model.GovernorateId ?? 0,
                        CityId: model.CityId ?? 0,
                        FieldId: 1,
                        start: model.FromTime ?? TimeSpan.Zero,
                        end: model.ToTime ?? TimeSpan.Zero,
                        Address: model.Address ?? string.Empty,
                        lat: model.Latitude ?? 0,
                        lng: model.Longitude ?? 0);

                    if (e_Menu != null)
                    {
                        var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK) ?? uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK);
                        var company = branch?.tbl_Company;
                        if (company != null)
                        {
                            company.EMenuId = e_Menu.id?.ToString();  
                            uow.db.SaveChanges();
                        }

                        try
                        {
                            string menuId = e_Menu.id?.ToString() ?? "";
                            string menuSerial = e_Menu.serial ?? "";

                            if (!string.IsNullOrEmpty(menuId))
                            {
                                Response.Cookies.Add(new HttpCookie("MenuId", menuId) { Expires = DateTime.Now.AddMonths(1), Path = "/" });
                            }

                            if (!string.IsNullOrEmpty(menuSerial))
                            {
                                Response.Cookies.Add(new HttpCookie("MenuSerial", menuSerial) { Expires = DateTime.Now.AddMonths(1), Path = "/" });
                            }


                            AuthServices auth = new AuthServices(uow);
                           
                            var com = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK);
                            EMenuUser user = await auth.Login(Functions.Decrypt(com.EMenuUsername), Functions.Decrypt(com.EMenuPassword));

                            await menu.UpdateMyMenu(menuSerial);
                        }
                        catch { }
                    }
                    return e_Menu;
                }
            }
            catch
            {
                return null;
            }
        }
        private async Task<RegisterResult> AddUser(EMenuUserDTO model)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    AuthServices auth = new AuthServices(uow);
                    var regResult = await auth.Register(
                        FullName: model.FullName,
                        Mobile1: model.Mobile1,
                        Mobile2: model.Mobile2,
                        Email: model.Email,
                        Pass: model.Password,
                        CityId: model.CityId ?? 1,
                        GovernmentId: model.GovernmentId ?? 1,
                        Address: model.Address);

                    if (regResult.IsSuccess && regResult.Data != null)
                    {
                        var branch = uow.db.tbl_branches.Find(uow.BranchId, uow.SysK) ?? uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK);
                        var company = branch?.tbl_Company;
                        if (company != null)
                        {
                            company.EMenuUserId = regResult.Data.uId;
                            uow.db.SaveChanges();
                        }

                        try
                        {
                            string userJson = JsonConvert.SerializeObject(regResult.Data);
                            HttpCookie emenuUserCookie = new HttpCookie("EMenuUser", HttpUtility.UrlEncode(userJson))
                            {
                                Expires = DateTime.Now.AddMonths(1),
                                Path = "/"
                            };
                            Response.Cookies.Add(emenuUserCookie);

                            string userId = regResult.Data.uId?.ToString() ?? regResult.Data.id?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(userId))
                            {
                                Response.Cookies.Add(new HttpCookie("EMenuUserId", userId) { Expires = DateTime.Now.AddMonths(1), Path = "/" });
                            }
                        }
                        catch { }

                        return regResult;
                    }
                    return regResult;
                }
            }
            catch (Exception ex)
            {
                return new RegisterResult { IsSuccess = false, Message = ex.Message };
            }
        }
        public async Task<string> GetDataAsync(string url)
        {
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        #endregion

    }
    #region Important Model
    public class EMenuUserDTO
    {
        public string FullName { get; set; }
        public int? GovernmentId { get; set; }
        public int? CityId { get; set; }
        public string Address { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        public string Email { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^.{8,}$", ErrorMessage = "Password must be longer than 8 characters.")]
        public string Password { get; set; }

        public string Username { get; set; }
    }

    public class EMenuFormDTO
    {
        public string ActivityName { get; set; }
        public int? GovernorateId { get; set; }
        public string GovernorateName { get; set; }
        public int? CityId { get; set; }
        public string CityName { get; set; }
        public string Address { get; set; }
        public TimeSpan? FromTime { get; set; }
        public TimeSpan? ToTime { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
    }

    public class EMenuDropDownItem
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    #endregion
}
