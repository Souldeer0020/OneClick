using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using OneClickWebApi.Data.ImportantFunctions;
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
    public class EmployeeAttendancesController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(AttendanceSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var employeesBusiness = new EmployeesBusiness(uow);
                var result = await employeesBusiness.GetAttendances(dto, sm);
                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.EmployeesName,
                        x.EmployeeId,
                        Date = x.Date.HasValue ? x.Date.Value.ToString("dd/MM/yyyy") : "",
                        x.AttendTime,
                        x.LeaveTime,
                        x.UserName,
                        x.BranchName,
                    }),
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(118)]
        public async Task<ActionResult> Index(AttendanceSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var employeesBusiness = new EmployeesBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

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

                var employees = dropDownBusiness.LoadEmployees(sm.BranchId);
                ViewBag.AllEmployees = new SelectList(employees, "Id", "Name", sm.EmployeeId);
                ViewBag.EmployeeId = sm.EmployeeId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await employeesBusiness.GetAttendances(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<EmpAttendancesVM>() }, JsonRequestBehavior.AllowGet);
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
                            x.EmployeesName,
                            x.EmployeeId,
                            Date = x.Date.HasValue
                                ? x.Date.Value.ToString("dd/MM/yyyy")
                                : "",
                            x.AttendTime,
                            x.LeaveTime,
                            x.UserName,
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

        [HttpPost]
        [PermissionFilterAttribute(118)]
        public ActionResult PrintAttendanceBon(string attendanceId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(attendanceId))
                    return Json(new { success = false, message = Messages.PleaseSelectRowFirst });

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var employeesBusiness = new EmployeesBusiness(uow);
                    var data = employeesBusiness.GetAttendanceBoon(attendanceId);

                    var path = ReportService.GeneratePdf(
                        data.ReportName,
                        data.Query,
                        data.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK
                    );

                    return Json(new
                    {
                        success = true,
                        message = Messages.ReceiptReadyForPrinting,
                        pdfUrl = path
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(119)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var employeesBusiness = new EmployeesBusiness(uow);
                    await employeesBusiness.DeleteAttendanceAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpGet]
        [PermissionFilterAttribute(118)]
        public async Task<ActionResult> EmployeeAttendancesForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var employeesBusiness = new EmployeesBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                AttendanceDTO model = null;

                int selectedBranchId = user.BranchId; // القيمة الافتراضية فرع المستخدم

                if (!string.IsNullOrEmpty(id))
                {
                    var attendance = await employeesBusiness.GetEmployeeAttendanceByIdAsync(id);

                    if (attendance != null)
                    {
                        model = new AttendanceDTO
                        {
                            Id = attendance.Id,
                            No = attendance.No,
                            EmployeeId = attendance.EmployeeId,
                            BranchId = attendance.BranchId ??0, // جلب فرع السجل القديم
                            Date = attendance.Date ?? DateTime.Now,
                            AttendTime = DateTime.TryParseExact(
                                           attendance.AttendTime,
                                           "hh:mm tt",
                                           System.Globalization.CultureInfo.InvariantCulture,
                                           System.Globalization.DateTimeStyles.None,
                                           out var atDt)
                                       ? atDt.TimeOfDay
                                       : TimeSpan.Zero,
                            LeaveTime = DateTime.TryParseExact(
                                           attendance.LeaveTime,
                                           "hh:mm tt",
                                           System.Globalization.CultureInfo.InvariantCulture,
                                           System.Globalization.DateTimeStyles.None,
                                           out var tDt)
                                       ? tDt.TimeOfDay
                                       : (TimeSpan?)null,
                            IsLeaveInNextDay = attendance.IsLeaveInNextDay ?? false,
                        };

                        ViewBag.EmployeeId = attendance.EmployeeId;
                        if (attendance.BranchId > 0)
                        {
                            selectedBranchId = attendance.BranchId.Value;
                        }
                    }
                }

         
                var employees = dropDownBusiness.LoadEmployees(selectedBranchId);

                ViewBag.AllEmployees = new SelectList(employees, "Id", "Name", model?.EmployeeId);
                ViewBag.BranchId = selectedBranchId;
                ViewBag.UserId = user.UserId;
                ViewBag.SessionId = await sessionBusiness.GetCurrentSessionId();
                ViewBag.No = await employeesBusiness.GetEmployeeAttendanceNoAsync();

                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);

                return PartialView("_EmployeeAttendancesForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveEmpAttendancesForm(string Id, AttendanceDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var employeesBusiness = new EmployeesBusiness(uow);
                     dto.Id = Id;

                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        int no = await employeesBusiness.GetEmployeeAttendanceNoAsync();
                        dto.No = no;
                        var result = await employeesBusiness.AddEditAttendanceAsync(Id, dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await employeesBusiness.AddEditAttendanceAsync(Id, dto);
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
                var result = employees.Select(e => new { Id = e.Id, Name = e.Name }).ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}