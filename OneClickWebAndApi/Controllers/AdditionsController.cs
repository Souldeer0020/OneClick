using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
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
    public class AdditionsController : Controller
    {
        [PermissionFilterAttribute(236)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", bool? isBasic = null, SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var _additionsBusiness = new AdditionsBusiness(uow);
                var result = await _additionsBusiness.GetAllAsync(dto, isBasic, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<AdditionVM>() }, JsonRequestBehavior.AllowGet);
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


        [PermissionFilterAttribute(238)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var additionsBusiness = new AdditionsBusiness(uow);

                    await additionsBusiness.DeleteAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(237)]
        [HttpGet]
        public async Task<ActionResult> AdditionsForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var additionBusiness = new AdditionsBusiness(uow);
                AdditionVM model = new AdditionVM();
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllAdditions = dropDownBusiness
                                        .LoadAdditions()
                                        .Where(x => x.Id != id)
                                        .ToList();

                if (!string.IsNullOrEmpty(id))
                {
                    var parentModel = await additionBusiness.GetByIdAsync(id);
                    if (parentModel != null)
                    {
                        model = new AdditionVM
                        {
                            Id = parentModel.Id,
                            No = parentModel.No,
                            Name = parentModel.Name,
                            Price = parentModel.Price,
                            IsBasic = parentModel.IsBasic
                        };

                        var parentNames = new List<string>();
                        var parentIds = new List<string>();

                        if (parentModel.ParentIds != null && parentModel.ParentIds.Any())
                        {
                            foreach (var parentId in parentModel.ParentIds)
                            {
                                var parentAddition = await additionBusiness.GetByIdAsync(parentId);
                                if (parentAddition != null && !string.IsNullOrEmpty(parentAddition.Name))
                                {
                                    parentNames.Add(parentAddition.Name);
                                    parentIds.Add(parentId);
                                }
                            }
                        }

                        ViewBag.ParentNames = parentNames;
                        ViewBag.ParentIds = parentIds;
                    }
                }
                else
                {
                    ViewBag.ParentNames = new List<string>();
                    ViewBag.ParentIds = new List<string>();
                }

                return PartialView("_AdditionsForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveAddition()
        {
            try
            {
                var id = Request.Form["Id"];
                var name = Request.Form["Name"];
                var priceStr = Request.Form["Price"];
                var isMainUnitStr = Request.Form["IsMainUnit"];
                var imagePath = Request.Form["ImagePath"];
                var addtionIdsStr = Request.Form["AddtionIds"];

                var dto = new AddtionDTO
                {
                    Id = id,
                    Name = name?.Trim(),
                    Price = decimal.TryParse(priceStr, out decimal price) ? price : 0,
                    ImagePath = imagePath,
                    AddtionIds = string.IsNullOrEmpty(addtionIdsStr) ? new List<string>() :
                    System.Text.Json.JsonSerializer.Deserialize<List<string>>(addtionIdsStr) ?? new List<string>()
                };

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var additionsBusiness = new AdditionsBusiness(uow);
                    if (string.IsNullOrWhiteSpace(id))
                    {
                        var result = await additionsBusiness.AddEditAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await additionsBusiness.AddEditAsync(dto);
                        return Json(new { success = true, message = Messages.UpdatedSuccessfully, reloadTable = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetAdditionsDropdown(string excludeId = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var list = dropDownBusiness
                    .LoadAdditions()
                    .Where(x => string.IsNullOrEmpty(excludeId) || x.Id != excludeId)
                    .Select(x => new { Id = x.Id, Name = x.Name })
                    .ToList();

                return Json(list, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}