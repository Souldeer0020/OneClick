using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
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
    public class UnitsController : Controller
    {
        [PermissionFilterAttribute(67)]
        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1, string Search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = Search?.Trim()
                };

                UnitBusiness _unitBusiness = new UnitBusiness(uow);
                var result = await _unitBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, Data = new List<UnitVM>() }, JsonRequestBehavior.AllowGet);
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

        [HttpGet]
        public JsonResult GetAllUnits()
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var query = uow.db.tbl_units.Where(u => u.IsDeleted != true && u.SysK == uow.SysK);
                    var units = from u in query
                                join parent in query on u.ParentUnitId equals parent.Id into parentJoin
                                from parent in parentJoin.DefaultIfEmpty()
                                orderby u.CreatedDate
                                select new UnitVM
                                {
                                    Id = u.Id,
                                    Name = u.Name,
                                    ParentUnitId = u.ParentUnitId,
                                    ParentUnitName = parent != null ? parent.Name : "---",
                                    IsMainUnit = u.IsMainUnit,
                                    QuantityFromParent = u.QuantityFromParent ?? 1,
                                };

                    return Json(new { success = true, data = units }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [PermissionFilterAttribute(69)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var unitBusiness = new UnitBusiness(uow);
                    await unitBusiness.DeleteUnitAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [PermissionFilterAttribute(68)]
        [HttpGet]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            UnitBusiness unitBusiness;
            DropDownBusiness dropDownBusiness;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                unitBusiness = new UnitBusiness(uow);
                dropDownBusiness = new DropDownBusiness(uow);
                UnitVM model = null;

                if (!string.IsNullOrEmpty(id))
                {
                    model = await unitBusiness.GetByIdAsync(id);
                }

                var allUnits = dropDownBusiness.MainUnitsAsync();

                if (model != null)
                {
                    allUnits = allUnits.Where(u => u.Id != model.Id).ToList();
                }

                ViewBag.ParentUnits = allUnits ?? new List<DropDownVM<string>>();

                return PartialView("_UnitForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(string Id, string Name, string ParentUnitId, decimal QuantityFromParent)
        {
            try
            {
                bool isMainUnit = string.IsNullOrWhiteSpace(ParentUnitId);

                var dto = new UnitDTO
                {
                    Name = Name?.Trim(),
                    ParentUnitId = isMainUnit ? null : ParentUnitId,
                    QuantityFromParent = isMainUnit ? 1m : QuantityFromParent
                };

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var unitBusiness = new UnitBusiness(uow);

                    if (string.IsNullOrWhiteSpace(Id))
                    {
                        var result = await unitBusiness.AddEditUnitAsync(dto);
                        return Json(new { success = true, message = Messages.AddedSuccessfully, reloadTable = true });
                    }
                    else
                    {
                        var result = await unitBusiness.AddEditUnitAsync(dto, Id);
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
        public ActionResult GetMainUnits()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var units = dropDownBusiness.MainUnitsAsync();
                return Json(units, JsonRequestBehavior.AllowGet);
            }
        }
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}