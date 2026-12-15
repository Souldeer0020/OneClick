using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.DTOS;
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
    public class ExchangePermissionsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(VoucherSM sm, string productName = "", string type = "",
             int pageIndex = 1,  string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };                
                sm.Type = VoucherType.Exchange;
                var inventoryVoucherBusiness = new InventoryVoucherBusiness(uow);
                var result = await inventoryVoucherBusiness.GetVouchers(dto, sm);
                return Json(new
                {
                    success = true,
                    data = result.Data.Select(x => new
                    {
                        x.PermId,
                        x.No,
                        x.Way,
                        x.Type,
                        Date = x.Date.ToString("dd/MM/yyyy hh:mm tt"),
                        x.StoreName,
                        x.StoreResident,
                        x.BranchName
                    }),
                    totalCount = result.TotalCounts,
                    page = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages,
                }, JsonRequestBehavior.AllowGet);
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
        [PermissionFilterAttribute(21)]
        public async Task<ActionResult> Index(VoucherSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;
                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = sm.BranchId ?? currentBranchId;

                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId);
                    ViewBag.BranchId = selectedBranchId;
                    sm.BranchId = selectedBranchId;
                }
                else
                {
                    sm.BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);
                    ViewBag.BranchId = currentBranchId;
                }

                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");

                var stores = sm.BranchId.HasValue ? dropDownBusiness.LoadStores(sm.BranchId.Value) : dropDownBusiness.LoadStores();
                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.StoreId = sm.StoreId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                sm.Type = VoucherType.Exchange;
                var inventoryVoucherBusiness = new InventoryVoucherBusiness(uow);

                var result = await inventoryVoucherBusiness.GetVouchers(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<VoucherVM>() }, JsonRequestBehavior.AllowGet);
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
                            x.PermId,
                            x.No,
                            x.Way,
                            x.Type,
                            Date = x.Date.ToString("dd/MM/yyyy hh:mm tt"),
                            x.StoreName,
                            x.StoreResident,
                            x.BranchName
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages,
                    }, JsonRequestBehavior.AllowGet);
                }

                return View(result);
            }
        }
        #region Exchange Permissions Report
        [HttpGet]
        [PermissionFilterAttribute(21)]
        public async Task<ActionResult> ExchangePermissionsReport(
            VoucherSM sm,
            string search = "",
            SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    sm.BranchId = sm.BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", sm.BranchId);
                }
                else
                {
                    sm.BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(dropDownBusiness.LoadBranches(currentBranchId), "Id", "Name", currentBranchId);
                }

                var stores = sm.BranchId.HasValue
                    ? dropDownBusiness.LoadStores(sm.BranchId.Value)
                    : dropDownBusiness.LoadStores();

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = sm.BranchId;
                ViewBag.GetAllStores = new SelectList(stores, "Id", "Name", sm.StoreId);
                ViewBag.StoreId = sm.StoreId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm") ?? "";
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm") ?? "";
                ViewBag.Search = search;
                ViewBag.SortColumn = sortingDto?.ColumnName ?? "";
                ViewBag.SortDir = sortingDto?.Dir ?? true;

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(21)]
        public async Task<ActionResult> ExchangePermissionsReport_Print(
            VoucherSM sm,
            string search = "",
            SortingDto sortingDto = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var inventoryVoucherBusiness = new InventoryVoucherBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);
                if (!hasUseAllBranchesPermission)
                {
                    sm.BranchId = uow.BranchId;
                }

                sm.Type = VoucherType.Exchange;
                bool isArabic = langIndex != 1;
                var data = await inventoryVoucherBusiness.GetVouchersReportAsync(sm, search, sortingDto, isArabic);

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
        [HttpGet]
        [PermissionFilterAttribute(122)]
        public async Task<ActionResult> DetailsExchangePermissions(string voucherId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (string.IsNullOrEmpty(voucherId))
                {
                    return RedirectToAction("Index");
                }
                try
                {
                    var inventoryVoucherBusiness = new InventoryVoucherBusiness(uow);
                    var result = await inventoryVoucherBusiness.GetVoucherDetails(voucherId);

                    if (result == null)
                    {
                        return RedirectToAction("Index");
                    }

                    ViewBag.ShowSearch = false;
                    return View(result);
                }
                catch (Exception)
                {
                    return RedirectToAction("Index");
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}