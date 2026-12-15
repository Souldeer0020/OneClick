using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SafeSettlementController : Controller
    {
        [PermissionFilterAttribute(264)]
        [HttpGet]
        public ActionResult Index(int pageIndex = 1, string search = "", bool? isBasic = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                ViewBag.ShowSearch = false;
                return View(new OneClickBusiness.VM.PagedResponse<OneClickBusiness.VM.SafeSettlementVM>
                {
                    Data = new List<OneClickBusiness.VM.SafeSettlementVM>()
                });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(264)]
        public async Task<ActionResult> SafeSettlementForm(string id = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var safesBalances = await dropDownBusiness.GetSafesBalanceAsync(DateTime.Now);
                    var model = safesBalances.Select(x => new SafeSettlementRowDTO
                    {
                        SafeId = x.Id,
                        SafeName = x.Name,
                        Balance = x.Balance,
                        RealBalance = 0,
                        Increase = 0,
                        Decrease = 0
                    }).ToList();

                    ViewBag.Safes = new SelectList(dropDownBusiness.LoadMoneySafes(), "Id", "Name");
                    ViewBag.SafeId = id;

                    return PartialView("_SafeSettlementForm", model);
                }
            }
            catch (Exception ex)
            {
                return Content($"Error: {ex.Message} - {ex.StackTrace}");
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveSafeSettlementForm(List<SafeSettlementRowDTO> rows, DateTime trxDate)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var safeSettlementBusiness = new MoneySafesBusiness(uow);

                    if (rows == null || !rows.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.NoDataToSave
                        });
                    }

                    var result = await safeSettlementBusiness.SaveSettlementAsync(rows, trxDate);

                    return Json(new
                    {
                        success = result,
                        message = result ? Messages.SettlementSavedSuccessfully : Messages.FailedToSaveSettlement,
                        reloadTable = true
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.InnerException?.Message
                           ?? ex.InnerException?.Message
                           ?? ex.Message
                });
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}