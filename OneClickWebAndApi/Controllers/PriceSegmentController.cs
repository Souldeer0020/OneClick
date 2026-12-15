using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class PriceSegmentController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> GetProductUnits(string productId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var units = await dropDownBusiness.GetItemUnitsAsync(null, productId);

                    return Json(units, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        public ActionResult Index()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.AllProduct = dropDownBusiness.LoadAllProducts();
                ViewBag.AllUnits = dropDownBusiness.LoadAllUnitsAsync();

                ViewBag.ShowSearch = false;
                return View();
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(256)]
        public async Task<ActionResult> Create(string ProductId, List<ProductPriceSegmentDTO> dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var productsPriceSegmentBusiness = new ProductsPriceSegmentBusiness(uow);
                    await productsPriceSegmentBusiness.AddEditProductPriceSegmentsAsync(ProductId, dto);
                    return Json(new { success = true, message = Messages.AddedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetPriceSegmentById(string _ProductId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var result = await uow.db.tbl_productsPriceSegment.Where(p => p.SysK == uow.SysK && p.IsDeleted != true && p.ProductId == _ProductId)
                        .Select(x => new
                        {
                            x.Id,
                            ProductName = x.tbl_product.Name,
                            UnitName = x.tbl_units.Name,
                            x.MinQ,
                            x.MaxQ,
                            x.Price,
                            UnitId = x.UnitId
                        }).ToListAsync();
                    return Json(new { success = true, result = result }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }
}