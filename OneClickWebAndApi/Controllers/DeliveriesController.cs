using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class DeliveriesController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1, string search = "", int? noFrom = null, int? noTo = null, string phone = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var deliveryBusiness = new DeliveryBusiness(uow);

        //        var sm = new DeliverSM
        //        {
        //            NoFrom = noFrom,
        //            NoTo = noTo,
        //            Phone = phone
        //        };

        //        var result = await deliveryBusiness.GetAllAsync(dto, sm);

        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Cast<DeliveryVM>().Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                x.DeliverName,
        //                x.Phone1,
        //                x.Phone2,
        //                x.Address,
        //                BirthDate = !string.IsNullOrWhiteSpace(x.BirthDate) ? Convert.ToDateTime(x.BirthDate).ToString("dd-MM-yyyy") : "",
        //                x.Available,
        //                x.Default,
        //                x.IdNumber,
        //                x.WarrantyIdNumber,
        //                x.Image,
        //                x.IdImage,
        //                x.BranchName
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [PermissionFilterAttribute(74)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", int? noFrom = null, int? noTo = null, string phone = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var sm = new DeliverSM
                {
                    NoFrom = noFrom,
                    NoTo = noTo,
                    Phone = phone
                };
                var deliveryBusiness = new DeliveryBusiness(uow);
                var result = await deliveryBusiness.GetAllAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DeliveryVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data.Cast<DeliveryVM>().Select(x => new
                        {
                            x.Id,
                            x.No,
                            x.DeliverName,
                            x.Phone1,
                            x.Phone2,
                            x.Address,
                            BirthDate = !string.IsNullOrWhiteSpace(x.BirthDate) ? Convert.ToDateTime(x.BirthDate).ToString("dd-MM-yyyy") : "",
                            x.Available,
                            x.Default,
                            x.IdNumber,
                            x.WarrantyIdNumber,
                            x.Image,
                            x.IdImage,
                            x.BranchName
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.Phone = phone;
                ViewBag.NoFrom = noFrom;
                ViewBag.NoTo = noTo;

                return View(result);
            }
        }

        [PermissionFilterAttribute(76)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryBusiness = new DeliveryBusiness(uow);
                    var result = await deliveryBusiness.DeleteAsync(id);
                    TempData["Deleted"] = Messages.DeletedSuccessfully;

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SetAvailableByDeliveryId(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryBusiness = new DeliveryBusiness(uow);
                    await deliveryBusiness.SetAvailableByDeliveryId(id);

                    return Json(new { success = true, message = Messages.AssignedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(75)]
        [HttpPost]
        public async Task<JsonResult> SetAllAvailable()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryBusiness = new DeliveryBusiness(uow);
                    await deliveryBusiness.SetAllAvailable();

                    return Json(new { success = true, message = Messages.AssignedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(75)]
        [HttpPost]
        public async Task<JsonResult> SetAllNonAvailable()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryBusiness = new DeliveryBusiness(uow);
                    await deliveryBusiness.SetAllNonAvailable();

                    return Json(new { success = true, message = Messages.UnassignedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(75)]
        [HttpGet]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            var deliveryVM = new DeliveryVM();
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryBusiness = new DeliveryBusiness(uow);

                    if (!string.IsNullOrEmpty(id))
                    {
                        var model = await deliveryBusiness.GetByIdAsync(id);
                        deliveryVM = new DeliveryVM()
                        {
                            Id = model.Id,
                            No = model.No,
                            DeliverName = model.DeliverName,
                            Phone1 = model.Phone1,
                            Phone2 = model.Phone2,
                            Address = model.Address,
                            BirthDate = model.BirthDate,
                            Available = model.Available,
                            Default = model.Default
                        };
                        ViewBag.IdNumber = model.IdNumber;
                        ViewBag.WarrantyIdNumber = model.WarrantyIdNumber;
                    }
                    return PartialView("_DeliveryForm", deliveryVM);
                }
                catch (Exception ex)
                {
                    return PartialView("_DeliveryForm", deliveryVM);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(DeliveryDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var deliveryBusiness = new DeliveryBusiness(uow);
                    var result = await deliveryBusiness.AddEditDeliverymanAsync(dto);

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