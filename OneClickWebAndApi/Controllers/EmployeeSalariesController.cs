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
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class EmployeeSalariesController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(SalarySM sm, int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var EmployeeSalariesBusiness = new EmployeesBusiness(uow);
        //        var sessionBusiness = new SessionBusiness(uow);

        //        var sesssionId = await sessionBusiness.GetCurrentSessionId() ?? string.Empty;

        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        if (sm.Month != null && sm.Year != null)
        //        {
        //            await EmployeeSalariesBusiness.GenerateSalariesAsync(sm.Month + 1  ?? 1, sm.Year ?? 2025, sesssionId);
        //        }
        //        sm.Month += 1;
        //        var result = await EmployeeSalariesBusiness.GetEmployeeSalaries(dto, sm);
        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                x.EmployeeId,
        //                x.EmployeeName,
        //                DueDate = x.DueDate.HasValue
        //                    ? x.DueDate.Value.ToString("dd-MM-yyyy")
        //                    : "",
        //                x.NetSalary,
        //                x.RecievedSalary,
        //                x.StandardValue,
        //                x.ExtraValue,
        //                x.DiscountValue,
        //                x.SalaryTypeName,
        //                RecivedDate = !string.IsNullOrWhiteSpace(x.RecivedDate)
        //                                ? Convert.ToDateTime(x.RecivedDate).ToString("dd-MM-yyyy")
        //                                : "",
        //                x.BranchName
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        [PermissionFilterAttribute(114)]
        public async Task<ActionResult> Index(SalarySM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var employeeSalariesBusiness = new EmployeesBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var sessionId = await sessionBusiness.GetCurrentSessionId();
                if (sessionId == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ShiftMustBeOpened,
                            data = new List<EmployeeSalaryVM>(),
                            totalCount = 0,
                            page = 1,
                            totalPages = 0
                        }, JsonRequestBehavior.AllowGet);
                    }

                    TempData["ErrorMessage"] = Messages.ShiftMustBeOpened;
                    return RedirectToAction("Index", "Home");
                }

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;
                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);
                    ViewBag.BranchId = selectedBranchId;
                    sm.BranchId = selectedBranchId;
                }
                else
                {
                    sm.BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);
                    ViewBag.BranchId = currentBranchId;
                }

                var employees = dropDownBusiness.LoadEmployees(sm.BranchId);
                ViewBag.EmployeeId = sm.EmployeeId;
                ViewBag.AllEmployees = new SelectList(employees, "Id", "Name", sm.EmployeeId);

                if (!sm.Month.HasValue || !sm.Year.HasValue)
                {
                    var lastMonthDate = DateTime.Now.AddMonths(-1);

                    if (!sm.Month.HasValue)
                        sm.Month = lastMonthDate.Month;

                    if (!sm.Year.HasValue)
                        sm.Year = lastMonthDate.Year;
                }

                if (sm.IsReceived == null)
                {
                    sm.IsReceived = false;
                }

                sm.Month += 1;

                if (!Request.IsAjaxRequest())
                {
                    await employeeSalariesBusiness.GenerateSalariesAsync(
                        sm.Month.Value,
                        sm.Year.Value,
                        sessionId
                    );
                }

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await employeeSalariesBusiness.GetEmployeeSalaries(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<EmployeeSalaryVM>() }, JsonRequestBehavior.AllowGet);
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
                            DueDate = x.DueDate.HasValue
                                ? x.DueDate.Value.ToString("dd-MM-yyyy")
                                : "",
                            x.NetSalary,
                            x.RecievedSalary,
                            x.StandardValue,
                            x.ExtraValue,
                            x.DiscountValue,
                            x.SalaryTypeName,
                            RecivedDate = !string.IsNullOrWhiteSpace(x.RecivedDate)
                                            ? Convert.ToDateTime(x.RecivedDate).ToString("dd-MM-yyyy")
                                            : "",
                            x.BranchName
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(25)]
        public async Task<ActionResult> AddSalary(string Id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                var employeesBusiness = new EmployeesBusiness(uow);
                var safes = dropDownBusiness.LoadMoneySafes();
                var model = new SalaryDetailsVM();

                ViewBag.AllStores = dropDownBusiness.LoadStores();
                ViewBag.SalaryId = Id;
                ViewBag.AllSafes = safes;
                ViewBag.ShowSearch = false;
                ViewBag.CashSafe = "2f6a96c8-a292-4b0c-b679-030de8f0846b";
                ViewBag.InstaSafe = "c1216967-db98-45d0-9f92-de4db048805e";
                ViewBag.VodafoneCashSafe= "e062c109-679e-4ae4-bcdd-1cefdd4d9c0c";

                model = await employeesBusiness.GetSalaryFullDetails(Id);
                return PartialView("AddSalary", model);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(115)]
        public async Task<ActionResult> SaveSalary(GiveSalaryDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    dto.UserId = user.UserId;
                    var employeesBusiness = new EmployeesBusiness(uow);

                    var result = await employeesBusiness.GiveSalaryAsync(dto);
                    return Json(new { success = true });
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