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
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class MenusController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search
        //        };

        //        var menuBusiness = new MenuBusiness(uow);

        //        var result = await menuBusiness.GetAllAsync(dto);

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

        [PermissionFilterAttribute(231)]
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

                MenuBusiness _menuBusiness = new MenuBusiness(uow);
                var result = await _menuBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<MenuVM>() }, JsonRequestBehavior.AllowGet);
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

        [PermissionFilterAttribute(233)]
        [HttpPost]
        public async Task<JsonResult> Delete(int id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var menuBusiness = new MenuBusiness(uow);

                    await menuBusiness.DeleteAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(232)]
        [HttpGet]
        public async Task<ActionResult> MenuForm(int? id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var menuBusiness = new MenuBusiness(uow);
                MenuVM model = null;

                if (id != null)
                {
                    model = await menuBusiness.GetByIdAsync((int)id);
                }

                return PartialView("_MenusForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveMenu(MenuDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var menuBusiness = new MenuBusiness(uow);
                    var result = await menuBusiness.AddEditMenuAsync(dto);

                    if (dto.Id == 0)
                    {

                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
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