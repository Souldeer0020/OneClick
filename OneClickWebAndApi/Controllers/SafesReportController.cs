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
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SafesReportController : Controller
    {
        [PermissionFilterAttribute(48)]
        [HttpGet]
        public async Task<ActionResult> Index(DateSM sm, string sessionId, string detailsType = "full", 
            int pageIndex = 1,  string search = "")
        {
            if (sm.FromDate == null || sm.ToDate == null)
            {
                var defaultFrom = DateTime.Today;
                var defaultTo = DateTime.Today.AddDays(1).AddSeconds(-1);

                return RedirectToAction("Index", new
                {
                    FromDate = defaultFrom.ToString("yyyy-MM-ddTHH:mm"),
                    ToDate = defaultTo.ToString("yyyy-MM-ddTHH:mm")
                });
            }
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var moneySafesBusiness = new MoneySafesBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var sessions = dropDownBusiness.LoadAllSessions();
                var currentSession = await sessionBusiness.GetCurrentSessionId();

                if (detailsType == "full")
                {
                    sessionId = null;
                }
                else
                {
                    sessionId = string.IsNullOrEmpty(sessionId)
                                ? sessions.FirstOrDefault()?.Id ?? ""
                                : sessionId;
                }

                sm.FromDate = sm.FromDate.HasValue ? sm.FromDate.Value.Date : DateTime.Today;
                sm.ToDate = sm.ToDate.HasValue ? sm.ToDate.Value.Date.AddDays(1).AddSeconds(-1) : DateTime.Today.AddDays(1).AddSeconds(-1);

                ViewBag.Sessions = sessions;
                ViewBag.SessionId = sessionId;
                ViewBag.DetailsType = detailsType;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-dd");
                ViewBag.ShowSearch = false;
                var currentLang = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;
                var langIndex = string.IsNullOrWhiteSpace(currentLang) || !currentLang.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
                var result = await moneySafesBusiness.GetMonthlySafeReportAsync(sm, sessionId, langIndex);
                return View(result);
            }
        }
    }
}