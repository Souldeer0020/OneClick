using OneClickData.Models;
using OneClickWebAndApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace OneClickWebAndApi.Controllers
{
    [AllowAnonymous]
    public class AdminController : Controller
    {
        // بيانات دخول أدمن OneClick الثابتة (تُستخدم من شاشة Login الرئيسية)
        public const string FixedAdminUserName = "zahran";
        public const string FixedAdminPassword = "Zahran_1234";
        public const string FixedAdminCompanyPhone = "1";
        public const string AdminSessionKey = "OneClickSuperAdminAuth";

        public static bool IsSuperAdminCredentials(string companyPhone, string userName, string password)
        {
            string cleanCompany = (companyPhone ?? string.Empty).Trim();
            string cleanUser = (userName ?? string.Empty).Trim();
            string cleanPass = password ?? string.Empty;

            return string.Equals(cleanCompany, FixedAdminCompanyPhone, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(cleanUser, FixedAdminUserName, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(cleanPass, FixedAdminPassword, StringComparison.Ordinal);
        }

        public static bool IsAdminAuthenticated(HttpSessionStateBase session)
        {
            return session != null && session[AdminSessionKey] as bool? == true;
        }

        [HttpGet]
        public async Task<ActionResult> Index(
            string search = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 2)
        {
            if (!IsAdminAuthenticated(Session))
                return RedirectToAction("Index", "Login");

            if (page < 1) page = 1;
            if (pageSize < 0) pageSize = 12;
            if (pageSize > 48) pageSize = 48;

            string cleanSearch = (search ?? string.Empty).Trim();

            var vm = new AdminIndexVm
            {
                Search = cleanSearch,
                FromDate = fromDate?.Date,
                ToDate = toDate?.Date,
                Page = page,
                PageSize = pageSize
            };

            using (var db = new Entities(Functions.GetEntitiesConnectionString()))
            {
                var baseCompanies = db.tbl_Company
                    .Where(c => c.IsDeleted != true)
                    .AsNoTracking();

                // إحصائيات عامة على مستوى قاعدة البيانات بالكامل
                DateTime trialCutoff = DateTime.Today.AddDays(-6);
                vm.TotalCompanies = await baseCompanies.CountAsync();
                vm.TotalBranches = await db.tbl_branches.CountAsync(b => b.IsDeleted != true);
                vm.SubscribedCount = await db.UserSubscriptions
                    .Where(s => s.IsDeleted != true && s.SysK != null)
                    .Select(s => s.SysK)
                    .Distinct()
                    .CountAsync();
                vm.FreeTrialCount = await baseCompanies
                    .Where(c => c.CreatedDate.HasValue &&
                                c.CreatedDate >= trialCutoff &&
                                !db.UserSubscriptions.Any(s => s.IsDeleted != true && s.SysK == c.SysK))
                    .CountAsync();
                vm.ExpiredCount = await baseCompanies
                    .Where(c => db.UserSubscriptions.Any(s => s.IsDeleted != true && s.SysK == c.SysK)
                        ? (db.UserSubscriptions
                               .Where(s => s.IsDeleted != true && s.SysK == c.SysK)
                               .OrderByDescending(s => s.Id)
                               .Select(s => s.StatusId)
                               .FirstOrDefault() != 1
                           && db.UserSubscriptions
                               .Where(s => s.IsDeleted != true && s.SysK == c.SysK)
                               .OrderByDescending(s => s.Id)
                               .Select(s => s.StatusId)
                               .FirstOrDefault() != 2)
                        : (!c.CreatedDate.HasValue || c.CreatedDate < trialCutoff))
                    .CountAsync();

                // تطبيق الفلاتر (الاسم / الموبايل / المسؤول + تاريخ الإنشاء من وإلى)
                var filteredQuery = baseCompanies;

                if (!string.IsNullOrEmpty(cleanSearch))
                {
                    filteredQuery = filteredQuery.Where(c =>
                        (c.branch_name != null && c.branch_name.Contains(cleanSearch)) ||
                        (c.branch_manager != null && c.branch_manager.Contains(cleanSearch)) ||
                        (c.branch_mobile != null && c.branch_mobile.Contains(cleanSearch)) ||
                        (c.branch_phone != null && c.branch_phone.Contains(cleanSearch)) ||
                        (c.email != null && c.email.Contains(cleanSearch)));
                }

                if (fromDate.HasValue)
                {
                    DateTime start = fromDate.Value.Date;
                    filteredQuery = filteredQuery.Where(c => c.CreatedDate >= start);
                }

                if (toDate.HasValue)
                {
                    DateTime endExclusive = toDate.Value.Date.AddDays(1);
                    filteredQuery = filteredQuery.Where(c => c.CreatedDate < endExclusive);
                }

                vm.FilteredCount = await filteredQuery.CountAsync();
                vm.TotalPages = Math.Max(1, (int)Math.Ceiling(vm.FilteredCount / (double)pageSize));
                if (page > vm.TotalPages)
                {
                    page = vm.TotalPages;
                    vm.Page = page;
                }

                var pageCompanies = await filteredQuery
                    .OrderByDescending(c => c.CreatedDate)
                    .ThenByDescending(c => c.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var pageSysKs = pageCompanies
                    .Select(c => c.SysK)
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .ToList();

                var branchesCounts = pageSysKs.Count == 0
                    ? new Dictionary<string, int>()
                    : await db.tbl_branches
                        .Where(b => b.IsDeleted != true && pageSysKs.Contains(b.SysK))
                        .GroupBy(b => b.SysK)
                        .Select(g => new { SysK = g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.SysK, x => x.Count);

                var machinesCounts = pageSysKs.Count == 0
                    ? new Dictionary<string, int>()
                    : await db.tbl_cashier_machines
                        .Where(m => m.IsDeleted != true && pageSysKs.Contains(m.SysK))
                        .GroupBy(m => m.SysK)
                        .Select(g => new { SysK = g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.SysK, x => x.Count);

                var usersCounts = pageSysKs.Count == 0
                    ? new Dictionary<string, int>()
                    : await db.tbl_users
                        .Where(u => u.IsDeleted != true && pageSysKs.Contains(u.SysK))
                        .GroupBy(u => u.SysK)
                        .Select(g => new { SysK = g.Key, Count = g.Count() })
                        .ToDictionaryAsync(x => x.SysK, x => x.Count);

                var subscriptions = pageSysKs.Count == 0
                    ? new List<UserSubscription>()
                    : await db.UserSubscriptions
                        .Where(s => s.IsDeleted != true && pageSysKs.Contains(s.SysK))
                        .AsNoTracking()
                        .ToListAsync();

                var latestSubBySysK = subscriptions
                    .GroupBy(s => s.SysK)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderByDescending(x => x.Id).FirstOrDefault());

                foreach (var c in pageCompanies)
                {
                    UserSubscription sub = null;
                    int branchCount = 0;
                    int machineCount = 0;
                    int userCount = 0;

                    if (!string.IsNullOrEmpty(c.SysK))
                    {
                        latestSubBySysK.TryGetValue(c.SysK, out sub);
                        branchesCounts.TryGetValue(c.SysK, out branchCount);
                        machinesCounts.TryGetValue(c.SysK, out machineCount);
                        usersCounts.TryGetValue(c.SysK, out userCount);
                    }

                    bool inTrial = c.CreatedDate.HasValue && (DateTime.Today - c.CreatedDate.Value.Date).TotalDays < 7;

                    vm.Companies.Add(new AdminCompanyCardVm
                    {
                        Id = c.Id,
                        SysK = c.SysK,
                        CompanyName = !string.IsNullOrWhiteSpace(c.branch_name) ? c.branch_name : "بدون اسم",
                        ManagerName = c.branch_manager,
                        Mobile = c.branch_mobile,
                        Phone = c.branch_phone,
                        Email = c.email,
                        Address = c.branch_address,
                        CreatedDate = c.CreatedDate,
                        BranchesCount = branchCount,
                        MachinesCount = machineCount,
                        UsersCount = userCount,
                        InFreeTrial = sub == null && inTrial,
                        HasSubscription = sub != null,
                        SubscriptionStatusId = sub?.StatusId,
                        RequestId = sub?.RequestId,
                        Serial = sub?.Serial,
                        LicenseTypeId = sub?.LicenseTypeId
                    });
                }
            }

            ViewBag.AdminUserName = FixedAdminUserName;
            ViewBag.AdminCompanyId = FixedAdminCompanyPhone;
            return View(vm);
        }

        [HttpGet]
        public async Task<ActionResult> CompanyDetails(string sysK)
        {
            if (!IsAdminAuthenticated(Session))
                return Json(new { success = false, message = "غير مصرح بالوصول." }, JsonRequestBehavior.AllowGet);

            if (string.IsNullOrWhiteSpace(sysK))
                return Json(new { success = false, message = "معرف المطعم غير صحيح." }, JsonRequestBehavior.AllowGet);

            using (var db = new Entities(Functions.GetEntitiesConnectionString()))
            {
                var company = await db.tbl_Company
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.SysK == sysK && c.IsDeleted != true);

                if (company == null)
                    return Json(new { success = false, message = "لم يتم العثور على المطعم." }, JsonRequestBehavior.AllowGet);

                var branches = await db.tbl_branches
                    .Where(b => b.SysK == sysK && b.IsDeleted != true)
                    .OrderBy(b => b.Id)
                    .AsNoTracking()
                    .ToListAsync();

                var machines = await db.tbl_cashier_machines
                    .Where(m => m.SysK == sysK && m.IsDeleted != true)
                    .OrderBy(m => m.BranchId)
                    .ThenBy(m => m.Id)
                    .AsNoTracking()
                    .ToListAsync();

                var users = await db.tbl_users
                    .Where(u => u.SysK == sysK && u.IsDeleted != true)
                    .OrderBy(u => u.branch_id)
                    .ThenBy(u => u.Id)
                    .AsNoTracking()
                    .ToListAsync();

                var latestSub = await db.UserSubscriptions
                    .Where(s => s.SysK == sysK && s.IsDeleted != true)
                    .OrderByDescending(s => s.Id)
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                bool inTrial = company.CreatedDate.HasValue && (DateTime.Today - company.CreatedDate.Value.Date).TotalDays < 7;
                string statusText = "منتهية";
                string statusClass = "pill-ended";

                if (latestSub != null)
                {
                    switch (latestSub.StatusId)
                    {
                        case 1:
                            statusText = "اشتراك ساري";
                            statusClass = "pill-valid";
                            break;
                        case 2:
                            statusText = "بانتظار التأكيد";
                            statusClass = "pill-pending";
                            break;
                        case 4:
                            statusText = "محظور";
                            statusClass = "pill-ended";
                            break;
                        default:
                            statusText = "اشتراك منتهي";
                            statusClass = "pill-ended";
                            break;
                    }
                }
                else if (inTrial)
                {
                    statusText = "فترة مجانية";
                    statusClass = "pill-trial";
                }

                var machinesByBranch = machines
                    .GroupBy(m => m.BranchId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var usersCountByBranch = users
                    .GroupBy(u => u.branch_id)
                    .ToDictionary(g => g.Key, g => g.Count());

                var branchNameById = branches.ToDictionary(
                    b => b.Id,
                    b => !string.IsNullOrWhiteSpace(b.branch_name) ? b.branch_name : ("فرع #" + b.Id));

                var branchDetails = branches.Select(b =>
                {
                    machinesByBranch.TryGetValue(b.Id, out var branchMachines);
                    branchMachines = branchMachines ?? new List<tbl_cashier_machines>();
                    usersCountByBranch.TryGetValue(b.Id, out int branchUsersCount);

                    return new
                    {
                        Id = b.Id,
                        Name = branchNameById[b.Id],
                        Manager = !string.IsNullOrWhiteSpace(b.branch_manager) ? b.branch_manager : "—",
                        Mobile = !string.IsNullOrWhiteSpace(b.branch_mobile) ? b.branch_mobile : (!string.IsNullOrWhiteSpace(b.branch_phone) ? b.branch_phone : "—"),
                        Address = !string.IsNullOrWhiteSpace(b.branch_address) ? b.branch_address : "—",
                        MachinesCount = branchMachines.Count,
                        UsersCount = branchUsersCount,
                        Machines = branchMachines.Select(m => new
                        {
                            m.Id,
                            Name = !string.IsNullOrWhiteSpace(m.Name) ? m.Name : ("Machine #" + m.Id)
                        }).ToList()
                    };
                }).ToList();

                var userDetails = users.Select(u =>
                {
                    branchNameById.TryGetValue(u.branch_id, out string bName);
                    return new
                    {
                        u.Id,
                        Name = !string.IsNullOrWhiteSpace(u.user_name) ? u.user_name : u.user_username,
                        Username = u.user_username,
                        BranchName = !string.IsNullOrWhiteSpace(bName) ? bName : ("فرع #" + u.branch_id),
                        IsAdmin = u.Is_Admin == true,
                        Authorized = u.Authourized == true
                    };
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        company.Id,
                        company.SysK,
                        CompanyName = !string.IsNullOrWhiteSpace(company.branch_name) ? company.branch_name : "بدون اسم",
                        ManagerName = !string.IsNullOrWhiteSpace(company.branch_manager) ? company.branch_manager : "—",
                        Mobile = !string.IsNullOrWhiteSpace(company.branch_mobile) ? company.branch_mobile : (!string.IsNullOrWhiteSpace(company.branch_phone) ? company.branch_phone : "—"),
                        Email = !string.IsNullOrWhiteSpace(company.email) ? company.email : "—",
                        Address = !string.IsNullOrWhiteSpace(company.branch_address) ? company.branch_address : "—",
                        CreatedDateText = company.CreatedDate.HasValue ? company.CreatedDate.Value.ToString("yyyy/MM/dd") : "—",
                        StatusText = statusText,
                        StatusClass = statusClass,
                        RequestId = latestSub?.RequestId,
                        Serial = latestSub?.Serial,
                        TotalBranches = branches.Count,
                        TotalMachines = machines.Count,
                        TotalUsers = users.Count,
                        Branches = branchDetails,
                        Users = userDetails
                    }
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session.Remove(AdminSessionKey);
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            return RedirectToAction("Index", "Login");
        }
    }

    public class AdminIndexVm
    {
        public string Search { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalPages { get; set; } = 1;
        public int FilteredCount { get; set; }

        public int TotalCompanies { get; set; }
        public int TotalBranches { get; set; }
        public int SubscribedCount { get; set; }
        public int FreeTrialCount { get; set; }
        public int ExpiredCount { get; set; }

        public List<AdminCompanyCardVm> Companies { get; set; } = new List<AdminCompanyCardVm>();
    }

    public class AdminCompanyCardVm
    {
        public int Id { get; set; }
        public string SysK { get; set; }
        public string CompanyName { get; set; }
        public string ManagerName { get; set; }
        public string Mobile { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int BranchesCount { get; set; }
        public int MachinesCount { get; set; }
        public int UsersCount { get; set; }
        public bool InFreeTrial { get; set; }
        public bool HasSubscription { get; set; }
        public int? SubscriptionStatusId { get; set; }
        public int? RequestId { get; set; }
        public string Serial { get; set; }
        public int? LicenseTypeId { get; set; }
    }
}
