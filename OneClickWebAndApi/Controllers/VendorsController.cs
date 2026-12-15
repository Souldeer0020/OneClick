using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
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
    public class VendorsController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(VendorSM sm, int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var vendorBusiness = new VendorBusiness(uow);
        //        var result = await vendorBusiness.GetAllAsync(dto, sm);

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

        [HttpGet]
        [PermissionFilterAttribute(27)]
        public async Task<ActionResult> Index(VendorSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.NoFrom = sm?.FromNum;
                ViewBag.NoTo = sm?.ToNum;
                ViewBag.Phone = sm?.Phone;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var vendorBusiness = new VendorBusiness(uow);
                var result = await vendorBusiness.GetAllAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<VendorVM>() }, JsonRequestBehavior.AllowGet);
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
        [PermissionFilterAttribute(43)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var vendorBusiness = new VendorBusiness(uow);
                    await vendorBusiness.DeleteVendorAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(26)]
        public async Task<ActionResult> VendorsForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var vendorsBusiness = new VendorBusiness(uow);
                var model = new VendorDTO
                {
                    BranchId = user.BranchId
                };

                if (!string.IsNullOrEmpty(id))
                {
                    var vendor = await vendorsBusiness.GetVendorByIdAsync(id);
                    if (vendor != null)
                    {
                        model = new VendorDTO
                        {
                            Id = vendor.Id,
                            Name = vendor.Name,
                            Phone = vendor.Phone,
                            Address = vendor.Address,
                            OpenBalance = vendor.OpenBalance ?? 0,
                            VendorNo = vendor.No ?? 0,
                            BranchId = user.BranchId,
                            TradeNo = vendor.TradeNo,
                            Resident = vendor.Resident,
                            Notes = vendor.Notes,
                        };
                    }
                }

                return PartialView("_VendorForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveVendorForm(VendorDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var clientsBusiness = new ClientsBusiness(uow);
                    var vendorsBusiness = new VendorBusiness(uow);

                    if (string.IsNullOrWhiteSpace(dto.Id))
                    {
                        dto.VendorNo = await clientsBusiness.GetClientNoAsync();
                        await vendorsBusiness.AddEditVendorAsync(dto);

                        return Json(new
                        {
                            success = true,
                            message = Messages.AddedSuccessfully,
                            reloadTable = true
                        });
                    }
                    else
                    {
                        await vendorsBusiness.AddEditVendorAsync(dto);

                        return Json(new
                        {
                            success = true,
                            message = Messages.UpdatedSuccessfully,
                            reloadTable = true
                        });
                    }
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