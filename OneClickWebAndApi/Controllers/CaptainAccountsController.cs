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
    public class CaptainAccountsController : Controller
    {
       
        [PermissionFilterAttribute(5)]
        [HttpGet]
        public async Task<ActionResult> CaptainAccount(CaptainAccountsSM sm = null, string CaptainId = null, string SessionId = null, DateTime? FromDate = null, DateTime? ToDate = null, int pageIndex = 1, SortingDto sortingDto = null, bool isAjax = false)
        {
            if (sm == null) sm = new CaptainAccountsSM();
            if (!string.IsNullOrEmpty(CaptainId)) sm.CaptainId = CaptainId;
            if (!string.IsNullOrEmpty(SessionId)) sm.SessionId = SessionId;
            if (FromDate.HasValue) sm.FromDate = FromDate;
            if (ToDate.HasValue) sm.ToDate = ToDate;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var captainBusiness = new AccountsBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                };
                var allCaptains = dropDownBusiness.LoadAllCaptains();

                if (string.IsNullOrEmpty(sm.CaptainId) && allCaptains != null && allCaptains.Any())
                    sm.CaptainId = allCaptains.FirstOrDefault()?.Id;

                var selectedCaptain = allCaptains?.FirstOrDefault(c => c.Id == sm.CaptainId);

                ViewBag.CaptainName = selectedCaptain?.Name;
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();
                ViewBag.AllCaptains = new SelectList(allCaptains, "Id", "Name", sm.CaptainId);
                ViewBag.DateFrom = sm.FromDate;
                ViewBag.DateTo = sm.ToDate;
                ViewBag.CaptainId = sm.CaptainId;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.ShowSearch = false;

                var result = await captainBusiness.GetCaptainAccountsAsync(dto, sm, sortingDto);

                bool isAjaxCall = Request.IsAjaxRequest() || isAjax || Request["isAjax"] == "true";

                if (result == null)
                {
                    if (isAjaxCall)
                    {
                        return Json(new { success = false, data = new List<CaptainAccountsVM>(), summary = new CaptainAccountSummaryVM() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("CaptainAccount");
                }

                if (isAjaxCall)
                {
                    return Json(new
                    {
                        success = true,
                        data = (result.Data ?? new List<CaptainAccountsVM>()).Select(x => new
                        {
                            x.Count,
                            x.TableNumber,
                            Date = !string.IsNullOrWhiteSpace(x.Date) ? Convert.ToDateTime(x.Date).ToString("dd-MM-yyyy") : "",
                            x.BillTime,
                            x.FinalValue,
                            x.Service,
                            x.CashPaid,
                            x.VisaPaid
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages,
                        summary = new
                        {
                            BillTotal = result.Summary?.BillTotal ?? "0",
                            ServiceValue = result.Summary?.ServiceValue ?? "0"
                        }
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }
       
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }
}