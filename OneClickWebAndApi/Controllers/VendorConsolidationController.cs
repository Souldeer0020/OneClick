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
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class VendorConsolidationController : Controller
    {
        private string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();

        [HttpGet]
        public async Task<ActionResult> Search(ClientConsolidationSM sm, bool isClient = true,
            int pageIndex = 1, string search = "")
        {
            var clientId = sm.ClientId;

            if (string.IsNullOrEmpty(clientId))
                return Json(new { success = false, message = Messages.PleaseSelectVendor },
                    JsonRequestBehavior.AllowGet);

            var user = User as CustomPrincipal;

            using (var uow = new UnitOfWork(CS, user.SK, machineId: user.MachineId, sync: true, pos: true,
                userId: user.UserId, BranchId: user.BranchId))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var clientsBusiness = new ClientsBusiness(uow);

                try
                {
                    var result = await clientsBusiness.GetClientStatementsSummary(dto, sm, false);

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.No,
                            Date = x.Date.ToString("dd/MM/yyyy"),
                            x.OperationNo,
                            x.Statement,
                            x.Depitor,
                            x.Creditor,
                            x.Balance,
                        }),
                        summary = result.Summary,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }
                catch (NullReferenceException)
                {
                    return Json(new { success = false, message = Messages.VendorNotFoundOrNoData },
                        JsonRequestBehavior.AllowGet);
                }
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(41)]
        public ActionResult Index()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllVendors = new SelectList(dropDownBusiness.LoadAllVendors(), "Id", "Name");

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(41)]
        public async Task<ActionResult> ClientConsolidationReports(ClientConsolidationSM sm, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var vendors = dropDownBusiness.LoadAllVendors();
                var clientId = sm.ClientId;

                ViewBag.AllClients = new SelectList(vendors, "Id", "Name");
                ViewBag.SelectedClientId = clientId;
                ViewBag.SelectedVendorName = vendors
                          .FirstOrDefault(x => x.Id.ToString() == clientId)?.Name;
                ViewBag.DateFrom = sm?.FromDate;
                ViewBag.DateTo = sm?.ToDate;

                if (string.IsNullOrEmpty(clientId))
                    return View((object)null);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var clientsBusiness = new ClientsBusiness(uow);
                ViewBag.ShowSearch = false;
                try
                {
                    var result = await clientsBusiness.GetClientStatementsSummary(dto, sm, false);
                    return View(result);
                }
                catch (NullReferenceException)
                {
                    ViewBag.ErrorMessage = Messages.VendorNotFoundOrNoData;
                    return View((object)null);
                }
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}