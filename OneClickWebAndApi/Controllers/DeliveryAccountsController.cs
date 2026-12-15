using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.ReportMaker;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using static OneClickBusiness.VM.DeliveryAccountsVM;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class DeliveryAccountsController : Controller
    {
    //    [HttpGet]
    //    public async Task<ActionResult> Search(DeliveryAccountsSM sm,
    //        int pageIndex = 1, string search = "")
    //    {
    //        using (var uow = UnitOfWorkHelper.Create(this))
    //        {
    //            var dto = new PaginationDTO
    //            {
    //                Page = pageIndex,
    //                Search = search?.Trim()
    //            };
    //            var deliveryAccountsBusniess = new DeliveryAccountBusiness(uow);
    //            var result = await deliveryAccountsBusniess.GetDeliveryAccountsAsync(dto, sm);

    //            return Json(new
    //            {
    //                success = true,
    //                data = result.Data.Select(x => new
    //                {
    //                    x.Id,
    //                    x.No,
    //                    x.Count,
    //                    Date = !string.IsNullOrWhiteSpace(x.Date)
    //                        ? Convert.ToDateTime(x.Date).ToString("dd-MM-yyyy")
    //                        : "",
    //                    x.BillTime,
    //                    x.DeliveryName,
    //                    x.ClientName,
    //                    x.ClientAddress,
    //                    x.ChargingCost,
    //                    x.BillWithoutDelivery,
    //                    x.FinalValue,
    //                    x.CashPaid,
    //                    x.VisaPaid,
    //                    x.CollectedFromDeliver,
    //                    x.DeliveryCostTaken,
    //                    x.Status
    //                }),
    //                summary = new
    //                {
    //                    BillTotals = result.Summary?.BillTotals,
    //                    TotalWithoutDelivery = result.Summary?.TotalWithoutDelivery,
    //                    Collected = result.Summary?.Collected,
    //                    UnCollected = result.Summary?.UnCollected,
    //                    DeliveryTotals = result.Summary?.DeliveryTotals,
    //                    RowCount = result.Summary?.RowCount
    //                },
    //                totalCount = result.TotalCounts,
    //                page = result.PageNumber,
    //                pageSize = result.PageSize,
    //                totalPages = result.TotalPages
    //            }, JsonRequestBehavior.AllowGet);
    //        }
    //    }

        [PermissionFilterAttribute(4)]
        [HttpGet]
        public async Task<ActionResult> DelieversAccount(
     DeliveryAccountsSM sm,
     string SessionId = null,
     string DeliveryId = null,
     int pageIndex = 1,
     string search = "",
     SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };
                var dropDownBusiness = new DropDownBusiness(uow);
                var deliveryAccountsBusniess = new DeliveryAccountBusiness(uow);
                var deliveries = dropDownBusiness.LoadDeliveryMen();

                if (string.IsNullOrEmpty(sm.DeliveryId) && deliveries != null && deliveries.Any())
                    sm.DeliveryId = deliveries.FirstOrDefault()?.Id;

                var result = await deliveryAccountsBusniess.GetDeliveryAccountsAsync(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<DeliveryAccountsVM>(), summary = new DeliveryAccountsSummaryVM() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("DelieversAccount");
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
                            x.Count,
                            Date = !string.IsNullOrWhiteSpace(x.Date)
                                ? Convert.ToDateTime(x.Date).ToString("dd-MM-yyyy")
                                : "",
                            x.BillTime,
                            x.DeliveryName,
                            x.ClientName,
                            x.ClientAddress,
                            x.ChargingCost,
                            x.BillWithoutDelivery,
                            x.FinalValue,
                            x.CashPaid,
                            x.VisaPaid,
                            x.CollectedFromDeliver,
                            x.DeliveryCostTaken,
                            x.Status
                        }),
                        summary = new
                        {
                            BillTotals = result.Summary?.BillTotals,
                            TotalWithoutDelivery = result.Summary?.TotalWithoutDelivery,
                            Collected = result.Summary?.Collected,
                            UnCollected = result.Summary?.UnCollected,
                            DeliveryTotals = result.Summary?.DeliveryTotals,
                            RowCount = result.Summary?.RowCount
                        },
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                var selectedDelivery = deliveries?.FirstOrDefault(d => d.Id == sm.DeliveryId);
                ViewBag.DelieveryName = selectedDelivery?.Name;
                ViewBag.AllDeliveries = new SelectList(deliveries, "Id", "Name");
                ViewBag.Users = dropDownBusiness.LoadUsers();
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();
                ViewBag.DeliveryId = sm.DeliveryId;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-ddTHH:mm");
                ViewBag.ShowSearch = false;

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(118)]
        public ActionResult PrintDeliveryCollectingReport(string billId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(billId))
                    return Json(new { success = false, message = Messages.PleaseSelectRowFirst });

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var reportData = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions.PrintBillCollecting(billId, uow);
                    var path = ReportService.GeneratePdf(
                        reportName: reportData.ReportName,
                        query: reportData.Query,
                        title: reportData.ReportTitle,
                        userId: user.UserId,
                        userName: user.Username,
                        sysK: user.SK,
                        parameters: reportData.Pairs 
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
                return Json(new { success = false, message = Messages.ErrorOccurred + ex.Message });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(273)]
        public async Task<ActionResult> CollectSelectedBill(string Id, bool IsDeliveryCost)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var deliveryAccountBusiness = new DeliveryAccountBusiness(uow);

                    var result =  await deliveryAccountBusiness.CollectSelectedBill(Id, IsDeliveryCost);
                    return Json(new
                    {
                        success = true,
                        message = Messages.InvoiceCollectedSuccessfully,
                        data = result
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorOccurred + ex.Message
                });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(274)]
        public async Task<ActionResult> CollectAllBill(string Id, bool IsDeliveryCost)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var deliveryAccountBusiness = new DeliveryAccountBusiness(uow);

                    var result = await deliveryAccountBusiness.CollectAllBills(Id, IsDeliveryCost);
                    return Json(new
                    {
                        success = true,
                        message = Messages.InvoiceCollectedSuccessfully,
                        data = result
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorOccurred + ex.Message
                });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(275)]
        public async Task<ActionResult> UnCollectBill(string Id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var deliveryAccountBusiness = new DeliveryAccountBusiness(uow);

                    var result = await deliveryAccountBusiness.CancelBillsCollection(Id);
                    return Json(new
                    {
                        success = true,
                        message = Messages.InvoiceCollectedSuccessfully,
                        data = result
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = Messages.ErrorOccurred + ex.Message
                });
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }
    }
}