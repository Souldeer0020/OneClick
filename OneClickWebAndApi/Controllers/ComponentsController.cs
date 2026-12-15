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
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ComponentsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(
            int pageIndex = 1,
            string search = "",
            string CategoryId = null,
            decimal? PriceFrom = null,
            decimal? PriceTo = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var sm = new ComponentSM
                {
                    CategoryId = CategoryId,
                    PriceFrom = PriceFrom,
                    PriceTo = PriceTo
                };

                var componentBusiness = new ComponentBusiness(uow);
                var result = await componentBusiness.GetAllAsync(dto, sm);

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
        }

        [PermissionFilterAttribute(61)]
        [HttpGet]
        public async Task<ActionResult> Index(
     int pageIndex = 1,
     string search = "",
     string CategoryId = null,
     decimal? PriceFrom = null,
     decimal? PriceTo = null,
     SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO { Page = pageIndex, Search = search?.Trim() };

                var sm = new ComponentSM
                {
                    CategoryId = CategoryId,
                    PriceFrom = PriceFrom,
                    PriceTo = PriceTo
                };

                var componentBusiness = new ComponentBusiness(uow);
                var result = await componentBusiness.GetAllAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ComponentVM>() }, JsonRequestBehavior.AllowGet);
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

                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.Categories = dropDownBusiness.LoadComponentCategories();

                ViewBag.CategoryId = CategoryId;
                ViewBag.PriceFrom = PriceFrom;
                ViewBag.PriceTo = PriceTo;

                return View(result);
            }
        }

        [PermissionFilterAttribute(63)]
        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var componentBusiness = new ComponentBusiness(uow);
                    var result = await componentBusiness.DeleteAsync(id);
                    TempData["Deleted"] = Messages.DeletedSuccessfully;

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(62)]
        [HttpGet]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                    var componentBusiness = new ComponentBusiness(uow);
                    var dropDownBusiness = new DropDownBusiness(uow);
                    var model = new ComponentVM();

                    if (!string.IsNullOrEmpty(id))
                    {
                        model = await componentBusiness.GetByIdAsync(id);
                        var comp = uow.db.tbl_component.FirstOrDefault(c => c.Id == id && c.SysK == uow.SysK && c.IsDeleted != true);
                        if (comp != null)
                        {
                            ViewBag.Category = comp.CategoryId;
                            ViewBag.unit = comp.UnitId;
                        }
                    }

                    ViewBag.allUnits = dropDownBusiness.LoadAllUnitsAsync();
                    ViewBag.allStores = dropDownBusiness.LoadStores();
                    ViewBag.allComponentCategory = dropDownBusiness.LoadComponentCategories();

                    return PartialView("_Component", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(string Id, ComponentDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var componentBusiness = new ComponentBusiness(uow);
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        var result = await componentBusiness.AddEditComponentAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await componentBusiness.AddEditComponentAsync(dto, Id);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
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