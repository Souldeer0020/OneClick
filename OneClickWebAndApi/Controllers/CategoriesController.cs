using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData;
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
    public class CategoriesController : Controller
    {
       

        [PermissionFilterAttribute(58)]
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

                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var categoryBusiness = new CategoryBusiness(uow);
                var settings = await machineSettingBusiness.GetSettings();

                ViewBag.OffersCategoryId = settings?.Company?.DefaultCategoryId?.ToString();

                var result = await categoryBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<CategoryVM>() }, JsonRequestBehavior.AllowGet);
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

        [PermissionFilterAttribute(60)]
        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var categoryBusiness = new CategoryBusiness(uow);
                    var result = await categoryBusiness.DeleteAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(234)]
        [HttpPost]
        public async Task<ActionResult> SetAdditionCategory(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var categoryBusiness = new CategoryBusiness(uow);
                var settings = await machineSettingBusiness.GetSettings();

                if (settings?.Company?.DefaultCategoryId?.ToString() == id)
                {
                    return Json(new { success = false, message = Messages.InvalidAddOnsSectionForOffers });
                }

                var result = await categoryBusiness.AssignAdditionCategory(id);
                return Json(new { success = true, message = Messages.AssignedSuccessfully, reloadTable = true });
            }
        }

        [PermissionFilterAttribute(235)]
        [HttpPost]
        public async Task<ActionResult> ClearAdditionCategories()
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {

                    var _categoryBusiness = new CategoryBusiness(uow);

                    var result = await _categoryBusiness.UnassignAllAdditionCategories();

                    return Json(new { success = true, message = Messages.CategoryAddonDisabled });

                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(59)]
        [HttpGet]
        public async Task<ActionResult> CategoryForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var categoryBusiness = new CategoryBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var model = new CategoryVM();

                var parentList = dropDownBusiness.LoadItemMenues();

                ViewBag.ParentCategory = parentList;

                if (!string.IsNullOrEmpty(id))
                {
                    model = await categoryBusiness.GetById(id);
                }
                else
                {
                    var firstMenu = parentList?.FirstOrDefault();

                    model = new CategoryVM
                    {
                        MenuId = firstMenu?.Id  
                    };
                }

                return PartialView("_CategoryForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveCategory(string Id, CategoryDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var categoryBusiness = new CategoryBusiness(uow);
                    var result = string.IsNullOrWhiteSpace(Id)
                        ? await categoryBusiness.AddEditAsync(dto)
                        : await categoryBusiness.AddEditAsync(dto, Id);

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