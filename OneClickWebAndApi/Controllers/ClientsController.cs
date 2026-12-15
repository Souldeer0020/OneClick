using OneClickWebAndApi.Helpers;
using System.Collections.Generic;
using System;
using System.Web.Mvc;
using System.Linq;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickWebApi.Data.ImportantFunctions;
using System.Threading.Tasks;
using OneClickBusiness.VM;
using System.Web.Security;
using System.Data.Entity.Infrastructure;
using Newtonsoft.Json;
using OneClickBusiness.Common.Enums;
using OneClickWebAndApi.Data;
using OneClickBusiness.Resources;
using OneClickWebAndApi.Data.ImportantFunctions;
using System.Data.Entity;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class ClientsController : Controller
    {
        //[HttpGet]
        //public async Task<ActionResult> Search(ClientSM model, int pageIndex = 1, string Search = "")
        //{
        //    using (var uow = UnitOfWorkHelper.Create(this))
        //    {
        //        var clientsBusiness = new ClientsBusiness(uow);

        //        var dto = new PaginationDTO
        //        {
        //            Page = pageIndex,
        //            Search = Search?.Trim()
        //        };

        //        var result = await clientsBusiness.GetClientsAsync(dto, model);
        //        return Json(new
        //        {
        //            success = true,
        //            data = result.Data.Select(x => new
        //            {
        //                x.Id,
        //                x.No,
        //                x.Name,
        //                x.Phone,
        //                x.Email,
        //                x.Address,
        //                x.Type,
        //                x.OpenBalance,
        //                AddDate = x.AddDate.ToString("dd-MM-yyyy hh:mm tt"),
        //                LastBillDate = DateTime.TryParse(x.LastBillDate, out var date)
        //                                ? date.ToString("dd-MM-yyyy")
        //                                : null
        //            }),
        //            totalCount = result.TotalCounts,
        //            page = result.PageNumber,
        //            pageSize = result.PageSize,
        //            totalPages = result.TotalPages
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        [HttpGet]
        [PermissionFilterAttribute(35)]
        public async Task<ActionResult> Index(ClientSM model, int pageIndex = 1, string Search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var clientsBusiness = new ClientsBusiness(uow);
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = Search?.Trim()
                };

                var result = await clientsBusiness.GetClientsAsync(dto, model, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ClientVM>() }, JsonRequestBehavior.AllowGet);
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
                            x.Id,
                            x.No,
                            x.Name,
                            x.Phone,
                            x.Email,
                            x.Address,
                            x.Type,
                            x.OpenBalance,
                            AddDate = x.AddDate.ToString("dd-MM-yyyy hh:mm tt"),
                            LastBillDate = DateTime.TryParse(x.LastBillDate, out var date)
                                            ? date.ToString("dd-MM-yyyy")
                                            : null
                        }),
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
        [PermissionFilterAttribute(42)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var clientBusiness = new ClientsBusiness(uow);
                    await clientBusiness.DeleteClientAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(34)]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var clientsBusiness = new ClientsBusiness(uow);
                ClientDTO model = null;

                if (!string.IsNullOrEmpty(id))
                {
                    model = await clientsBusiness.GetClientById(id);
                }

                return PartialView("_UnitForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(ClientDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var clientsBusiness = new ClientsBusiness(uow);
                    dto.ClientNo = await clientsBusiness.GetClientNoAsync();
                    var result = await clientsBusiness.AddEditClientAsync(dto);

                    return Json(new
                    {
                        success = true,
                        message = string.IsNullOrWhiteSpace(dto.Id) ? Messages.AddedSuccessfully : Messages.UpdatedSuccessfully,
                        reloadTable = true
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetBillsByClientId(string clientId)
        {
            var user = User as CustomPrincipal;
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var client = await uow.db.tbl_clients
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s =>
                        s.IsDeleted != true &&
                        s.SysK == uow.SysK &&
                        s.Id == clientId);

                if (client == null)
                {
                    return Json(new { success = false, message = Messages.ClientNotFound }, JsonRequestBehavior.AllowGet);
                }

                var clientInfo = new
                {
                    ClientNo = client.client_no.ToString(),
                    AddDate = client.AddDate.HasValue ? client.AddDate.Value.ToString("yyyy-MM-dd") : "",
                    ClientName = client.client_name,
                    CustomerAddress = client.client_address ?? "",
                    OpenBalance = client.OpenBalance.HasValue ? client.OpenBalance.Value.ToString() : "0"
                };

                // الفواتير
                var billsData = await uow.db.tbl_SaleBills
                    .Where(p =>
                        p.IsDeleted != true &&
                        p.Client_Id == clientId &&
                        p.SysK == uow.SysK)
                    .OrderByDescending(p => p.Count)
                    .Select(x => new
                    {
                        x.Id,
                        bill_no = x.Count,
                        countPerSession = x.CountPerSession,
                        bill_date = x.Date,

                        client_name = x.Client_Name ?? "",

                        x.Total,
                        x.DiscountPercent,
                        x.DiscountValue,
                        x.TotalAfterDiscount,
                        x.Service,
                        x.TotalAfterService,
                        x.VatValue,
                        x.VatPercent,
                        x.TotalAfterVat,
                        x.ChargingCost,
                        x.FinalValue,

                        x.DeliveryManId,
                        x.Paid,
                        x.Rest,
                        x.SalaCaptinId,
                        x.Client_Phone,

                        CasherId = x.tbl_users != null
                            ? x.tbl_users.user_name
                            : "",

                        x.Client_Id,
                        x.type,

                        Casher_Id = x.tbl_casher_sessions != null
                            ? x.tbl_casher_sessions.Casher_Id
                            : "",

                        de_name = x.DeliveryManId != null
                            ? x.tbl_deliverymen.de_name
                            : "",

                        sc_Name = x.SalaCaptinId != null
                            ? x.tbl_SalaCaptain.sc_Name
                            : "",

                        is_refund = x.is_refund
                    })
                    .ToListAsync();

                var bills = billsData
                    .Select(x => new
                    {
                        x.Id,
                        bill_no = x.bill_no,
                        countPerSession = x.countPerSession,

                        bill_date = x.bill_date,
                        DateString = x.bill_date.ToString("yyyy-MM-dd"),
                        bill_time = x.bill_date.ToShortTimeString(),

                        client_name = x.client_name,

                        Total = Math.Round(
                            x.Total.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        DiscountPercent = Math.Round(
                            x.DiscountPercent.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        DiscountValue = Math.Round(
                            x.DiscountValue.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        TotalAfterDiscount = Math.Round(
                            x.TotalAfterDiscount.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        Service = Math.Round(
                            x.Service.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        TotalAfterService = Math.Round(
                            x.TotalAfterService.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        VatValue = Math.Round(
                            x.VatValue.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        VatPercent = Math.Round(
                            x.VatPercent.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        TotalAfterVat = Math.Round(
                            x.TotalAfterVat.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        ChargingCost = Math.Round(
                            x.ChargingCost.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        FinalValue = Math.Round(
                            x.FinalValue.Value,
                            2,
                            MidpointRounding.AwayFromZero),

                        x.DeliveryManId,
                        x.Paid,
                        x.Rest,
                        x.SalaCaptinId,
                        x.Client_Phone,

                        x.CasherId,

                        x.Client_Id,
                        x.type,

                        x.Casher_Id,
                        x.de_name,
                        x.sc_Name,

                        billType = x.is_refund == true
                            ? "مرتجع بيع"
                            : "فاتورة بيع"
                    })
                    .ToList();


                return Json(new
                {
                    success = true,
                    clientInfo = clientInfo,
                    bills = bills
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [PermissionFilterAttribute(3)]
        [HttpGet]
        public async Task<ActionResult> GetDetailsBillSales(string billId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var billBusiness = new BillBusiness(uow);

                if (string.IsNullOrEmpty(billId))
                {
                    return Json(new { success = false, message = Messages.InvoiceNotFoundOrDeleted }, JsonRequestBehavior.AllowGet);
                }

                try
                {
                    var result = await billBusiness.GetSaleBillsDetailsAsync(billId, true);
                    return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
                }
            }
        }
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}