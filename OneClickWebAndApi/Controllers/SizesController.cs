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
    public class SizesController : Controller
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

        //        var sizeBusiness = new SizeBusiness(uow);
        //        var result = await sizeBusiness.GetAllAsync(dto);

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
        [PermissionFilterAttribute(250)]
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

                var sizeBusiness = new SizeBusiness(uow);
                var result = await sizeBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<SizeVM>() }, JsonRequestBehavior.AllowGet);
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
        [PermissionFilterAttribute(252)]
        public async Task<ActionResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var sizeBusiness = new SizeBusiness(uow);
                    var result = await sizeBusiness.DeleteSizeAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(251)]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new SizeVM();
                try
                {
                    var sizeBusiness = new SizeBusiness(uow);

                    if (!string.IsNullOrEmpty(id))
                    {
                        model = await sizeBusiness.GetByIdAsync(id);
                    }
                    return PartialView("_SizesForm", model);
                }
                catch (Exception ex)
                {
                    return PartialView("_SizesForm", model);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(SizesDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var sizeBusiness = new SizeBusiness(uow);

                    var result = await sizeBusiness.AddEditSizeAsync(dto);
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