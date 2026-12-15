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
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class CollectionSalesComponentsController : Controller
    {

        [HttpGet]
        [PermissionFilterAttribute(7)]
        public async Task<ActionResult> Index(CollectionSaleComponentsSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var collectionComponentsBusiness = new CollectionComponentsBusiness(uow);

                var canUseAllBranches = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                var currentBranchId = uow.BranchId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                if (!canUseAllBranches || !sm.BranchId.HasValue)
                {
                    sm.BranchId = currentBranchId;
                }

                var branches = canUseAllBranches ? dropDownBusiness.LoadBranches() : dropDownBusiness.LoadBranches(currentBranchId);
                var allStores = dropDownBusiness.LoadStores(sm.BranchId);

                ViewBag.Stores = new SelectList(allStores, "Id", "Name", sm.StoreId);
                ViewBag.SelectedStoreId = sm.StoreId;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.AllSessions = new SelectList(dropDownBusiness.LoadAllSessions(), "Id", "Name");
                ViewBag.UseAllBranches = canUseAllBranches;
                ViewBag.SelectedBranchId = sm.BranchId;
                ViewBag.Branches = branches;


                var result = await  collectionComponentsBusiness.GetCollectionSaleComponents(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<CollectionSaleComponentsVM>(), summary = new CollectionSaleComponentsSummary() }, JsonRequestBehavior.AllowGet);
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
        #region Collection Sale Components Report
        [HttpGet]
        [PermissionFilterAttribute(7)]
        public async Task<ActionResult> CollectionSaleComponentsReport(
            CollectionSaleComponentsSM sm,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var canUseAllBranches = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                var currentBranchId = uow.BranchId;

                if (!canUseAllBranches || !sm.BranchId.HasValue)
                {
                    sm.BranchId = currentBranchId;
                }

                var branches = canUseAllBranches
                    ? dropDownBusiness.LoadBranches()
                    : dropDownBusiness.LoadBranches(currentBranchId);

                var allStores = dropDownBusiness.LoadStores(sm.BranchId);

                ViewBag.UseAllBranches = canUseAllBranches;
                ViewBag.SelectedBranchId = sm.BranchId;
                ViewBag.Branches = new SelectList(branches, "Id", "Name", sm.BranchId);
                ViewBag.Stores = new SelectList(allStores, "Id", "Name", sm.StoreId);
                ViewBag.SelectedStoreId = sm.StoreId;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.AllSessions = new SelectList(dropDownBusiness.LoadAllSessions(), "Id", "Name", sm.SessionId);
                ViewBag.FromDate = sm.FromDate?.ToString("yyyy-MM-dd") ?? "";
                ViewBag.ToDate = sm.ToDate?.ToString("yyyy-MM-dd") ?? "";
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(7)]
        public async Task<ActionResult> CollectionSaleComponentsReport_Print(
            CollectionSaleComponentsSM sm,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var collectionComponentsBusiness = new CollectionComponentsBusiness(uow);

                var canUseAllBranches = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!canUseAllBranches)
                {
                    sm.BranchId = uow.BranchId;
                }

                bool isArabic = langIndex != 1;
                var data = await collectionComponentsBusiness.GetCollectionSaleComponentsReportAsync(sm, search, sortingDto, isArabic);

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