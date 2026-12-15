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
    public class CategoriesGroupController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var categoryGroupBusiness = new CategoryGroupBusiness(uow);
        //        var result = await categoryGroupBusiness.GetAllAsync(dto);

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

        [PermissionFilterAttribute(239)]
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

                var categoryGroupBusiness = new CategoryGroupBusiness(uow);
                var result = await categoryGroupBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<CategoriesGroupVM>() }, JsonRequestBehavior.AllowGet);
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

        [PermissionFilterAttribute(241)]
        [HttpPost]
        public async Task<ActionResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    CategoryGroupBusiness categoryGroupBusiness = new CategoryGroupBusiness(uow);
                    var result = await categoryGroupBusiness.DeleteAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(240)]
        [HttpGet]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new CategoryGroupVM();
                try
                {
                    var categoryGroupBusiness = new CategoryGroupBusiness(uow);
                    var categoryBusiness = new CategoryBusiness(uow);
                    var dropDownBusiness = new DropDownBusiness(uow);

                    if (!string.IsNullOrEmpty(id))
                    {
                        model = await categoryGroupBusiness.GetByIdAsync(id);
                    }

                    if (model != null && model.CategoryIds != null && model.CategoryIds.Any())
                    {
                        var categoryNames = new List<string>();
                        var categoryIds = new List<string>();

                        foreach (var categoryId in model.CategoryIds)
                        {
                            var category = await categoryBusiness.GetById(categoryId);
                            if (category != null)
                            {
                                categoryNames.Add(category.CategoryName);
                                categoryIds.Add(categoryId);
                            }
                        }

                        ViewBag.ParentNames = categoryNames;
                        ViewBag.ParentIds = categoryIds;
                    }
                    else
                    {
                        ViewBag.ParentNames = new List<string>();
                        ViewBag.ParentIds = new List<string>();
                    }

                    var allCategory = dropDownBusiness.LoadCategories();
                    ViewBag.allCategory = allCategory ?? new List<DropDownVM<string>>();

                    return PartialView("_CategoryGroupForm", model);
                }
                catch (Exception ex)
                {
                    return PartialView("_CategoryGroupForm", model);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(string Id, CategoriesGroupDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    CategoryGroupBusiness categoryGroupBusiness = new CategoryGroupBusiness(uow);

                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        var result = await categoryGroupBusiness.AddEditAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await categoryGroupBusiness.AddEditAsync(dto, Id);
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