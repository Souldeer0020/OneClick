using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class EmployeesController : Controller
    {
        [HttpGet]
        [PermissionFilterAttribute(102)]
        public async Task<ActionResult> Index( int? BranchId, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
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
                    var selectedBranchId = BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId
                    );
                    ViewBag.BranchId = selectedBranchId;
                    BranchId = selectedBranchId;
                }
                else
                {
                    BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId
                    );
                    ViewBag.BranchId = currentBranchId;
                }

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await employeesBusiness.GetAllEmployeeAsync(dto, BranchId, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<EmployeeVM>() }, JsonRequestBehavior.AllowGet);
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
                            Id = x.Id,
                            x.EmpName,
                            x.IDNumber,
                            x.Address,
                            BirthDate = x.BirthDate.HasValue
                                ? x.BirthDate.Value.ToString("dd/MM/yyyy")
                                : "",
                            x.BirthPlace,
                            x.Mobile,
                            x.Phone,
                            x.Religion,
                            x.SocialState,
                            SalaryValue = x.SalaryValue,
                            x.No,
                            x.BranchName,
                            x.NotActive

                        }),
                        totalCount = result.TotalCounts,
                        page = pageIndex,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(98)]
        public async Task<JsonResult> Delete(string id, string reason)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var dto = new EmployeeDeleteDto
                    {
                        ID = id,
                        Reason = reason
                    };
                    var employeesBusiness = new EmployeesBusiness(uow);
                    await employeesBusiness.DeleteEmployeeAsync(dto);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(97)]
        public async Task<ActionResult> EmployeeForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);
                var model = new EmployeeDto();
                var dropDownBusiness = new DropDownBusiness(uow);

                if (!string.IsNullOrEmpty(id))
                {
                    var empVM = await employeesBusiness.GetEmployeeByIdAsync(id);
                    if (empVM != null)
                    {
                        model.ID = empVM.Id ?? "";
                        model.EmpName = empVM.EmpName ?? "";
                        model.IDNumber = empVM.IDNumber ?? "";
                        model.Address = empVM.Address ?? "";
                        model.BirthDate = empVM.BirthDate ?? DateTime.Now.Date;
                        model.BirthPlace = empVM.BirthPlace ?? "";
                        model.Religion = empVM.Religion ?? "";
                        model.SocialState = empVM.SocialState ?? "";
                        model.Phone = empVM.Phone ?? "";
                        model.Mobile = empVM.Mobile ?? "";
                        model.Salary_Value = empVM.SalaryValue ?? 0m;
                        model.No = empVM.No ?? 0;
                        model.WorkHoursPerDay = empVM.WorkHoursPerDay;
                        model.UnAttendDayPrice = empVM.UnAttendDayPrice;
                        model.UnAttendHourPrice = empVM.UnAttendHourPrice;
                        model.HourOverPrice = empVM.HourOverPrice;
                        model.WeeklyVacationCount = empVM.WeeklyVacationCount;
                        model.Salary_Type_id = empVM.Salary_Type_id;
                        model.SalaryDayInMonth = empVM.SalaryDayInMonth;
                        model.SalaryDayInWeek = empVM.SalaryDayInWeek;
                        model.Notes = empVM.Notes ?? "";
                        model.EmployeeImage = empVM.EmployeeImage;
                        model.BranchId = empVM.BranchId ?? 0;
                        model.NotActive = empVM.NotActive;
                    }
                }
                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", model.BranchId);

                return PartialView("_EmployeeForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveEmployee(EmployeeDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var employeesBusiness = new EmployeesBusiness(uow);
                    if (string.IsNullOrWhiteSpace(dto.ID))
                    {
               
                        dto.No = await employeesBusiness.GetEmployeeNoAsync();
                        if (dto.BranchId <= 0)
                        {
                            dto.BranchId = (int)uow.BranchId;
                        }

                        var result = await employeesBusiness.AddEditEmployeeAsync(dto, false);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        dto.No = (await uow.db.tbl_employees
                                 .Where(w => w.Id == dto.ID &&
                                             w.SysK == uow.SysK &&
                                             w.IsDeleted != true)
                                 .FirstOrDefaultAsync())?.No ?? 0;

                        var result = await employeesBusiness.AddEditEmployeeAsync(dto, true);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                var errorMessage = ex.Message;

                if (ex.InnerException != null)
                    errorMessage += " | " + ex.InnerException.Message;

                if (ex.InnerException?.InnerException != null)
                    errorMessage += " | " + ex.InnerException.InnerException.Message;

                throw new Exception(errorMessage);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}