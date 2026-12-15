using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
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
    public class TopSellingItemsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(MostSaleReportSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var reportsBusiness = new ReportsBusiness(uow);

                var result = await reportsBusiness.GetMostSale(sm);
                return Json(new
                {
                    success = true,
                    data = result,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: TopSellingItems
        [PermissionFilterAttribute(219)]
        [HttpGet]
        public async Task<ActionResult> Index(MostSaleReportSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var reportsBusiness = new ReportsBusiness(uow);

                var allBranches = dropDownBusiness.LoadBranches();
                var allCategories = dropDownBusiness.LoadCategories();

                ViewBag.Branches = allBranches;
                ViewBag.GetAllCategory = new SelectList(allCategories, "Id", "Name");

                if (sm.BranchId == null && allBranches?.Any() == true)
                {
                    sm.BranchId = allBranches.First().Id;
                }

                ViewBag.SelectedBranchId = sm.BranchId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-dd");
                ViewBag.CategoryId = sm.CategoryId;
                ViewBag.ShowSearch = false;

                var result = await reportsBusiness.GetMostSale(sm);
                return View(result);
            }
        }
       
        #region Top Selling Items Report
        [PermissionFilterAttribute(219)]
        [HttpGet]
        public ActionResult TopSellingItemsReport(MostSaleReportSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var allBranches = dropDownBusiness.LoadBranches();
                var allCategories = dropDownBusiness.LoadCategories();

                if (sm.BranchId == null && allBranches?.Any() == true)
                {
                    sm.BranchId = allBranches.First().Id;
                }

                ViewBag.Branches = new SelectList(allBranches, "Id", "Name", sm.BranchId);
                ViewBag.Categories = new SelectList(allCategories, "Id", "Name", sm.CategoryId);
                ViewBag.SelectedBranchId = sm.BranchId;
                ViewBag.CategoryId = sm.CategoryId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-dd") ?? "";
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-dd") ?? "";

                return View();
            }
        }

        [PermissionFilterAttribute(219)]
        [HttpGet]
        public async Task<ActionResult> TopSellingItemsReport_Print(
            MostSaleReportSM sm,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var reportsBusiness = new ReportsBusiness(uow);

                bool isArabic = langIndex != 1;
                var data = await reportsBusiness.GetTopSellingItemsReportAsync(sm, isArabic);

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
    }
}