using Microsoft.Ajax.Utilities;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class SafesController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(int pageIndex = 1,  string search = "", int? branchId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };
                
                var safesBusiness = new MoneySafesBusiness(uow);
                var result = await safesBusiness.GetAllAsync(dto, branchId);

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
        }

        [HttpGet]
        public ActionResult SearchSafeReports(string id, DateTime? fromDate, DateTime? toDate, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var moneySafesBusiness = new MoneySafesBusiness(uow);
                var dto = new SafeStatementFilterDTO
                {
                    SafeId = id,
                    FromDate = fromDate,
                    ToDate = toDate,
                    Search = search
                };

                var result = moneySafesBusiness.GetSafeStatementWithSummary(dto);
                return Json(new
                {
                    success = true,
                    data = (result?.Data ?? new List<SafeAccountVM>())
                        .Select(x => new
                        {
                            x.Id,
                            Date = x.Date.ToString("dd/MM/yyyy hh:mm tt"),
                            x.OperationNo,
                            x.Statement,
                            x.depitor,
                            x.creditor,
                            x.balance
                        }).ToList(),
                    summary = result?.Summary ?? new SafeStatementSummaryVM()
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(257)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", int? branchId = null, SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var safesBusiness = new MoneySafesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var result = await safesBusiness.GetAllAsync(dto, branchId, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<MoneySafesVM>() }, JsonRequestBehavior.AllowGet);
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

                ViewBag.Branches = dropDownBusiness.LoadBranches();
                ViewBag.BranchId = branchId;

                return View(result);
            }
        }

        [PermissionFilterAttribute(257)]
        [HttpGet]
        public async Task<ActionResult> GetAllSafes()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {

                var dropDownBusiness = new DropDownBusiness(uow);

                var result = dropDownBusiness.LoadMoneySafes();

                
                    return Json(new
                    {
                        success = true,
                        data = result,
                    }, JsonRequestBehavior.AllowGet);

            }
        }

        [HttpGet]
        [PermissionFilterAttribute(258)]
        public async Task<ActionResult> SafeForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var moneySafesBusiness = new MoneySafesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var model = new MoneySafesVM();
                string selectedBranchId = null;

                if (!string.IsNullOrEmpty(id))
                {
                    model = await moneySafesBusiness.GetByIdAsync(id);
                    selectedBranchId = model.BranchId.ToString();
                }
                else
                {
                    model.No = await moneySafesBusiness.GetMoneySafeMaxNoAsync();
                }

                var allBranches = dropDownBusiness.LoadBranches();
                if (string.IsNullOrEmpty(selectedBranchId) && allBranches?.Any() == true)
                {
                    selectedBranchId = allBranches.FirstOrDefault()?.Id.ToString();
                }

                ViewBag.allBranches = allBranches ?? new List<DropDownVM<int>>();
                ViewBag.SelectedBranchId = selectedBranchId;

                return PartialView("_SafesForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveSafe(MoneySafeDTO dto, bool isToggle = false)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var moneySafesBusiness = new MoneySafesBusiness(uow);

                    if (isToggle)
                    {
                        var moneySafe = await moneySafesBusiness.GetByIdAsync(dto.Id);

                        dto.Name = moneySafe.Name;
                        dto.BranchId = moneySafe.BranchId;
                        dto.OpenBalance = moneySafe.OpenBalance ?? 0m;
                        dto.No = moneySafe.No ?? 0;
                        dto.IsDefault = moneySafe.IsDefault;
                        dto.IsVisa = moneySafe.IsVisa;

                        await moneySafesBusiness.AddEditMoneySafeAsync(dto);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully });
                    }

                    if (string.IsNullOrWhiteSpace(dto.Id)) // Add
                    {
                        if (dto.No <= 0)
                        {
                            dto.No = await moneySafesBusiness.GetMoneySafeMaxNoAsync();
                        }
                        dto.IsVisible = true;
                    }
                    else
                    {
                        var moneySafe = await moneySafesBusiness.GetByIdAsync(dto.Id);
                        dto.IsVisible = moneySafe.IsVisible;
                    }

                    var result = await moneySafesBusiness.AddEditMoneySafeAsync(dto);

                    if (string.IsNullOrWhiteSpace(dto.Id))
                    {
                        int nextNo = await moneySafesBusiness.GetMoneySafeMaxNoAsync();
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true, nextNo = nextNo });
                    }
                    else
                    {
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(259)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var safesBusiness = new MoneySafesBusiness(uow);
                    await safesBusiness.DeleteMoneySafeAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(263)]
        public async Task<ActionResult> SafeReport(string id, DateTime? fromDate, DateTime? toDate, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var moneySafesBusiness = new MoneySafesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var dto = new SafeStatementFilterDTO
                {
                    SafeId = id,
                    FromDate = fromDate,
                    ToDate = toDate,
                    Search = search
                };
                var safe = await moneySafesBusiness.GetByIdAsync(id);

                ViewBag.SafeName = safe?.Name;
                ViewBag.AllSafes = dropDownBusiness.LoadMoneySafes();
                ViewBag.SafeId = id;
                ViewBag.DateFrom = fromDate;
                ViewBag.DateTo = toDate;
                ViewBag.Search = search;

                var model = moneySafesBusiness.GetSafeStatementWithSummary(dto);
                return View(model);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(258)]
        public async Task<ActionResult> DefaultSafesSettings(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var moneySafesBusiness = new MoneySafesBusiness(uow);
                var availableSafes = await moneySafesBusiness.GetAvailableSafesAsync();
                var machine = await moneySafesBusiness.GetCashierMachineWithSafesAsync(user.MachineId);
                ViewBag.Safes = new SelectList(availableSafes, "Id", "Name");

                if (machine != null)
                {
                    ViewBag.MachineName = machine.Name;
                    ViewBag.DefaultVodafoneCashSafeId = machine.DefaultVodafoneCashSafeId;
                    ViewBag.DefaultInstaSafeId = machine.DefaultInstaSafeId;
                    ViewBag.DefaultMainSafeId = machine.DefaultMainSafeId;
                }

                return PartialView("_DefaultSafesSettingsForm");
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveDefaultSafesSettings(CashierMachineSafesDTO dto)
        {
            var user = User as CustomPrincipal;
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var moneySafesBusiness = new MoneySafesBusiness(uow);
                    dto.MachineId = user.MachineId;
                    var result = await moneySafesBusiness.UpdateMachineDefaultSafesAsync(dto);

                    if (result)
                    {
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully });
                    }

                    return Json(new { success = false, message = Messages.ErrorOccurred });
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