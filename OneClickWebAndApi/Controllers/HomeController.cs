using OneClickBusiness;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData;
using OneClickData.Models;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using OneClickWebAndApi.WebDTO;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class HomeController : Controller
    {
        private CustomPrincipal user => User as CustomPrincipal;

        public async Task<ActionResult> Index()
        {
            string userLang = Session["UserCulture"] as string;

            if (string.IsNullOrEmpty(userLang))
            {
                userLang = "ar-EG";
            }

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);

                var currentSessionId = await sessionBusiness.GetCurrentSessionId();
                var currentBranch = await uow.db.tbl_branches.FindAsync(uow.BranchId, uow.SysK);

                ViewBag.ShowEmployeesSalaries = currentBranch.HavePayRoll;

                ViewBag.IsExistSession = currentSessionId != null;
                if (ViewBag.IsExistSession)
                {
                    var result = await sessionBusiness.GetSessionTotalAsync(currentSessionId, uow.SysK);
                    ViewBag.OpenBalance = result.openBalance;
                    ViewBag.Balance = result.Balance;
                }
                else
                {
                    ViewBag.OpenBalance = 0;
                    ViewBag.Balance = 0;
                }
                ViewBag.SubscriptionStatus = await SubscriptionHelper.GetUserAccessStatusAsync(user);
                return View();
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetHomeStatistics()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dateFrom = new DateTime(
                    DateTime.Now.Year,
                    DateTime.Now.Month,
                    1
                );

                var dateTo = DateTime.Now;

                var rawSaleBills = await uow.db.tbl_SaleBills
                    .Where(s =>
                        s.IsDeleted != true &&
                        s.SysK == uow.SysK &&
                        s.is_refund != true &&
                        s.IsDone != true)
                    .OrderByDescending(x => x.Date)
                    .Select(s => new
                    {
                        Id = s.Id,
                        No = s.Count,
                        ClientName = s.Client_Name,
                        FinalValue = s.FinalValue,
                        RawDate = s.Date
                    })
                    .AsNoTracking()
                    .ToListAsync();

                var result = new
                {
                    TotalSales = await uow.db.tbl_SaleBills
                        .Where(s =>
                            s.SysK == uow.SysK &&
                            s.IsDeleted != true &&
                            s.is_refund != true &&
                            s.Date >= dateFrom &&
                            s.Date <= dateTo &&
                            s.IsDone == true)
                        .AsNoTracking()
                        .SumAsync(s => (decimal?)s.FinalValue) ?? 0,

                    TotalPurchase = await uow.db.tbl_purchase_bills
                        .Where(s =>
                            s.SysK == uow.SysK &&
                            s.IsDeleted != true &&
                            s.Is_Refund != true &&
                            s.Date >= dateFrom &&
                            s.Date <= dateTo)
                        .AsNoTracking()
                        .SumAsync(s => (decimal?)s.FinalValue) ?? 0,

                    TotalClients = await uow.db.tbl_clients
                        .Where(s =>
                            s.SysK == uow.SysK &&
                            s.IsDeleted != true &&
                            s.Is_customer == true)
                        .AsNoTracking()
                        .CountAsync(),

                    TotalVendores = await uow.db.tbl_clients
                        .Where(s =>
                            s.SysK == uow.SysK &&
                            s.IsDeleted != true &&
                            s.Is_customer != true)
                        .AsNoTracking()
                        .CountAsync(),

                    TotalProducts = await uow.db.tbl_product
                        .Where(s =>
                            s.SysK == uow.SysK &&
                            s.IsDeleted != true &&
                            s.IsAddition != true)
                        .AsNoTracking()
                        .CountAsync(),

                    TotalBills = await uow.db.tbl_SaleBills
                        .Where(s =>
                            s.SysK == uow.SysK &&
                            s.IsDeleted != true &&
                            s.is_refund != true)
                        .AsNoTracking()
                        .CountAsync(),

                    SaleBills = rawSaleBills.Select(s => new SaleBillVM
                    {
                        BillId = s.Id,
                        No = s.No,
                        ClientName = s.ClientName,
                        FinalValue = s.FinalValue,
                        Date = s.RawDate.ToString("yyyy-MM-dd"),
                        Time = s.RawDate.ToString("hh:mm tt")
                    }).OrderBy(o => o.No).ToList()
                };

                return Json(
                    result,
                    JsonRequestBehavior.AllowGet
                );
            }
        }

        [HttpGet]
        public async Task<ActionResult> Company()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.ShowSearch = false;
                var machineSettingBusiness = new MachineSettingBusiness(uow);

                var company = await uow.db.tbl_Company.FirstOrDefaultAsync(x => x.SysK == uow.SysK);

                var dto = new CompanyWebDTO();
                int companyId = 0;

                if (company != null)
                {
                    companyId = company.Id; 
                    dto.Name = company.branch_name;
                    dto.Manager = company.branch_manager;
                    dto.Email = company.email;
                    dto.Phone = company.branch_phone;
                    dto.Mobile1 = company.branch_mobile;
                    dto.Mobile2 = company.branch_mobile2;
                    dto.Address = company.branch_address;
                }

                ViewBag.CompanyId = companyId;

                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCompany(CompanyWebDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var businessDto = new CompanyDTO
                    {
                        Name = dto.Name,
                        Email = dto.Email,
                        Phone = dto.Phone,
                        Address = dto.Address,
                        Manager = dto.Manager,
                        Mobile1 = dto.Mobile1,
                        Mobile2 = dto.Mobile2
                    };

                    var companyBusiness = new CompanyBusiness(uow);

                    // استدعاء الدالة الجديدة الموحدة (AddOrUpdate)
                    await companyBusiness.AddOrUpdateCompanyAsync(businessDto, IsFromSetting: false);

                    return Json(new { success = true, message = Messages.CompanyDataSavedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> Branches()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.ShowSearch = false;

                var branchesFromDb = await uow.db.tbl_branches
                    .Where(x => x.SysK == uow.SysK && x.IsDeleted != true)
                    .ToListAsync();

                var branchesList = branchesFromDb.Select(b => new BranchDTO
                {
                    Id = b.Id,
                    Name = b.branch_name,
                    Manager = b.branch_manager,
                    Address = b.branch_address,
                    Email = b.email,
                    Phone = b.branch_phone,
                    Mobile1 = b.branch_mobile,
                    Mobile2 = b.branch_mobile2,
                    UseEMenu = b.UsingEMenu ?? false,
                    companyId = b.company_Id ?? 0
                }).ToList();

                return View(branchesList);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveBranch(BranchDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var branchBusiness = new BranchBusiness(uow);
                    bool isEdit = dto.Id > 0;


                    if (isEdit)
                    {
                        await branchBusiness.AddEditBranchAsync(dto, true);
                    }
                    else
                    {
                        dto.companyId = user.CompanyId;

                        await branchBusiness.AddEditBranchAsync(dto, false);
                    }

                    return Json(new { success = true, message = Messages.AddedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult> DeleteBranch(int id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var branchBusiness = new BranchBusiness(uow);

                    await branchBusiness.DeleteBranchAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> Warehouses()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.ShowSearch = false;
                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name");
                ViewBag.BranchId = user.BranchId;

                var storesFromDb = await uow.db.tbl_stores
                    .Where(x => x.SysK == user.SK && x.IsDeleted != true)
                    .ToListAsync();

                var storesList = storesFromDb.Select(s => new StoreDTO
                {
                    Id = s.Id,
                    Name = s.store_name,
                    StoreResident = s.store_resident,
                    Phone = s.store_phone,
                    Address = s.store_address,
                    branch_id = s.branch_id
                }).ToList();

                return View(storesList);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SaveWarehouse(StoreDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var storeBusiness = new StoreBusiness(uow);

                    bool isEdit = !string.IsNullOrEmpty(dto.Id);

                    if (dto.branch_id == 0)
                    {
                        dto.branch_id = user.BranchId;
                    }

                    await storeBusiness.AddEditStoreAsync(dto, isEdit);

                    return Json(new { success = true, message = Messages.AddedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult> DeleteWarehouse(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var storeBusiness = new StoreBusiness(uow);

                    await storeBusiness.DeleteStoreAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        public ActionResult About()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.ShowSearch = false;
                return View();
            }
        }

        public ActionResult ContactUs()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.ShowSearch = false;
                return View();
            }
        }

        public ActionResult UnAccessPermission()
        {
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> GetCommandPass(string pass)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var f = new Functions();
                string EncreptedPass = Functions.Encrypt(pass);
                var authUsers = await uow.db.tbl_users.Where(p => p.CommandsPassword != null && p.CommandsPassword == EncreptedPass && p.SysK == uow.SysK).Select(x => new { x.Id }).ToListAsync();

                bool Auth = false;
                foreach (var item in authUsers)
                {
                    bool isAdmin = f.IsAdmin(item.Id, uow.SysK);
                    if (isAdmin)
                    {
                        Auth = true;
                        break;
                    }
                }

                if (Auth == true)
                {
                    f.InsertIntoLog("CommandAuth",
                        "كلمة مرور الاومر",
                        "تم اضافة كلمة المرور بنجاح",
                        "عرض كلمة مرور الاوامر",
                        null, null, null,
                        uow.UserId, uow.SysK, uow.SysK);

                    string actionKey = Session["RequiredActionKey"] as string;
                    string originalUrl = Session["OriginalUrl"] as string;

                    if (!string.IsNullOrEmpty(actionKey))
                    {
                        string sessionKey = $"CommandAuth_{actionKey}";
                        Session[sessionKey] = true;
                    }

                    if (string.IsNullOrEmpty(originalUrl))
                    {
                        originalUrl = "/Home/Index";
                    }

                    Session["OriginalUrl"] = null;
                    Session["RequiredActionKey"] = null;
                    Session["RequiredPermissionId"] = null;

                    return Json(new { success = true, redirectUrl = originalUrl });
                }
                else
                {
                    f.InsertIntoLog("CommandAuth",
                        "كلمة مرور الاومر",
                        "تم اضافة كلمة المرور خاطئة",
                        "عرض كلمة مرور الاوامر",
                        null, null, null,
                        uow.UserId, uow.SysK, uow.SysK);

                    return Json(new { success = false, message = "كلمة المرور غير صحيحة" });
                }
            }
        }
       
        public ActionResult ResetCommandAuth()
        {
            Session["CommandPasswordAuthorized"] = null;
            Session["OriginalUrl"] = null;
            Session["RequiredPermissionId"] = null;

            return RedirectToAction("Index", "Home");
        }
        
        public ActionResult SetLanguage(string lang, string returnUrl)
        {
            if (lang != "ar" && lang != "en")
                lang = "ar";

            var cookie = new HttpCookie("lang", lang)
            {
                Expires = DateTime.Now.AddYears(1)
            };

            Response.Cookies.Add(cookie);

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
        
        public async Task<ActionResult> GetSetting()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var settingsVM = new SettingsVM();
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var categoryBusiness = new CategoryBusiness(uow);

                var allCategories = await categoryBusiness.GetAllAsync(new PaginationDTO { Page = 1, PageSize = int.MaxValue });

                ViewBag.Stores = dropDownBusiness.LoadStores();
                ViewBag.CategoryOffers = dropDownBusiness.LoadCategories();
                ViewBag.AdditionCategoryIds = allCategories.Data
                    .Where(x => x.IsAddition == true)
                    .Select(x => x.Id.ToString())
                    .ToList();
                ViewBag.ShowSearch = false;

                var result = await machineSettingBusiness.GetSettings();
                return View(result);
            }
        }
        
        public async Task<ActionResult> SaveSetting(MachineSettingsDTO machineSettingsDTO, BranchSettingsDTO branchSettingsDTO, CompanyDTO companyDTO)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var machineSettingBusiness = new MachineSettingBusiness(uow);
                    var companyBusiness = new CompanyBusiness(uow);

                    var result1 = await machineSettingBusiness.AddEditMachineSettingsAsync(machineSettingsDTO);
                    var result2 = await machineSettingBusiness.UpdateBranchSettingsAsync(branchSettingsDTO);

                    await companyBusiness.AddOrUpdateCompanyAsync(companyDTO, IsFromSetting: true);

                    var result = await machineSettingBusiness.GetSettings();

                    return Json(new
                    {
                        success = true,
                        data = result,
                        message = Messages.AddedSuccessfully
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new
                    {
                        success = false,
                        message = ex.Message
                    }, JsonRequestBehavior.AllowGet);
                }
            }
        }
        
        public async Task<ActionResult> OpenCloseSession(string action)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var moneySafeBusiness = new MoneySafesBusiness(uow);

                if (action != null)
                {
                    if (action == "open")
                    {
                        bool showSafesInputs = (await uow.db.tbl_branches
                                                .FindAsync(user.BranchId, user.SK))
                                                ?.MustUseMoneySafeForTrx ?? false;
                        ViewBag.ShowSafesInputs = showSafesInputs;

                        if (showSafesInputs)
                        {
                            var machine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);

                            string mainSafeId = machine?.DefaultMainSafeId;
                            string instaSafeId = machine?.DefaultInstaSafeId;
                            string vodafoneSafeId = machine?.DefaultVodafoneCashSafeId;

                            var instadto = new SafeStatementFilterDTO { SafeId = instaSafeId, FromDate = null, ToDate = null, Search = null };
                            var mainSafedto = new SafeStatementFilterDTO { SafeId = mainSafeId, FromDate = null, ToDate = null, Search = null };
                            var vodafonedto = new SafeStatementFilterDTO { SafeId = vodafoneSafeId, FromDate = null, ToDate = null, Search = null };

                            ViewBag.InstaPayBalance = moneySafeBusiness.GetSafeStatementWithSummary(instadto)?.Summary?.FinalBalance ?? 0;
                            ViewBag.MainSafeBalance = moneySafeBusiness.GetSafeStatementWithSummary(mainSafedto)?.Summary?.FinalBalance ?? 0;
                            ViewBag.VodafoneCashBalance = moneySafeBusiness.GetSafeStatementWithSummary(vodafonedto)?.Summary?.FinalBalance ?? 0;
                        }

                        return PartialView("OpenSession");
                    }
                    else
                    {
                        var currentSession = await sessionBusiness.GetCurrentSessionId();
                        ViewBag.SessionId = currentSession;

                        bool showSafesInputs = uow.db.tbl_branches.Find(user.BranchId, user.SK).MustUseMoneySafeForTrx ?? false;
                        ViewBag.ShowSafesInputs = showSafesInputs;

                        if (showSafesInputs)
                        {
                            var machine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);

                            string mainSafeId = machine?.DefaultMainSafeId;
                            string instaSafeId = machine?.DefaultInstaSafeId;
                            string vodafoneSafeId = machine?.DefaultVodafoneCashSafeId;

                            var instadto = new SafeStatementFilterDTO { SafeId = instaSafeId, FromDate = null, ToDate = null, Search = null };
                            var mainSafedto = new SafeStatementFilterDTO { SafeId = mainSafeId, FromDate = null, ToDate = null, Search = null };
                            var vodafonedto = new SafeStatementFilterDTO { SafeId = vodafoneSafeId, FromDate = null, ToDate = null, Search = null };

                            ViewBag.InstaPayBalance = moneySafeBusiness.GetSafeStatementWithSummary(instadto)?.Summary?.FinalBalance ?? 0;
                            ViewBag.MainSafeBalance = moneySafeBusiness.GetSafeStatementWithSummary(mainSafedto)?.Summary?.FinalBalance ?? 0;
                            ViewBag.VodafoneCashBalance = moneySafeBusiness.GetSafeStatementWithSummary(vodafonedto)?.Summary?.FinalBalance ?? 0;
                        }

                        var result = await sessionBusiness.GetSessionTotalAsync(currentSession, uow.SysK);
                        return PartialView("CloseSessionDetails", result);
                    }
                }
                else
                {
                    return View();
                }

            }
        }
        
        public async Task<ActionResult> CloseSession(string SessionId, decimal? finalBalance, decimal? casherFinalValue, bool PrintDailySales = false, bool PrintDailyDetails = false)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var result = await sessionBusiness.CloseSessionAsync(SessionId, finalBalance ?? 0, casherFinalValue ?? 0);

                return Json(new
                {
                    success = true,
                    message = Messages.ShiftClosedSuccessfully
                }, JsonRequestBehavior.AllowGet);
            }
        }
        
        public async Task<ActionResult> OpenSession(decimal? casherFinalValue, decimal? VodafoneCash, decimal? InstaPay, decimal? MainSafes)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var MustUseMoneySafeForTrx = uow.db.tbl_branches.FirstOrDefault(b => b.SysK == uow.SysK && b.IsDeleted != true && b.Id == uow.BranchId).MustUseMoneySafeForTrx;
                if ((MustUseMoneySafeForTrx??false) == true) 
                {
                    var cashierMachine = (await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK)).DefaultMainSafeId;
                    if (string.IsNullOrEmpty(cashierMachine))
                    {
                        return Json(new
                        {
                            success = false,
                            Message = "يجب تحديد خزينة رئيسية أولاً لفتح الوردية"
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                

                var sessionBusiness = new SessionBusiness(uow);
                var result = await sessionBusiness.StartOrGetSessionAsync(casherFinalValue ?? 0, false, VodafoneCash ?? 0, InstaPay ?? 0, MainSafes ?? 0);

                return Json(new
                {
                    success = true,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult SignQzRequest(string request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request))
                {
                    return new HttpStatusCodeResult(
                        400,
                        "QZ request is empty."
                    );
                }

                // مكان الـ private key
                string keyPath = Server.MapPath(
                    "~/QZKeys/private-key.pem"
                );

                if (!System.IO.File.Exists(keyPath))
                {
                    return new HttpStatusCodeResult(
                        500,
                        "QZ private key not found: " + keyPath
                    );
                }

                AsymmetricKeyParameter privateKey;

                // قراءة private-key.pem
                using (TextReader reader = System.IO.File.OpenText(keyPath))
                {
                    PemReader pemReader = new PemReader(reader);

                    object pemObject = pemReader.ReadObject();

                    if (pemObject is AsymmetricCipherKeyPair keyPair)
                    {
                        privateKey = keyPair.Private;
                    }
                    else if (pemObject is AsymmetricKeyParameter keyParameter)
                    {
                        privateKey = keyParameter;
                    }
                    else
                    {
                        return new HttpStatusCodeResult(
                            500,
                            "Invalid QZ private key format."
                        );
                    }
                }

                // لازم يكون RSA Private Key
                RsaPrivateCrtKeyParameters rsaPrivateKey =
                    privateKey as RsaPrivateCrtKeyParameters;

                if (rsaPrivateKey == null)
                {
                    return new HttpStatusCodeResult(
                        500,
                        "QZ private key is not an RSA private key."
                    );
                }

                // تحويل BouncyCastle RSA إلى .NET RSA Parameters
                RSAParameters rsaParameters =
                    DotNetUtilities.ToRSAParameters(rsaPrivateKey);

                byte[] data = Encoding.UTF8.GetBytes(request);

                byte[] signature;

                using (RSACryptoServiceProvider rsa =
                       new RSACryptoServiceProvider())
                {
                    rsa.ImportParameters(rsaParameters);

                    // SHA512 + RSA
                    signature = rsa.SignData(
                        data,
                        CryptoConfig.MapNameToOID("SHA512")
                    );
                }

                string base64Signature =
                    Convert.ToBase64String(signature);

                return Content(
                    base64Signature,
                    "text/plain",
                    Encoding.UTF8
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "QZ Signing Error: " + ex
                );

                return new HttpStatusCodeResult(
                    500,
                    "QZ Signing Error: " + ex.Message
                );
            }
        }
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

        [HttpGet]
        public ActionResult GetSalesAndExpencesStatics(int type = 0, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                DateTime effectiveFrom = fromDate ?? DateTime.Today;
                DateTime effectiveTo = toDate ?? DateTime.Today.AddDays(1).AddSeconds(-1);

                if (effectiveTo < effectiveFrom)
                {
                    effectiveTo = effectiveFrom.AddDays(1).AddSeconds(-1);
                }

                bool isArabic = Thread.CurrentThread.CurrentUICulture.Name.StartsWith("ar", StringComparison.OrdinalIgnoreCase);

                List<string> labels = new List<string>();
                List<DateTime> periodStarts = new List<DateTime>();
                List<DateTime> periodEnds = new List<DateTime>();

                if (type == 0)
                {
                    int daysInMonth = DateTime.DaysInMonth(effectiveFrom.Year, effectiveFrom.Month);

                    for (int d = 1; d <= daysInMonth; d++)
                    {
                        var dayStart = new DateTime(effectiveFrom.Year, effectiveFrom.Month, d, 0, 0, 0);
                        var dayEnd = dayStart.AddDays(1).AddSeconds(-1);

                        periodStarts.Add(dayStart);
                        periodEnds.Add(dayEnd);

                        labels.Add(d.ToString());
                    }
                }
                else if (type == 1)
                {
                    string[] arMonths = { "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
                                   "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر" };
                    string[] enMonths = { "Jan", "Feb", "Mar", "Apr", "May", "Jun",
                                  "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

                    for (int m = 1; m <= 12; m++)
                    {
                        var monthStart = new DateTime(effectiveFrom.Year, m, 1, 0, 0, 0);
                        var monthEnd = monthStart.AddMonths(1).AddSeconds(-1);

                        periodStarts.Add(monthStart);
                        periodEnds.Add(monthEnd);

                        labels.Add(isArabic ? arMonths[m - 1] : enMonths[m - 1]);
                    }
                }
                else if (type == 4)
                {
                    var totalDays = (effectiveTo.Date - effectiveFrom.Date).TotalDays;

                    if (totalDays <= 730)
                    {
                        int stepDays = 1;

                        if (totalDays <= 93)      
                            stepDays = 1;
                        else if (totalDays <= 365)   
                            stepDays = 5;
                        else
                            stepDays = 10;

                        for (var dt = effectiveFrom.Date; dt <= effectiveTo.Date; dt = dt.AddDays(stepDays))
                        {
                            var pStart = dt;
                            var nextLimit = dt.AddDays(stepDays).AddSeconds(-1);
                            var pEnd = nextLimit > effectiveTo ? effectiveTo : nextLimit;

                            periodStarts.Add(pStart);
                            periodEnds.Add(pEnd);

                            if (stepDays == 1)
                            {
                                labels.Add(pStart.ToString("yyyy-MM-dd"));
                            }
                            else
                            {
                                labels.Add($"{pStart:MM/dd} - {pEnd:MM/dd}");
                            }
                        }
                    }
                    else if (totalDays <= 1825)
                    {
                        var currentMonthStart = new DateTime(effectiveFrom.Year, effectiveFrom.Month, 1);
                        var targetMonthEnd = new DateTime(effectiveTo.Year, effectiveTo.Month, 1);

                        while (currentMonthStart <= targetMonthEnd)
                        {
                            var monthStart = currentMonthStart < effectiveFrom ? effectiveFrom : currentMonthStart;
                            var monthEnd = currentMonthStart.AddMonths(1).AddSeconds(-1);
                            if (monthEnd > effectiveTo) monthEnd = effectiveTo;

                            periodStarts.Add(monthStart);
                            periodEnds.Add(monthEnd);
                            labels.Add(currentMonthStart.ToString("yyyy-MM"));

                            currentMonthStart = currentMonthStart.AddMonths(1);
                        }
                    }
                    else
                    {
                        for (int y = effectiveFrom.Year; y <= effectiveTo.Year; y++)
                        {
                            var yearStart = new DateTime(y, 1, 1, 0, 0, 0);
                            if (yearStart < effectiveFrom) yearStart = effectiveFrom;

                            var yearEnd = new DateTime(y, 12, 31, 23, 59, 59);
                            if (yearEnd > effectiveTo) yearEnd = effectiveTo;

                            periodStarts.Add(yearStart);
                            periodEnds.Add(yearEnd);
                            labels.Add(y.ToString());
                        }
                    }
                }
                else
                {
                    int currentYear = DateTime.Now.Year;
                    int startYear = currentYear - 4;

                    for (int y = startYear; y <= currentYear; y++)
                    {
                        var yearStart = new DateTime(y, 1, 1, 0, 0, 0);
                        var yearEnd = new DateTime(y, 12, 31, 23, 59, 59);

                        periodStarts.Add(yearStart);
                        periodEnds.Add(yearEnd);

                        labels.Add(y.ToString());
                    }
                }

                List<decimal> salesData = new List<decimal>();
                List<decimal> expensesData = new List<decimal>();

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var globalFrom = periodStarts.Count > 0 ? periodStarts.First() : effectiveFrom;
                    var globalTo = periodEnds.Count > 0 ? periodEnds.Last() : effectiveTo;

                    var allSalesInRange = uow.db.tbl_SaleBills
                        .Where(s => s.Date >= globalFrom && s.Date <= globalTo && (s.IsDeleted == null || s.IsDeleted == false) && s.SysK == uow.SysK && s.IsDone == true && s.is_refund != true)
                        .Select(s => new { s.Date, s.FinalValue })
                        .ToList();

                    var allExpensesInRange = uow.db.tbl_expences
                        .Where(e => e.Date_Time >= globalFrom && e.Date_Time <= globalTo
                                    && (e.IsDeleted == null || e.IsDeleted == false) && e.SysK == uow.SysK)
                        .Select(e => new { e.Date_Time, e.Value })
                        .ToList();

                    for (int i = 0; i < periodStarts.Count; i++)
                    {
                        var pStart = periodStarts[i];
                        var pEnd = periodEnds[i];

                        var salesSum = allSalesInRange
                            .Where(s => s.Date >= pStart && s.Date <= pEnd)
                            .Sum(s => s.FinalValue ?? 0m);

                        var expensesSum = allExpensesInRange
                            .Where(e => e.Date_Time >= pStart && e.Date_Time <= pEnd)
                            .Sum(e => e.Value);

                        salesData.Add(Math.Round(salesSum, 2));
                        expensesData.Add(Math.Round(expensesSum, 2));
                    }
                }

                return Json(new
                {
                    success = true,
                    labels = labels,
                    sales = salesData,
                    expenses = expensesData
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    labels = new List<string>(),
                    sales = new List<decimal>(),
                    expenses = new List<decimal>()
                }, JsonRequestBehavior.AllowGet);
            }
        }

    }
    public class HomeStatics
    {
        public decimal TotslSales { get; set; }
        public decimal TotslPurchase { get; set; }
        public decimal TotslVendores { get; set; }
        public decimal TotslClients { get; set; }
        public decimal TotslBills { get; set; }
        public decimal TotslProducts { get; set; }

        public List<SaleBillHomeDTO> tbl_SaleBills = new List<SaleBillHomeDTO>(5);
    }

    public class SaleBillHomeDTO
    {
        public int Count { get; set; }
        public string Client_Name { get; set; }
        public decimal? FinalValue { get; set; }
        public DateTime Date { get; set; }
    }

    // الكلاس الجديد اللي إحنا عملنوه
    public class PurchaseBillHomeDTO
    {
        public int? No { get; set; }
        public decimal? FinalValue { get; set; }
        public DateTime Date { get; set; }
        public string ClientName { get; set; }
    }
}
