using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickBusiness.VM;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class CollectionPurchasesProductsController : Controller
    {

        [HttpGet]
        [PermissionFilterAttribute(15)]
        public async Task<ActionResult> GetStoresByBranch(int? branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                if (!hasUseAllBranchesPermission)
                {
                    branchId = uow.BranchId;
                }

                var stores = dropDownBusiness.LoadStores(branchId)
                    .Select(s => new
                    {
                        Value = s.Id,
                        Text = s.Name
                    })
                    .ToList();

                return Json(stores, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(15)]
        [HttpGet]
        public async Task<ActionResult> Index(CollectionPurchaseProductsSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var collectionProductsBusiness = new CollectionProductsBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                var currentBranchId = uow.BranchId;

                if (!hasUseAllBranchesPermission || !sm.BranchId.HasValue)
                {
                    sm.BranchId = currentBranchId;
                }

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = sm.BranchId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.SessionDate = sm.SessionDate;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.CategoryId = sm.CategoryId;
                ViewBag.MenuId = sm.MenuId;

                var branches = hasUseAllBranchesPermission
                    ? dropDownBusiness.LoadBranches()
                    : dropDownBusiness.LoadBranches(currentBranchId);

                ViewBag.Branches = new SelectList(branches, "Id", "Name", sm.BranchId);

                var allStores = dropDownBusiness.LoadStores(sm.BranchId.Value).ToList();

                if (string.IsNullOrEmpty(sm.StoreId) ||
                    sm.StoreId == "0" ||
                    !allStores.Any(s => s.Id.ToString() == sm.StoreId))
                {
                    sm.StoreId = null;
                }

                ViewBag.GetAllStores = new SelectList(
                    allStores,
                    "Id",
                    "Name",
                    sm.StoreId
                );
                ViewBag.StoreId = sm.StoreId;

                ViewBag.AllSessions = new SelectList(dropDownBusiness.LoadAllSessions(), "Id", "Name");
                ViewBag.AllMenus = new SelectList(dropDownBusiness.LoadItemMenues(), "Id", "Name");
                ViewBag.GetAllCategory = new SelectList(dropDownBusiness.LoadCategories(), "Id", "Name");

                var result = await collectionProductsBusiness.GetCollectionPurchaseProducts(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new
                        {
                            success = false,
                            data = new List<CollectionPurchaseProductsVM>(),
                            summary = new CollectionProductsSummary()
                        }, JsonRequestBehavior.AllowGet);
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

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}