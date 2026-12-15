using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;

namespace OneClickWebAndApi.Controllers
{
    [Authorize]
    public class ClientsPaymentController : Controller
    {
        [HttpGet]
        [PermissionFilterAttribute(36)]
        public async Task<ActionResult> Index(PaymentCustomersSM sm, int pageIndex = 1, string Search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var clientsBusiness = new ClientsBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = Search?.Trim()
                };

                var result = await clientsBusiness.GetPaymentCustomers(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<ClientPaymentsVM>(), summary = new ClientPaymentsSummary() }, JsonRequestBehavior.AllowGet);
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
                            x.ClientName,
                            x.Paidto,
                            x.RecievedFrom,
                            DateTime = x.DateTime != DateTime.MinValue
                                ? x.DateTime.ToString("dd/MM/yyyy hh:mm tt")
                                : "",
                            x.UserName,
                            x.SessionNo,
                            x.Notes
                        }),
                        summary = result.Summary,
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.Users = new SelectList(dropDownBusiness.LoadUsers(), "Id", "Name", sm?.CasherId);
                ViewBag.CashierId = sm?.CasherId;
                ViewBag.NoFrom = sm?.FromNum;
                ViewBag.NoTo = sm?.ToNum;

                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(38)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var clientsBusiness = new ClientsBusiness(uow);
                    var currentSession = await sessionBusiness.GetCurrentSessionId();
                    if (currentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    await clientsBusiness.DeleteClientPaymentAsync(id);
                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpGet]
        [PermissionFilterAttribute(37)]
        public async Task<ActionResult> UnitForm(string id = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ClientPaymentDTO model = null;
                var sessionBusiness = new SessionBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var clientsBusiness = new ClientsBusiness(uow); ;
                var user = User as CustomPrincipal;

                var currentBranch = await uow.db.tbl_branches.FindAsync(user.BranchId, user.SK);
                var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);

                var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                if (CurrentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }
                }

                ViewBag.UseMoneySafeWhileSaleing = currentBranch?.UseMoneySafeWhileSaleing ?? false; // استحدام خزائن رئيسية     
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false; // لا تعاملات بدون خزن

                if (ViewBag.MustUseSafes == true)
                {
                    string cashSafeId = currentMachine?.DefaultMainSafeId?.ToString();
                    string instaSafeId = currentMachine?.DefaultInstaSafeId?.ToString();
                    string vodafoneSafeId = currentMachine?.DefaultVodafoneCashSafeId?.ToString();

                    ViewBag.CashSafe = cashSafeId;
                    ViewBag.InstaSafe = instaSafeId;
                    ViewBag.VodafoneCashSafe = vodafoneSafeId;
                }
                else
                {
                    ViewBag.CashSafe = null;
                    ViewBag.InstaSafe = null;
                    ViewBag.VodafoneCashSafe = null;
                }

                if (ViewBag.UseMoneySafeWhileSaleing == true)
                {
                    ViewBag.Safes = new SelectList(dropDownBusiness.LoadMoneySafes(), "Id", "Name");
                }
                else
                {
                    ViewBag.Safes = null;
                }

                ViewBag.AllSafes = dropDownBusiness.LoadMoneySafes();

                var clients = await uow.db.tbl_clients
                    .Where(p => p.SysK == uow.SysK
                        && p.Is_Deleted != true
                        && p.IsDeleted != true
                        && p.Is_customer == true)
                    .OrderBy(p => p.client_name)
                    .Select(x => new
                    {
                        x.Id,
                        x.client_name,
                        x.client_phone
                    })
                    .ToListAsync();

                ViewBag.AllClients = clients.ToDictionary(
                    x => x.Id,
                    x => $"{x.client_name} | {x.client_phone}"
                );

                if (!string.IsNullOrEmpty(id))
                {
                    model = clientsBusiness.GetClientPaymentById(id);

                    decimal recievedFromAfterDisc = model.RecievedFrom.removeZeros();
                    decimal paidTo = model.PaidTo.removeZeros();
                    decimal discountValue = model.DiscountValue.removeZeros();
                    decimal totalReceivedOld = recievedFromAfterDisc + discountValue;

                    var Depits = (await clientsBusiness.GetCustomerDepits(model.ClientId)).removeZeros();
                    Depits = Depits + totalReceivedOld - paidTo;

                    decimal currentTotalDebits =  Depits - totalReceivedOld + paidTo;
                    ViewBag.TotalDebits = currentTotalDebits.removeZeros().ToString();
                    ViewBag.HasTotalDebits = !string.IsNullOrEmpty(ViewBag.TotalDebits?.ToString()) && ViewBag.TotalDebits.ToString() != "0";

                    ViewBag.PaidTo = paidTo.ToString("G29");
                    ViewBag.DisValue = discountValue.ToString("G29");
                    ViewBag.RecievedFrom = totalReceivedOld.ToString("G29");
                    ViewBag.ReceviedAfterDis = recievedFromAfterDisc.ToString("G29");
                    ViewBag.Notes = model.Notes;
                    ViewBag.DesValue = discountValue.ToString("G29");
                    if (discountValue > 0 && totalReceivedOld > 0)
                    {
                        ViewBag.DiscPer = (discountValue / totalReceivedOld * 100).ToString("G29");
                    }
                    else
                    {
                        ViewBag.DiscPer = "0";
                    }
                    ViewBag.ExistSafeId = model.safes?.FirstOrDefault()?.SafeId;
                    ViewBag.SafeId = model.safes.Select(x => x.SafeId).FirstOrDefault();
                }
                else
                {
                    ViewBag.TotalDebits = "0";
                    ViewBag.OriginalDepits = "0";
                    ViewBag.RecievedFrom = "";
                    ViewBag.PaidTo = "";
                    ViewBag.DiscountValue = "0";
                    ViewBag.FinalAmount = "0";
                    ViewBag.DiscountPercentage = "0";
                    ViewBag.Notes = "";
                    ViewBag.SafeId = null;
                }
                return PartialView("_UnitForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveUnit(ClientPaymentDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var clientsBusiness = new ClientsBusiness(uow);
                    var sessionBusiness = new SessionBusiness(uow);
                    var sessionId = await sessionBusiness.GetCurrentSessionId();
                    if (sessionId == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ShiftMustBeOpened
                        });
                    }

                    dto.SessionId = sessionId;
                    dto.CreatedUserId = user.UserId;
                    dto.BranchId = user.BranchId;

                    var isEdit = !string.IsNullOrWhiteSpace(dto.Id);

                    if (!isEdit)
                    {
                        dto.No = await clientsBusiness.GetPaymentNoAsync();
                    }

                    var paymentId = await clientsBusiness.AddEditClientPaymentAsync(dto, isEdit);

                    return Json(new
                    {
                        success = true,
                        message = isEdit
                            ? Messages.UpdatedSuccessfully
                            : Messages.AddedSuccessfully,
                        reloadTable = true,
                        paymentId = paymentId 
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        public JsonResult PrintPaymentBoon(string paymentId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentId))
                    return Json(new { success = false, message = Messages.TransactionNumberRequired });

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var clientsBusiness = new ClientsBusiness(uow);
                    var data = clientsBusiness.GetClientPaymentBoonReport(paymentId);

                    string reportName = "PaymentBoon.rpt";

                    var pairs = new Dictionary<string, object>
                    {
                        { "CustomerName", data.CustomerName },
                        { "No", data.No },
                        { "Date", data.Date },
                        { "RecievedFrom", data.RecievedFrom },
                        { "PaidTo", data.PaidTo },
                        { "BalanceBefore", data.BalanceBefore },
                        { "Balance", data.Balance },
                        { "DisPer", data.DisPer }
                    };

                    var path = ReportService.GeneratePdf(
                        reportName,
                        null,
                        "",
                        user.UserId,
                        user.Username,
                        user.SK,
                        pairs,
                        null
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
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDepits(string Id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    ClientsBusiness clientsBusiness = new ClientsBusiness(uow);

                    decimal result = await clientsBusiness.GetCustomerDepits(Id);

                    return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    data = 0,
                    message = Messages.ErrorFetchingIndebtedness + ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}