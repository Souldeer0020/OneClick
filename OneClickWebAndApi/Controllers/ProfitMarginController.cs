using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOs;
using OneClickBusiness.DTOS;
using OneClickBusiness.Permissions;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Data;
using System.IO;
using System.Reflection;


namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ProfitMarginController : Controller
    {
        #region هامش ربح مجمع
        [HttpGet]
        public async Task<ActionResult> Index(
           int? BranchId = null,
           DateTime? FromDate = null,
           DateTime? ToDate = null,
           string sortColumn = "Date",
           bool isAscending = true)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var profitMarginBusiness = new ProfitMarginBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286) ||
                    await permissionBusiness.HasPermissionAsync(173);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;
                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId
                    );
                    ViewBag.BranchId = selectedBranchId;
                    BranchId = selectedBranchId;
                }
                else
                {
                    BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId
                    );
                    ViewBag.BranchId = currentBranchId;
                }

                DateTime start = FromDate ?? DateTime.Today;
                DateTime end = ToDate ?? DateTime.Today;

                if (Request.IsAjaxRequest())
                {
                    try
                    {
                        var result = await profitMarginBusiness.GetDailyProfitAnalysisAsync(
                            start,
                            end,
                            BranchId,
                            sortColumn,
                            isAscending
                        );

                        return Json(new
                        {
                            success = true,
                            data = result.Rows,
                            summary = new
                            {
                                result.TotalSales,
                                result.TotalCost,
                                result.TotalGrossProfit,
                                result.TotalSalaries,
                                result.TotalExpenses,
                                result.TotalNetProfit,
                                result.CostMethod
                            }
                        }, JsonRequestBehavior.AllowGet);
                    }
                    catch (Exception ex)
                    {
                        return Json(new
                        {
                            success = false,
                            message = ex.Message,
                            data = new List<DailyProfitRowDTO>(),
                            summary = (object)null
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                ViewBag.DateFrom = start.ToString("yyyy-MM-dd");
                ViewBag.DateTo = end.ToString("yyyy-MM-dd");
                ViewBag.CostMethod = await profitMarginBusiness.GetBranchCostMethodAsync(BranchId ?? currentBranchId ?? 1);

                ViewBag.ShowSearch = false;
                return View();
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetProfitMarginReport(
            int? branchId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string sortColumn = "Date",
            bool isAscending = true)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var permissionBusiness = new PermissionBusiness(uow);
                    var profitMarginBusiness = new ProfitMarginBusiness(uow);

                    var hasUseAllBranchesPermission = user.IsAdmin ||
                        await permissionBusiness.HasPermissionAsync(286) ||
                        await permissionBusiness.HasPermissionAsync(173);

                    if (!hasUseAllBranchesPermission)
                    {
                        branchId = uow.BranchId;
                    }

                    DateTime start = fromDate ?? DateTime.Today;
                    DateTime end = toDate ?? DateTime.Today;

                    var result = await profitMarginBusiness.GetDailyProfitAnalysisAsync(
                        start,
                        end,
                        branchId,
                        sortColumn,
                        isAscending
                    );

                    return Json(new
                    {
                        success = true,
                        data = result.Rows,
                        summary = new
                        {
                            result.TotalSales,
                            result.TotalCost,
                            result.TotalGrossProfit,
                            result.TotalSalaries,
                            result.TotalExpenses,
                            result.TotalNetProfit,
                            result.CostMethod
                        }
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    data = new List<DailyProfitRowDTO>(),
                    summary = (object)null
                }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region هامش ربح تفصيلي
        [HttpGet]
        public async Task<ActionResult> ProfitMarginDetailed_Index(int? BranchId = null, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);
                var profitMarginBusiness = new ProfitMarginBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286) ||
                    await permissionBusiness.HasPermissionAsync(173);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;
                if (hasUseAllBranchesPermission)
                {
                    var selectedBranchId = BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(),
                        "Id",
                        "Name",
                        selectedBranchId
                    );
                    ViewBag.BranchId = selectedBranchId;
                    BranchId = selectedBranchId;
                }
                else
                {
                    BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id",
                        "Name",
                        currentBranchId
                    );
                    ViewBag.BranchId = currentBranchId;
                }

                DateTime start = FromDate ?? DateTime.Today;
                DateTime end = ToDate ?? DateTime.Today;

                ViewBag.DateFrom = start.ToString("yyyy-MM-dd");
                ViewBag.DateTo = end.ToString("yyyy-MM-dd");
                ViewBag.CostMethod = await profitMarginBusiness.GetBranchCostMethodAsync(BranchId ?? currentBranchId ?? 1);

                ViewBag.ShowSearch = false;
                return View();
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDetailedProfitMarginReport(
            int? branchId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string searchText = null,
            string sortColumn = "ItemName",
            bool isAscending = true)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var permissionBusiness = new PermissionBusiness(uow);
                    var profitMarginBusiness = new ProfitMarginBusiness(uow);

                    var hasUseAllBranchesPermission = user.IsAdmin ||
                        await permissionBusiness.HasPermissionAsync(286) ||
                        await permissionBusiness.HasPermissionAsync(173);

                    if (!hasUseAllBranchesPermission)
                    {
                        branchId = uow.BranchId;
                    }

                    DateTime start = fromDate ?? DateTime.Today;
                    DateTime end = toDate ?? DateTime.Today;

                    var result = await profitMarginBusiness.GetDetailedProfitMarginAsync(
                        start,
                        end,
                        branchId,
                        searchText,
                        sortColumn,
                        isAscending
                    );

                    return Json(new
                    {
                        success = true,
                        data = result.Rows,
                        costMethod = result.CostMethod
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    data = new List<ItemProfitRowDTO>()
                }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }
}