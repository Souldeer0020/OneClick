using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class DeliveryAreasController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1,  string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var deliveryAreaCostsBusiness = new DeliveryAreaCostsBusiness(uow);
        //        var result = await deliveryAreaCostsBusiness.GetAllAsync(dto);

        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data,
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [PermissionFilterAttribute(253)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var deliveryAreaCostsBusiness = new DeliveryAreaCostsBusiness(uow);
                var result = await deliveryAreaCostsBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DeliveryAreaCostVM>() }, JsonRequestBehavior.AllowGet);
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
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }
        [HttpPost]
        [PermissionFilterAttribute(255)]
        public async Task<JsonResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryAreaCostsBusiness = new DeliveryAreaCostsBusiness(uow);
                    var result = await deliveryAreaCostsBusiness.DeleteDeliveryAreaAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(254)]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new DeliveryAreaCostVM();
                try
                {
                    var deliveryAreaCostsBusiness = new DeliveryAreaCostsBusiness(uow);
                    if (!string.IsNullOrEmpty(id))
                    {
                        model = await deliveryAreaCostsBusiness.GetByIdAsync(id);
                    }
                    return PartialView("_DelieryAreaForm", model);
                }
                catch (Exception ex)
                {
                    return PartialView("_DelieryAreaForm", model);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(DeliveryAreaCostDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryAreaCostsBusiness = new DeliveryAreaCostsBusiness(uow);
                    await deliveryAreaCostsBusiness.AddEditDeliveryAreaAsync(dto);

                    var message = string.IsNullOrWhiteSpace(dto.Id)
                        ? Messages.AddedSuccessfully
                        : Messages.UpdatedSuccessfully;

                    return Json(new { success = true, message = message, reloadTable = true });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}