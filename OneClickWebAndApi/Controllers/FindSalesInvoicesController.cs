using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class FindSalesInvoicesController : Controller
    {
        private string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();

        [HttpGet]
        public async Task<ActionResult> Search(SaleBillsSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search
                };

                var billBusiness = new BillBusiness(uow);
                var result = await billBusiness.GetSaleBillsAsync(dto,sm);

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
        }

        // GET: FindSalesInvoices
        [HttpGet]
        [PermissionFilterAttribute(3)]
        public async Task<ActionResult> Index(SaleBillsSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search
                };

                var billBusiness = new BillBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var result = await billBusiness.GetSaleBillsAsync(dto, sm);
                var allCaptains = dropDownBusiness.LoadAllCaptains();
                var deliveries = dropDownBusiness.LoadDeliveryMen();

                ViewBag.AllCaptains = new SelectList(
                    allCaptains,
                    "Id",
                    "Name",
                    sm.SalaCaptainId
                );
                sm.SalaCaptainId = string.IsNullOrEmpty(sm.SalaCaptainId) ? allCaptains.FirstOrDefault()?.Id : sm.SalaCaptainId;

                ViewBag.NoFrom = sm.FromNum;
                ViewBag.NoTo = sm.ToNum;
                ViewBag.DateFrom = sm.FromDate;
                ViewBag.DateTo = sm.ToDate;
                ViewBag.GetAllCasher = dropDownBusiness.LoadUsers();
                ViewBag.SelectedCashierId = sm.CasherId;
                ViewBag.SelectedClientId = sm.ClientId;
                ViewBag.SelectedCaptainId = sm.SalaCaptainId;
                ViewBag.SessionId = sm.SessionId;
                ViewBag.DeliveryId = sm.DeliveryId;
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();
                ViewBag.AllDeliveries = new SelectList(deliveries, "Id", "Name");
                ViewBag.AllClients = new SelectList(dropDownBusiness.LoadAllClients(), "Id", "Name");
                ViewBag.AllBranches = dropDownBusiness.LoadBranches();

                return View(result);
            }
        }

    }
}