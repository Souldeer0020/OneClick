using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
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
    public class InventoryManagerController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(InventorySettlementSM sm, string productName = "", string type = "",
             int pageIndex = 1,  string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);
                var result = await inventorySettlementBusiness.GetInventorySettlement(dto, sm);

                return Json(new
                {
                    success = true,
                    data = result.Data,
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages,
                    productName = productName,
                    type = type
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(20)]
        public async Task<ActionResult> Index(InventorySettlementSM sm, string productName = "", string type = "", int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);
                var result = await inventorySettlementBusiness.GetInventorySettlement(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<InventorySettlementVM>() }, JsonRequestBehavior.AllowGet);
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
                        productName = productName,
                        type = type
                    }, JsonRequestBehavior.AllowGet);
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

                var stores = sm.BranchId.HasValue
                    ? dropDownBusiness.LoadStores(sm.BranchId.Value)
                    : dropDownBusiness.LoadStores();

                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(), "Id", "Name", sm.CashierId);
                ViewBag.ProductName = productName;
                ViewBag.Type = type;
                ViewBag.CashierId = sm.CashierId;
                ViewBag.StoreId = sm.StoreId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(88)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var inventoryBusiness = new InventoryBusiness(uow);
                    await inventoryBusiness.DeleteInventoryAdjustmentAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(92)]
        public ActionResult InventoryManagerForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(), "Id", "Name");

                var model = new InventoryAdjustmentDTO();
                ViewBag.StoreId = model.StoreId;
                return PartialView("_InventorySettlementForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveInventoryManagerForm(InventoryAdjustmentDto dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var inventorySettlementBusiness = new InventoryBusiness(uow);

                    await inventorySettlementBusiness.AddInventoryAdjustmentAsync(dto);
                    return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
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