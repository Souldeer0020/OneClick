using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Models;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class BoxInOutController : Controller
    {
        [PermissionFilterAttribute(45)]
        [HttpGet]
        public async Task<ActionResult> Index(BoxInOuSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var boxInOutBusniess = new BoxInOutBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                ViewBag.DateFrom = sm?.FromDate;
                ViewBag.DateTo = sm?.ToDate;
                ViewBag.NoFrom = sm?.FromNum;
                ViewBag.NoTo = sm?.ToNum;

                var result = await boxInOutBusniess.GetBoxInOut(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<BoxInOutVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }

        [PermissionFilterAttribute(47)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var boxInOutBusniess = new BoxInOutBusiness(uow);
                    var currentSession = await sessionBusiness.GetCurrentSessionId();
                    if (currentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    await boxInOutBusniess.DeleteBoxInOutAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(46)]
        [HttpGet]
        public async Task<ActionResult> BoxInOutForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var sessionBusiness = new SessionBusiness(uow);
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var boxInOutBusniess = new BoxInOutBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var sessionId = await sessionBusiness.GetCurrentSessionId();

                if (string.IsNullOrEmpty(sessionId))
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }

                    ViewBag.AllBoxes = new List<DropDownVM<int>>();
                    ViewBag.SessionId = 0;
                    ViewBag.NoSession = true;
                    return PartialView("_BoxInOutForm", null);
                }

                var currentMachine = await uow.db.tbl_cashier_machines
                    .Where(x => x.Id == user.MachineId && x.SysK == user.SK)
                    .Select(x => new
                    {
                        x.DefaultMainSafeId,
                        x.DefaultInstaSafeId,
                        x.DefaultVodafoneCashSafeId
                    })
                    .FirstOrDefaultAsync();

                var safes = dropDownBusiness.LoadMoneySafes();
                var currentBranch = await uow.db.tbl_branches.FindAsync(user.BranchId, user.SK);
                var sessionDetails = await sessionBusiness.GetSessionTotalAsync(sessionId, user.SK);
                var allBoxes = dropDownBusiness.LoadBoxes();

                BoxInOutVM model = null;
                if (!string.IsNullOrEmpty(id))
                {
                    model = await boxInOutBusniess.GetBoxInOutById(id);
                    ViewBag.SafeId = model.SafeId;
                }

                ViewBag.UseMoneySafeWhileSaleing = await machineSettingBusiness.GetUseMoneySafeWhileSaleing();
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false;

                if (ViewBag.MustUseSafes == true)
                {
                    ViewBag.CashSafe = currentMachine?.DefaultMainSafeId?.ToString();
                    ViewBag.InstaSafe = currentMachine?.DefaultInstaSafeId?.ToString();
                    ViewBag.VodafoneCashSafe = currentMachine?.DefaultVodafoneCashSafeId?.ToString();
                }
                else
                {
                    ViewBag.CashSafe = null;
                    ViewBag.InstaSafe = null;
                    ViewBag.VodafoneCashSafe = null;
                }

                ViewBag.Safes = ViewBag.UseMoneySafeWhileSaleing == true
                    ? new SelectList(safes, "Id", "Name")
                    : null;

                ViewBag.AllBoxes = allBoxes ?? new List<DropDownVM<int>>();
                ViewBag.AllSafes = safes;
                ViewBag.SessionId = sessionId;
                ViewBag.NoSession = false;
                ViewBag.TotalAmount = sessionDetails.Balance;
                ViewBag.BranchId = uow.BranchId;

                return PartialView("_BoxInOutForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveBoxInOut(BoxInOutDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var boxInOutBusniess = new BoxInOutBusiness(uow);
                    var result = await boxInOutBusniess.AddBoxInOut(dto);

                    ViewBag.InsertDate = dto.Date.ToString("yyyy-MM-ddTHH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    ViewBag.InsertSide = dto.Side;
                    ViewBag.Value = dto.Value;

                    return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}