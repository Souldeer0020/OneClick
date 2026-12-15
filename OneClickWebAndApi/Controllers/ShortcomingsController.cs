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
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ShortcomingsController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(ShortageSM sm, int pageIndex = 1, string search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var inventoryBusiness = new InventoryBusiness(uow);
        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = search?.Trim()
        //        };

        //        var result = await inventoryBusiness.GetShortages(dto,sm);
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

        // GET: Shortcomings
        [HttpGet]
        [PermissionFilterAttribute(24)]
        public async Task<ActionResult> Index(ShortageSM sm, int? BranchId = null, int pageIndex = 1, string search = "", int? type = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var permissionBusiness = new PermissionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var hasUseAllBranchesPermission =
                    user.IsAdmin || await permissionBusiness.HasPermissionAsync(286);

                var currentBranchId = uow.BranchId;

                if (!hasUseAllBranchesPermission)
                {
                    BranchId = currentBranchId;
                }
                else if (!BranchId.HasValue)
                {
                    BranchId = currentBranchId;
                }

                sm.BranchId = BranchId;
                sm.Type = 0;
                sm.Type = type ?? 0;
                ViewBag.UseAllBranches = hasUseAllBranchesPermission;
                ViewBag.BranchId = BranchId;

                var branches = hasUseAllBranchesPermission
                    ? dropDownBusiness.LoadBranches()
                    : dropDownBusiness.LoadBranches(currentBranchId);

                ViewBag.Branches = new SelectList(branches, "Id", "Name", BranchId);

                ViewBag.GetAllStores = new SelectList(
                    dropDownBusiness.LoadStores(BranchId),
                    "Id",
                    "Name",
                    sm.StoreId);

                ViewBag.StoreId = sm.StoreId;

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var inventoryBusiness = new InventoryBusiness(uow);
                var result = await inventoryBusiness.GetShortages(dto, sm);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new
                        {
                            success = false,
                            data = new List<ShortageVM>(),
                            totalCount = 0,
                            page = 1,
                            pageSize = 0,
                            totalPages = 1
                        }, JsonRequestBehavior.AllowGet);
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

        [HttpPost]
        [PermissionFilterAttribute(24)]
        public async Task<ActionResult> PrintShortcomings(ShortageSM sm)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    if (user == null)
                        return Json(new { success = false, message = Messages.AccessDenied });
                    var inventoryBusiness = new InventoryBusiness(uow);

                    var dto = new PaginationDTO
                    {
                        Page = 1,
                        PageSize = int.MaxValue,
                        Search = ""
                    };

                    var result = await inventoryBusiness.GetShortages(dto, sm);

                    if (result.Data == null || !result.Data.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.NoData
                        });
                    }

                    System.Diagnostics.Debug.WriteLine("=== Data from GetShortages ===");
                    foreach (var item in result.Data)
                    {
                        System.Diagnostics.Debug.WriteLine($"Barcode: {item.Barcode}, ComponentName: {item.ComponentName}, Balance: {item.Balance}");
                    }

                    var reportData = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions.PrintItemsWithMinQuantity(result.Data);

                    System.Diagnostics.Debug.WriteLine("=== Report DataTable ===");
                    foreach (DataRow row in reportData.DataTable.Rows)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            $"Barcode: {row["Barcode"]}, " +
                            $"OpenBalance: {row["open_balance"]}, " +
                            $"Balance: {row["Stock"]}"
                        );
                    }

                    var path = ReportService.GeneratePdf(
                        reportData.ReportName,
                        reportData.Query,
                        reportData.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        dataSource: reportData.DataTable
                    );

                    return Json(new
                    {
                        success = true,
                        message = Messages.ReceiptReadyForPrinting,
                        pdfUrl = path
                    });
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