using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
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
    public class StockComponentController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(StockComponentSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var storeBusiness = new InventoryBusiness(uow);
                var result = await storeBusiness.GetStockComponentAsync(dto, sm);
                return Json(new
                {
                    success = true,
                    data = result.Data,
                    summary = result.Summary,
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(18)]
        public async Task<ActionResult> Index(StockComponentSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };
                var storeBusiness = new InventoryBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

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

                var stores = sm.BranchId.HasValue
                    ? dropDownBusiness.LoadStores(sm.BranchId.Value)
                    : dropDownBusiness.LoadStores();

                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.StoreId = sm.StoreId;

                ViewBag.GetAllCategory = new SelectList(dropDownBusiness.LoadComponentCategories(), "Id", "Name", sm.ComponentCategoryId);
                ViewBag.categoryId = sm.ComponentCategoryId;

                var result = await storeBusiness.GetStockComponentAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<StockComponentVM>(), summary = new StockItemSummaryVM() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data,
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
        #region Stock Component Report
        [HttpGet]
        [PermissionFilterAttribute(18)]
        public async Task<ActionResult> StockComponentReport(
            StockComponentSM sm,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    sm.BranchId = sm.BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", sm.BranchId);
                }
                else
                {
                    sm.BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);
                }

                var stores = sm.BranchId.HasValue
                    ? dropDownBusiness.LoadStores(sm.BranchId.Value)
                    : dropDownBusiness.LoadStores();

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = sm.BranchId;
                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.StoreId = sm.StoreId;
                ViewBag.GetAllCategory = new SelectList(dropDownBusiness.LoadComponentCategories(), "Id", "Name", sm.ComponentCategoryId);
                ViewBag.CategoryId = sm.ComponentCategoryId;
                ViewBag.FromNum = sm.FromNum;
                ViewBag.ToNum = sm.ToNum;
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(18)]
        public async Task<ActionResult> StockComponentReport_Print(
            StockComponentSM sm,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var storeBusiness = new InventoryBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!hasUseAllBranchesPermission)
                {
                    sm.BranchId = uow.BranchId;
                }

                bool isArabic = langIndex != 1;
                var data = await storeBusiness.GetStockComponentReportAsync(sm, search, sortingDto, isArabic);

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