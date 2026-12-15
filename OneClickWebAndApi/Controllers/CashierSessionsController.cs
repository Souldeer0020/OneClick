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
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickBusiness.Helpers;
namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class CashierSessionsController : Controller
    {
        private string lang => LocalizationHelper.CurrentLanguage;

        [PermissionFilterAttribute(80)]
        [HttpGet]
        public async Task<ActionResult> Index( string CashierId = "", int? FromNum = null, int? ToNum = null, DateTime? FromDate = null, DateTime? ToDate = null, int? BranchId = null, int pageIndex = 1, string search = "", SortingDto sortingDto = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                var hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                var currentBranchId = uow.BranchId;

                if (hasUseAllBranchesPermission)
                {
                    BranchId = BranchId ?? currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(), "Id", "Name", BranchId);
                }
                else
                {
                    BranchId = currentBranchId;
                    ViewBag.Branches = new SelectList(
                        dropDownBusiness.LoadBranches(currentBranchId),
                        "Id", "Name", currentBranchId);
                }

                var sm = new SessionSM
                {
                    CashierId = CashierId,
                    FromNum = FromNum,
                    ToNum = ToNum,
                    FromDate = FromDate,
                    ToDate = ToDate,
                    BranchId = BranchId
                };

                var dto = new PaginationDTO
                {
                    Page = pageIndex,
                    Search = search?.Trim()
                };

                var sessionBusiness = new SessionBusiness(uow);
                var result = await sessionBusiness.GetCasherSessions(dto, sm, sortingDto);

                if (result == null)
                {
                    if (Request.IsAjaxRequest())
                    {
                        return Json(new { success = false, data = new List<CasherSessionsVM>() }, JsonRequestBehavior.AllowGet);
                    }
                    return RedirectToAction("Index");
                }

                if (Request.IsAjaxRequest())
                {
                    var culture = System.Threading.Thread.CurrentThread.CurrentUICulture.Name == "ar" ? new System.Globalization.CultureInfo("ar-EG") : new System.Globalization.CultureInfo("en-US");

                    return Json(new
                    {
                        success = true,
                        data = result.Data.Select(x => new
                        {
                            x.CasherSessionId,
                            x.No,
                            x.DayInWeek,
                            DateFrom = !string.IsNullOrWhiteSpace(x.DateFrom) ? Convert.ToDateTime(x.DateFrom).ToString("dd-MM-yyyy") : "",
                            DateTo = !string.IsNullOrWhiteSpace(x.DateTo) ? Convert.ToDateTime(x.DateTo).ToString("dd-MM-yyyy") : "",
                            SessionStartTime = !string.IsNullOrWhiteSpace(x.SessionStartTime) ? Convert.ToDateTime(x.SessionStartTime).ToString("hh:mm tt", culture) : "",
                            SessionEndTime = !string.IsNullOrWhiteSpace(x.SessionEndTime) ? Convert.ToDateTime(x.SessionEndTime).ToString("hh:mm tt", culture) : "",
                            StartDateTime = !string.IsNullOrWhiteSpace(x.DateFrom) && !string.IsNullOrWhiteSpace(x.SessionStartTime) ? Convert.ToDateTime(x.DateFrom).ToString("yyyy-MM-dd") + "T" + Convert.ToDateTime(x.SessionStartTime).ToString("HH:mm") : "",
                            EndDateTime = !string.IsNullOrWhiteSpace(x.DateTo) && !string.IsNullOrWhiteSpace(x.SessionEndTime) ? Convert.ToDateTime(x.DateTo).ToString("yyyy-MM-dd") + "T" + Convert.ToDateTime(x.SessionEndTime).ToString("HH:mm") : "",
                            x.UserName,
                            x.PreBalance,
                            x.FinalBalance,
                            x.CasherFinalValue,
                            x.Difference
                        }),
                        totalCount = result.TotalCounts,
                        page = result.PageNumber,
                        pageSize = result.PageSize,
                        totalPages = result.TotalPages
                    }, JsonRequestBehavior.AllowGet);
                }

                ViewBag.Users = dropDownBusiness.LoadUsers();
                ViewBag.SelectedCashierId = sm.CashierId;
                ViewBag.JournalNoFrom = sm.FromNum;
                ViewBag.JournalNoTo = sm.ToNum;
                ViewBag.DateFrom = sm.FromDate?.ToString("yyyy-MM-dd");
                ViewBag.DateTo = sm.ToDate?.ToString("yyyy-MM-dd");
                ViewBag.BranchId = BranchId;
                ViewBag.ShowSearch = false;

                //for pagination
                ViewBag.CurrentPage = result?.PageNumber ?? pageIndex;
                ViewBag.TotalPages = result?.TotalPages ?? 1;

                return View(result);
            }
        }

        [PermissionFilterAttribute(110)]
        [HttpPost]
        public async Task<ActionResult> UpdateActualAmount(string sessionId, decimal casherFinalValue, DateTime dateFrom, DateTime? dateTo)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);

                    var result = await sessionBusiness.UpdateCasherFinalValueAsync(sessionId, casherFinalValue, dateFrom, dateTo);

                    return Json(new
                    {
                        success = result,
                        message = result ? Messages.AddedSuccessfully : Messages.DataUpdateFailed,
                        startDateTime = result ? dateFrom.ToString("yyyy-MM-ddTHH:mm") : "",
                        endDateTime = result && dateTo.HasValue ? dateTo.Value.ToString("yyyy-MM-ddTHH:mm") : ""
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

        [PermissionFilterAttribute(110)]
        [HttpPost]
        public async Task<ActionResult> UpdateOpeningBalance(string sessionId, decimal newPreBalance, DateTime dateFrom, DateTime? dateTo)
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);

                    var result = await sessionBusiness.UpdateOpeningBalanceAsync(sessionId, newPreBalance, dateFrom, dateTo);

                    return Json(new
                    {
                        success = result,
                        message = result ? Messages.AddedSuccessfully : Messages.DataUpdateFailed,
                        startDateTime = result ? dateFrom.ToString("yyyy-MM-ddTHH:mm") : "",
                        endDateTime = result && dateTo.HasValue ? dateTo.Value.ToString("yyyy-MM-ddTHH:mm") : ""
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

        [PermissionFilterAttribute(110)]
        [HttpPost]
        public async Task<ActionResult> RecalculateFinalBalanceForAllShift()
        {
            try
            {
                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);

                    var result = await sessionBusiness.RecalculateFinalBalanceForAllShift();

                    return Json(new
                    {
                        success = result,
                        message = result ? Messages.AllShiftsUpdatedSuccessfully : Messages.FinalBalanceRecalculationFailed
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

        [PermissionFilterAttribute(116)]
        [HttpGet]
        public async Task<ActionResult> CashierSessionsDetails(string sessionId = "", int pageIndex = 1, int pageSize = 10, string search = "")
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var user = User as CustomPrincipal;
                var sessionBusiness = new SessionBusiness(uow);
                var sessionDetailsRows = sessionBusiness.GetSessionDetailsRows(sessionId);
                var result = await sessionBusiness.GetSessionReportExact(sessionId);
                var dropDownBusiness = new DropDownBusiness(uow);

                // Session Details Rows
                ViewBag.SessionDetailsRows = sessionDetailsRows;

                ViewBag.Users = dropDownBusiness.LoadUsers();

                ViewBag.SessionNo = result.SessionNo;
                ViewBag.CasherName = result.CasherName;
                ViewBag.MachineName = result.MachineName;
                ViewBag.BranchName = result.BranchName;
                ViewBag.OpenBalance = result.OpenBalance;
                ViewBag.FinalTotal = result.FinalTotal;
                ViewBag.StartDate = result.StartDate;
                ViewBag.EndDate = result.EndDate;
                ViewBag.Diference = result.Diference ?? "0";
                ViewBag.CasherFinalValue = result.CasherFinalValue ?? "0";
                ViewBag.Status = result.Status;
                ViewBag.PaidCAsh = result.PaidCAsh;
                ViewBag.PaidVis = result.PaidVis;
                ViewBag.PersonCount = result.PersonCount;

                ViewBag.SalesCount = result.SalesCount;
                ViewBag.SaleFinalTotals = result.SaleFinalTotals;
                ViewBag.SalePaidTotals = result.SalePaidTotals;
                ViewBag.SalePaidVisaTotals = result.SalePaidVisaTotals;
                ViewBag.SaleRestTotals = result.SaleRestTotals;
                ViewBag.SaleTaxTotals = result.SaleTaxTotals;

                ViewBag.SalesRefundCount = result.SalesRefundCount;
                ViewBag.SalesRefundFinalTotals = result.SalesRefundFinalTotals;
                ViewBag.SalesRefundPaidTotals = result.SalesRefundPaidTotals;
                ViewBag.SalesRefundRestTotals = result.SalesRefundRestTotals;
                ViewBag.SalesRefundTaxTotals = result.SalesRefundTaxTotals;

                ViewBag.PurchasesCount = result.PurchasesCount;
                ViewBag.PurchasesFinalTotals = result.PurchasesFinalTotals;
                ViewBag.PurchasesPaidTotals = result.PurchasesPaidTotals;
                ViewBag.PurchasesRestTotals = result.PurchasesRestTotals;
                ViewBag.PurchasesTaxTotals = result.PurchasesTaxTotals;

                ViewBag.PurchasesRefundCount = result.PurchasesRefundCount;
                ViewBag.PurchasesRefundFinalTotals = result.PurchasesRefundFinalTotals;
                ViewBag.PurchasesRefundPaidTotals = result.PurchasesRefundPaidTotals;
                ViewBag.PurchasesRefundRestTotals = result.PurchasesRefundRestTotals;
                ViewBag.PurchasesRefundTaxTotals = result.PurchasesRefundTaxTotals;

                ViewBag.ExpencesCount = result.ExpencesCount;
                ViewBag.ExpencesTotal = result.ExpencesTotal;

                ViewBag.EmpSalaries = result.EmpSalaries;
                ViewBag.EmpAdvances = result.EmpAdvances;
                ViewBag.EmpPayments = result.EmpPayments;
                ViewBag.EmpPrizes = result.EmpPrizes;

                ViewBag.PaidCount = result.PaidCount;
                ViewBag.ClientPaidTotal = result.ClientPaidTotal;
                ViewBag.RecieveCount = result.RecieveCount;
                ViewBag.ClientRecieveTotal = result.ClientRecieveTotal;

                ViewBag.BoxInCount = result.BoxInCount;
                ViewBag.BoxOutCount = result.BoxOutCount;
                ViewBag.BoxInTotal = result.BoxInTotal;
                ViewBag.BoxOutTotal = result.BoxOutTotal;
                var Machine = await uow.db.tbl_cashier_machines.FindAsync(user.MachineId, user.SK);

                if (Machine != null)
                {
                    var DefaultMainSafes = Machine.DefaultMainSafeId;
                    var DefaultInstaSafes = Machine.DefaultInstaSafeId;
                    var DefaultVodafoneSafes = Machine.DefaultVodafoneCashSafeId;

                    // حساب قيم الخزن لكل قسم
                    var MainSafes_Result = sessionBusiness.Get_SasfeBalance(DefaultMainSafes, sessionId);
                    var Insta_Result = sessionBusiness.Get_SasfeBalance(DefaultInstaSafes, sessionId);
                    var Vodafone_Result = sessionBusiness.Get_SasfeBalance(DefaultVodafoneSafes, sessionId);

                    // ================= المشتريات =================
                    ViewBag.PurchasesVodafone = Vodafone_Result?.Purchase_Balence ?? 0;
                    ViewBag.PurchasesInstaPay = Insta_Result?.Purchase_Balence ?? 0;
                    ViewBag.PurchasesMainSafe = MainSafes_Result?.Purchase_Balence ?? 0;

                    // ================= مرتجع المشتريات =================
                    ViewBag.PurRefundVodafone = Vodafone_Result?.PurchaseRefund_Balence ?? 0;
                    ViewBag.PurRefundInstaPay = Insta_Result?.PurchaseRefund_Balence ?? 0;
                    ViewBag.PurRefundMainSafe = MainSafes_Result?.PurchaseRefund_Balence ?? 0;

                    // ================= المبيعات =================
                    ViewBag.SalesVodafone = Vodafone_Result?.Sale_Balence ?? 0;
                    ViewBag.SalesInstaPay = Insta_Result?.Sale_Balence ?? 0;
                    ViewBag.SalesMainSafe = MainSafes_Result?.Sale_Balence ?? 0;

                    // ================= مرتجع المبيعات =================
                    ViewBag.SalesRefundVodafone = Vodafone_Result?.SaleRefund_Balence ?? 0;
                    ViewBag.SalesRefundInstaPay = Insta_Result?.SaleRefund_Balence ?? 0;
                    ViewBag.SalesRefundMainSafe = MainSafes_Result?.SaleRefund_Balence ?? 0;

                    // ================= المصروفات =================
                    ViewBag.ExpencesVodafone = Vodafone_Result?.Expenses_Balence ?? 0;
                    ViewBag.ExpencesInstaPay = Insta_Result?.Expenses_Balence ?? 0;
                    ViewBag.ExpencesMainSafe = MainSafes_Result?.Expenses_Balence ?? 0;

                    // ================= الرواتب =================
                    ViewBag.EmpVodafone = Vodafone_Result?.SalariesAndAdvance_Balence ?? 0;
                    ViewBag.EmpInstaPay = Insta_Result?.SalariesAndAdvance_Balence ?? 0;
                    ViewBag.EmpMainSafe = MainSafes_Result?.SalariesAndAdvance_Balence ?? 0;

                    // ================= سداد العملاءوالموردين =================
                    ViewBag.ClientsVodafone = Vodafone_Result?.PaymentClientsAndVendors_Balence ?? 0;
                    ViewBag.ClientsInstaPay = Insta_Result?.PaymentClientsAndVendors_Balence ?? 0;
                    ViewBag.ClientsMainSafe = MainSafes_Result?.PaymentClientsAndVendors_Balence ?? 0;

                    // ================= سحب وايداع من الصندوق =================
                    ViewBag.BoxVodafone = Vodafone_Result?.BoxInAndOut_Balence ?? 0;
                    ViewBag.BoxInstaPay = Insta_Result?.BoxInAndOut_Balence ?? 0;
                    ViewBag.BoxMainSafe = MainSafes_Result?.BoxInAndOut_Balence ?? 0;

                    // ================= الإجماليات النهائية للخزن =================
                    ViewBag.GrandTotalVodafone = Vodafone_Result?.TotalBalance ?? 0;
                    ViewBag.GrandTotalInstaPay = Insta_Result?.TotalBalance ?? 0;
                    ViewBag.GrandTotalMainSafe = MainSafes_Result?.TotalBalance ?? 0;

                }

                ViewBag.IsDone = uow.db.tbl_casher_sessions.Find(sessionId, uow.SysK).DateTo != null ? true : false;

                ViewBag.ShowSearch = false;
                return View(result);
            }
        }

        #region Print Session Details

        //private ActionResult ReturnReport(ReportDTO report)
        //{
        //    if (report == null)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = Messages.ReportNotFound
        //        });
        //    }

        //    return Json(new
        //    {
        //        success = true,
        //        report = report
        //    });
        //}

        [PermissionFilterAttribute(110)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> PrintDailySalesReport(string sessionId)
        {
            try
            {
                if (!(User is CustomPrincipal user))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.AccessDenied
                    });
                }

                if (string.IsNullOrWhiteSpace(sessionId))
                {
                    return Json(new
                    {
                        success = false,
                        message = Messages.SessionNotFound
                    });
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var sessionBusiness = new SessionBusiness(uow);

                    int langIndex = lang.StartsWith("ar", StringComparison.OrdinalIgnoreCase) ? 0 : 1;

                    var data = await sessionBusiness.GetDailySalesReport(sessionId, langIndex);

                    if (data == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ReportNotFound
                        });
                    }

                    var path = ReportService.GeneratePdf(
                        data.ReportName,
                        null,
                        data.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        parameters: data.Pairs,
                        dataSource: data.Items
                    );

                    if (string.IsNullOrWhiteSpace(path))
                    {
                        return Json(new
                        {
                            success = false,
                            message = Messages.ReportNotFound
                        });
                    }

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
                    message = Messages.ErrorOccurred
                });
            }
        }

        // ==================== All Actions Print For Session Details ====================
        [PermissionFilterAttribute(116)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PrintSessionDetails(string SessionId, string reportType)
        {
            var user = User as CustomPrincipal;
            try
            {
                if (!(user is CustomPrincipal))
                    return Json(new { success = false, message = Messages.AccessDenied });

                if (string.IsNullOrWhiteSpace(SessionId))
                    return Json(new { success = false, message = Messages.SessionNotFound });

                if (string.IsNullOrWhiteSpace(reportType))
                    return Json(new { success = false, message = Messages.ReportTypeNotFound });

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    ReportDTO report;

                    switch (reportType.Trim().ToLowerInvariant())
                    {
                        case "purchases":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintPurchaseBillsReport(SessionId, uow);
                            break;

                        case "sales":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintSaleBillsReport(SessionId, uow);
                            break;

                        case "purchasereturns":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintRefundPurchaseReport(SessionId, uow);
                            break;

                        case "salesreturns":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintRefundSaleReport(SessionId, uow);
                            break;

                        case "expenses":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintExpensesReport(SessionId, uow);
                            break;

                        case "employee":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintSalaryPrizePunishmentsExpensesReport(SessionId, uow);
                            break;

                        case "clientsvendors":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintClientsPaymentsReport(SessionId, uow);
                            break;

                        case "cashbox":
                            report = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                                .PrintBoxInOutReport(SessionId, uow);
                            break;

                        default:
                            return Json(new
                            {
                                success = false,
                                message = Messages.InvalidReportType
                            });
                    }

                    var path = ReportService.GeneratePdf(
                        report.ReportName,
                        report.Query,
                        report.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        parameters: report.Pairs,
                        dataSource: report.DataTable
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

        // ==================== طباعة تفاصيل الوردية ====================
        [PermissionFilterAttribute(116)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> PrintSessionSummary(string SessionId)
        {
            var totalWatch = Stopwatch.StartNew();

            if (!(User is CustomPrincipal user))
                return Json(new { success = false, message = Messages.AccessDenied });

            try
            {
                if (string.IsNullOrWhiteSpace(SessionId))
                    return Json(new { success = false, message = Messages.SessionNotFound });

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var reportWatch = Stopwatch.StartNew();

                    var report = await OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions
                        .PrintAllDetailsReport(SessionId, uow);

                    reportWatch.Stop();

                    var pdfWatch = Stopwatch.StartNew();

                    var path = ReportService.GeneratePdf(
                        report.ReportName,
                        report.Query,
                        report.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        parameters: report.Pairs,
                        dataSource: report.DataTable  
                    );

                    pdfWatch.Stop();
                    totalWatch.Stop();

                    return Json(new
                    {
                        success = true,
                        pdfUrl = path,

                        reportBuildMilliseconds = reportWatch.ElapsedMilliseconds,
                        pdfGenerateMilliseconds = pdfWatch.ElapsedMilliseconds,
                        totalMilliseconds = totalWatch.ElapsedMilliseconds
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

        #endregion
        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}