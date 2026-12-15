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
    [Authorize]
    public class EmployeePaymentsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(AdvanceSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var employeesBusiness = new EmployeesBusiness(uow);
                var result = await employeesBusiness.GetEmployeesPayments(dto, sm);
                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.EmployeeName,
                        Date = x.Date?.ToString("dd/MM/yyyy hh:mm tt"),
                        x.Value,
                        x.Notes,
                        x.UserName,
                        x.BranchName
                    }),
                    summary = result.Summary,
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(105)]
        public async Task<ActionResult> Index(AdvanceSM sm, int? BranchId = null, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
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

                var result = await employeesBusiness.GetEmployeesPayments(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<EmployeePaymentVM>(), summary = new EmployeeAdvanceSummary() }, JsonRequestBehavior.AllowGet);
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
                            Date = x.Date?.ToString("dd/MM/yyyy hh:mm tt"),
                            x.Value,
                            x.Notes,
                            x.UserName,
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
        [PermissionFilterAttribute(230)]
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

                        TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                        return RedirectToAction("Index");
                    }

                    var employeesBusiness = new EmployeesBusiness(uow);
                    await employeesBusiness.DeleteEmployeePaymentAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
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
                var result = employees.Select(e => new { Id = e.Id, Name = e.Name }).ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(106)]
        public async Task<ActionResult> EmployeePaymentForm(string id = null)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var sessionBusiness = new SessionBusiness(uow);
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                var employeesBusiness = new EmployeesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                if (CurrentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }

                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index");
                }

                EmployeePaymentVM model = null;
                int selectedBranchId = user.BranchId; 

                if (!string.IsNullOrEmpty(id))
                {
                    model = await employeesBusiness.GetEmployeePaymentByIdAsync(id);
                    ViewBag.SafeId = model?.SafeId;
                    ViewBag.EmployeeId = model?.EmployeeId;

   
                    if (model != null && model.BranchId.HasValue && model.BranchId.Value > 0)
                    {
                        selectedBranchId = model.BranchId.Value;
                    }
                }

                var currentBranch = await uow.db.tbl_branches.FindAsync(selectedBranchId, user.SK);
                var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);

                
                var employees = dropDownBusiness.LoadEmployees(selectedBranchId);
                var safes = dropDownBusiness.LoadMoneySafes();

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

                ViewBag.AllEmployees = new SelectList(employees, "Id", "Name", model?.EmployeeId);
                ViewBag.BranchId = selectedBranchId;
                ViewBag.UserId = user.UserId;
                ViewBag.SessionId = CurrentSession;
                ViewBag.No = await employeesBusiness.GetEmployeePaymentNoAsync();
                ViewBag.AllSafes = safes;

                stopwatch.Stop();
                Debug.WriteLine($"EmployeePaymentForm Action Took : {stopwatch.ElapsedMilliseconds} ms");

                
                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);
                return PartialView("_EmployeePaymentForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveEmpPaymentForm(string Id, EmployeePaymentDto dto)
        {
            try
            {
                dto.ID = Id;
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var employeesBusiness = new EmployeesBusiness(uow);
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        await employeesBusiness.AddEditEmployeePaymentAsync(dto, false);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        await employeesBusiness.AddEditEmployeePaymentAsync(dto, true);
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