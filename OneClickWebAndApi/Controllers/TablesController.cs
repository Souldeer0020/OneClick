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
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class TablesController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(int pageIndex = 1,  string search = "",
        //    int? tableNoFrom = null, int? tableNoTo = null, int? chairNoFrom = null, int? chairNoTo = null,
        //    int? BranchId = null, string HallId = null)
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var dropDownBusiness = new DropDownBusiness(uow);
        //        var tableBusiness = new TableBusiness(uow);
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };
        //        var sm = new TableSM
        //        {
        //            TableNoFrom = tableNoFrom,
        //            TableNoTo = tableNoTo,
        //            ChairNoFrom = chairNoFrom,
        //            ChairNoTo = chairNoTo,
        //            BranchId = BranchId,
        //            HallId = HallId
        //        };
        //        var result = await tableBusiness.GetAllAsync(dto, sm);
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
        [PermissionFilterAttribute(81)]
        [HttpGet]
        public async Task<ActionResult> Index(
                int pageIndex = 1,
                string search = "",
                int? tableNoFrom = null,
                int? tableNoTo = null,
                int? chairNoFrom = null,
                int? chairNoTo = null,
                int? BranchId = null,
                string HallId = null,
                SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var tableBusiness = new TableBusiness(uow);

                var allBranches = dropDownBusiness.LoadBranches();
                if (!BranchId.HasValue && allBranches != null && allBranches.Any())
                    BranchId = allBranches.First().Id;

                var halls = BranchId.HasValue
                            ? dropDownBusiness.LoadTableCategoryBranch(BranchId.Value)
                            : new List<DropDownVM<string>>();

                if (string.IsNullOrEmpty(HallId) && halls != null && halls.Any())
                    HallId = halls.First().Id.ToString();

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var sm = new TableSM
                {
                    TableNoFrom = tableNoFrom,
                    TableNoTo = tableNoTo,
                    ChairNoFrom = chairNoFrom,
                    ChairNoTo = chairNoTo,
                    BranchId = BranchId ?? 0,
                    HallId = HallId
                };

                var result = await tableBusiness.GetAllAsync(dto, sm, sortingDto);

                // 🌟 دعم طلبات الـ AJAX وإرجاع JSON
                if (Request.IsAjaxRequest() || Request["isAjax"] == "true")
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

                ViewBag.Branches = allBranches;
                ViewBag.Halls = halls;
                ViewBag.BranchId = BranchId;
                ViewBag.SelectedBranchId = BranchId;
                ViewBag.SelectedHallId = HallId;
                ViewBag.TableNoFrom = tableNoFrom;
                ViewBag.TableNoTo = tableNoTo;
                ViewBag.ChairNoFrom = chairNoFrom;
                ViewBag.ChairNoTo = chairNoTo;

                return View(result);
            }
        }

        [HttpGet]
        public JsonResult GetHallsByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var halls = dropDownBusiness.LoadTableCategoryBranch(branchId);

                return Json(new { success = true, data = halls }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetNextTableNo(int branchId, string hallId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var tableBusiness = new TableBusiness(uow);
                    int nextNo = await tableBusiness.GetMaxNo(branchId, hallId);

                    return Json(new { success = true, no = nextNo }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }

        [PermissionFilterAttribute(83)]
        [HttpPost]
        public async Task<JsonResult> Delete(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var tableBusiness = new TableBusiness(uow);
                    await tableBusiness.DeleteTableAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
        }

        [PermissionFilterAttribute(82)]
        [HttpGet]
        public async Task<ActionResult> TableForm(string id = null, int BranchId = 0)
        {
            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var model = new TableVM();
                try
                {
                    var tableBusiness = new TableBusiness(uow);
                    var dropDownBusiness = new DropDownBusiness(uow);

                    string selectedBranchId = null;
                    string selectedHallId = null;

                    if (!string.IsNullOrEmpty(id))
                    {
                        model = await tableBusiness.GetByIdAsync(id);

                        var tableData = await uow.db.tbl_Tables
                            .Where(p => p.Id == id && p.SysK == uow.SysK)
                            .Select(p => new { p.BranchId, p.TableCategoryId })
                            .FirstOrDefaultAsync();

                        selectedBranchId = tableData?.BranchId.ToString() ?? "";
                        selectedHallId = tableData?.TableCategoryId ?? "";
                    }
                    else
                    {
                        int targetBranchId = BranchId > 0 ? BranchId : user.BranchId;
                        int maxNo = await tableBusiness.GetMaxNo(targetBranchId, selectedHallId);
                        model.No = maxNo;
                    }

                    var allBranches = dropDownBusiness.LoadBranches();
                    var allHalls = dropDownBusiness.LoadAllHalls();

                    if (string.IsNullOrEmpty(selectedBranchId) && allBranches?.Any() == true)
                        selectedBranchId = allBranches.FirstOrDefault()?.Id.ToString() ?? "";
                    if (string.IsNullOrEmpty(selectedHallId) && allHalls?.Any() == true)
                        selectedHallId = allHalls.FirstOrDefault()?.Id.ToString() ?? "";

                    int branchIdToLoad = int.TryParse(selectedBranchId, out int bId) ? bId : 0;
                    var hallList = (branchIdToLoad > 0)
                        ? dropDownBusiness.LoadTableCategoryBranch(branchIdToLoad)
                        : new List<DropDownVM<string>>();

                    ViewBag.Branches = allBranches;
                    ViewBag.SelectedBranchId = selectedBranchId;
                    ViewBag.Halls = hallList;
                    ViewBag.SelectedHallId = selectedHallId;

                    return PartialView("_TableForm", model);
                }
                catch (Exception ex)
                {
                    return PartialView("_TableForm", model);
                }
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveTable(TableDTO dto)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                try
                {
                    var dropDownBusiness = new DropDownBusiness(uow);
                    ViewBag.Branches = dropDownBusiness.LoadBranches();
                    ViewBag.Halls = dropDownBusiness.LoadAllHalls();

                    var tableBusiness = new TableBusiness(uow);
                    bool isAdd = string.IsNullOrWhiteSpace(dto.Id);

                    if (isAdd)
                    {
                        dto.No = await tableBusiness.GetMaxNo(dto.BranchId, dto.TableCategoryId);
                    }

                    await tableBusiness.AddEditTableAsync(dto, !isAdd);

                    return Json(new
                    {
                        success = true,
                        message = isAdd ? Messages.AddedSuccessfully : Messages.UpdatedSuccessfully,
                        reloadTable = true
                    });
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