using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using OneClickWebApi.Data.ImportantFunctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ProfitAndLossController : Controller
    {
        [PermissionFilterAttribute(51)]
        [HttpGet]
        public async Task<ActionResult> Index(ProfitAndLossSM sm)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var profitAndLossBusiness = new ProfitAndLossBusiness(uow);
                var branches = dropDownBusiness.LoadBranches();

                ViewBag.AllBranch = new SelectList(
                    branches,
                    "Id",
                    "Name",
                    sm.BranchId
                );
                ViewBag.BranchId = sm.BranchId;
                ViewBag.ShowSearch = false;

                string dateFormat = "dddd, dd MMMM yyyy";

                DateTime actualDateFrom = sm.dateFrom ?? DateTime.Today;
                DateTime actualDateTo = sm.dateTo ?? DateTime.Today.AddDays(1).AddSeconds(-1);



                ViewBag.datefrom = actualDateFrom.ToString(dateFormat);
                ViewBag.dateto = actualDateTo.ToString(dateFormat);

                var result = await profitAndLossBusiness.GetProfitAndLoss(sm);
                return View(result);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}