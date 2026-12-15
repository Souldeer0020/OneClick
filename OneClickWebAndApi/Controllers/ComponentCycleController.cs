using OneClickBusiness.Base;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickBusiness.Business;
using OneClickData.ModelsMenue;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System.Data.Entity;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ComponentCycleController : Controller
    {
        [HttpGet]
        public JsonResult GetBarcodeComponentsSuggestions(string term, int take = 10)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var barcodes = dropDownBusiness.GetBarcodeComponentsSuggestions(term, take);

                return Json(barcodes, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetComponentIdByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            barcode = barcode.Trim();
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var component = await uow.db.tbl_component
                    .FirstOrDefaultAsync(c => c.SysK == uow.SysK &&
                                         c.IsDeleted != true &&
                                         c.Barcode == barcode);

                if (component != null)
                {
                    return Json(new { success = true, componentId = component.Id }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetBarcodeByComponentId(string componentId)
        {
            if (string.IsNullOrWhiteSpace(componentId))
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            componentId = componentId.Trim();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var component = await uow.db.tbl_component
                    .FirstOrDefaultAsync(c => c.SysK == uow.SysK &&
                                         c.IsDeleted != true &&
                                         c.Id == componentId);

                if (component != null && !string.IsNullOrEmpty(component.Barcode))
                {
                    return Json(new { success = true, barcode = component.Barcode }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: ComponentCycle
        [HttpGet]
        [PermissionFilterAttribute(271)]
        public ActionResult Index(
            string componentId, string barcode, string storeId = null, DateTime? fromDate = null, DateTime? toDate = null,
            int pageIndex = 1,
            string search = "")
        {
            string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();
            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(), "Id", "Name");
                ViewBag.DateFrom = fromDate?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = toDate?.ToString("yyyy-MM-dd");
                ViewBag.ComponentId = componentId;
                ViewBag.GetAllComponents = new SelectList(dropDownBusiness.LoadComponents(), "Id", "Name");
                ViewBag.ShowSearch = false;

                try
                {
                    var dto = new PaginationDTO
                    {
                        Page = pageIndex,
                        Search = search?.Trim()
                    };

                    componentId = componentId?.Trim();
                    barcode = barcode?.Trim();
                    storeId = storeId == null
                        ? uow.db.tbl_stores.FirstOrDefault(u => u.IsDeleted != true && u.SysK == uow.SysK)?.Id
                        : storeId.Trim();

                    ViewBag.StoreId = storeId;

                    var storeBusiness = new OneClickBusiness.MenuhatBusiness.ComponentCycleBusiness(CS);
                    var itemCycle = storeBusiness.GetComponentCycle(
                        componentId,
                        barcode,
                        uow.SysK,
                        string.IsNullOrEmpty(storeId) ? null : storeId,
                        fromDate,
                        toDate
                    );

                    if (itemCycle?.ItemInfo != null)
                    {
                        ViewBag.Barcode = itemCycle.ItemInfo.Barcode;
                        ViewBag.ItemName = itemCycle.ItemInfo.Name;
                        ViewBag.CategoryName = itemCycle.ItemInfo.CategoryName;
                        ViewBag.UnitName = itemCycle.ItemInfo.UnitName;
                        ViewBag.SalePrice = itemCycle.ItemInfo.SalePrice;
                        ViewBag.PurchasePrice = itemCycle.ItemInfo.PurchasePrice;
                    }

                    return View(itemCycle);
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = ex.Message;
                    return View(new ComponentCycleVM());
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}