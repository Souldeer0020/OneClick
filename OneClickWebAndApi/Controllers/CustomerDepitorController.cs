using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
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
    public class CustomerDepitorController : Controller
    {
        [PermissionFilterAttribute(53)]
        [HttpGet]
        public async Task<ActionResult> Index(NumberSm sm, int? BranchId = null, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                var currentBranchId = uow.BranchId;

                if (!hasUseAllBranchesPermission)
                {
                    BranchId = currentBranchId;
                }
                else if (!BranchId.HasValue)
                {
                    BranchId = currentBranchId;
                }

                sm.BranchId = BranchId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var customerDepitor = new AccountsBusiness(uow);
                var result = customerDepitor.GetDues(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DueVM>(), summary = new DueSummaryVM() }, JsonRequestBehavior.AllowGet);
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
                        totalPages = result.TotalPages,
                        summary = new
                        {
                            TotalDebts = result.Summary?.TotalDebts
                        }
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = BranchId;
                ViewBag.Branches = new SelectList(
                    hasUseAllBranchesPermission
                        ? dropDownBusiness.LoadBranches()
                        : dropDownBusiness.LoadBranches(currentBranchId),
                    "Id",
                    "Name",
                    BranchId);

                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;

                return View(result);
            }
        }
        #region Customer Depitor Report
        [PermissionFilterAttribute(53)]
        [HttpGet]
        public async Task<ActionResult> CustomerDepitorReport_View(
            NumberSm sm,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                var selectedBranchId = hasUseAllBranchesPermission
                    ? (sm.BranchId ?? uow.BranchId)
                    : uow.BranchId;

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = selectedBranchId;
                ViewBag.Branches = new SelectList(
                    hasUseAllBranchesPermission
                        ? dropDownBusiness.LoadBranches()
                        : dropDownBusiness.LoadBranches(uow.BranchId),
                    "Id",
                    "Name",
                    selectedBranchId);

                ViewBag.FromNum = sm.FromNum;
                ViewBag.ToNum = sm.ToNum;
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [PermissionFilterAttribute(53)]
        [HttpGet]
        public async Task<ActionResult> CustomerDepitorReport_Print(
            NumberSm sm,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var accountsBusiness = new AccountsBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                if (!hasUseAllBranchesPermission)
                    sm.BranchId = uow.BranchId;

                bool isArabic = langIndex != 1;
                var data = accountsBusiness.GetCustomerDepitorReport(sm, search, sortingDto, isArabic);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}