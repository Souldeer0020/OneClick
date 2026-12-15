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
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class PrizesPunishmentController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(PrizesPunishmentSM sm, int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var employeesBusiness = new EmployeesBusiness(uow);
        //        var result = await employeesBusiness.GetAllEmployeesPrizesPunishmentAsync(dto, sm);

        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                x.EmployeeName,
        //                x.Reason,
        //                Date = x.Date.HasValue ? x.Date.Value.ToString("dd/MM/yyyy") : "",
        //                x.Value,
        //                x.Notes,
        //                x.UserName,
        //                x.BranchName,
        //                x.Type
        //            }),
        //            summary = result.Summary,
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}
        [HttpGet]
        [PermissionFilterAttribute(107)]
        public async Task<ActionResult> Index(PrizesPunishmentSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;

                var errorMessage = TempData["ErrorMessage"];
                if (errorMessage != null)
                {
                    TempData.Keep("ErrorMessage");
                }

                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var employeesBusiness = new EmployeesBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId
                    );

                    ViewBag.BranchId = selectedBranchId;
                    sm.BranchId = selectedBranchId;
                }
                else
                {
                    sm.BranchId = currentBranchId;

                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId
                    );

                    ViewBag.BranchId = currentBranchId;
                }

                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.AllEmployees = dropDownBusiness.LoadEmployees(sm.BranchId);
                ViewBag.EmployeeId = sm.EmployeeId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await employeesBusiness.GetAllEmployeesPrizesPunishmentAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<PrizesPunishmentsVM>(), summary = new PrizesPunishmentsSummary() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.Id,
                            x.No,
                            x.EmployeeName,
                            x.Reason,
                            Date = x.Date.HasValue ? x.Date.Value.ToString("dd/MM/yyyy") : "",
                            x.Value,
                            x.Notes,
                            x.UserName,
                            x.BranchName,
                            x.Type
                        }),
                        summary = result.Summary,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(120)]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var employeesBusiness = new EmployeesBusiness(uow);
                    var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                    if (CurrentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    await employeesBusiness.DeletePrizePunishmentAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        [PermissionFilterAttribute(108)]
        public async Task<ActionResult> PrizesPunishmentForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var sessionBusiness = new SessionBusiness(uow);
                var CurrentSession = await sessionBusiness.GetCurrentSessionId();

                if (CurrentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }
                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index");
                }

                var employeesBusiness = new EmployeesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var model = new PrizePunishmentDto
                {
                    Date = DateTime.Now,
                    IsPrize = true,
                    No = await employeesBusiness.GetEmployeePrizePunishmentNoAsync(),
                    BranchId = user.BranchId 
                };

                if (!string.IsNullOrEmpty(id))
                {
                    var vm = await employeesBusiness.GetEmployeePrizePunishmentByIdAsync(id);
                    if (vm != null)
                    {
                        model.Id = vm.Id;
                        model.No = vm.No ?? 0;
                        model.EmployeeId = vm.EmployeeId ?? "";
                        model.Value = vm.Value ?? 0m;
                        model.Reason = vm.Reason ?? "";
                        model.Notes = vm.Notes ?? "";
                        model.Date = vm.Date ?? DateTime.Now;
                        model.IsPrize = vm.Type == "حافز";

                    
                        model.BranchId = vm.BranchId ?? user.BranchId;
                    }
                }

                int targetBranchId = (model.BranchId.HasValue && model.BranchId.Value > 0) ? model.BranchId.Value : user.BranchId;

               
                var employees = dropDownBusiness.LoadEmployees(targetBranchId);

                ViewBag.AllEmployees = new SelectList(employees, "Id", "Name", model.EmployeeId);
                ViewBag.EmployeeId = model.EmployeeId;
                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", targetBranchId);

                return PartialView("_PrizesPunishmentForm", model);
            }
        }
        [HttpPost]
        public async Task<JsonResult> SavePrizesPunishmentForm(string Id, PrizePunishmentDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var employeesBusiness = new EmployeesBusiness(uow);
                    dto.Id = Id;
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        int no = await employeesBusiness.GetEmployeePrizePunishmentNoAsync();
                        dto.No = no;
                        await employeesBusiness.AddEditPrizePunishmentAsync(dto, false);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        await employeesBusiness.AddEditPrizePunishmentAsync(dto, true);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        public JsonResult GetEmployeesByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var employees = dropDownBusiness.LoadEmployees(branchId);

                var result = employees
                    .Select(e => new
                    {
                        Id = e.Id,
                        Name = e.Name
                    })
                    .ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}