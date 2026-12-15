using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ComponentCategoriesController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1, string search = "")
        //{
        //    try
        //    {
        //        using (var uow = UnitOfWorkHelper.Create(this))
        //        {
        //            var componentCategoryBusiness = new ComponentCategoryBusiness(uow);

        //            var dto = new PaginationDTO
        //            {
        //                Page = pageIndex,
        //                Search = search?.Trim()
        //            };

        //            var result = await componentCategoryBusiness.GetAllAsync(dto);

        //            return Json(new
        //            {
        //                success = true,
        //                data = result.Data,
        //                totalCount = result.TotalCounts,
        //                page = result.PageNumber,
        //                pageSize = result.PageSize,
        //                totalPages = result.TotalPages
        //            }, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [PermissionFilterAttribute(242)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var componentCategoryBusiness = new ComponentCategoryBusiness(uow);
                    var dto = new PaginationDTO
                    {
                        Page = pageIndex,
                        Search = search?.Trim()
                    };
                    var result = await componentCategoryBusiness.GetAllAsync(dto, sortingDto);

                    if (result == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, data = new List<ComponentCategoryVM>() }, JsonRequestBehavior.AllowGet);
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
            catch (Exception ex)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
                return View(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(244)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var componentCategoryBusiness = new ComponentCategoryBusiness(uow);
                    var result = await componentCategoryBusiness.DeleteAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(243)]
        [HttpGet]
        public async Task<ActionResult> UnitForm(string id = null)
        {

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var componentCategoryBusiness = new ComponentCategoryBusiness(uow);
                var model = new ComponentCategoryVM();
                if (!string.IsNullOrEmpty(id))
                {
                    model = await componentCategoryBusiness.GetByIdAsync(id);
                }
                return PartialView("_ComponentCategoryForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(string Id, ComponentCategoryDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var componentCategoryBusiness = new ComponentCategoryBusiness(uow);

                    var result = string.IsNullOrWhiteSpace(Id)
                        ? await componentCategoryBusiness.AddEditAsync(dto)
                        : await componentCategoryBusiness.AddEditAsync(dto, Id);

                    var message = string.IsNullOrWhiteSpace(Id)
                        ? Messages.AddedSuccessfully
                        : Messages.UpdatedSuccessfully;

                    return Json(new { success = true, message = message, reloadTable = true });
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