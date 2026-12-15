using Microsoft.IdentityModel.Tokens;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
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
    public class ManufacturingOrdersController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(int pageIndex = 1,  string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var manufactoringBusiness = new ManufactoringBusiness(uow);
                var result = await manufactoringBusiness.GetAllAsync(dto);

                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.Id,
                        x.No,
                        DateTime = x.DateTime.HasValue
                                 ? x.DateTime.Value.ToString("dd/MM/yyyy hh:mm tt")
                                 : "",
                        x.EmployeeName,
                        x.BranchName,
                        x.UserName
                    }),
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetUnitsByMaterialId(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var units = await dropDownBusiness.GetItemUnitsAsync(null, id);
                return Json(new { success = true, data = units }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetUnitsByComponentId(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var units = await dropDownBusiness.GetComponentUnitsAsync(null, id);
                return Json(new { success = true, data = units }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetItemUnitsWithPrice(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var unitsWithPrice = await dropDownBusiness.GetItemUnitsWithPriceAsync(null, id);
                return Json(new { success = true, data = unitsWithPrice }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetComponentUnitsWithPrice(string id)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var unitsWithPrice = await dropDownBusiness.GetComponentUnitsWithPriceAsync(null, id);
                return Json(new { success = true, data = unitsWithPrice }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult GetStoresByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);
                var storesList = stores.Select(s => new
                {
                    Value = s.Id,
                    Text = s.Name
                }).ToList();
                return Json(storesList, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(267)]
        public async Task<ActionResult> Index(int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var manufactoringBusiness = new ManufactoringBusiness(uow);
                var employees = dropDownBusiness.LoadEmployees(user.BranchId);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await manufactoringBusiness.GetAllAsync(dto, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ManufactoringVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.Id,
                            x.No,
                            DateTime = x.DateTime.HasValue
                                ? x.DateTime.Value.ToString("dd/MM/yyyy hh:mm tt", System.Globalization.CultureInfo.InvariantCulture)
                                : "",
                            x.EmployeeName,
                            x.BranchName,
                            x.UserName
                        }),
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
        [PermissionFilterAttribute(269)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var manufactoringBusiness = new ManufactoringBusiness(uow);
                    await manufactoringBusiness.DeleteManufactoringAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(268)]
        public async Task<ActionResult> CreateEdit(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var manufactoringBusiness = new ManufactoringBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var model = new ManufactoringDTO();

                if (!string.IsNullOrEmpty(id))
                {
                    try
                    {
                        var vm = await manufactoringBusiness.GetManufactoringByIdAsync(id);
                        if (vm != null)
                        {
                            model = new ManufactoringDTO
                            {
                                Id = vm.Id ?? "",
                                BranchId = int.TryParse(vm.BranchId, out int branchId) ? branchId : 0,
                                ManufactoringDate = vm.DateTime ?? DateTime.Now,
                                EmployeeId = vm.EmployeeId ?? "",
                                StoreId = vm.StoreId ?? "",
                                UsedComponents = vm.UsedComponents?.Select(u => new ManufactoringUsedDTO
                                {
                                    ComponentId = u.ComponentId ?? "",
                                    UnitId = u.UnitId ?? "",
                                    Quantity = u.Quantity,
                                    Cost = u.Cost,
                                    TotalCost = u.TotalCost
                                }).ToList() ?? new List<ManufactoringUsedDTO>(),
                                ProducedComponents = vm.ProducedComponents?.Select(p => new ManufactoringProducedDTO
                                {
                                    ComponentId = p.ComponentId ?? "",
                                    UnitId = p.UnitId ?? "",
                                    Quantity = p.Quantity,
                                    TotalCost = p.TotalCost
                                }).ToList() ?? new List<ManufactoringProducedDTO>()
                            };
                        }
                    }
                    catch
                    {
                        TempData["Error"] = Messages.ErrorOccurred;
                    }
                }

                ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", model.BranchId);
                ViewBag.AllEmployees = new SelectList(dropDownBusiness.LoadEmployees(user.BranchId), "Id", "Name", model.EmployeeId);
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(), "Id", "Name", model.StoreId);

                ViewBag.AllComponents = new SelectList(dropDownBusiness.LoadComponents(), "Id", "Name");
                ViewBag.AllUnitsList = new SelectList(dropDownBusiness.LoadAllUnitsAsync(), "Id", "Name");
                ViewBag.ShowSearch = false;

                return View("CreateEdit", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> Save(ManufactoringDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var manufactoringBusiness = new ManufactoringBusiness(uow);
                    await manufactoringBusiness.AddEditManufactoringAsync(dto);
                    bool isEdit = !string.IsNullOrEmpty(dto.Id);
                    return Json(new
                    {
                        success = true,
                        message = isEdit ? Messages.UpdatedSuccessfully : Messages.AddedSuccessfully,
                        redirectUrl = Url.Action("Index", "ManufacturingOrders")
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        #region Manufactoring Report
        [HttpGet]
        [PermissionFilterAttribute(267)]
        public ActionResult ManufactoringReport(
            string search = "",
            SortingDto sortingDto = null)
        {
            ViewBag.Search = search;
            ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
            ViewBag.SortDir = sortingDto?.Dir ?? true;

            return View();
        }

        [HttpGet]
        [PermissionFilterAttribute(267)]
        public async Task<ActionResult> ManufactoringReport_Print(
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var manufactoringBusiness = new ManufactoringBusiness(uow);

                bool isArabic = langIndex != 1;
                var data = await manufactoringBusiness.GetManufactoringReportAsync(search, sortingDto, isArabic);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}