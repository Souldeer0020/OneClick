using OneClickBusiness.Business;
using OneClickBusiness.Common.Enums;
using OneClickBusiness.DTOS;
using OneClickBusiness.Helpers;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickData.Extentions;
using OneClickData.Services;
using OneClickWebAndApi.Data;
using OneClickWebAndApi.Data.ImportantFunctions;
using OneClickWebAndApi.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace OneClickWebAndApi.Controllers
{
    [SessionState(System.Web.SessionState.SessionStateBehavior.ReadOnly)]
    [SessionLoginKey]
    [Authorize]
    public class ReportsController : Controller
    {
        private CustomPrincipal user => User as CustomPrincipal;

        private string lang => LocalizationHelper.CurrentLanguage;

        private int? NormalizeNonNegative(int? value)
        {
            if (!value.HasValue)
                return null;

            return Math.Max(0, value.Value);
        }

        public ActionResult BoxInOutReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                return View();
            }
        }

        public ActionResult BoxInOutReport_Print(
            int? fromNum,
            int? toNum,
            DateTime? fromDate,
            DateTime? toDate,
            int langIndex)
        {
            fromNum = NormalizeNonNegative(fromNum);
            toNum = NormalizeNonNegative(toNum);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var boxInOutBusiness = new BoxInOutBusiness(uow);

                var sm = new DateNumberSM
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    FromNum = fromNum,
                    ToNum = toNum
                };

                var data = boxInOutBusiness.GetBoxInOutReport(sm, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public ActionResult CategoeyReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                return View();
            }
        }
        public ActionResult CategoeyReport_Print(int? fromNo, int? toNo, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var categoryBusiness = new CategoryBusiness(uow);
                ReportDTO data = categoryBusiness.GetCategoriesReport(fromNo, toNo, langIndex);

                var path = ReportService.GeneratePdf(
                            data.ReportName,
                            data.Query,
                            data.ReportTitle,
                            user.UserId,
                            user.Username,
                            user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public ActionResult ClientPaymentsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllClients = dropDownBusiness.LoadAllClients();
                return View();
            }
        }
        public ActionResult ClientPaymentsReport_Print(PaymentCustomersSM sm, int langIndex)
        {
            sm.FromNum = NormalizeNonNegative(sm.FromNum);
            sm.ToNum = NormalizeNonNegative(sm.ToNum);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var clientsBusiness = new ClientsBusiness(uow);
                ClientPaymentsReportDTO data = clientsBusiness.GetClientPaymentsReport(sm);

                string reportName = langIndex == 1 ? "ClientPaymentsReport_EN.rpt" : "ClientPaymentsReport_AR.rpt";
                string reportTitle = langIndex == 1 ? "Client Payments Report" : "تقرير سداد العملاء ";
              

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    reportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    null,
                    data.Rows.ToArray());

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public ActionResult ComponentReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                return View();
            }
        }
        public ActionResult ComponentReport_Print(int? fromNo, int? toNo, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var componentBusiness = new OneClickBusiness.Business.ComponentBusiness(uow);

                ReportDTO data = componentBusiness.GetComponentReport(fromNo, toNo, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public async Task<ActionResult> CaptainAccountReport_View(string captainId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var sessionBusiness = new SessionBusiness(uow);

                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();
                ViewBag.CurrentSession = await sessionBusiness.GetCurrentSessionId();
                ViewBag.AllCaptains = dropDownBusiness.LoadAllCaptains();
                ViewBag.CaptainId = captainId;

                return View();
            }
        }

        public async Task<ActionResult> CaptainAccountReport_Print(
            string captainId,
            string sessionId,
            int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var reportFunctions = new OneClickBusiness.ReportMaker.ReportFunctions(uow); 
                var data = await reportFunctions.PrintCaptainAccountReport(captainId, sessionId, langIndex);
                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs);
                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DeliveryAccountReport_View(string deliveryId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();
                ViewBag.AllDeliveries = dropDownBusiness.LoadDeliveryMen();
                ViewBag.DeliveryId = deliveryId;

                return View();
            }
        }

        public async Task<ActionResult> DeliveryAccountReport_Print(
            string deliveryId,
            DateTime? fromDate,
            DateTime? toDate,
            string sessionId,
            int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var reportFunctions = new OneClickBusiness.ReportMaker.ReportFunctions(uow);

                var sm = new DateSM
                {
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var data = await reportFunctions.DeliveryAccountReport(deliveryId, sm, sessionId,langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeAttendanceReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllCashier = dropDownBusiness.LoadUsers();

                return View();
            }
        }
        public ActionResult EmployeeAttendanceReport_Print(DateTime? fromDate, DateTime? toDate, string employeeId, string userId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);
                var data = employeesBusiness.GetEmployeeAttendanceReport(fromDate, toDate, employeeId, userId, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeAdvancesReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllCashier = dropDownBusiness.LoadUsers();
                return View();
            }
        }
        public ActionResult EmployeeAdvancesReport_Print(DateTime? fromDate, DateTime? toDate, string employeeId, string userId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetEmployeeAdvancesReport(fromDate, toDate, employeeId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeConsumptionsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllCashier = dropDownBusiness.LoadUsers();

                return View();
            }
        }
        public ActionResult EmployeeConsumptionsReport_Print(DateTime? fromDate, DateTime? toDate, string employeeId, string userId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetEmployeeConsumptionsReport(fromDate, toDate, employeeId, userId, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public ActionResult EmployeeDataReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();

                return View();
            }
        }
        public ActionResult EmployeeDataReport_Print(string EmpId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetEmployeeReport(EmpId, langIndex, null);

                var path = ReportService.GeneratePdf(
                                data.ReportName,
                                data.Query,
                                data.ReportTitle,
                                user.UserId,
                                user.Username,
                                user.SK, data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();

                return View();
            }
        }
        public ActionResult EmployeeReport_Print(int? fromNo, int? toNo, string EmployeeId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetEmployeesReport(fromNo, toNo, EmployeeId, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeePaymentsManagerReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllCashier = dropDownBusiness.LoadUsers();

                return View();
            }
        }
        public ActionResult EmployeePaymentsManagerReport_Print(DateTime? fromDate, DateTime? toDate, string EmployeeId, string CashierId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetEmployeesPaymentsReport(fromDate, toDate, EmployeeId, CashierId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeePrizesPunishmentsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllCashier = dropDownBusiness.LoadUsers();

                return View();
            }
        }
        public ActionResult EmployeePrizesPunishmentsReport_Print(int? fromNo, int? toNo, DateTime? fromDate, DateTime? toDate, string EmployeeId, string CashierId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetPrizesPunishmentsReport(fromNo, toNo, fromDate, toDate, EmployeeId, CashierId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK,data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeSalariesReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.AllCashier = dropDownBusiness.LoadUsers();

                return View();
            }
        }
        public ActionResult EmployeeSalariesReport_Print(int? fromNo, int? toNo, DateTime? fromDate, DateTime? toDate, string EmployeeId, string CashierId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetSalariesReport(fromNo, toNo, fromDate, toDate, EmployeeId, CashierId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeStatementReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                ViewBag.AllBranches = uow.db.tbl_branches
                    .Where(x => x.SysK == uow.SysK)
                    .ToList();

                ViewBag.CurrentBranchId = uow.BranchId;

                return View();
            }
        }

        public ActionResult EmployeeStatementReport_GetEmployees(int? branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (!branchId.HasValue || branchId <= 0)
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);

                var dropDownBusiness = new DropDownBusiness(uow);

                var employees = dropDownBusiness.LoadEmployees(branchId)
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Name
                    })
                    .ToList();

                return Json(employees, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EmployeeStatementReport_Print(
            int? branchId,
            string employeeId,
            DateTime? fromDate,
            DateTime? toDate,
            int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                if (string.IsNullOrEmpty(employeeId))
                    return Json(new { error = Messages.EmployeeNotFound }, JsonRequestBehavior.AllowGet);

                bool employeeExists = uow.db.tbl_employees.Any(x =>
                    x.Id == employeeId &&
                    x.BranchID == branchId &&
                    x.SysK == uow.SysK &&
                    x.IsDeleted != true &&
                    x.Deleted != true);

                if (!employeeExists)
                    return Json(new { error = Messages.EmployeeNotFound }, JsonRequestBehavior.AllowGet);

                var employeesBusiness = new EmployeesBusiness(uow);

                ReportDTO data = employeesBusiness.GetEmployeeStatementReport(
                    employeeId,
                    fromDate,
                    toDate,
                    langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ExpencesReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllEmployee = dropDownBusiness.LoadEmployees();
                ViewBag.ExpencesSide = dropDownBusiness.LoadExpensesSide();

                return View();
            }
        }
        public ActionResult ExpencesReport_Print(int? fromNo, int? toNo, DateTime? fromDate, DateTime? toDate, string ExpencesSideId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var expensesBusiness = new ExpensesBusiness(uow);

                ReportDTO data = expensesBusiness.GetExpencesReport(fromNo, toNo, fromDate, toDate, ExpencesSideId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public ActionResult ExpencesReportSmall_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.ExpencesSide = dropDownBusiness.LoadExpensesSide();

                return View();
            }
        }
        public ActionResult ExpencesReportSmall_Print(int? fromNo, int? toNo, DateTime? fromDate, DateTime? toDate, string ExpencesSideId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var expensesBusiness = new ExpensesBusiness(uow);

                ReportDTO data = expensesBusiness.GetExpencesSmallReport(fromNo, toNo, fromDate, toDate, ExpencesSideId, langIndex);

                var path = ReportService.GeneratePdf(
                                            data.ReportName,
                                            data.Query,
                                            data.ReportTitle,
                                            user.UserId,
                                            user.Username,
                                            user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        // تقرير الجرد العام
        public ActionResult InventoryAdjustmentcsReport_View ()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Branches = dropDownBusiness.LoadBranches();
                ViewBag.Stores = dropDownBusiness.LoadStores();

                return View();
            }
        }
        //
        [HttpGet]
        public async Task<ActionResult> GetStoresByBranch(int branchId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);

                var storesList = stores.Select(s => new
                {
                    Value = s.Id,
                    Text = s.Name
                }).ToList();

                var branchManager = await uow.db.tbl_branches.Where(p => p.Id == branchId && p.SysK == user.SK).Select(x => x.branch_manager).FirstOrDefaultAsync();

                return Json(new { stores = storesList, branchManager = branchManager ?? "" }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult InventoryAdjustmentcsReport_Print(int? fromNo, int? toNo, DateTime? fromDate, DateTime? toDate, string BranchId, string StoreId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);

                ReportDTO data = inventorySettlementBusiness.GetInventorySettlementReport(fromNo, toNo, fromDate, toDate, BranchId, StoreId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        // استماره جرد الخامات
        public ActionResult InventoryComponentReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.ComponentCategory = dropDownBusiness.LoadComponentCategories();
                ViewBag.Stores = dropDownBusiness.LoadStores();
                ViewBag.Branches = dropDownBusiness.LoadBranches();

                return View();
            }
        }
        public ActionResult InventoryComponentReport_Print(string ComponentCategory, string StoreId, int BranchId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);

                ReportDTO data = inventorySettlementBusiness.GetInventorySettlementComponentReport(ComponentCategory, BranchId, StoreId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK,
                                        data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        // استماره جرد الاصناف
        public ActionResult InventoryReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Category = dropDownBusiness.LoadCategories();
                ViewBag.Stores = dropDownBusiness.LoadStores();
                ViewBag.Branches = dropDownBusiness.LoadBranches();

                return View();
            }
        }
        public ActionResult InventoryReport_Print(string Category, string StoreId, int BranchId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var inventorySettlementBusiness = new InventorySettlementBusiness(uow);

                ReportDTO data = inventorySettlementBusiness.GetInventorySettlementItemReport(Category, BranchId, StoreId, langIndex);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK, data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ProductCollectionSalesReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllBranches = dropDownBusiness.LoadBranches();    
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();    
                ViewBag.AllCategories = dropDownBusiness.LoadCategories(); 
                ViewBag.AllCaptains = dropDownBusiness.LoadAllCaptains();
                ViewBag.AllBillTypes = Enum
                           .GetValues(typeof(OrderType))
                           .Cast<OrderType>()
                           .Select(o => new
                           {
                               Value = ((int)o).ToString(),         
                               Text = OneClickBusiness.Common.Helper.ToArabic(o) ?? o.ToString()
                           })
                           .ToList();

                return View();
            }
        }

        public ActionResult ProductCollectionSalesReport_Print(
            DateTime? fromDate,
            DateTime? toDate,
            int? branchId,
            DateTime? sessionDate,
            string sessionId,
            string categoryId,
            int? menuId,
            string billType,
            string captainId,
            string search = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var collectionProductsBusiness = new CollectionProductsBusiness(uow);

                var sm = new CollectionSaleProductsSM
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    BranchId = branchId,
                    SessionDate = sessionDate,
                    SessionId = sessionId,
                    CategoryId = categoryId,
                    MenuId = menuId,
                    BillType = billType,
                    CaptainId = captainId,
                    //LangIndex = langIndex
                };

                if (!string.IsNullOrEmpty(sm.BillType))
                {
                    sm.BillType = OneClickBusiness.Common.Helper.ToArabic(
                        (OrderType)int.Parse(sm.BillType)
                    );
                }

                DataTable data = collectionProductsBusiness.GetItemsSoldQuantityAdo(
                    sm.BranchId != null ? sm.BranchId : null,
                    string.IsNullOrEmpty(sm.SessionId) ? null : sm.SessionId,
                    string.IsNullOrEmpty(sm.CategoryId) ? null : sm.CategoryId,
                    string.IsNullOrEmpty(sm.BillType) ? null : sm.BillType,
                    sm.FromDate != null ? sm.FromDate : null,
                    sm.ToDate != null ? sm.ToDate : null,
                    string.IsNullOrEmpty(search) ? null : search,
                    sm.MenuId != null ? sm.MenuId : null,
                    sm.SessionDate != null ? sm.SessionDate : null,
                    string.IsNullOrEmpty(sm.CaptainId) ? null : sm.CaptainId
                 
                );

                string reportName = langIndex == 1 ? "ProductCollectionSalesEN.rpt" : "ProductCollection.rpt";
                string reportTitle = langIndex == 1 ? "Product Collection Report" : "تجميع الأصناف";

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    "",
                    user.UserId,
                    user.Username,
                    user.SK,
                    null,
                    data);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult PurchaseProductCollectionReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllBranches = dropDownBusiness.LoadBranches();     
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();   
                ViewBag.AllCategories = dropDownBusiness.LoadCategories();  

                return View();
            }
        }

        public ActionResult PurchaseProductCollectionReport_Print(
            DateTime? fromDate,
            DateTime? toDate,
            int? branchId,
            DateTime? sessionDate,
            string sessionId,
            string categoryId,
            int? menuId,
            string search,
            bool useSmallPaper,int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var collectionProductsBusiness = new CollectionProductsBusiness(uow);

                var sm = new CollectionPurchaseProductsSM
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    BranchId = branchId,
                    SessionDate = sessionDate,
                    SessionId = sessionId,
                    CategoryId = categoryId,
                    MenuId = menuId,
                    Search = search,
                    UseSmallPaper = useSmallPaper,
                    LangIndex = langIndex
                };

                var data = collectionProductsBusiness.GetPurchaseProductCollectionReport(sm);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PurchaseComponentsCollectionReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllBranches = dropDownBusiness.LoadBranches();     
                ViewBag.AllSessions = dropDownBusiness.LoadAllSessions();   
                ViewBag.AllCategories = dropDownBusiness.LoadCategories(); 

                return View();
            }
        }

        public ActionResult PurchaseComponentsCollectionReport_Print(
            DateTime? fromDate,
            DateTime? toDate,
            int? branchId,
            DateTime? sessionDate,
            string sessionId,
            string categoryId,
            int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var collectionComponentsBusiness = new CollectionComponentsBusiness(uow);

                var sm = new CollectionPurchaseComponentsSM
                {
                    FromDate = fromDate,
                    ToDate = toDate,
                    BranchId = branchId,
                    SessionDate = sessionDate,
                    SessionId = sessionId,
                    CategoryId = categoryId,
                    LangIndex=langIndex


                };

                var data = collectionComponentsBusiness.GetPurchaseComponentsCollectionReport(sm);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult PurchaseBillsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                
                string query = $@"
        SELECT 
            tbl_casher_sessions.Id,
    N'الجلسة رقم ' + CAST(tbl_casher_sessions.No AS NVARCHAR)
    + N' || من: ' + ISNULL(CONVERT(NVARCHAR, tbl_casher_sessions.DateFrom, 120), N'')
    + N' || إلى: ' + ISNULL(CONVERT(NVARCHAR, tbl_casher_sessions.DateTo, 120), N'')
    AS SessionText
        FROM tbl_casher_sessions
where (IsDeleted = 0 Or IsDeleted is null) And SysK = '{uow.SysK}' 
        ORDER BY tbl_casher_sessions.No DESC";

                var da = new SqlDataAdapter(query, uow.CS);
                var dt = new DataTable();
                da.Fill(dt);

                var sessions = dt.AsEnumerable().Select(x => new
                {
                    Id = x["Id"],
                    SessionText = x["SessionText"].ToString()
                }).ToList();

                ViewBag.Sessions = new SelectList(
                    sessions,
                    "Id",
                    "SessionText"
                );

                ViewBag.Clients = dropDownBusiness.LoadAllVendors();
                ViewBag.Delivery = dropDownBusiness.LoadDeliveryMen();

                return View();
            }
        }
        public ActionResult PurchaseBillsReport_Print(PurchaseBillsSM sm, string SessionId, int langIndex)
        {
            sm.FromNum = NormalizeNonNegative(sm.FromNum);
            sm.ToNum = NormalizeNonNegative(sm.ToNum);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var purchasesBusiness = new PurchasesBusiness(uow);

                ReportDTO data = purchasesBusiness.GetPurchaseBillReport(sm, SessionId, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK, data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SafeStatementReport_View(string safeId)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllSafes = dropDownBusiness.LoadMoneySafes(); 
                ViewBag.SafeId = safeId;

                return View();
            }
        }

        public ActionResult SafeStatementReport_Print(string safeId, DateTime? fromDate, DateTime? toDate, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var moneySafesBusiness = new MoneySafesBusiness(uow);

                var sm = new DateSM
                {
                    FromDate = fromDate,
                    ToDate = toDate
                };

                var data = moneySafesBusiness.GetSafeStatement(safeId, sm.FromDate, sm.ToDate);

                string reportName = langIndex == 1 ? "SafeStatement_EN.rpt" : "SafeStatement.rpt";
                string reportTitle = langIndex == 1 ? "Safe Statement" :  "كشف حساب خزنه";
                

                var param = new Dictionary<string, object>
                {
                    {"BranchMobile", data.BranchMobile},
                    {"BranchAddress", data.BranchAddress},
                    {"MoneySafeName", data.SafeName},
                    {"StartDate", data.StartDate},
                    {"EndDate", data.EndDate},
                    {"totalDepits", data.TotalDepits},
                    {"TotalCredits", data.TotalCredits},
                    {"TotalBalnce", data.FinalBalance}
                };

                var path = ReportService.GeneratePdf(
                    reportName,
                    reportTitle,
                    "",
                    user.UserId,
                    user.Username,
                    user.SK,
                    param,
                    data.Rows);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SaleBillsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                string query = $@"
        SELECT 
            tbl_casher_sessions.Id,
    N'الجلسة رقم ' + CAST(tbl_casher_sessions.No AS NVARCHAR)
    + N' || من: ' + ISNULL(CONVERT(NVARCHAR, tbl_casher_sessions.DateFrom, 120), N'')
    + N' || إلى: ' + ISNULL(CONVERT(NVARCHAR, tbl_casher_sessions.DateTo, 120), N'')
    AS SessionText
        FROM tbl_casher_sessions
where (IsDeleted = 0 Or IsDeleted is null) And SysK = '{uow.SysK}' 
        ORDER BY tbl_casher_sessions.No DESC";

                var da = new SqlDataAdapter(query, uow.CS);
                var dt = new DataTable();
                da.Fill(dt);

                var sessions = dt.AsEnumerable().Select(x => new
                {
                    Id = x["Id"],
                    SessionText = x["SessionText"].ToString()
                }).ToList();

                ViewBag.Sessions = new SelectList(
                    sessions,
                    "Id",
                    "SessionText"
                );

                ViewBag.Clients = dropDownBusiness.LoadAllClients();
                ViewBag.Delivery = dropDownBusiness.LoadDeliveryMen();
                return View();
            }
        }
        public ActionResult SaleBillsReport_Print(SaleBillReport saleBillReport)
        {
            saleBillReport.FromNo = NormalizeNonNegative(saleBillReport.FromNo);
            saleBillReport.ToNo = NormalizeNonNegative(saleBillReport.ToNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var billBusiness = new BillBusiness(uow);

                ReportDTO data = billBusiness.GetSaleBillReport(saleBillReport);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK, data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SessionsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllBranch = dropDownBusiness.LoadBranches();
                ViewBag.Casher = dropDownBusiness.LoadUsers();

                return View();
            }
        }
        public ActionResult SessionsReport_Print(DateNumberSM sm, string CasherId, int? BranchId, int langIndex)
        {
            sm.FromNum = NormalizeNonNegative(sm.FromNum);
            sm.ToNum = NormalizeNonNegative(sm.ToNum);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);
                ReportDTO data = sessionBusiness.GetSessionReport(sm, CasherId, langIndex, BranchId);

                var path = ReportService.GeneratePdf(
                                        data.ReportName,
                                        data.Query,
                                        data.ReportTitle,
                                        user.UserId,
                                        user.Username,
                                        user.SK, data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SuppliersPaymentsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Vendors = dropDownBusiness.LoadAllVendors();

                return View();
            }
        }
        public ActionResult SuppliersPaymentsReport_Print(SuppliersPaymentsSM sm, int langIndex)
        {
            sm.FromNo = NormalizeNonNegative(sm.FromNo);
            sm.ToNo = NormalizeNonNegative(sm.ToNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var vendorBusiness = new VendorBusiness(uow);

                SuppliersPaymentsReportDTO data = vendorBusiness.GetSuppliersPaymentsReport(sm);

                string reportName = "SuppliersPaymentsReport_AR.rpt";
                string reportTitle = "تقرير سداد الموردين";

                if (langIndex == 1)
                {
                    reportName = "SuppliersPaymentsReport_EN.rpt";
                    reportTitle = "Payment Suppliers Report";
                }


                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    reportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    null,
                    data.Rows);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SuppliersReports_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                return View();
            }
        }
        public ActionResult SuppliersReports_Print(VendorSM sm, int langIndex)
        {
            sm.FromNum = NormalizeNonNegative(sm.FromNum);
            sm.ToNum = NormalizeNonNegative(sm.ToNum);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var vendorBusiness = new VendorBusiness(uow);

                SuppliersReportDTO data = vendorBusiness.GetSuppliersReport(sm);

                string reportName = "Suppliers_AR.rpt";
                string reportTitle = "تقرير الموردين";

                if (langIndex == 1)
                {
                    reportName = "Suppliers_En.rpt";
                    reportTitle = "Suppliers Report";
                }

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    reportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    null,
                    data.Rows);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        //
        public ActionResult TableReservationsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.AllClients = dropDownBusiness.LoadAllClients();
                return View();
            }
        }
        public ActionResult TableReservationsReport_Print(int? fromNo, int? toNo, DateTime? fromDate, DateTime? toDate, string ClientId, int langIndex)
        {
            fromNo = NormalizeNonNegative(fromNo);
            toNo = NormalizeNonNegative(toNo);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var f = new Functions();
                string where = "";

                if (fromNo != null)
                {
                    where = where + $" and  tbl_TablesReservations.No >= {fromNo.Value} ";
                }
                if (toNo != null)
                {
                    where = where + $" and  tbl_TablesReservations.No <= {toNo.Value} ";
                }


                if (fromDate != null)
                {
                    where = where + $" and  tbl_TablesReservations.FromDate >= '{fromDate.Value.ToString("yyyy/MM/dd")}' ";
                }
                if (toDate != null)
                {
                    where = where + $" and  tbl_TablesReservations.FromDate <= '{toDate.Value.ToString("yyyy/MM/dd")}'";
                }
                if (!string.IsNullOrEmpty(ClientId))
                {
                    where = where + $" and tbl_TablesReservations.ClientId  = '{ClientId}'";
                }



                string RecieptPrinter = f.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={user.MachineId}").Rows[0][0].ToString();
                string Query = $@"SELECT        tbl_TablesReservations.No, tbl_TablesReservations.FromDate, tbl_TablesReservations.FromTime, tbl_TablesReservations.ClientId, tbl_clients.client_name, tbl_TablesReservations.BranchId, tbl_branches.branch_name, 
                         tbl_TablesReservations.TableId, tbl_Tables.No AS TableNo
                        FROM            tbl_TablesReservations INNER JOIN
                         tbl_clients ON tbl_TablesReservations.ClientId = tbl_clients.Id INNER JOIN
                         tbl_branches ON tbl_TablesReservations.BranchId = tbl_branches.Id INNER JOIN
                         tbl_Tables ON tbl_TablesReservations.TableId = tbl_Tables.Id
                              where  1=1 {where}  ORDER BY  tbl_Tables.No";

                string reportName = "TableReservation_AR.rpt";
                string reportTitle = "تقرير حجز طاوله";
                if (langIndex == 1)
                {
                    reportName = "TableReservation_EN.rpt";
                    reportTitle = "Table Reservation Reports";
                }

                var path = ReportService.GeneratePdf(
                           reportName,
                           Query,
                           reportTitle,
                           user.UserId,
                           user.Username,
                           user.SK,
                           null,
                           null);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Transfer_StoreReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                
                ViewBag.StockTransferNo = dropDownBusiness.LoadStockTransferNo();
                return View();
            }
        }
        public ActionResult Transfer_StoreReport_Print(DateTime? fromDate, DateTime? toDate, string transferId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var storeBusiness = new StoreBusiness(uow);

                ReportDTO data = storeBusiness.GetTransferStoreReport(fromDate, toDate, transferId, langIndex);

                var path = ReportService.GeneratePdf(
                           data.ReportName,
                           data.Query,
                           data.ReportTitle,
                           user.UserId,
                           user.Username,
                           user.SK, data.Pairs);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ClientReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                return View();
            }
        }
        public ActionResult ClientReport_Print(int? fromNum, int? toNum, int langIndex)
        {
            fromNum = NormalizeNonNegative(fromNum);
            toNum = NormalizeNonNegative(toNum);
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var clientsBusiness = new ClientsBusiness(uow);

                var sm = new ClientSM
                {
                    FromNum = fromNum,
                    ToNum = toNum
                };
                var data = clientsBusiness.GetClientsReport(sm);
                string reportName = langIndex == 1 ? "Client_en.rpt" : "Client_AR.rpt";
                string reportTitle = langIndex == 1 ? "Clients Report" : "تقرير العملاء";

                var path = ReportService.GeneratePdf(
                        reportName,
                        null,
                        reportTitle,
                        user.UserId,
                        user.Username,
                        user.SK,
                        null,
                        data.Rows);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ClientStatementsSummaryReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Users = dropDownBusiness.LoadAllClients();
                return View();
            }
        }
        public ActionResult ClientStatementsSummaryReport_Print(DateTime? fromDate, DateTime? toDate, string UserId,int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var _clientsBusiness = new ClientsBusiness(uow);

                string reportName = langIndex == 1 ? "ClientStatement_EN.rpt" : "ClientStatement.rpt";
                string reportTitle = langIndex == 1 ? "Clients Report" : "تقرير العملاء";


                var data = _clientsBusiness.GetClientStatement(UserId, fromDate, toDate);
                Dictionary<string, object> pairs = new Dictionary<string, object>
                {
                    { "CompanyName", data.CompanyName },
                    { "BranchAddress", data.BranchAddress },
                    { "BranchMobile", data.BranchMobile },

                    { "ClientName", data.ClientName },
                    { "ClientCode", data.ClientCode },
                    { "ClientAddress", data.ClientAddress },
                    { "ClientPhone", data.ClientPhone },

                    { "StartDate", data.StartDate },
                    { "EndDate", data.EndDate },

                    { "ImageUrl", data.ImageUrl },

                    { "totalDepits", data.TotalDepits.FormatDecimals() },
                    { "TotalCredits", data.TotalCredits.FormatDecimals() },
                    { "TotalBalnce", data.Balance.FormatDecimals() },

                    { "TotalSales", data.TotalSales },
                    { "TotalRefundedSales", data.TotalRefundedSales },
                    { "NetSales", data.NetSales }
                };

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    "",
                    user.UserId,
                    user.Username,
                    user.SK,
                    pairs,
                    data.Rows);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }


        public async Task<ActionResult> ClientStatementsDetailedReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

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

                ViewBag.Users = dropDownBusiness.LoadAllClients();
                return View();
            }
        }
        public ActionResult ClientStatementsDetailedReport_Print(DateTime? fromDate, DateTime? toDate, string UserId)
        {

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var _clientsBusiness = new ClientsBusiness(uow);

                string reportName = LocalizationHelper.IsEnglish ? "ConsolidatedClientStatement_EN.rpt" : "ConsolidatedClientStatement.rpt";

                string reportTitle = LocalizationHelper.IsEnglish ? "Customer Statement Detailed Reports" : "كشف حساب عميل";

                var data = _clientsBusiness.GetClientStatementSummary(UserId, fromDate, toDate, lang);
                Dictionary<string, object> pairs = new Dictionary<string, object>
                {
                    { "CompanyName", data.CompanyName },
                    { "BranchAddress", data.BranchAddress },
                    { "BranchMobile", data.BranchMobile },

                    { "ClientName", data.ClientName },
                    { "ClientCode", data.ClientCode },
                    { "ClientAddress", data.ClientAddress },
                    { "ClientPhone", data.ClientPhone },

                    { "StartDate", data.StartDate },
                    { "EndDate", data.EndDate },

                    { "totalDepits", data.TotalDepits.showThousandSeperatorToStr() },
                    { "TotalCredits", data.TotalCredits.showThousandSeperatorToStr() },
                    { "TotalBalnce", data.TotalBalance.showThousandSeperatorToStr() },

                    { "TotalSales", data.TotalSales },
                    { "TotalRefundedSales", data.TotalRefundedSales },
                    { "NetSales", data.NetSales }
                };

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    reportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    pairs,
                    data.Rows);


                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult VendorStatementsReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Vendor = dropDownBusiness.LoadAllVendors();
                return View();
            }
        }
        public ActionResult VendorStatementsReport_Print(DateTime? fromDate, DateTime? toDate, string UserId , int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var _vendorBusiness = new VendorBusiness(uow);

                string reportName = langIndex == 1 ? "ConsolidatedVendorStatement_EN.rpt" : "ConsolidatedVendorStatement.rpt";
                string reportTitle = langIndex == 1 ? "Vendor Statement" : "كشف حساب مورد";


                var data = _vendorBusiness.GetVendorReport(UserId, fromDate, toDate);

                Dictionary<string, object> pairs = new Dictionary<string, object>
                {
                    { "CompanyName", data.CompanyName },
                    { "BranchAddress", data.BranchAddress },
                    { "BranchMobile", data.BranchMobile },

                    { "ClientName", data.ClientName },
                    { "ClientCode", data.ClientNo },

                    { "StartDate", data.StartDate },
                    { "EndDate", data.EndDate },

                    { "totalDepits", data.TotalDebits.showThousandSeperatorToStr() },
                    { "TotalCredits", data.TotalCredits.showThousandSeperatorToStr() },
                    { "TotalBalnce", data.Balance.showThousandSeperatorToStr() },

                };

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    reportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    pairs,
                    data.Rows);


                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult VendorStatementsDetailedReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

                ViewBag.Vendor = dropDownBusiness.LoadAllVendors();
                return View();
            }
        }
        public ActionResult VendorStatementsDetailedReport_Print(DateTime? fromDate, DateTime? toDate, string UserId, int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var _vendorBusiness = new VendorBusiness(uow);
                string reportName = langIndex == 1 ? "CRVendorStatement-EN.rpt" : "CRVendorStatement.rpt";
                string reportTitle = langIndex == 1 ? "Vendor Statements Detailed" : "كشف حساب مورد مفصل";
              

                var data = _vendorBusiness.GetVendorStatement(UserId, fromDate, toDate);

                Dictionary<string, object> pairs = new Dictionary<string, object>
                {
                    { "CompanyName", data.CompanyName },
                    { "BranchAddress", data.BranchAddress },
                    { "BranchMobile", data.BranchMobile },
                
                    { "ClientName", data.ClientName },
                    { "ClientPhone", data.ClientPhone },
                    { "ClientAddress", data.ClientAddress },
                    { "ClientCode", data.ClientCode },
                
                    { "BillDate", data.BillDate },
                
                    { "ImageUrl", data.ImageUrl },
                
                    { "totalDepits", data.TotalDebits.FormatDecimals() },
                    { "TotalCredits", data.TotalCredits.FormatDecimals() },
                
                    { "totalBalnce", data.Balance },
                };

                var path = ReportService.GeneratePdf(
                    reportName,
                    null,
                    "",
                    user.UserId,
                    user.Username,
                    user.SK,
                    pairs,
                    data.Rows);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DailySalesReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);

              
                ViewBag.Sessions = dropDownBusiness.LoadAllSessions();

                return View();
            }
        }
        public async Task<ActionResult> GetDailySalesReport_Print(string SessionId,int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);

                var data = await sessionBusiness.GetDailySalesReport(SessionId, langIndex);
          
                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.Items);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SessionReport_View()
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                ViewBag.Sessions = dropDownBusiness.LoadAllSessions();
                return View();
            }
        }
        public ActionResult GetSessionReport_Print(string SessionId,int langIndex)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var sessionBusiness = new SessionBusiness(uow);

                var data = sessionBusiness.GetSelectedSessionReport(SessionId, langIndex);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    data.Query,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs);
               

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }
        #region تقارير هامش الربح (المجمع والتفصيلي)

        public async Task<ActionResult> DailyProfitMarginReport_View(
            int? branchId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                bool hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286) ||
                    await permissionBusiness.HasPermissionAsync(173);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                int? selectedBranchId = hasUseAllBranchesPermission
                    ? (Request.QueryString["branchId"] != null ? branchId : uow.BranchId)
                    : uow.BranchId;

                ViewBag.Branches = hasUseAllBranchesPermission
                    ? new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId)
                    : new SelectList(dropDownBusiness.LoadBranches(uow.BranchId), "Id", "Name", uow.BranchId);

                ViewBag.DateFrom = (fromDate ?? DateTime.Today).ToString("yyyy-MM-dd");
                ViewBag.DateTo = (toDate ?? DateTime.Today).ToString("yyyy-MM-dd");

                return View();
            }
        }

        public async Task<ActionResult> DailyProfitMarginReport_Print(
            int? branchId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var permissionBusiness = new PermissionBusiness(uow);
                var reportsBusiness = new ReportsBusiness(uow);

                bool hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286) ||
                    await permissionBusiness.HasPermissionAsync(173);

                if (!hasUseAllBranchesPermission)
                    branchId = uow.BranchId;

                bool isArabic = langIndex != 1;

                var data = await reportsBusiness.GetDailyProfitMarginReportAsync(
                    fromDate ?? DateTime.Today,
                    toDate ?? DateTime.Today,
                    branchId,
                    "Date",
                    true,
                    isArabic);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> DetailedProfitMarginReport_View(
          int? branchId = null,
          DateTime? fromDate = null,
          DateTime? toDate = null,
          string searchText = null)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var dropDownBusiness = new DropDownBusiness(uow);
                var permissionBusiness = new PermissionBusiness(uow);

                bool hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286) ||
                    await permissionBusiness.HasPermissionAsync(173);

                ViewBag.UseAllBranches = hasUseAllBranchesPermission;

                int? selectedBranchId = hasUseAllBranchesPermission
                    ? (Request.QueryString["branchId"] != null ? branchId : uow.BranchId)
                    : uow.BranchId;

                ViewBag.Branches = hasUseAllBranchesPermission
                    ? new SelectList(dropDownBusiness.LoadBranches(), "Id", "Name", selectedBranchId)
                    : new SelectList(dropDownBusiness.LoadBranches(uow.BranchId), "Id", "Name", uow.BranchId);

                ViewBag.DateFrom = (fromDate ?? DateTime.Today).ToString("yyyy-MM-dd");
                ViewBag.DateTo = (toDate ?? DateTime.Today).ToString("yyyy-MM-dd");
                ViewBag.SearchText = searchText;

                return View();
            }
        }

        public async Task<ActionResult> DetailedProfitMarginReport_Print(
            int? branchId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            string searchText = null,
            int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var permissionBusiness = new PermissionBusiness(uow);
                var reportsBusiness = new ReportsBusiness(uow);

                bool hasUseAllBranchesPermission = user.IsAdmin ||
                    await permissionBusiness.HasPermissionAsync(286) ||
                    await permissionBusiness.HasPermissionAsync(173);

                if (!hasUseAllBranchesPermission)
                    branchId = uow.BranchId;

                bool isArabic = langIndex != 1;

                var data = await reportsBusiness.GetDetailedProfitMarginReportAsync(
                    fromDate ?? DateTime.Today,
                    toDate ?? DateTime.Today,
                    branchId,
                    searchText,
                    "ItemName",
                    true,
                    isArabic);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
        public async Task<ActionResult> EmployeeConsumptionReport_View(string id)
        {
            if (string.IsNullOrEmpty(id))
                return HttpNotFound();

            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var empBusiness = new EmployeesBusiness(uow);
                var data = await empBusiness.GetEmployeeConsumptionByIdAsync(id);

                if (data == null)
                    return HttpNotFound();

                ViewBag.ConsumptionId = id;
                ViewBag.No = data.No;
                ViewBag.EmployeeName = data.EmployeeName;
                ViewBag.Date = data.Date;

                return View();
            }
        }

        public async Task<ActionResult> EmployeeConsumptionReport_Print(string id, int langIndex = 0)
        {
            using (var uow = UnitOfWorkHelper.Create(this))
            {
                var reportsBusiness = new ReportsBusiness(uow);
                bool isArabic = langIndex != 1;

                var data = await reportsBusiness.GetEmployeeConsumptionReportAsync(id, isArabic);

                var path = ReportService.GeneratePdf(
                    data.ReportName,
                    null,
                    data.ReportTitle,
                    user.UserId,
                    user.Username,
                    user.SK,
                    data.Pairs,
                    data.DataTable);

                return Json(new { url = path }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ViewBag.ShowSearch = false;
            base.OnActionExecuting(filterContext);
        }

    }
}