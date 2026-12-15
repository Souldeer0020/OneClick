using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickData.ModelsMenue;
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
    public class ItemCycleController : Controller
    {
        [HttpGet]
        public JsonResult GetBarcodeProductsSuggestions(string term, int take = 10)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var barcodes = dropDownBusiness.GetBarcodeProductsSuggestions(term, take);

                return Json(barcodes, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetProductIdByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);

            barcode = barcode.Trim();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var item = await uow.db.tbl_product
                    .FirstOrDefaultAsync(c => c.SysK == uow.SysK &&
                                         c.IsDeleted != true &&
                                         c.Barcode == barcode);
                if (item != null)
                {
                    return Json(new { success = true, itemId = item.Id }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetBarcodeByProductId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            itemId = itemId.Trim();
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var item = await uow.db.tbl_product
                    .FirstOrDefaultAsync(c => c.SysK == uow.SysK &&
                                         c.IsDeleted != true &&
                                         c.Id == itemId);
                if (item != null && !string.IsNullOrEmpty(item.Barcode))
                {
                    return Json(new { success = true, barcode = item.Barcode }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: ItemCycle
        [HttpGet]
        [PermissionFilterAttribute(272)]
        public ActionResult Index(
            string itemId, string barcode, string storeId = null, DateTime? fromDate = null, DateTime? toDate = null,
            int pageIndex = 1,
            string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(), "Id", "Name");
                ViewBag.DateFrom = fromDate?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = toDate?.ToString("yyyy-MM-dd");
                ViewBag.ItemId = itemId;
                ViewBag.GetAllProducts = new SelectList(dropDownBusiness.LoadAllProducts(), "Id", "Name");
                ViewBag.ShowSearch = false;
                try
                {
                    var dto = new PaginationDTO
                    {
                        Page = pageIndex,
                        Search = search?.Trim()
                    };

                    itemId = itemId?.Trim();
                    barcode = barcode?.Trim();
                    storeId = storeId == null
                        ? uow.db.tbl_stores.FirstOrDefault(u => u.IsDeleted != true && u.SysK == uow.SysK)?.Id
                        : storeId.Trim();

                    ViewBag.StoreId = storeId;

                    var storeBusiness = new OneClickBusiness.MenuhatBusiness.ItemCycleBusiness(CS);
                    var itemCycle = storeBusiness.GetItemCycle(
                        itemId,
                        barcode,
                        uow.SysK,
                        string.IsNullOrEmpty(storeId) ? null : storeId,
                        fromDate,
                        toDate
                    );

                    if (itemCycle?.ItemInfo != null)
                    {
                        ViewBag.Barcode = itemCycle.ItemInfo.ItemBarcode;
                        ViewBag.ItemName = itemCycle.ItemInfo.ItemName;
                        ViewBag.CategoryName = itemCycle.ItemInfo.CategoryName;
                        ViewBag.UnitName = itemCycle.ItemInfo.UnitName;
                        ViewBag.SalePrice = itemCycle.ItemInfo.SalePrice;
                        ViewBag.PurchasePrice = itemCycle.ItemInfo.PurchasePrice;
                        ViewBag.GainPercent = itemCycle.ItemInfo.GainPercent;
                    }

                    return View(itemCycle);
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = ex.Message;
                    return View(new ItemCycleVM());
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}