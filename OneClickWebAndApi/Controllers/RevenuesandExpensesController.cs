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
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionLoginKey]
    [Authorize]
    public class RevenuesandExpensesController : Controller
    {
        [PermissionFilterAttribute(266)]
        [HttpGet]
        public async Task<ActionResult> Index(DateSM sm)
        {
            if (sm.FromDate == null || sm.ToDate == null)
            {
                var defaultFrom = DateTime.Today;
                var defaultTo = DateTime.Today.AddDays(1).AddSeconds(-1);

                return RedirectToAction("Index", new
                {
                    FromDate = defaultFrom.ToString("yyyy-MM-ddTHH:mm"),
                    ToDate = defaultTo.ToString("yyyy-MM-ddTHH:mm")
                });
            }

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var revenuesExpensesBusiness = new ReportsBusiness(uow);

                ViewBag.DateFrom = sm.FromDate;
                ViewBag.DateTo = sm.ToDate;

                var result = await revenuesExpensesBusiness.GetIncomeExpensesSummary(sm);

                ViewBag.ShowSearch = false;
                return View(result);
            }
        }

        [HttpPost]
        [PermissionFilterAttribute(266)]
        public async Task<ActionResult> PrintReport(DateSM sm)
        {
            var user = User as CustomPrincipal;
            try
            {
                if (sm.FromDate == null || sm.ToDate == null)
                {
                    var defaultFrom = DateTime.Today;
                    var defaultTo = DateTime.Today.AddDays(1).AddSeconds(-1);
                    sm.FromDate = defaultFrom;
                    sm.ToDate = defaultTo;
                }

                using (var uow = UnitOfWorkHelper.Create(this))
                {
                    var reportsBusiness = new ReportsBusiness(uow);
                    var summary = await reportsBusiness.GetIncomeExpensesSummary(sm);
                    var reportDto = OneClickWebAndApi.Data.ImportantFunctions.ReportFunctions.PrintIncomeOutCome(
                        startDate: sm.FromDate.Value,
                        endDate: sm.ToDate.Value,
                        lastBalance: summary.PreviousBalance.ToString("0.00"),
                        sales: summary.Income.SaleBills.ToString("0.00"),
                        refundPurchases: summary.Income.RefundPurchase.ToString("0.00"),
                        clientPayments: summary.Income.CustomerPayments.ToString("0.00"),
                        inBox: summary.Income.BoxIn.ToString("0.00"),
                        empExpenses: summary.Income.EmployeePayments.ToString("0.00"),
                        totalIncome: summary.Income.TotalInput.ToString("0.00"),
                        purchases: summary.Expense.PurchaseBills.ToString("0.00"),
                        refundSales: summary.Expense.RefundSaleBills.ToString("0.00"),
                        supPayment: summary.Expense.VendorPayments.ToString("0.00"),
                        outBox: summary.Expense.BoxOut.ToString("0.00"),
                        expenses: summary.Expense.Expenses.ToString("0.00"),
                        empPrizes: (summary.Expense.EmployeeAdvance + summary.Expense.EmployeePrize).ToString("0.00"),
                        empSalary: summary.Expense.EmployeeSalaries.ToString("0.00"),
                        totalOutCome: summary.Expense.TotalOutput.ToString("0.00"),
                        currentBalance: summary.FinalBalance.ToString("0.00")
                    );

                    var path = ReportService.GeneratePdf(
                        reportDto.ReportName,
                        reportDto.Query,
                        reportDto.ReportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        reportDto.Pairs,
                        dataSource: reportDto.DataTable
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

        protected override void HandleUnknownAction(string actionName)
        {
            this.RedirectToAction("Index").ExecuteResult(this.ControllerContext);
        }

    }
}