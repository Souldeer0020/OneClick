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
    public class ClientConsolidationController : Controller
    {
        [HttpGet]
        public async Task<ActionResult> Search(ClientConsolidationSM sm, int pageIndex = 1, string search = "")
        {
            var clientId = sm.ClientId;

            if (string.IsNullOrEmpty(clientId))
                return Json(new { success = false, message = Messages.PleaseSelectClient }, JsonRequestBehavior.AllowGet);

            var user = User as CustomPrincipal;

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var clientsBusiness = new ClientsBusiness(uow);

                try
                {
                    var result = await clientsBusiness.GetClientStatementsSummary(dto, sm, true);

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.No,
                            Date = x.Date.ToString("dd/MM/yyyy hh:mm tt"),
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
                    return Json(new { success = false, message = Messages.CustomerNotFoundOrNoData }, JsonRequestBehavior.AllowGet);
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

                ViewBag.AllClients = new SelectList(dropDownBusiness.LoadAllClients(), "Id", "Name");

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
                var clients = dropDownBusiness.LoadAllClients();
                var clientId = sm.ClientId;

                ViewBag.AllClients = new SelectList(clients, "Id", "Name");
                ViewBag.SelectedClientId = clientId;
                ViewBag.DateFrom = sm?.FromDate;
                ViewBag.DateTo = sm?.ToDate;
                ViewBag.ShowSearch = false;
                ViewBag.SelectedClientName = clients
                       .FirstOrDefault(x => x.Id.ToString() == clientId)?.Name;

                if (string.IsNullOrEmpty(clientId))
                    return View((object)null);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var clientsBusiness = new ClientsBusiness(uow);

                try
                {
                    var result = await clientsBusiness.GetClientStatementsSummary(dto, sm, true);
                    return View(result);
                }
                catch (NullReferenceException)
                {
                    ViewBag.ErrorMessage = Messages.CustomerNotFoundOrNoData;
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