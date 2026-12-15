using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Runtime.Caching;
using OneClickData.Models;
using OneClickData;
using OneClickBusiness;

namespace OneClickWebAndApi.Controllers
{
    public class FirstInstallController : Controller
    {
        private const string OtpCacheKeyPrefix = "OTP_";
        private const string CompanyCacheKey = "PendingCompany";
        private const int OtpExpiryMinutes = 5;
        private const string CompanySysKCookieName = "CompanySysK";

        #region Cookie Helpers
        private string GetCompanySysKFromCookie()
        {
            var cookie = Request.Cookies[CompanySysKCookieName];
            return cookie != null ? cookie.Value : null;
        }

        private void SetCompanySysKCookie(string sysK)
        {
            HttpCookie cookie = new HttpCookie(CompanySysKCookieName, sysK)
            {
                HttpOnly = true,
                Expires = DateTime.Now.AddYears(1)
            };
            Response.Cookies.Set(cookie);
        }

        private void RemoveCompanySysKCookie()
        {
            if (Request.Cookies[CompanySysKCookieName] != null)
            {
                HttpCookie cookie = new HttpCookie(CompanySysKCookieName, "")
                {
                    HttpOnly = true,
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Set(cookie);
            }
        }
        #endregion

        #region WelcomeScreen
        [HttpGet]
        public async Task<ActionResult> WelcomeScreen()
        {
            string currentSysK = GetCompanySysKFromCookie();

            if (!string.IsNullOrEmpty(currentSysK))
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    if (uow.db.tbl_stores.Any(u => u.IsDeleted != true && u.SysK == currentSysK))
                    {
                        return RedirectToAction(nameof(CreateUser));
                    }
                    else if (uow.db.tbl_branches.Any(u => u.IsDeleted != true && u.SysK == currentSysK))
                    {
                        return RedirectToAction(nameof(CreateStore));
                    }
                    else if (uow.db.tbl_Company.Any(u => u.IsDeleted != true && u.SysK == currentSysK))
                    {
                        return RedirectToAction(nameof(CreateBranch));
                    }
                }
            }

            return View();
        }
        #endregion

        #region CreateCompany
        [HttpGet]
        public async Task<ActionResult> CreateCompany(string phone = null)
        {
            CompanyDTO companyModel = new CompanyDTO();
            string currentSysK = GetCompanySysKFromCookie();

            if (!string.IsNullOrWhiteSpace(phone))
            {
                var cache = MemoryCache.Default;
                var cachedData = cache.Get(OtpCacheKeyPrefix + phone) as dynamic;
                if (cachedData != null && cachedData.Company != null)
                {
                    companyModel = cachedData.Company;
                }
                else
                {
                    using (var uow = UnitOfWorkHelper.Create(this))
                    {
                        companyModel = uow.db.tbl_Company.Where(c => c.IsDeleted != true && c.branch_mobile == phone).Select(c => new CompanyDTO
                        {
                            Name = c.branch_name,
                            Address = c.branch_address,
                            Phone = c.branch_phone,
                            Mobile1 = c.branch_mobile,
                            Mobile2 = c.branch_mobile2,
                            Email = c.email,
                            Manager = c.branch_manager
                        }).FirstOrDefault();

                        var result = uow.db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.branch_mobile == phone);

                        if (result != null)
                        {
                            uow.db.tbl_Company.Remove(result);
                            uow.db.SaveChanges();
                        }
                        RemoveCompanySysKCookie();
                    }
                }
            }
            else if (!string.IsNullOrEmpty(currentSysK))
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    companyModel = uow.db.tbl_Company.Where(c => c.IsDeleted != true && c.SysK == currentSysK).Select(c => new CompanyDTO
                    {
                        Name = c.branch_name,
                        Address = c.branch_address,
                        Phone = c.branch_phone,
                        Mobile1 = c.branch_mobile,
                        Mobile2 = c.branch_mobile2,
                        Email = c.email,
                        Manager = c.branch_manager
                    }).FirstOrDefault();

                    var result = uow.db.tbl_Company.FirstOrDefault(c => c.IsDeleted != true && c.SysK == currentSysK);

                    if (result != null)
                    {
                        uow.db.tbl_Company.Remove(result);
                        uow.db.SaveChanges();
                    }
                    RemoveCompanySysKCookie();
                }
            }
            return View(companyModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCompany(CompanyDTO companyDTO)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "البيانات غير صحيحة" });
            }

            try
            {
                string otp = SMS.GenerateOtp();

                var cache = MemoryCache.Default;
                var otpData = new
                {
                    Otp = otp,
                    Company = companyDTO,
                    CreatedAt = DateTime.Now
                };
                cache.Set(
                    OtpCacheKeyPrefix + companyDTO.Mobile1,
                    otpData,
                    new CacheItemPolicy { AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(OtpExpiryMinutes) }
                );

                string message = $"رمز التحقق الخاص بإعداد شركة {companyDTO.Name} هو: {otp}. الرمز صالح لمدة 5 دقائق. - OneClick";
                bool smsSent = await SMS.SendSmsAsync(companyDTO.Mobile1, message);

                if (!smsSent)
                {
                    Response.StatusCode = 500;
                    return Json(new
                    {
                        success = false,
                        message = "تعذّر إرسال رمز التحقق. حاول مرة أخرى."
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "تم إرسال رمز التحقق إلى رقم الموبايل",
                    phone = companyDTO.Mobile1
                });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        #endregion

        #region ValidateOtp
        [HttpGet]
        public async Task<ActionResult> ValidateOtp(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return RedirectToAction("CreateCompany");
            }

            ViewBag.Phone = phone;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ValidateOtp(string Phone, string Otp)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Otp))
                {
                    Response.StatusCode = 400;
                    return Json(new { success = false, message = "يجب إدخال رقم الهاتف والرمز" });
                }

                var cache = MemoryCache.Default;
                string cacheKey = OtpCacheKeyPrefix + Phone;
                var otpData = cache[cacheKey] as dynamic;

                if (otpData == null)
                {
                    Response.StatusCode = 400;
                    return Json(new
                    {
                        success = false,
                        message = "انتهت صلاحية الرمز أو لم يتم إرساله. يرجى المحاولة مرة أخرى."
                    });
                }

                if (otpData.Otp != Otp)
                {
                    Response.StatusCode = 400;
                    return Json(new { success = false, message = "الرمز غير صحيح" });
                }

                CompanyDTO company = otpData.Company;
                tbl_Company tbl_Company = null;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    FirstInstallBusiness firstInstallBusiness = new FirstInstallBusiness(uow);
                    tbl_Company = await firstInstallBusiness.AddCompanyAsync(company, null, Phone);
                }

                cache.Remove(cacheKey);

                SetCompanySysKCookie(tbl_Company.SysK);

                return Json(new
                {
                    success = true,
                    message = "تم تفعيل الشركة بنجاح",
                    redirectUrl = Url.Action("CreateBranch", "FirstInstall")
                });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        #endregion

        #region CreateBranch
        [HttpGet]
        public async Task<ActionResult> CreateBranch()
        {
            string currentSysK = GetCompanySysKFromCookie();

            if (string.IsNullOrWhiteSpace(currentSysK))
            {
                return RedirectToAction("CreateCompany");
            }

            ViewBag.CompanySysK = currentSysK;
            BranchDTO branchModel = new BranchDTO();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (!string.IsNullOrWhiteSpace(currentSysK))
                {
                    var branchEntity = uow.db.tbl_branches.FirstOrDefault(b => b.SysK == currentSysK && b.IsDeleted != true);

                    if (branchEntity != null)
                    {
                        branchModel.Name = branchEntity.branch_name;
                        branchModel.Manager = branchEntity.branch_manager;
                        branchModel.Address = branchEntity.branch_address;
                        branchModel.Email = branchEntity.email;
                        branchModel.Phone = branchEntity.branch_phone;
                        branchModel.Mobile1 = branchEntity.branch_mobile;
                        branchModel.Mobile2 = branchEntity.branch_mobile2;

                        uow.db.tbl_branches.Remove(branchEntity);
                        uow.db.SaveChanges();
                    }
                }
            }

            return View(branchModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateBranch(BranchDTO branchDTO)
        {
            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "البيانات غير صحيحة" });
            }

            try
            {
                string sysK = GetCompanySysKFromCookie();

                if (string.IsNullOrWhiteSpace(sysK))
                {
                    Response.StatusCode = 400;
                    return Json(new { success = false, message = "انتهت الجلسة أو تعذر تحديد الشركة" });
                }

                tbl_branches tbl_Branches = new tbl_branches();
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    FirstInstallBusiness firstInstallBusiness = new FirstInstallBusiness(uow);

                    branchDTO.companyId = uow.db.tbl_Company.FirstOrDefault(c => c.SysK == sysK && c.IsDeleted != true).Id;

                    tbl_Branches = await firstInstallBusiness.AddBranchAsync(branchDTO, sysK, null);
                }

                return Json(new
                {
                    success = true,
                    message = "تم حفظ الفرع بنجاح",
                    redirectUrl = Url.Action("CreateStore", "FirstInstall")
                });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        #endregion

        #region CreateStore
        [HttpGet]
        public async Task<ActionResult> CreateStore()
        {
            string currentSysK = GetCompanySysKFromCookie();

            if (string.IsNullOrWhiteSpace(currentSysK))
            {
                return RedirectToAction("CreateCompany");
            }

            ViewBag.CompanySysK = currentSysK;
            StoreDTO storeModel = new StoreDTO();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var branchesList = uow.db.tbl_branches
                    .Where(b => b.SysK == currentSysK && b.IsDeleted != true)
                    .Select(s => new BranchOptionVM
                    {
                        Id = s.Id,
                        Name = s.branch_name
                    }).ToList();

                ViewBag.Branches = branchesList;

                var storeEntity = uow.db.tbl_stores.FirstOrDefault(s => s.SysK == currentSysK && s.IsDeleted != true);

                if (storeEntity != null)
                {
                    storeModel.Name = storeEntity.store_name;
                    storeModel.branch_id = storeEntity.branch_id;
                    storeModel.StoreResident = storeEntity.store_resident;
                    storeModel.Address = storeEntity.store_address;
                    storeModel.Phone = storeEntity.store_phone;
                    uow.db.tbl_stores.Remove(storeEntity);
                    uow.db.SaveChanges();
                }
            }

            return View(storeModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStore(StoreDTO storeDTO)
        {
            string currentSysK = GetCompanySysKFromCookie();

            if (string.IsNullOrWhiteSpace(currentSysK))
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "انتهت الجلسة، يرجى إعادة المحاولة" });
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "البيانات غير صحيحة" });
            }

            if (storeDTO.branch_id <= 0)
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "يجب تحديد الفرع المرتبط بالمخزن" });
            }

            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    FirstInstallBusiness firstInstallBusiness = new FirstInstallBusiness(uow);
                    tbl_stores tbl_Stores = await firstInstallBusiness.AddStoreAsync(storeDTO, currentSysK, null);

                    return Json(new
                    {
                        success = true,
                        message = "تم حفظ المخزن بنجاح",
                        redirectUrl = Url.Action("CreateUser", "FirstInstall")
                    });
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        #endregion

        #region CreateUser
        [HttpGet]
        public async Task<ActionResult> CreateUser()
        {
            string currentSysK = GetCompanySysKFromCookie();

            if (string.IsNullOrWhiteSpace(currentSysK))
            {
                TempData["ErrorMessage"] = "يجب إنشاء الشركة أولاً قبل إضافة المستخدم";
                return RedirectToAction("CreateCompany");
            }

            ViewBag.CompanySysK = currentSysK;
            UserDTO userModel = new UserDTO();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                // إذا كان المستخدم مسجل بالفعل لهذا النظام يتم التوجيه لصفحة الدخول
                var existingUser = uow.db.tbl_users.FirstOrDefault(u => u.SysK == currentSysK && u.IsDeleted != true);
                if (existingUser != null)
                {
                    RemoveCompanySysKCookie();
                    TempData["InfoMessage"] = "لديك حساب بالفعل، يرجى تسجيل الدخول";
                    return RedirectToAction("Index", "Login");
                }

                var branchIds = uow.db.tbl_branches
                    .Where(b => b.SysK == currentSysK && b.IsDeleted != true)
                    .Select(b => b.Id)
                    .ToList();
            }

            return View(userModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateUser(UserDTO userDTO)
        {
            string sysK = GetCompanySysKFromCookie();

            if (string.IsNullOrWhiteSpace(sysK))
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "انتهت الجلسة" });
            }

            if (!ModelState.IsValid)
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "البيانات غير صحيحة" });
            }

            if (string.IsNullOrWhiteSpace(userDTO.Name) ||
                string.IsNullOrWhiteSpace(userDTO.username) ||
                string.IsNullOrWhiteSpace(userDTO.Pass) ||
                string.IsNullOrWhiteSpace(userDTO.Email))
            {
                Response.StatusCode = 400;
                return Json(new { success = false, message = "يجب إدخال الاسم واسم المستخدم وكلمة المرور او الايميل" });
            }

            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    bool userExists = uow.db.tbl_users.Any(u => u.SysK == sysK && u.IsDeleted != true);
                    if (userExists)
                    {
                        RemoveCompanySysKCookie();
                        return Json(new
                        {
                            success = false,
                            message = "لديك حساب بالفعل على هذا النظام، يرجى تسجيل الدخول",
                            redirectUrl = Url.Action("Index", "Login")
                        });
                    }

                    FirstInstallBusiness firstInstallBusiness = new FirstInstallBusiness(uow);

                    userDTO.BranchId = uow.db.tbl_branches.FirstOrDefault(b => b.SysK == sysK && b.IsDeleted != true).Id;
                    userDTO.Pass = Functions.Encrypt(userDTO.Pass);

                    tbl_users tbl_Users = await firstInstallBusiness.AddUserAsync(userDTO, sysK);

                    DataSeed.UpdateDataSeed(uow.CS, GetCompanySysKFromCookie());
                    RemoveCompanySysKCookie();

                    return Json(new
                    {
                        success = true,
                        message = "تم إعداد النظام بالكامل بنجاح 🎉",
                        redirectUrl = Url.Action("Index", "Login")
                    });
                }
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "حدث خطأ: " + ex.Message });
            }
        }
        #endregion

        [HttpGet]
        public async Task<ActionResult> CheckPhoneExists(string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(phone))
                {
                    return Json(new { exists = false, message = "" }, JsonRequestBehavior.AllowGet);
                }

                var mobileRegex = new System.Text.RegularExpressions.Regex(@"^01[0125][0-9]{8}$");
                if (!mobileRegex.IsMatch(phone))
                {
                    return Json(new { exists = false, message = "" }, JsonRequestBehavior.AllowGet);
                }

                bool exists = false;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    exists = uow.db.tbl_Company.Any(c => c.branch_mobile == phone && c.IsDeleted != true);
                }

                return Json(new
                {
                    exists = exists,
                    message = exists ? "هذا الرقم مسجل بالفعل، يرجى استخدام رقم آخر" : ""
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { exists = false, message = "" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CancelSetup(string sysK)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sysK))
                    sysK = GetCompanySysKFromCookie();
                

                if (!string.IsNullOrWhiteSpace(sysK))
                {
                    using (var uow = UnitOfWorkHelper.Create(this))
                    {
                        FirstInstallBusiness business = new FirstInstallBusiness(uow);
                        await business.DeleteSystemSetupAsync(sysK);
                    }
                }

                RemoveCompanySysKCookie();
                Session.Remove("StoreId");

                return Json(new { success = true, redirectUrl = Url.Action("Index", "Home") });
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Json(new { success = false, message = "حدث خطأ أثناء إلغاء الإعداد: " + ex.Message });
            }
        }
    }

    public class BranchOptionVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}