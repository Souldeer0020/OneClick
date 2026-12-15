using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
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

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class CollectionSalesProductsController : Controller
    {
        [HttpGet]
        [PermissionFilterAttribute(6)]
        public async Task<ActionResult> Index(CollectionSaleProductsSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var collectionProductsBusiness = new CollectionProductsBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var allStores = dropDownBusiness.LoadStores().ToList();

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

                ViewBag.StoreId = sm.StoreId;
                ViewBag.GetAllStores = new SelectList(allStores, "Id", "Name", sm.StoreId);

                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.SessionDate = sm.SessionDate;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.CategoryId = sm.CategoryId;
                ViewBag.MenuId = sm.MenuId;
                ViewBag.CaptainId = sm.CaptainId;
                ViewBag.BillType = sm.BillType;

                ViewBag.AllSessions = new SelectList(dropDownBusiness.LoadAllSessions(), "Id", "Name");
                ViewBag.AllCaptains = new SelectList(dropDownBusiness.LoadAllCaptains(), "Id", "Name");
                ViewBag.AllMenus = new SelectList(dropDownBusiness.LoadItemMenues(), "Id", "Name");
                ViewBag.GetAllCategory = new SelectList(dropDownBusiness.LoadCategories(), "Id", "Name");

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await collectionProductsBusiness.GetCollectionSaleProducts(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<CollectionProductsVM>(), summary = new CollectionProductsSummary() }, JsonRequestBehavior.AllowGet);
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