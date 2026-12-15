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
    public class NotSalesItemsController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(NotSalesItemsReportSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var reportsBusiness = new ReportsBusiness(uow);

                var result = await reportsBusiness.GetNotSalesItems(sm);
                return Json(new
                {
                    success = true,
                    data = result,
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

        // GET: TopSellingItems
        [PermissionFilterAttribute(219)]
        [HttpGet]
        public async Task<ActionResult> Index(NotSalesItemsReportSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var reportsBusiness = new ReportsBusiness(uow);
                var allBranches = dropDownBusiness.LoadBranches();
                var allCategories = dropDownBusiness.LoadCategories();
                ViewBag.Branches = allBranches;
                ViewBag.GetAllStores = new SelectList(dropDownBusiness.LoadStores(), "Id", "Name");
                ViewBag.GetAllCategory = new SelectList(allCategories, "Id", "Name");

                if (sm.BranchId == 0 && allBranches?.Any() == true)
                {
                    sm.BranchId = allBranches.First().Id;
                }

                if (sm.StoreId == null && sm.BranchId != 0)
                {
                    var branchStores = dropDownBusiness.LoadStoreByBranch(sm.BranchId);
                    if (branchStores?.Any() == true)
                    {
                        sm.StoreId = branchStores.First().Id;
                    }
                }

                ViewBag.SelectedBranchId = sm.BranchId;
                ViewBag.DateFrom = sm.BeforeDate;
                ViewBag.StoreId = sm.StoreId;
                ViewBag.CategoryId = sm.CategoryId;
                ViewBag.ShowSearch = false;
                var result =  await reportsBusiness.GetNotSalesItems(sm);

                return View(result);
            }
        }
        #region Not Sales Items Report
        [PermissionFilterAttribute(219)]
        [HttpGet]
        public ActionResult NotSalesItemsReport(NotSalesItemsReportSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                var allBranches = dropDownBusiness.LoadBranches();
                var allCategories = dropDownBusiness.LoadCategories();

                if (sm.BranchId == 0 && allBranches?.Any() == true)
                {
                    sm.BranchId = allBranches.First().Id;
                }

                var storesList = sm.BranchId != 0
                    ? dropDownBusiness.LoadStoreByBranch(sm.BranchId)
                    : dropDownBusiness.LoadStores();

                if (sm.StoreId == null && storesList?.Any() == true)
                {
                    sm.StoreId = storesList.First().Id;
                }

                ViewBag.Branches = new SelectList(allBranches, "Id", "Name", sm.BranchId);
                ViewBag.Stores = new SelectList(storesList, "Id", "Name", sm.StoreId);
                ViewBag.Categories = new SelectList(allCategories, "Id", "Name", sm.CategoryId);
                ViewBag.BeforeDate = sm.BeforeDate != null ? string.Format("{0:yyyy-MM-dd}", sm.BeforeDate) : "";

                return View();
            }
        }

        [PermissionFilterAttribute(219)]
        [HttpGet]
        public async Task<ActionResult> NotSalesItemsReport_Print(
            NotSalesItemsReportSM sm,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var reportsBusiness = new ReportsBusiness(uow);

                bool isArabic = langIndex != 1;
                var data = await reportsBusiness.GetNotSalesItemsReportAsync(sm, isArabic);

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