using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace OneClickWebAndApi.Controllers
{
    [Authorize]
    public class VendorsPaymentController : Controller
    {
        [HttpGet]
        [PermissionFilterAttribute(36)]
        public async Task<ActionResult> Index(PaymentCustomersSM sm, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var vendorBusiness = new VendorBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var result = await vendorBusiness.GetPaymentVendors(dto, sm, sortingDto);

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
                            DateTime = x.DateTime != DateTime.MinValue
                                ? x.DateTime.ToString("dd/MM/yyyy hh:mm tt")
                                : "",
                            x.Paidto,
                            x.RecievedFrom,
                            x.Notes,
                            x.UserName,
                            x.SessionNo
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
        [PermissionFilterAttribute(30)]
        public async Task<JsonResult> Delete(string id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);
                    var vendorBusiness = new VendorBusiness(uow);
                    var currentSession = await sessionBusiness.GetCurrentSessionId();
                    if (currentSession == null)
                    {
                        if (Request.IsAjaxRequest())
                        {
                            return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    await vendorBusiness.DeleteVendorPaymentAsync(id);

                    return Json(new { success = true, message = Messages.DeletedSuccessfully });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        [PermissionFilterAttribute(216)]
        public async Task<ActionResult> VendorPaymentForm(string id = null)
        {
            var user = User as CustomPrincipal;

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            using (var uow = UnitOfWorkHelper.Create(this))
            {

                var sessionBusiness = new SessionBusiness(uow);
                var machineSettingBusiness = new MachineSettingBusiness(uow);
                var vendorsBusiness = new VendorBusiness(uow);
                var dropDownBusiness = new DropDownBusiness(uow);
                var model = new VendorPaymentDTO();

                var currentBranch = await uow.db.tbl_branches.FindAsync(user.BranchId, user.SK);
                var currentMachine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);
                var safes = dropDownBusiness.LoadMoneySafes();
                var vendors = dropDownBusiness.LoadAllVendors();
                var safeId = safes.FirstOrDefault()?.Id;

                var CurrentSession = await sessionBusiness.GetCurrentSessionId();
                if (CurrentSession == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, message = Messages.ShiftMustBeOpened }, JsonRequestBehavior.AllowGet);
                    }
                }

                ViewBag.UseMoneySafeWhileSaleing = await machineSettingBusiness.GetUseMoneySafeWhileSaleing();
                ViewBag.MustUseSafes = currentBranch?.MustUseMoneySafeForTrx ?? false; // لا تعاملات بدون خزن
                ViewBag.Vendors = new SelectList(vendors, "Id", "Name");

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
                    ViewBag.Safes = new SelectList(safes, "Id", "Name");
                }
                else
                {
                    ViewBag.Safes = null;
                }

                if (!string.IsNullOrEmpty(id))
                {
                    model = await vendorsBusiness.GetPaymentVendorByIdAsync(id);
                    ViewBag.SupplierCredits = await vendorsBusiness.GetSupplierCredits(model.VendorId);
                    ViewBag.VendorId = model.VendorId;
                    ViewBag.ExistSafeId = model.safes?.FirstOrDefault()?.SafeId;
                    if (model.safes != null && model.safes.Any())
                    {
                        ViewBag.SafeId = model.safes.FirstOrDefault().SafeId;
                    }
                    else
                    {
                        ViewBag.SafeId = null;
                    }
                }

                stopwatch.Stop();
                System.Diagnostics.Debug.WriteLine(
                    $"VendorPaymentForm took: {stopwatch.Elapsed.TotalSeconds:F3} seconds ({stopwatch.ElapsedMilliseconds} ms)"
                );

                return PartialView("_PaymentVendorForm", model);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SaveVendorPaymentForm(VendorPaymentDTO dto)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var sessionBusiness = new SessionBusiness(uow);
                    var vendorsBusiness = new VendorBusiness(uow);

                    var isEdit = !string.IsNullOrWhiteSpace(dto.Id);
                    if (!isEdit)
                    {
                        dto.SessionId = await sessionBusiness.GetCurrentSessionId();
                        dto.BranchId = user.BranchId;
                        dto.CreatedUserId = user.UserId;

                        await vendorsBusiness.AddEditVendorPaymentAsync(dto, false);

                        var savedPayment = await uow.db.tbl_client_payments
                            .Where(x =>
                                x.Client_Id == dto.VendorId &&
                                x.Session_Id == dto.SessionId &&
                                x.SysK == user.SK &&
                                x.IsDeleted != true)
                            .OrderByDescending(x => x.CreatedDate)
                            .FirstOrDefaultAsync();

                        if (savedPayment == null)
                        {
                            return Json(new
                            {
                                success = false,
                                message = Messages.SavedButTransactionNumberUnavailableForPrinting
                            });
                        }

                        return Json(new
                        {
                            success = true,
                            message = Messages.AddedSuccessfully,
                            reloadTable = true,
                            paymentId = savedPayment.Id
                        });
                    }

                    await vendorsBusiness.AddEditVendorPaymentAsync(dto, true);

                    return Json(new
                    {
                        success = true,
                        message = Messages.UpdatedSuccessfully,
                        reloadTable = true,
                        paymentId = dto.Id
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.InnerException?.Message
                           ?? ex.InnerException?.Message
                           ?? ex.Message
                });
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(216)]
        public ActionResult PrintVendorPaymentBoon(string paymentId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentId))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.PleaseSelectRowFirst
                    });
                }
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var user = User as CustomPrincipal;
                    var report = ReportFunctions.PrintVendorPaymentBon(
                        paymentId,
                        uow
                    );

                    var path = ReportService.GeneratePdf(
                        report.ReportName,
                        report.Query,
                        report.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        report.Pairs,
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
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.InnerException?.Message
                           ?? ex.InnerException?.Message
                           ?? ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetDepits(string Id)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var vendorBusiness = new VendorBusiness(uow);

                    decimal result = await vendorBusiness.GetSupplierCredits(Id);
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