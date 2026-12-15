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
    public class StockManagerController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(StoreBalanceSM sm, int pageIndex = 1, string search = "", string Type = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                if (!string.IsNullOrEmpty(Type))
                {
                    sm.Type = int.Parse(Type);
                }

                var storeBusiness = new InventoryBusiness(uow);
                var result = await storeBusiness.GetStoreBalanceAsync(dto, sm);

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
        [PermissionFilterAttribute(19)]
        public async Task<ActionResult> Index(StoreBalanceSM sm, int pageIndex = 1, string search = "", string Type = null, SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                if (!string.IsNullOrEmpty(Type))
                {
                    sm.Type = int.Parse(Type);
                }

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

                ViewBag.StoreId = sm.StoreId;
                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);

                ViewBag.ShowMinQuantityOnly = sm.ShowMinQuantityOnly;
                ViewBag.ShowZeroBalance = sm.ShowZeroBalance;

                var storeBusiness = new InventoryBusiness(uow);
                var result = await storeBusiness.GetStoreBalanceAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<StoreBalanceVM>(), summary = new StoreBalanceSummaryVM() }, JsonRequestBehavior.AllowGet);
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
        [HttpGet]
        [PermissionFilterAttribute(19)]
        public async Task<ActionResult> StoreBalanceReportView(
                                    StoreBalanceSM sm,
                                    string search = "",
                                    string Type = null,
                                    SortingDto sortingDto = null)
       {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                if (!string.IsNullOrEmpty(Type))
                    sm.Type = int.Parse(Type);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var selectedBranchId = hasUseAllBranchesPermission
                    ? (sm.BranchId ?? uow.BranchId)
                    : uow.BranchId;

                ViewBag.Branches = hasUseAllBranchesPermission
                    ? new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId)
                    : new SelectList(dropDownBusiness.LoadBranches(uow.BranchId), "Id", "Name", uow.BranchId);

                var stores = selectedBranchId.HasValue
                    ? dropDownBusiness.LoadStores(selectedBranchId.Value)
                    : dropDownBusiness.LoadStores();

                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.BranchId = selectedBranchId;
                ViewBag.StoreId = sm.StoreId;
                ViewBag.Type = sm.Type.ToString() ?? "";
                ViewBag.ShowMinQuantityOnly = sm.ShowMinQuantityOnly;
                ViewBag.ShowZeroBalance = sm.ShowZeroBalance;
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(19)]
        public async Task<ActionResult> StoreBalanceReport_Print(
            StoreBalanceSM sm,
            string search = "",
            string Type = null,
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var reportsBusiness = new ReportsBusiness(uow);

                if (!string.IsNullOrEmpty(Type))
                    sm.Type = int.Parse(Type);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!hasUseAllBranchesPermission)
                    sm.BranchId = uow.BranchId;

                bool isArabic = langIndex != 1;
                var data = await reportsBusiness.GetStoreBalanceReportAsync(sm, search, sortingDto, isArabic);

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

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}