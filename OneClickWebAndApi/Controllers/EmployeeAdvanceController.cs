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
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class EmployeeAdvanceController : Controller
    {
        [HttpGet]
        [PermissionFilterAttribute(103)]
        public async Task<ActionResult> Index(AdvanceSM sm, int? BranchId = null, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var employeesBusiness = new EmployeesBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? BranchId ?? currentBranchId;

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

                var result = await employeesBusiness.GetEmployeesAdvances(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<EmployeeAdvanceVM>(), summary = new EmployeeAdvanceSummary() }, JsonRequestBehavior.AllowGet);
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
                            x.EmployeeId,
                            x.EmployeeName,
                            Date = x.Date?.ToString("dd/MM/yyyy hh:mm tt"),
                            Value = x.Value,
                            DueDate = x.DueDate?.ToString("dd/MM/yyyy"),
                            x.Notes,
                            x.UserName,
                            x.SessionNo,
                            x.BranchName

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
        [PermissionFilterAttribute(117)]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var currentSession = await sessionBusiness.GetCurrentSessionId();
                    if (currentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    var employeesBusiness = new EmployeesBusiness(uow);
                    await employeesBusiness.DeleteEmployeeAdvanceAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(104)]
        public async Task<ActionResult> EmployeeAdvanceForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var sessionBusiness = new SessionBusiness(uow);
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var employeesBusiness = new EmployeesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                EmployeeAdvanceVM model = null;
                int selectedBranchId = user.BranchId; 

                if (!string.IsNullOrEmpty(id))
                {
                    model = await employeesBusiness.GetEmployeeAdvanceByIdAsync(id);
                    ViewBag.SafeId = model?.SafeId;
                    ViewBag.EmployeeId = model?.EmployeeId;
                    if (model != null && model.BranchId > 0)
                    {
                        selectedBranchId = model.BranchId.Value;
                    }
                }

                var currentBranch = await uow.db.tbl_branches.FindAsync(selectedBranchId, user.SK);
                var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);

               
                var employees = dropDownBusiness.LoadEmployees(selectedBranchId);
                var safes = dropDownBusiness.LoadMoneySafes();
                var CurrentSession = await sessionBusiness.GetCurrentSessionId();

                if (CurrentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }
                }

                ViewBag.AllEmployees = new SelectList(employees, "Id", "Name", model?.EmployeeId);
                ViewBag.BranchId = selectedBranchId;
                ViewBag.UserId = user.UserId;
                ViewBag.SessionId = await sessionBusiness.GetCurrentSessionId();
                ViewBag.No = await employeesBusiness.GetEmployeeAdvanceNoAsync();
                ViewBag.AllSafes = safes;
                ViewBag.UseMoneySafeWhileSaleing = await machineSettingBusiness.GetUseMoneySafeWhileSaleing();
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false;

                if (ViewBag.MustUseSafes == true)
                {
                    string cashSafeId = currentMachine?.DefaultMainSafeId?.ToString();
                    string instaSafeId = currentMachine?.DefaultInstaSafeId?.ToString();
                    string vodafoneSafeId = currentMachine?.DefaultVodafoneCashSafeId?.ToString();

                    ViewBag.CashSafe = cashSafeId;
                    ViewBag.InstaSafe = instaSafeId;
                    ViewBag.VodafoneCashSafe = vodafoneSafeId;
                }
                else
                {
                    ViewBag.CashSafe = null;
                    ViewBag.InstaSafe = null;
                    ViewBag.VodafoneCashSafe = null;
                }

                if (ViewBag.UseMoneySafeWhileSaleing == true)
                {
                    ViewBag.Safes = new SelectList(safes, "Id", "Name", model?.SafeId);
                }
                else
                {
                    ViewBag.Safes = null;
                }
             
                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);
                return PartialView("_EmployeeAdvanceForm", model);
            }
        }


        [HttpGet]
        public JsonResult GetEmployeesByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var employees = dropDownBusiness.LoadEmployees(branchId);
                var result = employees.Select(e => new { Id = e.Id, Name = e.Name }).ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveAdvanceForm(string Id, EmployeeAdvanceDTO dto)
        {
            try
            {
                dto.Id = Id;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var employeesBusiness = new EmployeesBusiness(uow);
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        await employeesBusiness.AddEditEmployeeAdvanceAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        await employeesBusiness.AddEditEmployeeAdvanceAsync(dto);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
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