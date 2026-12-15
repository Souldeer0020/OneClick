using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class HallsController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int? BranchId, int pageIndex = 1,  string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var tableCategoriesBusiness = new TableCategoriesBusiness(uow);
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };
        //        var result = await tableCategoriesBusiness.GetAllAsync(dto, BranchId);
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

        [PermissionFilterAttribute(247)]
        [HttpGet]
        public async Task<ActionResult> Index(int? BranchId = null, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var tableCategoriesBusiness = new TableCategoriesBusiness(uow);

                var dto = new PaginationDTO { Page = pageIndex, Search = search?.Trim() };

                var result = await tableCategoriesBusiness.GetAllAsync(dto, BranchId, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<TableCategoriesVM>() }, JsonRequestBehavior.AllowGet);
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

                var allBranches = dropDownBusiness.LoadBranches();
                ViewBag.Branches = allBranches;
                ViewBag.BranchId = BranchId;

                return View(result);
            }
        }

        [PermissionFilterAttribute(249)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var tableCategoriesBusiness = new TableCategoriesBusiness(uow);
                    await tableCategoriesBusiness.DeleteAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(248)]
        [HttpGet]
        public async Task<ActionResult> HallForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new TableCategoriesVM();
                try
                {
                    var tableCategoriesBusiness = new TableCategoriesBusiness(uow);
                    var dropDownBusiness = new DropDownBusiness(uow);

                    string selectedBranchId = null;

                    if (!string.IsNullOrEmpty(id))
                    {
                        model = await tableCategoriesBusiness.GetByIdAsync(id);

                        selectedBranchId = await uow.db.TablesCategories
                            .Where(p => p.Id == id && p.IsDeleted != true && p.SysK == uow.SysK)
                            .Select(p => p.BranchId.ToString())
                            .FirstOrDefaultAsync();
                    }

                    var allBranches = dropDownBusiness.LoadBranches();

                    if (string.IsNullOrEmpty(selectedBranchId) && allBranches?.Any() == true)
                        selectedBranchId = allBranches.FirstOrDefault()?.Id.ToString();

                    ViewBag.Branches = allBranches;
                    ViewBag.SelectedBranchId = selectedBranchId;
                    ViewBag.Halls = dropDownBusiness.LoadAllHalls();

                    return PartialView("_HallForm", model);
                }
                catch (Exception ex)
                {
                    return PartialView("_HallForm", model);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveHall(string Id, TablesCategoryDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    ViewBag.Branches = dropDownBusiness.LoadBranches();
                    ViewBag.Halls = dropDownBusiness.LoadAllHalls();

                    var tableCategoriesBusiness = new TableCategoriesBusiness(uow);
                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        var result = await tableCategoriesBusiness.AddEditTablesCategoryAsync(dto, false);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await tableCategoriesBusiness.AddEditTablesCategoryAsync(dto, true);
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