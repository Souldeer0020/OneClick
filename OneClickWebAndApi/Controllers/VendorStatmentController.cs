using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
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
    public class VendorStatmentController : Controller
    {
        private string CS = Data.ImportantFunctions.Functions.GetEntitiesConnectionString();

        [HttpGet]
        public async Task<ActionResult> Search(CustomerStatementSM sm, bool isClient = false, int pageIndex = 1, string search = "")
        {
            var clientId = sm.ClientId;
            if (string.IsNullOrEmpty(clientId))
                return Json(new { success = false, message = Messages.PleaseSelectVendor },
                    JsonRequestBehavior.AllowGet);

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
                    var result = await clientsBusiness.GetClientStatementsDetailed(dto, sm, isClient);

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.Id,
                            x.No,
                            Date = x.Date.ToString("dd/MM/yyyy"),
                            x.OperationNo,
                            x.Statement,
                            x.UnitName,
                            x.quantity,
                            x.price,
                            x.depitor,
                            x.creditor,
                            x.balance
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
                ViewBag.GetAllClients = new SelectList(dropDownBusiness.LoadAllVendors(), "Id", "Name");

                return View();
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(41)]
        public async Task<ActionResult> VendorsReports(CustomerStatementSM sm, bool isClient = false, int pageIndex = 1, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var clientId = sm.ClientId;

                ViewBag.GetAllClients = new SelectList(dropDownBusiness.LoadAllVendors(), "Id", "Name");
                ViewBag.SelectedClientId = clientId;
                ViewBag.DateFrom = sm?.FromDate;
                ViewBag.DateTo = sm?.ToDate;
                ViewBag.ShowSearch = false;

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
                    var result = await clientsBusiness.GetClientStatementsDetailed(dto, sm, isClient);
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