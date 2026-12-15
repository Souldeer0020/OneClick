using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using OneClickData.Models;
using OneClickPOS;
using OneClickData;
using OneClickPOS.FrmReports;
using OneClickPOS.ReportMaker;
using OneClickData.Extentions;
using OneClickPOS.Data;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.Sync;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;

namespace OneClickPOS.ReportMaker
{
    public static class ReportFunctions
    {
        private static string path = Directory.GetCurrentDirectory() + "\\rpt\\";

        public static ReportDocument CashedKitchenBoonReport = null;

        private static Entities db;
        private static Functions d;
        private static UnitOfWork uow;

        // ✅ يتنفذ مرة واحدة تلقائي أول استخدام
        static ReportFunctions()
        {
            uow = new UnitOfWork(
                Program.CS,
                Program.SysK,
                Program.Machine.Id,
                Program.sync,
                Program.pos,
                Program.CurrentUser.Id
            );

            d = new Functions(uow.CS);
            db = new Entities(uow.CS);
        }

        public static void PrintSessionSales(string SessionId)
        {
            string reportName = POSLanguageHelper.IsEnglish ? "ProductCollection_80mm_EN.rpt" : "ProductCollection_80mm.rpt";
            Dictionary<string, object> pairs = new Dictionary<string, object>();

            DataTable Data = d.GetItemsSoldQuantityAdo(uow.SysK, null, SessionId, null, null, null, null, "");
            decimal? saleFinalTotals = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.Total) ?? 0;
            decimal? salesTotalDiscounts = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.DiscountValue) ?? 0;
            decimal? salesTotalService = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.Service) ?? 0;
            decimal? salesTotalDeliveryService = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.ChargingCost) ?? 0;
            decimal? saleTaxTotals = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.VatValue) ?? 0;
            decimal? SalesCount = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).Count();
            decimal? CashPaid = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.CashPaid) ?? 0;
            decimal? VisaPaid = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.VisaPaid) ?? 0;


            decimal? RefundTax = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).ToList().Sum(p => p.VatValue) ?? 0;
            decimal? RefundService = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).ToList().Sum(p => p.Service) ?? 0;
            decimal? RefundDelivery = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).ToList().Sum(p => p.ChargingCost) ?? 0;
            decimal? RefundDiscount = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).ToList().Sum(p => p.DiscountValue) ?? 0;
            decimal? RefundTotalBills = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).ToList().Sum(p => p.Total) ?? 0;
            decimal? RefundCount = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).Count();

            decimal? TotalRefundValue = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund == true).ToList().Sum(p => p.FinalValue) ?? 0;

            decimal? TotalValue = db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == SessionId).Where(p => p.is_refund != true).ToList().Sum(p => p.FinalValue) ?? 0;

            decimal? TotalSalesAfterRefund = saleFinalTotals /*- RefundTotalBills*/;
            decimal? TotalCountAfterRefund = SalesCount /*- RefundCount*/;
            decimal? TotalDiscountsAfterRefund = salesTotalDiscounts - RefundDiscount;
            decimal? TotalTaxAfterRefund = saleTaxTotals - RefundTax;
            decimal? TotalServiceAfterRefund = salesTotalService - RefundService;
            decimal? TotalDeliveryAfterRefund = salesTotalDeliveryService - RefundDelivery;

            decimal? TotalValueAfterRefund = TotalValue - TotalRefundValue;
            decimal? totalcashpaid = CashPaid - TotalRefundValue;


            OneClickData.Models.tbl_casher_sessions sess = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == SessionId);
            pairs.Add("CasherName", sess.tbl_users.user_name);
            pairs.Add("startDate", sess.DateFrom.Value.ToString("yyyy/MM/dd"));


            pairs.Add("TotalItems", TotalSalesAfterRefund ?? 0);
            pairs.Add("TotalRefundItems", TotalRefundValue ?? 0);
            pairs.Add("ItemsCount", TotalCountAfterRefund ?? 0);
            pairs.Add("RefundCount", RefundCount ?? 0);
            pairs.Add("TotalDis", TotalDiscountsAfterRefund ?? 0);
            pairs.Add("TotalVat", TotalTaxAfterRefund ?? 0);
            pairs.Add("TotalService", TotalServiceAfterRefund ?? 0);
            pairs.Add("TotalDeliveryService", TotalDeliveryAfterRefund ?? 0);
            pairs.Add("NetValue", TotalValueAfterRefund ?? 0);
            pairs.Add("CashPaid", totalcashpaid ?? 0);
            pairs.Add("VisaPaid", VisaPaid ?? 0);


            OneClickPOS.FrmReports.PrepareReport.ViewReport(null, reportName, "تجميع بالاصناف".GetLocalized("Assembly by Items"), pairs, Data);


        }

        public static DataTable GetSoldItemsDT(string SessionId)
        {
            string Query = $@"Declare @SessionId nvarchar(50)='{SessionId}';
                              Select  Name as Name, cast(sum(x.Quantity)as float) as Quantity ,
                              cast (sum(x.Total)as float) as Total  from (
                              SELECT tbl_sale_bill_transactions.Product_Id,Case when tbl_SaleBills.is_refund=0 or tbl_SaleBills.is_refund is null then tbl_sale_bill_transactions.Quantity else -(tbl_sale_bill_transactions.Quantity) end as Quantity
							  , tbl_SaleBills.is_refund,
                              Case when tbl_SaleBills.is_refund=0 or tbl_SaleBills.is_refund is null then tbl_sale_bill_transactions.TotalPrice else -(tbl_sale_bill_transactions.TotalPrice) end as Total,
                              tbl_product.Name, tbl_product.Barcode, tbl_SaleBills.IsDeleted, 
                              tbl_SaleBills.Session_Id, tbl_SaleBills.Date
                              FROM  tbl_sale_bill_transactions INNER JOIN
                              tbl_product ON tbl_sale_bill_transactions.Product_Id = tbl_product.Id INNER JOIN
                              tbl_SaleBills ON tbl_sale_bill_transactions.sale_bill_Id = tbl_SaleBills.Id
                              where (tbl_SaleBills.IsDeleted is null or tbl_SaleBills.IsDeleted=0) 
                              and (tbl_sale_bill_transactions.IsDeleted is null or tbl_sale_bill_transactions.IsDeleted <> 1)
                              and (tbl_SaleBills.Session_Id=@SessionId or @SessionId is null))x
                              Group by x.Product_Id ,Name
                              Order by Name";
            var dt = d.GetDataTable(Query);
            return dt;
        }

        public static void printExpensesSessionReport(string sissionId)
        {

            string RecieptPrinter = ImportantFunctions.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id = {Program.Machine.Id}").Rows[0][0].ToString();
            string Query = $@"SELECT tbl_expences.Name, tbl_expences.Value, CONVERT(varchar(10), tbl_expences.Date_Time, 103) AS Date_Time, tbl_users.user_name, tbl_expences.No, tbl_expences.SideName, tbl_expences.SideId, tbl_expences.IsDeleted
                              FROM   tbl_expences INNER JOIN
                                     tbl_users ON tbl_expences.Casher_Id = tbl_users.Id
                              WHERE  (tbl_expences.IsDeleted = 0 or tbl_expences.IsDeleted is null) and Session_Id ='{sissionId}' ORDER BY tbl_expences.No";

            string reportName = "Expences_80mm.rpt";
            string reportTitle = "تقرير مصروفات";

            if (POSLanguageHelper.IsEnglish) 
            {
                reportName = "Expences_80mm_EN.rpt";
                reportTitle = "Expense Report";
            }

            PrepareReport.ViewReport(Query, reportName, reportTitle, new Dictionary<string, object>(), null);
        }


        //        public static void printSaleBill2(tbl_SaleBills bill, string userId = null, int? machineId = null, string branchEmail = null, bool? branchPointActive = null)
        //        {
        //            try
        //            {
        //                using (Entities db = new Entities(Program.CS))
        //                {
        //                    Functions d = new Functions();
        //                    string PointsCount = "";

        //                    // جلب المعاملات مع المنتجات مباشرة للذاكرة
        //                    var transactions = db.tbl_sale_bill_transactions
        //                        .Where(p => p.sale_bill_Id == bill.Id && p.IsDeleted != true)
        //                        .Select(p => new
        //                        {
        //                            Quantity = p.Quantity ?? 1,
        //                            PointsCount = p.tbl_product.PointsCount ?? 0
        //                        })
        //                        .ToList(); // تحميل البيانات في الذاكرة

        //                    // حساب نقاط العميل إذا كانت مفعلة
        //                    if ((branchPointActive ?? Program.currentBranch.PointsActive) == true)
        //                    {
        //                        int totalPoints = transactions
        //                            .Sum(item => Convert.ToInt32(item.PointsCount * item.Quantity));

        //                        PointsCount = totalPoints.ToString();
        //                    }


        //                    // اسم العملة
        //                    string currencyName = db.tbl_branches
        //                        .FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id))?.LogoUrl ?? "جنيه";

        //                    bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);
        //                    string query = "";

        //                    bool hasAdditions = bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null);

        //                    if (!hasAdditions)
        //                    {
        //                        query = $@"SELECT 
        //    x.*,
        //    -- حساب السعر بعد الضريبة لكل وحدة
        //    CAST(
        //        CASE 
        //            WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
        //            THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
        //            ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        //        END AS decimal(18,2)
        //    ) AS PriceAfterVat,

        //    -- حساب الإجمالي بعد الضريبة لكل صنف
        //    CAST(
        //        CASE 
        //            WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
        //            THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
        //            ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        //        END AS decimal(18,2)
        //    ) AS TotalAfterVat,

        //    -- الإضافات الأربعة كما هي فارغة
        //    '' AS FirstAdditionName, '' AS FirstAdditionQuantity, '' AS FirstAdditionUPrice, '' AS FirstAdditionTPrice,
        //    '' AS SecondAdditionName, '' AS SecondAdditionQuantity, '' AS SecondAdditionUPrice, '' AS SecondAdditionTPrice,
        //    '' AS ThirdAdditionName, '' AS ThirdAdditionQuantity, '' AS ThirdAdditionUPrice, '' AS ThirdAdditionTPrice,
        //    '' AS FourthAdditionName, '' AS FourthAdditionQuantity, '' AS FourthAdditionUPrice, '' AS FourthAdditionTPrice

        //FROM (
        //    SELECT 
        //        Id, 
        //        No, 
        //        Name, 
        //        CAST(UnitPrice AS float) AS UnitPrice,
        //        CAST(Quantity AS float) AS Quantity,
        //        CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
        //        sale_bill_Id, 
        //        Notes
        //    FROM tbl_sale_bill_transactions
        //    WHERE (IsDeleted IS NULL OR IsDeleted <> 1) 
        //          AND sale_bill_Id = N'{bill.Id}'
        //) x
        //INNER JOIN tbl_SaleBills b
        //    ON b.Id = x.sale_bill_Id
        //ORDER BY x.No;

        //";

        //                    }
        //                    else
        //                    {
        //                        // Query مع الإضافات الأربعة
        //                        query = $@"SELECT 
        //    x.*,

        //    -- حساب السعر بعد الضريبة لكل صنف رئيسي
        //    CAST(
        //        CASE 
        //            WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
        //            THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
        //            ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        //        END AS decimal(18,2)
        //    ) AS PriceAfterVat,

        //    CAST(
        //        CASE 
        //            WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
        //            THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
        //            ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        //        END AS decimal(18,2)
        //    ) AS TotalAfterVat,

        //    -- الإضافات الأربعة لكل صنف
        //    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionName,
        //    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionQuantity,
        //    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionUPrice,
        //    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionTPrice,

        //    -- نفس الشيء للإضافة الثانية
        //    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionName,
        //    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionQuantity,
        //    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionUPrice,
        //    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionTPrice,

        //    -- الإضافة الثالثة
        //    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionName,
        //    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionQuantity,
        //    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionUPrice,
        //    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionTPrice,

        //    -- الإضافة الرابعة
        //    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionName,
        //    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionQuantity,
        //    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionUPrice,
        //    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
        //                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionTPrice

        //FROM (
        //    SELECT 
        //        Id, No, Name, CAST(UnitPrice AS float) AS UnitPrice,
        //        CAST(Quantity AS float) AS Quantity,
        //        CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
        //        sale_bill_Id, Notes
        //    FROM tbl_sale_bill_transactions
        //    WHERE (IsDeleted IS NULL OR IsDeleted <> 1) 
        //          AND sale_bill_Id = N'{bill.Id}' 
        //          AND RelatedTransactionId IS NULL
        //) x
        //INNER JOIN tbl_SaleBills b
        //    ON b.Id = x.sale_bill_Id
        //ORDER BY x.No;

        //";
        //                    }
        //                    // التحقق من عدد الصفوف
        //                    var dtRowCount = d.GetDataTable(query).Rows.Count;
        //                    var trxCount = bill.tbl_sale_bill_transactions.Count(p => p.IsDeleted != true && p.RelatedTransactionId == null);

        //                    if (dtRowCount != trxCount)
        //                        DevExpress.XtraEditors.XtraMessageBox.Show("يرجي مراجعة الفاتورة");

        //                    string receiptPrinter = d.GetDataTable($"SELECT TOP 1 Reciept_Printer_Name FROM tbl_cashier_machines WHERE Id={machineId ?? Program.Machine.Id}").Rows[0][0].ToString();
        //                    string taxNum = branchEmail ?? Program.CurrentUser.tbl_branches.email;
        //                    var isCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id)).IsCountPerSession;

        //                    Dictionary<string, object> repParams = new Dictionary<string, object>()
        //            {
        //                {"Printed", bill.Printed == true ? "1" : "0"},
        //                {"BillCode", (isCountPerSession == true ? bill.CountPerSession?.ToString() : bill.Count.ToString()) ?? bill.Count.ToString()},
        //                {"SessionNo", bill.tbl_casher_sessions.No},
        //                {"MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name},
        //                {"Type", bill.type},
        //                {"Total", bill.Total},
        //                {"disP", bill.DiscountPercent == 0 ? 0 : bill.DiscountPercent.Value},
        //                {"disV", bill.DiscountValue},
        //                {"AfterDiscount", bill.TotalAfterDiscount},
        //                {"vatP", bill.VatPercent},
        //                {"vatV", bill.VatValue},
        //                   {"EntertainmentPercent",    (bill.EntertainmentTaxValue ??0 )== 0 ? 0 : Convert.ToInt32((bill.EntertainmentTaxValue / bill.Total) * 100)},
        //                {"EntertainmentV", bill.EntertainmentTaxValue ?? 0},
        //                 {"BillNotes", Program.Machine.BillNotes ?? ""},
        //                {"AfterVat", bill.TotalAfterVat},
        //                {"Final", bill.FinalValue},
        //                {"Points", PointsCount},
        //                {"CurrencyName", currencyName},
        //                {"Notes", bill?.Notes ?? ""},
        //                {"taxNum", taxNum.Length > 4 ? "الرقم الضريبي : " + taxNum : ""},
        //                {"cashPaid", bill.IsDone == true ? bill.CashPaid?.ToString() : ""},
        //                {"VisaPaid", bill.IsDone == true ? bill.VisaPaid?.ToString("G29") : ""},
        //                {"Paid", bill.IsDone == true ? bill.Paid?.ToString("G29") : ""},
        //                {"cashRest", bill.IsDone == true ? bill.Rest?.ToString("G29") : ""},
        //                {"PayType", bill.VisaPaid == 0 ? "Cash" : (bill.VisaPaid != 0 && bill.CashPaid != 0) ? "Cash & Visa" : (bill.VisaPaid != 0 && bill.CashPaid == 0) ? "Visa" : "Cash"}
        //            };

        //                    // بيانات العميل والديون
        //                    if (bill.Client_Id != null)
        //                    {
        //                        decimal depits = d.GetCustomerDepits(bill.Client_Id, uow.SysK);
        //                        decimal oldDepits = (bill.CashPaid < bill.FinalValue) ? depits - (bill.RestPaid ?? 0) : 0;
        //                        repParams.Add("depits", depits > 0 || oldDepits > 0 ? depits.ToString("G29") : "");
        //                        repParams.Add("oldDepits", depits > 0 || oldDepits > 0 ? oldDepits.ToString("G29") : "");
        //                    }
        //                    else
        //                    {
        //                        repParams.Add("depits", "");
        //                        repParams.Add("oldDepits", "");
        //                    }

        //                    // إعداد بيانات التقرير حسب نوع الفاتورة
        //                    string reportName = "TakeawaySaleBill.rpt";
        //                    if (bill.type == "تيك اواي")
        //                    {
        //                        repParams.Add("ClientName", bill.Client_Name ?? "");
        //                        repParams.Add("ClientPhone", bill.Client_Phone ?? "");
        //                        repParams.Add("ClientAddress", "");
        //                        repParams.Add("Delivery", "");
        //                        repParams.Add("DService", 0);
        //                        repParams.Add("service", 0);
        //                        repParams.Add("servicePer", 0);
        //                        repParams.Add("SalaName", "");
        //                        repParams.Add("TableName", "");
        //                        repParams.Add("TableNo", "");
        //                        repParams.Add("SalaCaptin", "");
        //                        repParams.Add("AfterService", "");
        //                    }
        //                    else if (bill.type == "دليفري")
        //                    {
        //                        string phone = string.Join(" - ", bill.tbl_clients?.ClientPhones.Select(x => x.PhoneNo) ?? new List<string>());
        //                        repParams.Add("ClientName", bill.Client_Name ?? "");
        //                        repParams.Add("ClientPhone", $"({bill.tbl_clients.client_no})-{phone}");
        //                        repParams.Add("ClientAddress", bill.Client_Address);
        //                        repParams.Add("Delivery", bill.tbl_deliverymen?.de_name ?? "");
        //                        repParams.Add("DService", bill.ChargingCost);
        //                        repParams.Add("TableNo", "");
        //                        repParams.Add("service", 0);
        //                        repParams.Add("SalaName", "");
        //                        repParams.Add("TableName", "");
        //                        repParams.Add("SalaCaptin", "");
        //                        repParams.Add("servicePer", 0);
        //                        repParams.Add("AfterService", "");
        //                    }
        //                    else
        //                    {
        //                        repParams.Add("ClientName", bill.Client_Name ?? "");
        //                        repParams.Add("ClientPhone", "");
        //                        repParams.Add("ClientAddress", "");
        //                        repParams.Add("Delivery", "");
        //                        repParams.Add("DService", 0);
        //                        repParams.Add("servicePer", (bill.TotalAfterDiscount == 0) ? 0 : Convert.ToInt32((bill.Service / bill.TotalAfterDiscount) * 100));
        //                        repParams.Add("service", bill.Service ?? 0);
        //                        repParams.Add("SalaName", bill.tbl_Tables?.TablesCategory?.Name ?? bill.RoomDevice?.Room?.Name ?? "");
        //                        repParams.Add("TableNo", bill.tbl_Tables?.No ?? bill.RoomDevice?.No ?? 0);
        //                        repParams.Add("TableName", bill.tbl_Tables?.Name ?? bill.RoomDevice?.Name ?? "");
        //                        repParams.Add("SalaCaptin", bill.tbl_SalaCaptain?.sc_Name ?? "");
        //                        repParams.Add("AfterService", bill.TotalAfterService?.ToString("G29") ?? "");
        //                    }

        //                    // تحميل وطباعة التقرير
        //                    try
        //                    {
        //                        string path = AppDomain.CurrentDomain.BaseDirectory;
        //                        string logoUrl = Path.Combine(path, "Images", "logo.jpg");
        //                        string headerSlideUrl = Path.Combine(path, "Images", "header.jpg");

        //                        if (!File.Exists(logoUrl)) logoUrl = "";

        //                        ReportDocument repDoc = new ReportDocument();
        //                        string rptPath = Path.Combine(path, "rpt", reportName);

        //                        if (!File.Exists(rptPath))
        //                        {
        //                            DevExpress.XtraEditors.XtraMessageBox.Show($"❌ ملف التقرير غير موجود:\n{rptPath}");
        //                            return;
        //                        }

        //                        repDoc.Load(rptPath);

        //                        DataTable dtReport = !string.IsNullOrEmpty(query) ? d.GetDataTable(query) : new DataTable();
        //                        repDoc.SetDataSource(dtReport);

        //                        // باراميترات عامة
        //                        repDoc.SetParameterValue("CompanyName", Program.currentCompany.branch_name);
        //                        repDoc.SetParameterValue("CompanyPhone", Program.currentBranch.branch_phone + " - " + Program.currentBranch.branch_mobile);
        //                        repDoc.SetParameterValue("CompanyAddress", Program.currentBranch.branch_address);
        //                        repDoc.SetParameterValue("ImageUrl", logoUrl);
        //                        repDoc.SetParameterValue("HeaderSlideUrl", headerSlideUrl);
        //                        repDoc.SetParameterValue("Title", bill.is_refund == true ? "مرتجع بيع" : bill.paymentTypeId == 2 ? "فاتوره بيع اجل" : "");
        //                        repDoc.SetParameterValue("ReportDate", DateTime.Now.ToLongDateString());
        //                        repDoc.SetParameterValue("UserName", Program.CurrentUser.user_name);

        //                        // باراميترات إضافية
        //                        foreach (var item in repParams)
        //                        {
        //                            try { repDoc.SetParameterValue(item.Key, item.Value); }
        //                            catch (Exception ex) { DevExpress.XtraEditors.XtraMessageBox.Show($"Parameter error: {item.Key}\n{ex.Message}"); }
        //                        }

        //                        // الطباعة أو PDF
        //                        if (!string.IsNullOrEmpty(receiptPrinter))
        //                        {
        //                            try
        //                            {
        //                                System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings() { PrinterName = receiptPrinter, Copies = 1 };
        //                                System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings() { PrinterSettings = p };
        //                                repDoc.PrintToPrinter(p, ps, false);
        //                            }
        //                            catch
        //                            {
        //                                string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
        //                                Directory.CreateDirectory(pdfDir);
        //                                string pdfPath = Path.Combine(pdfDir, $"{(userId ?? Program.Casher_Id)}_{reportName.Split('.')[0]}.pdf");
        //                                repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
        //                                System.Diagnostics.Process.Start(pdfPath);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
        //                            Directory.CreateDirectory(pdfDir);
        //                            string pdfPath = Path.Combine(pdfDir, $"{(userId ?? Program.Casher_Id)}_{reportName.Split('.')[0]}.pdf");
        //                            repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
        //                            System.Diagnostics.Process.Start(pdfPath);
        //                        }

        //                        repDoc.Close();
        //                        repDoc.Dispose();
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        DevExpress.XtraEditors.XtraMessageBox.Show($"Load report failed:\n{ex.Message}\n{ex.StackTrace}");
        //                    }

        //                    bill.Printed = true;
        //                    db.SaveChanges();
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                DevExpress.XtraEditors.XtraMessageBox.Show($"{ex.Message} \n {ex.StackTrace}");
        //            }
        //        }

        public static void printSaleBill2(
    tbl_SaleBills bill,
    string userId = null,
    int? machineId = null,
    string branchEmail = null,
    bool? branchPointActive = null,
    bool isDeleted = false) // 👈 البارامتر الاختياري لمعرفة حالة الحذف
        {
            try
            {
                using (Entities db = new Entities(Program.CS))
                {
                    Functions d = new Functions();
                    string PointsCount = "";

                    // ==========================================
                    // 1. جلب المعاملات (LINQ) باستخدام if / else
                    // ==========================================
                    var transactionsQuery = db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == bill.Id);

                    if (isDeleted)
                    {
                        transactionsQuery = transactionsQuery.Where(p => p.IsDeleted == true);
                    }
                    else
                    {
                        transactionsQuery = transactionsQuery.Where(p => p.IsDeleted != true);
                    }

                    var transactions = transactionsQuery
                        .Select(p => new
                        {
                            Quantity = p.Quantity ?? 1,
                            PointsCount = p.tbl_product.PointsCount ?? 0
                        })
                        .ToList();

                    // حساب نقاط العميل
                    if ((branchPointActive ?? Program.currentBranch.PointsActive) == true)
                    {
                        int totalPoints = transactions
                            .Sum(item => Convert.ToInt32(item.PointsCount * item.Quantity));

                        PointsCount = totalPoints.ToString();
                    }

                    // اسم العملة
                    string currencyName = db.tbl_branches
                        .FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id))?.LogoUrl ?? Messages.EGP;

                    bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);
                    string query = "";

                    // ==========================================
                    // 2. تحديد شرط SQL باستخدام if / else
                    // ==========================================
                    string sqlIsDeletedCondition = "";
                    if (isDeleted)
                    {
                        sqlIsDeletedCondition = "IsDeleted = 1";
                    }
                    else
                    {
                        sqlIsDeletedCondition = "(IsDeleted IS NULL OR IsDeleted <> 1)";
                    }

                    bool hasAdditions = bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null);

                    if (!hasAdditions)
                    {
                        query = $@"SELECT 
    x.*,
    CAST(
        CASE 
            WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS PriceAfterVat,

    CAST(
        CASE 
            WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS TotalAfterVat,

    '' AS FirstAdditionName, '' AS FirstAdditionQuantity, '' AS FirstAdditionUPrice, '' AS FirstAdditionTPrice,
    '' AS SecondAdditionName, '' AS SecondAdditionQuantity, '' AS SecondAdditionUPrice, '' AS SecondAdditionTPrice,
    '' AS ThirdAdditionName, '' AS ThirdAdditionQuantity, '' AS ThirdAdditionUPrice, '' AS ThirdAdditionTPrice,
    '' AS FourthAdditionName, '' AS FourthAdditionQuantity, '' AS FourthAdditionUPrice, '' AS FourthAdditionTPrice

FROM (
    SELECT 
        Id, 
        No, 
        Name, 
        CAST(UnitPrice AS float) AS UnitPrice,
        CAST(Quantity AS float) AS Quantity,
        CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
        sale_bill_Id, 
        Notes
    FROM tbl_sale_bill_transactions
    WHERE {sqlIsDeletedCondition} 
          AND sale_bill_Id = N'{bill.Id}'
) x
INNER JOIN tbl_SaleBills b
    ON b.Id = x.sale_bill_Id
ORDER BY x.No;";
                    }
                    else
                    {
                        query = $@"SELECT 
    x.*,

    CAST(
        CASE 
            WHEN (x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.UnitPrice * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS PriceAfterVat,

    CAST(
        CASE 
            WHEN (x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0) - FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0))) >= 0.9
            THEN FLOOR(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0)) + 1
            ELSE ROUND(x.TotalBeforeDiscont * (1 + ISNULL(b.VatPercent,0)/100.0), 2)
        END AS decimal(18,2)
    ) AS TotalAfterVat,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionTPrice,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionTPrice,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionTPrice,

    (SELECT TOP 1 Name FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                             FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionName,
    (SELECT TOP 1 Quantity FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                 FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionQuantity,
    (SELECT TOP 1 UnitPrice FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                  FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionUPrice,
    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT Name, Quantity, UnitPrice, TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No
                                          FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionTPrice

FROM (
    SELECT 
        Id, No, Name, CAST(UnitPrice AS float) AS UnitPrice,
        CAST(Quantity AS float) AS Quantity,
        CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont,
        sale_bill_Id, Notes
    FROM tbl_sale_bill_transactions
    WHERE {sqlIsDeletedCondition} 
          AND sale_bill_Id = N'{bill.Id}' 
          AND RelatedTransactionId IS NULL
) x
INNER JOIN tbl_SaleBills b
    ON b.Id = x.sale_bill_Id
ORDER BY x.No;";
                    }

                    // ==========================================
                    // 3. التحقق من عدد الصفوف باستخدام if / else
                    // ==========================================
                    var dtRowCount = d.GetDataTable(query).Rows.Count;
                    int trxCount = 0;

                    if (isDeleted)
                    {
                        trxCount = bill.tbl_sale_bill_transactions
                            .Count(p => p.IsDeleted == true && p.RelatedTransactionId == null);
                    }
                    else
                    {
                        trxCount = bill.tbl_sale_bill_transactions
                            .Count(p => p.IsDeleted != true && p.RelatedTransactionId == null);
                    }

                    if (dtRowCount != trxCount)
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ReviewInvoice);

                    string receiptPrinter = d.GetDataTable($"SELECT TOP 1 Reciept_Printer_Name FROM tbl_cashier_machines WHERE Id={machineId ?? Program.Machine.Id}").Rows[0][0].ToString();
                    string taxNum = branchEmail ?? Program.CurrentUser.tbl_branches.email;
                    var isCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id)).IsCountPerSession;

                    var paymentItems = new List<string>();

                    // الكاش (الدرج)
                    decimal cashAmount = bill.CashPaid ?? 0;

                    if (bill.Is_Cash == false)
                    {
                        cashAmount = 0;
                    }

                    if (bill.IsCashVisa == true)
                    {
                        cashAmount = bill.CashPaid ?? 0;
                    }

                    if (bill.IsManyMoneySafes == true)
                    {
                        cashAmount = bill.CashPaid ?? 0;
                    }

                    if (cashAmount > 0)
                    {
                        paymentItems.Add(string.Format(Messages.CashAmountFormat, d.formatdecimals(cashAmount)));
                    }

                    // الخزائن الأخرى (إنستا باي - بنك - ... إلخ)
                    var safePayments = db.tbl_MoneySafeTrxs
                        .Where(x => x.BillId == bill.Id &&
                                    x.IsDeleted != true)
                        .GroupBy(x => x.tbl_MoneySafes.Name)
                        .Select(g => new
                        {
                            SafeName = g.Key,
                            Amount = g.Sum(x => x.MoneyIn ?? 0)
                        })
                        .ToList();

                    foreach (var item in safePayments)
                    {
                        if (item.Amount > 0)
                        {
                            paymentItems.Add($"{d.formatdecimals(item.Amount)} {item.SafeName}");
                        }
                    }

                    string paymentType;

                    if (paymentItems.Any())
                    {
                        paymentType = string.Join(" + ", paymentItems);
                    }
                    else
                    {
                        paymentType = bill.VisaPaid == 0
                            ? "Cash"
                            : (bill.VisaPaid != 0 && bill.CashPaid != 0)
                                ? "Cash & Visa"
                                : "Visa";
                    }

                    Dictionary<string, object> repParams = new Dictionary<string, object>()
                    {
                        {"Printed", bill.Printed == true ? "1" : "0"},
                        {"BillCode", (isCountPerSession == true ? bill.CountPerSession?.ToString() : bill.Count.ToString()) ?? bill.Count.ToString()},
                        {"SessionNo", bill.tbl_casher_sessions.No},
                        {"BillDate", bill.Date},
                        {"MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name},
                        {"Type", bill.type},
                        {"Total", bill.Total},
                        {"disP", bill.DiscountPercent == 0 ? 0 : bill.DiscountPercent.Value},
                        {"disV", bill.DiscountValue},
                        {"AfterDiscount", bill.TotalAfterDiscount},
                        {"vatP", bill.VatPercent},
                        {"vatV", bill.VatValue},
                        {"EntertainmentPercent", (bill.EntertainmentTaxValue ?? 0) == 0 ? 0 : Convert.ToInt32((bill.EntertainmentTaxValue / bill.Total) * 100)},
                        {"EntertainmentV", bill.EntertainmentTaxValue ?? 0},
                        {"BillNotes", Program.Machine.BillNotes ?? ""},
                        {"AfterVat", bill.TotalAfterVat},
                        {"Final", bill.FinalValue},
                        {"Points", PointsCount},
                        {"CurrencyName", currencyName},
                        {"Notes", bill?.Notes ?? ""},
                        {"taxNum", taxNum.Length > 4 ? Messages.TaxNumberLabel + taxNum : ""},
                        {"cashPaid", bill.IsDone == true ? bill.CashPaid?.ToString() : ""},
                        {"VisaPaid", bill.IsDone == true ? bill.VisaPaid?.ToString("G29") : ""},
                        {"Paid", bill.IsDone == true ? bill.Paid?.ToString("G29") : ""},
                        {"cashRest", bill.IsDone == true ? bill.RestPaid?.ToString("G29") : ""},
                        {"PayType", paymentType}
                        //{"PayType", bill.VisaPaid == 0 ? "Cash" : (bill.VisaPaid != 0 && bill.CashPaid != 0) ? "Cash & Visa" : (bill.VisaPaid != 0 && bill.CashPaid == 0) ? "Visa" : "Cash"}
                    };

                    // بيانات العميل والديون
                    if (bill.Client_Id != null)
                    {
                        decimal depits = d.GetCustomerDepits(bill.Client_Id, uow.SysK);
                        decimal oldDepits = bill.paymentTypeId == 2 ? depits - (bill.Bill_Rest ?? 0) : 0;
                        repParams.Add("depits", depits > 0 || oldDepits > 0 ? depits.ToString("G29") : "");
                        repParams.Add("oldDepits", depits > 0 || oldDepits > 0 ? oldDepits.ToString("G29") : "");
                    }
                    else
                    {
                        repParams.Add("depits", "");
                        repParams.Add("oldDepits", "");
                    }

                    // إعداد بيانات التقرير حسب نوع الفاتورة
                    string reportName = POSLanguageHelper.IsEnglish ? "TakeawaySaleBill_EN.rpt" : "TakeawaySaleBill.rpt";
                    if (bill.type == "تيك اواي")
                    {
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                        repParams.Add("ClientAddress", "");
                        repParams.Add("Delivery", "");
                        repParams.Add("DService", 0);
                        repParams.Add("service", 0);
                        repParams.Add("servicePer", 0);
                        repParams.Add("SalaName", "");
                        repParams.Add("TableName", "");
                        repParams.Add("TableNo", "");
                        repParams.Add("SalaCaptin", "");
                        repParams.Add("AfterService", "");
                    }
                    else if (bill.type == "دليفري")
                    {
                        string phone = string.Join(" - ", bill.tbl_clients?.ClientPhones.Select(x => x.PhoneNo) ?? new List<string>());
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", $"({bill.tbl_clients.client_no})-{phone}");
                        repParams.Add("ClientAddress", bill.Client_Address);
                        repParams.Add("Delivery", bill.tbl_deliverymen?.de_name ?? "");
                        repParams.Add("DService", bill.ChargingCost);
                        repParams.Add("TableNo", "");
                        repParams.Add("service", 0);
                        repParams.Add("SalaName", "");
                        repParams.Add("TableName", "");
                        repParams.Add("SalaCaptin", "");
                        repParams.Add("servicePer", 0);
                        repParams.Add("AfterService", "");
                    }
                    else
                    {
                        repParams.Add("ClientName", bill.Client_Name ?? "");
                        repParams.Add("ClientPhone", "");
                        repParams.Add("ClientAddress", "");
                        repParams.Add("Delivery", "");
                        repParams.Add("DService", 0);
                        repParams.Add("servicePer", (bill.TotalAfterDiscount == 0) ? 0 : Convert.ToInt32((bill.Service / bill.TotalAfterDiscount) * 100));
                        repParams.Add("service", bill.Service ?? 0);
                        repParams.Add("SalaName", bill.tbl_Tables?.TablesCategory?.Name ?? bill.RoomDevice?.Room?.Name ?? "");
                        repParams.Add("TableNo", bill.tbl_Tables?.No ?? bill.RoomDevice?.No ?? 0);
                        repParams.Add("TableName", bill.tbl_Tables?.Name ?? bill.RoomDevice?.Name ?? "");
                        repParams.Add("SalaCaptin", bill.tbl_SalaCaptain?.sc_Name ?? "");
                        repParams.Add("AfterService", bill.TotalAfterService?.ToString("G29") ?? "");
                    }

                    // تحميل وطباعة التقرير
                    try
                    {
                        string path = AppDomain.CurrentDomain.BaseDirectory;
                        string logoUrl = Path.Combine(path, "Images", "logo.jpg");
                        string headerSlideUrl = Path.Combine(path, "Images", "header.jpg");

                        if (!File.Exists(logoUrl)) logoUrl = "";

                        ReportDocument repDoc = new ReportDocument();
                        string rptPath = Path.Combine(path, "rpt", reportName);

                        if (!File.Exists(rptPath))
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ReportFileNotFound, Environment.NewLine, rptPath));
                            return;
                        }

                        repDoc.Load(rptPath);

                        DataTable dtReport = !string.IsNullOrEmpty(query) ? d.GetDataTable(query) : new DataTable();
                        repDoc.SetDataSource(dtReport);

                        // تحديد العنوان حسب حالة الحذف
                        string billTitle = isDeleted
                            ? Messages.CancelledInvoice
                            : (bill.is_refund == true ? Messages.SalesReturn : bill.paymentTypeId == 2 ? Messages.DeferredSalesInvoice : "");

                        // باراميترات عامة
                        repDoc.SetParameterValue("CompanyName", Program.currentCompany.branch_name);
                        // 1. تجميع الأرقام وغير الفارغة فقط
                        var phoneList = new[]
                        {
                            Program.currentBranch.branch_mobile,
                            Program.currentBranch.branch_mobile2,
                            Program.currentBranch.branch_phone
                        }
                        .Where(p => !string.IsNullOrWhiteSpace(p));

                        // 2. دمج الأرقام بفاصل "-" وإرسالها للتقرير
                        string companyPhones = string.Join(" - ", phoneList);

                        repDoc.SetParameterValue("CompanyPhone", companyPhones);
                        repDoc.SetParameterValue("CompanyAddress", Program.currentBranch.branch_address);
                        repDoc.SetParameterValue("ImageUrl", logoUrl);
                        repDoc.SetParameterValue("HeaderSlideUrl", headerSlideUrl);
                        repDoc.SetParameterValue("Title", billTitle);
                        repDoc.SetParameterValue("ReportDate", DateTime.Now.ToLongDateString());
                        repDoc.SetParameterValue("UserName", Program.CurrentUser.user_name);

                        // باراميترات إضافية
                        foreach (var item in repParams)
                        {
                            try { repDoc.SetParameterValue(item.Key, item.Value); }
                            catch (Exception ex) { DevExpress.XtraEditors.XtraMessageBox.Show($"Parameter error: {item.Key}\n{ex.Message}"); }
                        }

                        // الطباعة أو PDF
                        if (!string.IsNullOrEmpty(receiptPrinter))
                        {
                            try
                            {
                                System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings() { PrinterName = receiptPrinter, Copies = 1 };
                                System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings() { PrinterSettings = p };
                                repDoc.PrintToPrinter(p, ps, false);
                            }
                            catch
                            {
                                string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                                Directory.CreateDirectory(pdfDir);
                                string pdfPath = Path.Combine(pdfDir, $"{(userId ?? Program.Casher_Id)}_{reportName.Split('.')[0]}.pdf");
                                repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                                System.Diagnostics.Process.Start(pdfPath);
                            }
                        }
                        else
                        {
                            string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                            Directory.CreateDirectory(pdfDir);
                            string pdfPath = Path.Combine(pdfDir, $"{(userId ?? Program.Casher_Id)}_{reportName.Split('.')[0]}.pdf");
                            repDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                            System.Diagnostics.Process.Start(pdfPath);
                        }

                        repDoc.Close();
                        repDoc.Dispose();
                    }
                    catch (Exception ex)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show($"Load report failed:\n{ex.Message}\n{ex.StackTrace}");
                    }

                    bill.Printed = true;
                    db.SaveChanges();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerChanges.ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", bill.Id)
                        },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"{ex.Message} \n {ex.StackTrace}");
            }
        }

        public static async void PrintBillCollecting(string BillId)
        {
            Entities db = new Entities(Program.CS);

            var bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == BillId);


            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id = {Program.Machine.Id}").Rows[0][0].ToString();
            var reportName = POSLanguageHelper.IsEnglish ? "CollectingBoon_EN.rpt" : "CollectingBoon.rpt";
            ReportDocument RepDoc = new ReportDocument();
            await Task.Factory.StartNew(() =>
            {
                try
                {
                    RepDoc.Load(Directory.GetCurrentDirectory() + "\\rpt\\" + reportName);
                    RepDoc.SetParameterValue("No", bill.Count);
                    RepDoc.SetParameterValue("Date", bill.Date);
                    RepDoc.SetParameterValue("Deliver", bill.tbl_deliverymen.de_name);
                    RepDoc.SetParameterValue("Type", bill.type);
                    RepDoc.SetParameterValue("Total", bill.Paid);
                    RepDoc.SetParameterValue("Customer", bill.Client_Name);
                    RepDoc.SetParameterValue("Address", bill.Client_Address);
                    try
                    {
                        System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                        p.PrinterName = RecieptPrinter;
                        p.Copies = (short)1;
                        System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                        {
                            PrinterSettings = p
                        };
                        RepDoc.PrintToPrinter(p, ps, false);
                        RepDoc.Close();
                        RepDoc.Dispose();
                        RepDoc = null;

                    }
                    catch
                    {
                        string[] Drivers = Environment.GetLogicalDrives();
                        string Path = Drivers[0] + "One Click PDF Reports";
                        if (!File.Exists(Path))
                        {
                            Directory.CreateDirectory(Path);

                        }
                        RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + "CollectingBoon.pdf");
                        var filepath = Path + "/" + Program.Casher_Id + "_CollectingBoon.pdf";
                        System.Diagnostics.Process.Start(filepath);
                        RepDoc.Close();
                        RepDoc.Dispose();
                    }
                }
                catch { }
            });


        }

        public static void printPurchaseBill(tbl_purchase_bills bill)
        {
            Entities db = new Entities(Program.CS);
            Functions d = new Functions();

            string currancyName = db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? Messages.EgyptianPound;
            bill = db.tbl_purchase_bills.FirstOrDefault(p => p.Id == bill.Id);
            string Query = $@"select x.Id,ISNULL( x.ProductName,x.ComponentName) as Name, x.Quantity,x.UnitPrice,x.DiscountValue,x.TotalPrice from (
SELECT        tbl_Purchase_Bill_Transactions.Id, tbl_Purchase_Bill_Transactions.Bill_Id, tbl_Purchase_Bill_Transactions.Quantity, tbl_Purchase_Bill_Transactions.No, tbl_Purchase_Bill_Transactions.UnitPrice, 
                         tbl_Purchase_Bill_Transactions.TotalBeforeDiscont, tbl_Purchase_Bill_Transactions.DiscountPercent, tbl_Purchase_Bill_Transactions.DiscountValue, tbl_Purchase_Bill_Transactions.TotalPrice, 
                         tbl_Purchase_Bill_Transactions.UnitId, tbl_component.Name AS ComponentName, tbl_product.Name AS ProductName, tbl_units.Name AS UnitName
FROM            tbl_Purchase_Bill_Transactions INNER JOIN
                         tbl_units ON tbl_Purchase_Bill_Transactions.UnitId = tbl_units.Id LEFT OUTER JOIN
                         tbl_component ON tbl_Purchase_Bill_Transactions.Component_Id = tbl_component.Id LEFT OUTER JOIN
                         tbl_product ON tbl_Purchase_Bill_Transactions.ItemId = tbl_product.Id

						 )x
						 where x.Bill_Id='{bill.Id}'
						 order by No";
            var DtRowCount = d.GetDataTable(Query).Rows.Count;
            if (DtRowCount == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ReviewInvoice);
            }

            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            string taxNum = Program.CurrentUser.tbl_branches.email;
            Dictionary<string, object> RepParams = new Dictionary<string, object>();
            var IsCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).IsCountPerSession;
            RepParams.Add("BillCode", bill.No);
            RepParams.Add("SessionNo", bill.tbl_casher_sessions.No);
            RepParams.Add("MachineNo", bill.tbl_casher_sessions.tbl_cashier_machines.Name);
            RepParams.Add("Total", bill.Total);
            RepParams.Add("disP", bill.DiscountPercent == 0 ? "" : bill.DiscountPercent.Value.ToString("G29"));
            RepParams.Add("disV", bill.DiscountValue);
            RepParams.Add("AfterDiscount", bill.TotalAfterDiscount);
            RepParams.Add("vatP", bill.VatPercent);
            RepParams.Add("vatV", bill.VatValue);
            RepParams.Add("AfterVat", bill.TotalAfterVat);
            RepParams.Add("Final", bill.FinalValue);

            RepParams.Add("CurrencyName", currancyName);
            RepParams.Add("Paid", bill.Paid);
            RepParams.Add("Rest", bill.Rest);

            RepParams.Add("ClientName", bill.tbl_clients?.client_name ?? "");
            RepParams.Add("ClientPhone", bill.tbl_clients?.client_phone ?? "");

            string ReportName =POSLanguageHelper.IsEnglish? "PurchaseBillEN" : "PurchaseBill.rpt";




            var dtCompany = d.GetDataTable("select top 1 * from tbl_company");
            string companyName = dtCompany.Rows[0]["branch_name"].ToString();
            string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
            string LogoUrl = Directory.GetCurrentDirectory() + "/Images/logo.jpg";
            if (!File.Exists(LogoUrl))
            {
                LogoUrl = "";
            }
            string HeaderSlideUrl = Directory.GetCurrentDirectory() + "/Images/header.jpg";/* dtCompany.Rows[0]["HeaderSlideUrl"].ToString();*/
            var dtBranch = d.GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
            string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
            string branch_address = dtBranch.Rows[0]["branch_address"].ToString();
            string Date = DateTime.Now.ToLongDateString();
            var dtUser = d.GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
            string UserName = dtUser.Rows[0]["user_name"].ToString();

            Calendar umAlQura = new UmAlQuraCalendar();

            try
            {
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + ReportName);
                DataTable DTReport = new DataTable();
                if (Query != null)
                {
                    DTReport = d.GetDataTable(Query);
                    RepDoc.SetDataSource(DTReport);
                }
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? Messages.ContactNumbers + Environment.NewLine + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? Messages.VisitAddress + Environment.NewLine + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Messages.Invoice);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                Dictionary<string, object> Controls = RepParams;
                if (Controls != null)
                {
                    foreach (var item in Controls)
                    {
                        try
                        {
                            RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch
                        {

                        }
                    }
                }
                int rowsInReport = RepDoc.Rows.Count;
                int SentRows = DTReport.Rows.Count;
                if (rowsInReport != SentRows)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringPrintingTryAgain);
                    return;
                }
                if (RecieptPrinter != null && RecieptPrinter != "")
                {

                    try
                    {
                        System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                        p.PrinterName = RecieptPrinter;
                        p.Copies = (short)1;
                        System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                        {
                            PrinterSettings = p
                        };
                        //RepDoc.PrintToPrinter(p, ps, false);
                        //RepDoc.Close();
                        //RepDoc.Dispose();

                        db = new Entities(Program.CS);
                        var reciept = db.tbl_SaleBills.FirstOrDefault(x => x.Id == bill.Id);
                        reciept.Printed = true;
                        db.SaveChanges();
                        ServerChanges.SaveServerChanges(new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerChanges.ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", reciept.Id)
                        },
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = uow.SysK
                        });
                    }
                    catch
                    {
                        string[] Drivers = Environment.GetLogicalDrives();
                        string Path = Drivers[0] + "Z Restaurant PDF Reports";
                        if (!File.Exists(Path))
                        {
                            Directory.CreateDirectory(Path);

                        }
                        RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                        var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                        System.Diagnostics.Process.Start(filepath);
                    }
                }
                else
                {
                    string[] Drivers = Environment.GetLogicalDrives();
                    string Path = Drivers[0] + "Z Restaurant PDF Reports";
                    if (!File.Exists(Path))
                    {
                        Directory.CreateDirectory(Path);

                    }
                    RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                    var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                    System.Diagnostics.Process.Start(filepath);
                }

                //RepDoc.Close();
                //RepDoc.Dispose();
                new frmCrystalReportViewer(RepDoc).Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private static string GetBillTypeByLocale(string billType, string locale)
        {
            if (locale == "سعودي")
            {
                if (billType == "تيك اواي") return "سفري";
                if (billType == "دليفري") return "توصيل";
                if (billType == "صالة") return "محلي";
            }

            // افتراضي (مصري)
            return billType;
        }

        public static void printBoon(tbl_SaleBills bill, int? machineId = null, string machineName = null, int? branchId = null, string userId = null)
        {
            try
            {
                using (Entities db = new Entities(Program.CS))
                {
                    bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);
                    if (bill == null) return;

                    string sessionNo = bill.tbl_casher_sessions?.No?.ToString() ?? "";

                    var repParams = new Dictionary<string, object>();

                    var branch = db.tbl_branches.FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id));
                    bool? isCountPerSession = branch?.IsCountPerSession;
                    string billTypeLocalized = GetBillTypeByLocale(bill.type, Program.currentBranch.Locale);

                    // 1. تجهيز القيم المعقدة مسبقاً لزيادة المقروئية والأمان
                    string billCode = isCountPerSession == true
                        ? (bill.CountPerSession?.ToString() ?? bill.Count.ToString())
                        : bill.Count.ToString();

                    // حل مشكلة الـ NullReferenceException المحتملة في الـ RoomDevice
                    string tableName = bill.tbl_Tables?.Name
                        ?? bill.RoomDevice?.Name
                        ?? "";

                    string salaName = bill.tbl_Tables?.TablesCategory?.Name
                        ?? bill.RoomDevice?.Room?.Name
                        ?? "";

                    string tableNo = bill.tbl_Tables != null
                        ? string.Format(Messages.TableNumberFormat, bill.tbl_Tables.No, bill.tbl_Tables.Name)
                        : (bill.RoomDevice != null
                            ? string.Format(Messages.DeviceNumberFormat, bill.RoomDevice.No, bill.RoomDevice.Name)
                            : "");

                    // 2. إضافة البارامترات إلى القاموس بأمان تام
                    repParams.Add("BillCode", billCode);
                    repParams.Add("ClientName", bill.Client_Name ?? "");
                    repParams.Add("SessionNo", sessionNo);
                    repParams.Add("MachineNo", machineName ?? Program.Machine?.Name ?? "");
                    repParams.Add("Type", billTypeLocalized ?? "");
                    repParams.Add("total", (bill.FinalValue ?? 0).ToString());
                    repParams.Add("TableName", tableName);
                    repParams.Add("SalaName", salaName);
                    repParams.Add("TableNo", tableNo);
                    repParams.Add("subBill", bill.KitchenPrinted == true ? Messages.ModifiedOrder : Messages.NewOrderRPT);
                    repParams.Add("SalaCaptain", bill.tbl_SalaCaptain?.sc_Name ?? "");
                    repParams.Add("Final", bill.FinalValue ?? 0);
                    repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                    repParams.Add("ClientAddress", bill.Client_Address ?? "");
                    repParams.Add("BillNotes", bill.Notes ?? "");
                    repParams.Add("CategoryName", "");

                    DataTable dtPrinter = ImportantFunctions.GetDataTable($@"
                SELECT DISTINCT tbl_CategoriesGroupItem.GroupId
                FROM tbl_sale_bill_transactions
                INNER JOIN tbl_product ON tbl_sale_bill_transactions.Product_Id = tbl_product.Id
                INNER JOIN tbl_CategoriesGroupItem ON tbl_product.Category_Id = tbl_CategoriesGroupItem.CategoryId
                WHERE ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 
                AND RelatedTransactionId IS NULL AND sale_bill_Id = N'{bill.Id}'");

                    var otherProducts = db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == bill.Id &&
                                    p.RelatedTransactionId == null &&
                                    p.tbl_product != null &&
                                    p.tbl_product.tbl_categories != null &&
                                    !p.tbl_product.tbl_categories.tbl_CategoriesGroupItem.Where(x => x.IsDeleted != true).Any())
                        .ToList();


                    int printerCount = dtPrinter.Rows.Count + (otherProducts.Count > 0 ? 1 : 0);
                    repParams.Add("MoreThanOnePrinter", printerCount > 1 ? "1" : "0");
                 
                    var cancelled = POSLanguageHelper.IsEnglish ? "Cancelled" : "ملغي";
                    var cancelledPrefix = "**" + cancelled + "**";

                    var reportTitle = POSLanguageHelper.IsEnglish ? "Kitchen Ticket" : "بون التجهيز";
                    var reportName = POSLanguageHelper.IsEnglish ? "KitchenBoon_EN.rpt" : "KitchenBoon.rpt";

                    foreach (DataRow row in dtPrinter.Rows)
                    {
                        if (row[0] == DBNull.Value || string.IsNullOrEmpty(row[0].ToString()))
                            continue;

                        string printer = row[0].ToString();
                        var newRepParams = new Dictionary<string, object>();

                        int groupCount = Convert.ToInt32($"select count(*) from tbl_CategoriesGroupItem where ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND GroupId = N'{printer}'".ExecuteScalar(Program.CS) ?? 0);
                        if (groupCount == 1)
                        {
                            string catName = (ImportantFunctions.ExecuteScaler($@"select category_name from tbl_categories where Id = (select top(1) CategoryId from tbl_CategoriesGroupItem where ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND GroupId = N'{printer}')") ?? "").ToString();
                            repParams["CategoryName"] = catName;

                            foreach (var item in repParams)
                                newRepParams[item.Key] = (item.Key == "CategoryName") ? catName : item.Value;
                        }



                        string query = $@";WITH Additions AS (
                            SELECT 
                                RelatedTransactionId,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER (PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL
                              AND QuantityToPrint <> 0  -- فقط الإضافات التي لها كمية للطباعة
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- اسم الصنف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'{cancelledPrefix}' + x.Name  ELSE x.Name END AS Name,
                            x.UnitPrice,
                            x.QuantityToPrint,
                            x.TotalPrice,
                            x.sale_bill_Id,
                            x.Notes,
                            x.deleted,             -- العمود الجديد
                            x.Category_Id,
                            x.category_name,
                            x.productNotes,

                            -- إضافة الأولى
                            CASE WHEN a1.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN   N'{cancelledPrefix}' + a2.Name  ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN N'{cancelledPrefix}' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a4.Name ELSE a4.Name END AS FourthAdditionName,
                            a4.Quantity AS FourthAdditionQuantity,
                            a4.UnitPrice AS FourthAdditionUPrice,
                            a4.TotalPrice AS FourthAdditionTPrice

                        FROM (
                            SELECT 
                                t.Id, 
                                t.No, 
                                t.Name AS Name,
                                t.UnitPrice, 
                                t.QuantityToPrint, 
                                t.TotalBeforeDiscont AS TotalPrice,
                                t.sale_bill_Id, 
                                t.Notes,

                                CASE WHEN t.IsDeleted = 1 OR t.QuantityToPrint < 0 THEN N'{cancelled}' ELSE '' END AS deleted,
                                p.Category_Id, 
                                c.category_name, 
                                p.Notes AS productNotes,
                                t.IsDeleted
                            FROM tbl_sale_bill_transactions t
                            INNER JOIN tbl_product p ON t.Product_Id = p.Id
                            INNER JOIN tbl_categories c ON p.Category_Id = c.Id
                            INNER JOIN tbl_CategoriesGroupItem g ON c.Id = g.CategoryId
                            WHERE t.sale_bill_Id = N'{bill.Id}'
                              AND t.RelatedTransactionId IS NULL
                              AND ISNULL(g.IsDeleted, 0) <> 1
                              AND g.GroupId = N'{printer}'
                              AND(
                                  t.QuantityToPrint <> 0
                                  OR EXISTS(
                                      SELECT 1
                                      FROM tbl_sale_bill_transactions a
                                      WHERE a.RelatedTransactionId = t.Id
                                        AND a.QuantityToPrint <> 0
                                  )
                              )
                        ) x
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4

                        ORDER BY x.No;";


                        string printerName = (ImportantFunctions.ExecuteScaler($@"select top 1 PrinterName from tbl_CategoriesGroup where ISNULL(IsDeleted, 0) <> 1 and Id=N'{printer}'") ?? "").ToString();
                        


                        if (ImportantFunctions.GetDataTable(query).Rows.Count > 0)
                            printBoonToPrinter(query, printerName, reportName, reportTitle, newRepParams.Count == 0 ? repParams : newRepParams, null, 1, CashedKitchenBoonReport);
                    }

                    if (otherProducts.Count > 0)
                    {

                        string query = $@";WITH Additions AS (
                            SELECT 
                                RelatedTransactionId,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER(PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL
                              AND QuantityToPrint <> 0
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- الصف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'**ملغي**' + x.Name  ELSE x.Name END AS Name,
                            x.UnitPrice,
                            x.QuantityToPrint,
                            x.TotalBeforeDiscont AS TotalPrice,
                            x.sale_bill_Id,
                            x.Notes,
                            p.Category_Id,
                            c.category_name,
                            p.Notes AS productNotes,

                           -- العمود الجديد
                            CASE WHEN x.QuantityToPrint < 0 THEN N'ملغي' ELSE N'' END AS deleted,


                            -- إضافة الأولى
                            CASE WHEN a1.IsDeleted = 1 THEN  N'**ملغي**' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN  N'**ملغي**' + a2.Name ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN  N'**ملغي**' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'**ملغي**'+ a4.Name  ELSE a4.Name END AS FourthAdditionName,
                            a4.Quantity AS FourthAdditionQuantity,
                            a4.UnitPrice AS FourthAdditionUPrice,
                            a4.TotalPrice AS FourthAdditionTPrice

                        FROM tbl_sale_bill_transactions x
                        LEFT JOIN tbl_product p ON x.Product_Id = p.Id
                        LEFT JOIN tbl_categories c ON p.Category_Id = c.Id
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4
                        WHERE 
                            x.sale_bill_Id = N'{bill.Id}'
                            AND x.RelatedTransactionId IS NULL
                            AND (
                                x.QuantityToPrint <> 0
                                OR EXISTS (
                                    SELECT 1
                                    FROM tbl_sale_bill_transactions a
                                    WHERE a.RelatedTransactionId = x.Id
                                      AND a.QuantityToPrint <> 0
                                )
                            )
                            AND p.Category_Id NOT IN (
                                SELECT CategoryId
                                FROM tbl_CategoriesGroupItem
                                WHERE ISNULL(IsDeleted, 0) <> 1
                            )
                        ORDER BY x.No;";

                        repParams["CategoryName"] = "";

                        string kitchenPrinter = ImportantFunctions.GetDataTable($@"SELECT TOP 1 KitchenPrinter FROM tbl_cashier_machines WHERE Id={machineId ?? Program.Machine.Id}")
                            .Rows[0][0].ToString();

                        if (ImportantFunctions.GetDataTable(query).Rows.Count > 0)
                            printBoonToPrinter(query, kitchenPrinter, reportName, reportTitle, repParams, null, 1, CashedKitchenBoonReport);
                    }


                    bill.KitchenPrinted = true;
                    db.SaveChanges();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerChanges.ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", bill.Id)
                        },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public static void printDeleteBoon(tbl_SaleBills bill, int? machineId = null, string machineName = null, int? branchId = null, string userId = null)
        {
            try
            {
                using (Entities db = new Entities(Program.CS))
                {
                    bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);
                    if (bill == null) return;

                    string sessionNo = bill.tbl_casher_sessions?.No?.ToString() ?? "";

                    var repParams = new Dictionary<string, object>();

                    var branch = db.tbl_branches.FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id));
                    bool? isCountPerSession = branch?.IsCountPerSession;
                    string billTypeLocalized = GetBillTypeByLocale(bill.type, Program.currentBranch.Locale);

                    // 1. تجهيز القيم المعقدة مسبقاً لزيادة المقروئية والأمان
                    string billCode = isCountPerSession == true
                        ? (bill.CountPerSession?.ToString() ?? bill.Count.ToString())
                        : bill.Count.ToString();

                    // حل مشكلة الـ NullReferenceException المحتملة في الـ RoomDevice
                    string tableName = bill.tbl_Tables?.Name
                        ?? bill.RoomDevice?.Name
                        ?? "";

                    string salaName = bill.tbl_Tables?.TablesCategory?.Name
                        ?? bill.RoomDevice?.Room?.Name
                        ?? "";

                    string tableNo = bill.tbl_Tables != null
                        ? string.Format(Messages.TableNumberFormat, bill.tbl_Tables.No, bill.tbl_Tables.Name)
                        : (bill.RoomDevice != null
                            ? string.Format(Messages.DeviceNumberFormat, bill.RoomDevice.No, bill.RoomDevice.Name)
                            : "");

                    // 2. إضافة البارامترات إلى القاموس بأمان تام
                    repParams.Add("BillCode", billCode);
                    repParams.Add("ClientName", bill.Client_Name ?? "");
                    repParams.Add("SessionNo", sessionNo);
                    repParams.Add("MachineNo", machineName ?? Program.Machine?.Name ?? "");
                    repParams.Add("Type", billTypeLocalized ?? "");
                    repParams.Add("total", (bill.FinalValue ?? 0).ToString());
                    repParams.Add("TableName", tableName);
                    repParams.Add("SalaName", salaName);
                    repParams.Add("TableNo", tableNo);
                    repParams.Add("subBill", bill.KitchenPrinted == true ? Messages.AttachmentWithPrefix : "");
                    repParams.Add("SalaCaptain", bill.tbl_SalaCaptain?.sc_Name ?? "");
                    repParams.Add("Final", bill.FinalValue ?? 0);
                    repParams.Add("ClientPhone", bill.Client_Phone ?? "");
                    repParams.Add("ClientAddress", bill.Client_Address ?? "");
                    repParams.Add("BillNotes", bill.Notes ?? "");
                    repParams.Add("CategoryName", "");

                    DataTable dtPrinter = ImportantFunctions.GetDataTable($@"
                SELECT DISTINCT tbl_CategoriesGroupItem.GroupId
                FROM tbl_sale_bill_transactions
                INNER JOIN tbl_product ON tbl_sale_bill_transactions.Product_Id = tbl_product.Id
                INNER JOIN tbl_CategoriesGroupItem ON tbl_product.Category_Id = tbl_CategoriesGroupItem.CategoryId
                WHERE ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 
                AND RelatedTransactionId IS NULL AND sale_bill_Id = N'{bill.Id}'");

                    var otherProducts = db.tbl_sale_bill_transactions
                        .Where(p => p.sale_bill_Id == bill.Id &&
                                    p.RelatedTransactionId == null &&
                                    p.tbl_product != null &&
                                    p.tbl_product.tbl_categories != null &&
                                    !p.tbl_product.tbl_categories.tbl_CategoriesGroupItem.Where(x => x.IsDeleted != true).Any())
                        .ToList();


                    int printerCount = dtPrinter.Rows.Count + (otherProducts.Count > 0 ? 1 : 0);
                    repParams.Add("MoreThanOnePrinter", printerCount > 1 ? "1" : "0");
                   
                    var cancelled = POSLanguageHelper.IsEnglish ? "Cancelled" : "ملغي";
                    var cancelledPrefix = "**" + cancelled + "**";
                
                    var reportTitle = POSLanguageHelper.IsEnglish ? "Kitchen Ticket" : "بون التجهيز";
                    var reportName = POSLanguageHelper.IsEnglish ? "KitchenBoon_EN.rpt" : "KitchenBoon.rpt";

                    foreach (DataRow row in dtPrinter.Rows)
                    {
                        if (row[0] == DBNull.Value || string.IsNullOrEmpty(row[0].ToString()))
                            continue;

                        string printer = row[0].ToString();
                        var newRepParams = new Dictionary<string, object>();

                        int groupCount = Convert.ToInt32($"select count(*) from tbl_CategoriesGroupItem where ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND GroupId = N'{printer}'".ExecuteScalar(Program.CS) ?? 0);
                        if (groupCount == 1)
                        {
                            string catName = (ImportantFunctions.ExecuteScaler($@"select category_name from tbl_categories where Id = (select top(1) CategoryId from tbl_CategoriesGroupItem where ISNULL(tbl_CategoriesGroupItem.IsDeleted, 0) <> 1 AND GroupId = N'{printer}')") ?? "").ToString();
                            repParams["CategoryName"] = catName;

                            foreach (var item in repParams)
                                newRepParams[item.Key] = (item.Key == "CategoryName") ? catName : item.Value;
                        }


                        string query = $@";WITH Additions AS (
                            SELECT 
                                RelatedTransactionId,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER (PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL
                              AND QuantityToPrint <> 0  -- فقط الإضافات التي لها كمية للطباعة
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- اسم الصنف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'{cancelledPrefix}' + x.Name  ELSE x.Name END AS Name,
                            x.UnitPrice,
                            x.QuantityToPrint,
                            x.TotalPrice,
                            x.sale_bill_Id,
                            x.Notes,
                            x.deleted,             -- العمود الجديد
                            x.Category_Id,
                            x.category_name,
                            x.productNotes,

                            -- إضافة الأولى
                            CASE WHEN a1.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN   N'{cancelledPrefix}' + a2.Name  ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN N'{cancelledPrefix}' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a4.Name ELSE a4.Name END AS FourthAdditionName,
                            a4.Quantity AS FourthAdditionQuantity,
                            a4.UnitPrice AS FourthAdditionUPrice,
                            a4.TotalPrice AS FourthAdditionTPrice

                        FROM (
                            SELECT 
                                t.Id, 
                                t.No, 
                                t.Name AS Name,
                                t.UnitPrice, 
                                t.QuantityToPrint, 
                                t.TotalBeforeDiscont AS TotalPrice,
                                t.sale_bill_Id, 
                                t.Notes,

                                CASE WHEN t.IsDeleted = 1 OR t.QuantityToPrint < 0 THEN N'{cancelled}' ELSE '' END AS deleted,
                                p.Category_Id, 
                                c.category_name, 
                                p.Notes AS productNotes,
                                t.IsDeleted
                            FROM tbl_sale_bill_transactions t
                            INNER JOIN tbl_product p ON t.Product_Id = p.Id
                            INNER JOIN tbl_categories c ON p.Category_Id = c.Id
                            INNER JOIN tbl_CategoriesGroupItem g ON c.Id = g.CategoryId
                            WHERE t.sale_bill_Id = N'{bill.Id}'
                              AND t.RelatedTransactionId IS NULL
                              AND ISNULL(g.IsDeleted, 0) <> 1
                              AND g.GroupId = N'{printer}'
                              AND(
                                  t.QuantityToPrint <> 0
                                  OR EXISTS(
                                      SELECT 1
                                      FROM tbl_sale_bill_transactions a
                                      WHERE a.RelatedTransactionId = t.Id
                                        AND a.QuantityToPrint <> 0
                                  )
                              )
                        ) x
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4

                        ORDER BY x.No;";


                        string printerName = (ImportantFunctions.ExecuteScaler($@"select top 1 PrinterName from tbl_CategoriesGroup where ISNULL(IsDeleted, 0) <> 1 and Id=N'{printer}'") ?? "").ToString();

                        if (ImportantFunctions.GetDataTable(query).Rows.Count > 0)
                            printBoonToPrinter(query, printerName, reportName, reportTitle, newRepParams.Count == 0 ? repParams : newRepParams, null, 1, CashedKitchenBoonReport);
                    }

                    if (otherProducts.Count > 0)
                    {

                        string query = $@";WITH Additions AS (
                            SELECT 
                                RelatedTransactionId,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER(PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL
                              AND QuantityToPrint <> 0
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- الصف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'{cancelledPrefix}' + x.Name  ELSE x.Name END AS Name,
                            x.UnitPrice,
                            x.QuantityToPrint,
                            x.TotalBeforeDiscont AS TotalPrice,
                            x.sale_bill_Id,
                            x.Notes,
                            p.Category_Id,
                            c.category_name,
                            p.Notes AS productNotes,

                           -- العمود الجديد
                            CASE WHEN x.QuantityToPrint < 0 THEN N'{cancelledPrefix}' ELSE N'' END AS deleted,


                            -- إضافة الأولى
                            CASE WHEN a1.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a2.Name ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'{cancelledPrefix}' + a4.Name  ELSE a4.Name END AS FourthAdditionName,
                            a4.Quantity AS FourthAdditionQuantity,
                            a4.UnitPrice AS FourthAdditionUPrice,
                            a4.TotalPrice AS FourthAdditionTPrice

                        FROM tbl_sale_bill_transactions x
                        LEFT JOIN tbl_product p ON x.Product_Id = p.Id
                        LEFT JOIN tbl_categories c ON p.Category_Id = c.Id
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4
                        WHERE 
                            x.sale_bill_Id = N'{bill.Id}'
                            AND x.RelatedTransactionId IS NULL
                            AND (
                                x.QuantityToPrint <> 0
                                OR EXISTS (
                                    SELECT 1
                                    FROM tbl_sale_bill_transactions a
                                    WHERE a.RelatedTransactionId = x.Id
                                      AND a.QuantityToPrint <> 0
                                )
                            )
                            AND p.Category_Id NOT IN (
                                SELECT CategoryId
                                FROM tbl_CategoriesGroupItem
                                WHERE ISNULL(IsDeleted, 0) <> 1
                            )
                        ORDER BY x.No;";

                        repParams["CategoryName"] = "";

                        string kitchenPrinter = ImportantFunctions.GetDataTable($@"SELECT TOP 1 KitchenPrinter FROM tbl_cashier_machines WHERE Id={machineId ?? Program.Machine.Id}")
                            .Rows[0][0].ToString();

                        if (ImportantFunctions.GetDataTable(query).Rows.Count > 0)
                            printBoonToPrinter(query, kitchenPrinter,POSLanguageHelper.IsEnglish ? "DeletedKitchenBoon_EN.rpt" : "DeletedKitchenBoon.rpt", reportTitle, repParams, null, 1, CashedKitchenBoonReport);
                    }


                    bill.KitchenPrinted = true;
                    db.SaveChanges();
                    ServerChanges.SaveServerChanges(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerChanges.ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("Id", bill.Id)
                        },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public static void printBoonToPrinter(string query,
                                    string printername,
                                    string ReportName,
                                    string Title,
                                    Dictionary<string, object> Controls,
                                    DataTable DTSubReport = null,
                                    int CopiesNumber = 1,
                                    ReportDocument CashedReport = null)
        {
            string UserName, companyName, BranchMobile, branch_address, LogoUrl, HeaderSlideUrl;

            companyName = Program.currentCompany.branch_name;
            branch_address = Program.currentBranch.branch_address;
            BranchMobile = Program.currentBranch.branch_phone + " - " + Program.currentBranch.branch_mobile;
            UserName = Program.CurrentUser.user_name;
            string Date = DateTime.Now.ToLongDateString();
            string path = Directory.GetCurrentDirectory();
            LogoUrl = Path.Combine(path, "Images", "logo.jpg");
            HeaderSlideUrl = Path.Combine(path, "Images", "header.jpg");
            if (!File.Exists(LogoUrl)) LogoUrl = "";

            ReportDocument RepDoc = new ReportDocument();
            DataTable DTReport = null;

            try
            {
                RepDoc.Load(Path.Combine(path, "rpt", ReportName));

                if (!string.IsNullOrEmpty(query))
                {
                    DTReport = d.GetDataTable(query);

                    // ✅ تعديل الأعمدة لتكون قابلة للكتابة (لو اتعاملت مع قيم)
                    foreach (DataColumn col in DTReport.Columns)
                        col.ReadOnly = false;

                    // ✅ تنسيق الأرقام بشكل صحيح
                    foreach (DataRow row in DTReport.Rows)
                    {
                        for (int j = 0; j < DTReport.Columns.Count; j++)
                        {
                            if (decimal.TryParse(row[j]?.ToString(), out decimal num))
                                row[j] = (num % 1 == 0) ? ((int)num).ToString() : num.ToString();
                        }
                    }

                    RepDoc.SetDataSource(DTReport);
                }

                // ✅ إعدادات التقرير العامة
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? Messages.ContactNumbers + Environment.NewLine + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? Messages.VisitAddress + Environment.NewLine + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Title ?? Messages.PreparationBoon);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                // ✅ تمرير باقي البراميترز إن وجدت
                if (Controls != null && Controls.Count > 0)
                {
                    foreach (var item in Controls)
                    {
                        try
                        {
                            RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch { }
                    }
                }

                // ✅ طباعة أو تصدير PDF
                if (!string.IsNullOrEmpty(printername))
                {
                    var p = new System.Drawing.Printing.PrinterSettings
                    {
                        PrinterName = printername,
                        Copies = (short)CopiesNumber
                    };
                    var ps = new System.Drawing.Printing.PageSettings { PrinterSettings = p };

                    RepDoc.PrintToPrinter(p, ps, false);
                }
                else
                {
                    string pdfDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Z Restaurant PDF Reports");
                    Directory.CreateDirectory(pdfDir);
                    string pdfPath = Path.Combine(pdfDir, $"{Program.Casher_Id}_{Path.GetFileNameWithoutExtension(ReportName)}.pdf");

                    RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, pdfPath);
                    System.Diagnostics.Process.Start(pdfPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Report Failed: " + ex.Message);
            }
            finally
            {
                // ✅ تفريغ الموارد لتجنب التسريب
                if (RepDoc != null)
                {
                    RepDoc.Close();
                    RepDoc.Dispose();
                }
            }
        }

        public static void printReciveBoon(tbl_SaleBills bill)
        {
            // التحقق من نوع الفاتورة وإعدادات الفرع
            if (bill.type == "صالة" && Program.currentBranch.CaptinOrderNotRecieveBoon == true)
                return;

            using (var db = new Entities(Program.CS))
            {
                // جلب بيانات الفرع
                string currencyName = db.tbl_branches
                    .Where(p => p.Id == Program.currentBranch.Id)
                    .Select(p => p.LogoUrl)
                    .FirstOrDefault() ?? Messages.EgyptianPound;

                // إعادة تحميل بيانات الفاتورة من قاعدة البيانات
                bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);
                if (bill == null) return;



                // في حالة عدم وجود معاملات فرعية (additions)

                string Query = "";
                if (bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null) == false)
                {
                    Query = $@"select * ,
                '' as FirstAdditionName, '' as FirstAdditionQuantity ,'' as FirstAdditionUPrice , '' as FirstAdditionTPrice ,
                '' as SecondAdditionName,'' as SecondAdditionQuantity , '' as SecondAdditionUPrice , '' as SecondAdditionTPrice   ,
                '' as ThirdAdditionName, '' as ThirdAdditionQuantity ,'' as ThirdAdditionUPrice ,'' as ThirdAdditionTPrice ,
                '' as FourthAdditionName,'' as FourthAdditionQuantity ,'' as FourthAdditionUPrice ,'' as FourthAdditionTPrice 
                 from (SELECT       Id, No, Name, cast( UnitPrice as float) AS UnitPrice,
                 cast( Quantity as float)  AS Quantity, cast( TotalBeforeDiscont as float) AS TotalBeforeDiscont,
                  sale_bill_Id, Notes
                                              FROM            tbl_sale_bill_transactions
                                              WHERE (IsDeleted is null or IsDeleted <> 1) and (sale_bill_Id = N'{bill.Id}'))x
                                              ORDER BY No";
                }
                else
                {
                    Query = $@"select * , (
                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=1  ) as FirstAdditionName, (
                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=1  ) as FirstAdditionQuantity , (
                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=1  ) as FirstAdditionUPrice , (
                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=1  ) as FirstAdditionTPrice 

                 , (
                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=2  ) as SecondAdditionName, (
                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=2  ) as SecondAdditionQuantity , (
                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=2  ) as SecondAdditionUPrice , (
                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=2  ) as SecondAdditionTPrice 

                  , (
                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=3  ) as ThirdAdditionName, (
                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=3  ) as ThirdAdditionQuantity , (
                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=3  ) as ThirdAdditionUPrice , (
                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=3  ) as ThirdAdditionTPrice 

                 , (
                select Top 1 Name from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=4  ) as FourthAdditionName, (
                select Top 1 Quantity from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=4  ) as FourthAdditionQuantity , (
                select Top 1 UnitPrice from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=4  ) as FourthAdditionUPrice , (
                select Top 1 TotalBeforeDiscont from (select  Name ,Quantity,UnitPrice ,TotalBeforeDiscont ,ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No from tbl_sale_bill_transactions
                 where RelatedTransactionId=x.Id) y where _No=4  ) as FourthAdditionTPrice 

                 from (SELECT       Id, No, Name, cast( UnitPrice as float) AS UnitPrice,
                 cast( Quantity as float)  AS Quantity, cast( TotalBeforeDiscont as float) AS TotalBeforeDiscont,
                  sale_bill_Id, Notes
                                              FROM            tbl_sale_bill_transactions
                                              WHERE (IsDeleted is null or IsDeleted <> 1) and (sale_bill_Id = N'{bill.Id}' 
                							  and RelatedTransactionId is null))x
                                              ORDER BY No";
                }

                // اسم الطابعة
                string recivePrinterName = d.GetDataTable(
                    $"SELECT TOP 1 Usage_Printer_Name FROM tbl_cashier_machines WHERE Id = {Program.Machine.Id}"
                ).Rows[0][0].ToString();

                // إعداد التقرير
                string sessionNo = bill.tbl_casher_sessions?.No?.ToString() ?? "";
                bool? isCountPerSession = db.tbl_branches
                    .Where(p => p.Id == Program.currentBranch.Id)
                    .Select(p => p.IsCountPerSession)
                    .FirstOrDefault();

                var repParams = new Dictionary<string, object>
                {
                    ["BillCode"] = (isCountPerSession == true
                        ? bill.CountPerSession?.ToString()
                        : bill.Count.ToString()) ?? bill.Count.ToString(),
                    ["ClientName"] = bill.Client_Name ?? "",
                    ["SessionNo"] = sessionNo,
                    ["MachineNo"] = Program.Machine?.Name ?? "",
                    ["Type"] = bill.type ?? "",
                    ["TableNo"] = bill.TableId == null ? "" : bill.tbl_Tables?.No.ToString() ?? "",
                    ["total"] = bill.Total.ToString(),
                    ["Final"] = bill.FinalValue.ToString(),
                    ["subBill"] = bill.KitchenPrinted == true ? Messages.AttachmentShort : "",
                    ["CurrencyName"] = currencyName,
                    ["ClientPhone"] = bill.Client_Phone ?? ""
                };

                var reportTitle = POSLanguageHelper.IsEnglish ? "Receiving Ticket" : "بون الاستلام";
                var reportName = POSLanguageHelper.IsEnglish ? "ReciveBoon_EN.rpt" : "ReciveBoon.rpt";

                // طباعة التقرير
                OneClickPOS.FrmReports.PrepareReport.PrintAutomatic(Query, recivePrinterName, reportName, reportTitle, repParams, null);
            }
        }


        public static void printSaleBillReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT Count, Date, CONVERT(varchar(20),FinalValue) as FinalValue, CONVERT(varchar(20),VatValue) as VatValue, CONVERT   (varchar(20),CashPaid) as Paid
                FROM tbl_SaleBills
                WHERE (Session_Id = N'{sissionId}' and IsDeleted != 'true' and Is_Refund != 'true')
                ORDER BY Count";
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);

            string reportTitle = Messages.SalesInvoices;

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);

            string ReportName = POSLanguageHelper.IsEnglish ? "SaleBills_EN.rpt" : "SaleBills.rpt";
            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ ReportName, reportTitle, RepParams, null);
        }

        public static void printRefundSaleReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT Count, Date, CONVERT(varchar(20),FinalValue) as FinalValue, CONVERT(varchar(20),VatValue) as VatValue, CONVERT   (varchar(20),Paid) as Paid
                FROM tbl_SaleBills
                WHERE (Session_Id = N'{sissionId}' and IsDeleted != 'true' and Is_Refund = 'true')
                ORDER BY Count";
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);

            string reportTitle = Messages.SalesReturnInvoices;
            string ReportName = POSLanguageHelper.IsEnglish ? "SaleBillsRefund_EN.rpt" : "SaleBillsRefund.rpt";

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ ReportName, reportTitle, RepParams, null);

        }

        public static void printPurchaseBillReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT No, Date, CONVERT(varchar(20),FinalValue) as FinalValue, CONVERT(varchar(20),VatValue) as VatValue, CONVERT   (varchar(20),Paid) as Paid
                FROM tbl_purchase_bills
                WHERE (Session_Id = N'{sissionId}' and (IsDeleted <>1 or IsDeleted is null) and Is_Refund <> 1)
                ORDER BY No";
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            var reportTitle = Messages.PurchaseInvoices;

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);

            // اكتب اسم التقرير
            string ReportName = POSLanguageHelper.IsEnglish ? "PurchaseBills_EN.rpt" : "PurchaseBills.rpt";

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ ReportName, reportTitle, RepParams, null);

        }

        public static void printRefundPurchaseReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT No, Date, CONVERT(varchar(20),FinalValue) as FinalValue, CONVERT(varchar(20),VatValue) as VatValue, CONVERT   (varchar(20),Paid) as Paid
                FROM tbl_purchase_bills
                WHERE (Session_Id = N'{sissionId}' and IsDeleted != 'true' and Is_Refund = 'true')
                ORDER BY No";
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            var reportTitle = Messages.PurchaseReturnInvoices;
            string ReportName = POSLanguageHelper.IsEnglish ? "PurchaseBillsRefund_EN.rpt" : "PurchaseBillsRefund.rpt";

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);

            // اكتب اسم التقرير

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ ReportName, reportTitle, RepParams, null);

        }

        public static void printBoxInOutReport(string sissionId)
        {
            string deposit = POSLanguageHelper.IsEnglish ? "Deposit" : "إيداع";
            string withdrawal = POSLanguageHelper.IsEnglish ? "Withdrawal" : "سحب";

            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT No, Date, CONVERT(varchar(20),Value) as Value, side , CASE 
	                When Is_In = 1 THEN N'{deposit}' 
	                When Is_In = 0 THEN N'{withdrawal}'
                    END as Is_In
                    FROM tbl_box_inout
                    WHERE (Session_Id = N'{sissionId}')
                    ORDER BY No";
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            string reportName = POSLanguageHelper.IsEnglish ? "BoxInOut_EN.rpt" : "BoxInOut.rpt";
            string reportTitle = Messages.WithdrawAndDepositDrawer;

            Dictionary<string, object> RepParams = new Dictionary<string, object>();
            if (session != null)
            {
                RepParams.Add("UserName", session.tbl_users.user_name);
                RepParams.Add("StartDate", session.DateFrom.ToString());
                RepParams.Add("EndDate", session.DateTo.ToString());
                RepParams.Add("SessionNo", session.No);
                RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            }

            RepParams.Add("Title", reportTitle);


            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, RepParams, null);

        }

        public static void printClientsPaymentsReport(string sissionId)
        {
            string supplier = POSLanguageHelper.IsEnglish ? "Supplier" : "مورد";
            string customer = POSLanguageHelper.IsEnglish ? "Customer" : "عميل";
            string customerSupplier = POSLanguageHelper.IsEnglish ? "Customer / Supplier" : "م/ع";

            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT tbl_client_payments.No, tbl_client_payments.Date_Time, CONVERT(varchar(20), tbl_client_payments.Paidto) AS Paidto, CONVERT(varchar(20), tbl_client_payments.RecievedFrom) AS RecievedFrom, tbl_clients.client_name ,
              CASE 
              When tbl_clients.Is_vendor = 1 and tbl_clients.Is_customer = 0 THEN N'{supplier}'
              When tbl_clients.Is_vendor = 0 and tbl_clients.Is_customer = 1 THEN N'{customer}'
              When tbl_clients.Is_vendor = 1 and tbl_clients.Is_customer = 1 THEN N'{customerSupplier}'
              END as Type
              FROM tbl_client_payments INNER JOIN
              tbl_clients ON tbl_client_payments.Client_Id = tbl_clients.Id
              WHERE (Session_Id = N'{sissionId}' and tbl_clients.Is_Deleted != 'true')
              ORDER BY No";
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            string reportName = POSLanguageHelper.IsEnglish ? "ClientsPayments_EN.rpt" : "ClientsPayments.rpt";
            string reportTitle = Messages.ClientsAndSuppliersPayment;

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);


            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, RepParams, null);

        }

        public static void printExpencesReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT No, Date_Time, CONVERT(varchar(20),Value) as Value, Name
                    FROM tbl_expences
                    WHERE (Session_Id = N'{sissionId}')
                    ORDER BY No";
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            string reportTitle = Messages.Expenses;
            string reportName = POSLanguageHelper.IsEnglish ? "Expences_EN.rpt" : "Expences.rpt";

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, RepParams, null);

        }

        public static void printEmployeeReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);
            string Query = $@"SELECT No, Date_Time, CONVERT(varchar(20),Value) as Value, Name
                    FROM tbl_expences
                    WHERE (Session_Id = N'{sissionId}')
                    ORDER BY No";
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", Messages.Expenses);

            // اكتب اسم التقرير
            string ReportName = POSLanguageHelper.IsEnglish ? "Expences_EN.rpt" : "Expences.rpt";

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ ReportName, Messages.Expenses, RepParams, null);

        }


        public static async void PrintAllDetailsReport(string sessionId)
        {
            using (var db = new Entities(Program.CS))
            {
                Functions d = new Functions();
                var uow = new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id);

                var sessionBusiness = new SessionBusiness(uow);

                var session = db.tbl_casher_sessions
                    .FirstOrDefault(p => p.Id == sessionId && p.SysK == Program.SysK);

                if (session == null)
                    return;

                string recieptPrinter = d.GetDataTable(
                    $"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}"
                ).Rows[0][0].ToString();

                Dictionary<string, object> RepParams = new Dictionary<string, object>();

                // =========================
                // Sale Bills
                // =========================
                var saleBills = db.tbl_SaleBills
                    .Where(p => p.Session_Id == sessionId
                             && p.SysK == Program.SysK
                             && p.IsDeleted != true
                             && p.IsDone == true)
                    .ToList();

                var saleData = new SaleBillsDto
                {
                    TakeAwayCount = saleBills.Count(p => p.type == "تيك اواي" && p.is_refund != true),
                    TakeAwayTotal = saleBills.Where(p => p.type == "تيك اواي" && p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,

                    DeliveryCount = saleBills.Count(p => p.type == "دليفري" && p.is_refund != true),
                    DeliveryService = saleBills.Where(p => p.type == "دليفري" && p.is_refund != true).Sum(p => (decimal?)p.ChargingCost) ?? 0,
                    DeliveryTotal = saleBills.Where(p => p.type == "دليفري" && p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,

                    SalaCount = saleBills.Count(p => p.type == "صالة" && p.is_refund != true),
                    SalaTotal = saleBills.Where(p => p.type == "صالة" && p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,

                    SalesCount = saleBills.Count(p => p.paymentTypeId == 1 && p.is_refund != true),
                    SalesAgelCount = saleBills.Count(p => p.paymentTypeId == 2 && p.is_refund != true),

                    SaleFinalTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    SalesTotalDiscounts = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.DiscountValue) ?? 0,
                    SalesTotalService = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.Service) ?? 0,
                    SalePaidTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.CashPaid) ?? 0,
                    SalePaidVisaTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.VisaPaid) ?? 0,
                    SaleRestTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.RestPaid) ?? 0,
                    SaleTaxTotals = saleBills.Where(p => p.is_refund != true).Sum(p => (decimal?)p.VatValue) ?? 0,

                    SalesRefundCount = saleBills.Count(p => p.is_refund == true),
                    SalesRefundFinalTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    SalesRefundPaidTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.Paid) ?? 0,
                    SalesRefundRestTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.Rest) ?? 0,
                    SalesRefundTaxTotals = saleBills.Where(p => p.is_refund == true).Sum(p => (decimal?)p.VatValue) ?? 0
                };

                // =========================
                // Purchase Bills
                // =========================
                var purchaseBills = db.tbl_purchase_bills
                    .Where(p => p.Session_Id == sessionId
                             && p.SysK == Program.SysK
                             && p.IsDeleted != true)
                    .ToList();

                var purchaseData = new PurchaseBillsDto
                {
                    PurchasesCount = purchaseBills.Count(p => p.Is_Refund != true),
                    PurchasesFinalTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    PurchasesPaidTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.Paid) ?? 0,
                    PurchasesRestTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.Rest) ?? 0,
                    PurchasesTaxTotals = purchaseBills.Where(p => p.Is_Refund != true).Sum(p => (decimal?)p.VatValue) ?? 0,

                    PurchasesRefundCount = purchaseBills.Count(p => p.Is_Refund == true),
                    PurchasesRefundFinalTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.FinalValue) ?? 0,
                    PurchasesRefundPaidTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.Paid) ?? 0,
                    PurchasesRefundRestTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.Rest) ?? 0,
                    PurchasesRefundTaxTotals = purchaseBills.Where(p => p.Is_Refund == true).Sum(p => (decimal?)p.VatValue) ?? 0
                };

                // =========================
                // Expences
                // =========================
                var expData = new ExpencesDto
                {
                    ExpencesCount = db.tbl_expences.Count(p => p.Session_Id == sessionId && p.SysK == Program.SysK && p.IsDeleted != true),
                    ExpencesTotal = db.tbl_expences
                        .Where(p => p.Session_Id == sessionId && p.SysK == Program.SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0
                };

                // =========================
                // Client Payments
                // =========================
                var clientPayments = db.tbl_client_payments
                    .Where(p => p.Session_Id == sessionId && p.SysK == Program.SysK && p.IsDeleted != true)
                    .ToList();

                var clientData = new ClientPaymentsDto
                {
                    PaidCount = clientPayments.Count(p => p.Paidto > 0),
                    ClientpaidTotal = clientPayments.Sum(p => (decimal?)p.Paidto) ?? 0,
                    ReciveCount = clientPayments.Count(p => p.RecievedFrom > 0),
                    ClientRecieveTotal = clientPayments.Sum(p => (decimal?)p.RecievedFrom) ?? 0
                };

                // =========================
                // Box In / Out
                // =========================
                var boxData = new BoxDto
                {
                    BoxInCount = db.tbl_box_inout.Count(p => p.Session_Id == sessionId && p.SysK == Program.SysK && p.Is_In && p.IsDeleted != true),
                    BoxOutCount = db.tbl_box_inout.Count(p => p.Session_Id == sessionId && p.SysK == Program.SysK && !p.Is_In && p.IsDeleted != true),
                    BoxInTotal = db.tbl_box_inout.Where(p => p.Session_Id == sessionId && p.SysK == Program.SysK && p.Is_In && p.IsDeleted != true).Sum(p => (decimal?)p.Value) ?? 0,
                    BoxOutTotal = db.tbl_box_inout.Where(p => p.Session_Id == sessionId && p.SysK == Program.SysK && !p.Is_In && p.IsDeleted != true).Sum(p => (decimal?)p.Value) ?? 0
                };

                // =========================
                // Employees
                // =========================
                var empData = new EmployeeDto
                {
                    EmpAdvances = db.tbl_employee_advences
                        .Where(p => p.SessionId == sessionId && p.SysK == Program.SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0,

                    EmpPayments = db.tbl_employees_payments
                        .Where(p => p.SessionId == sessionId && p.SysK == Program.SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0,

                    EmpPrizes = db.tbl_prizes_punishments
                        .Where(p => p.SessionId == sessionId && p.SysK == Program.SysK && p.IsDeleted != true)
                        .Sum(p => (decimal?)p.Value) ?? 0,

                    EmpSalaries = (
                        from g in db.tbl_given_salaries
                        join s in db.tbl_salary on g.SalaryId equals s.Id
                        where g.SessionId == sessionId
                           && g.SysK == Program.SysK
                           && g.IsDeleted != true
                           && s.IsDeleted != true
                        select (decimal?)s.NetSalary
                    ).Sum() ?? 0
                };

                // =========================
                // Session Totals
                // =========================
                var sessionBalances = await sessionBusiness.GetSessionTotalAsync(sessionId, Program.SysK);

                string currancyName = db.tbl_branches
                    .FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? Messages.EgyptianPound;

                var reportTitle = Messages.ShiftDetails;

                // =========================
                // Fill RepParams (نفس اللي عندك بالظبط)
                // =========================
                RepParams.Add("CurrancyName", currancyName);
                RepParams.Add("UserName", session.tbl_users.user_name);
                RepParams.Add("StartDate", session.DateFrom?.ToString("yyyy-MM-dd HH:mm"));
                RepParams.Add("EndDate", session.DateTo?.ToString("yyyy-MM-dd HH:mm") ?? "");
                RepParams.Add("SessionNo", session.No);
                RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);

                RepParams.Add("TakeAwayCount", saleData.TakeAwayCount ?? 0);
                RepParams.Add("TakeAwayTotal", saleData.TakeAwayTotal ?? 0);
                RepParams.Add("DeliveryCount", saleData.DeliveryCount ?? 0);
                RepParams.Add("DeliveryService", saleData.DeliveryService ?? 0);
                RepParams.Add("DeliveryTotal", saleData.DeliveryTotal ?? 0);
                RepParams.Add("SalaCount", saleData.SalaCount ?? 0);
                RepParams.Add("SalaTotal", saleData.SalaTotal ?? 0);

                RepParams.Add("SaleBillsNo", saleData.SalesCount ?? 0);
                RepParams.Add("SaleBillsNoAgel", saleData.SalesAgelCount ?? 0);
                RepParams.Add("SaleBillTotal", saleData.SaleFinalTotals ?? 0);
                RepParams.Add("SaleTaxTotal", saleData.SaleTaxTotals ?? 0);
                RepParams.Add("SaleBillPaid", saleData.SalePaidTotals ?? 0);
                RepParams.Add("SaleBillPaidVisa", saleData.SalePaidVisaTotals ?? 0);
                RepParams.Add("TotalService", saleData.SalesTotalService ?? 0);
                RepParams.Add("SaleBillRest", saleData.SaleRestTotals ?? 0);
                RepParams.Add("salesTotalDiscounts", saleData.SalesTotalDiscounts ?? 0);

                RepParams.Add("RefundSaleBillsNo", saleData.SalesRefundCount ?? 0);
                RepParams.Add("RefundSaleBillsTotal", saleData.SalesRefundFinalTotals ?? 0);
                RepParams.Add("RefundSalesTaxTotal", saleData.SalesRefundTaxTotals ?? 0);
                RepParams.Add("RefundSaleBillPaid", saleData.SalesRefundPaidTotals ?? 0);
                RepParams.Add("RefundSaleBillReset", saleData.SalesRefundRestTotals ?? 0);

                RepParams.Add("PurchaseBillsNo", purchaseData.PurchasesCount ?? 0);
                RepParams.Add("PurchaseBillTotal", purchaseData.PurchasesFinalTotals ?? 0);
                RepParams.Add("PurchaseTaxTotal", purchaseData.PurchasesTaxTotals ?? 0);
                RepParams.Add("PurchaseBillPaid", purchaseData.PurchasesPaidTotals ?? 0);
                RepParams.Add("PurchaseBillRest", purchaseData.PurchasesRestTotals ?? 0);

                RepParams.Add("RefundPurchaseBillsNo", purchaseData.PurchasesRefundCount ?? 0);
                RepParams.Add("RefundPurchaseBillsTotal", purchaseData.PurchasesRefundFinalTotals ?? 0);
                RepParams.Add("RefundPurchaseTaxTotal", purchaseData.PurchasesRefundTaxTotals ?? 0);
                RepParams.Add("RefundPurchaseBillPaid", purchaseData.PurchasesRefundPaidTotals ?? 0);
                RepParams.Add("RefundPurchaseBillReset", purchaseData.PurchasesRefundRestTotals ?? 0);

                RepParams.Add("ExpencesNo", expData.ExpencesCount ?? 0);
                RepParams.Add("ExpencesTotal", expData.ExpencesTotal ?? 0);

                RepParams.Add("ReciveCount", clientData.ReciveCount ?? 0);
                RepParams.Add("TotalClientRecived", clientData.ClientRecieveTotal ?? 0);
                RepParams.Add("PaidCount", clientData.PaidCount ?? 0);
                RepParams.Add("TotalClientPaid", clientData.ClientpaidTotal ?? 0);

                RepParams.Add("BoxOutNo", boxData.BoxOutCount ?? 0);
                RepParams.Add("BoxOutTotal", boxData.BoxOutTotal ?? 0);
                RepParams.Add("BoxInNo", boxData.BoxInCount ?? 0);
                RepParams.Add("BoxInTotal", boxData.BoxInTotal ?? 0);

                RepParams.Add("EmpSalaries", empData.EmpSalaries ?? 0);
                RepParams.Add("EmpAdvances", empData.EmpAdvances ?? 0);
                RepParams.Add("EmpPayments", empData.EmpPayments ?? 0);
                RepParams.Add("EmpPrizes", empData.EmpPrizes ?? 0);

                RepParams.Add("OpenBalance", sessionBalances.openBalance);
                RepParams.Add("TotalIn", sessionBalances.InMoney);
                RepParams.Add("TotalInVisa", sessionBalances.VisaInMoney);
                RepParams.Add("TotalOut", sessionBalances.OutMoney);
                RepParams.Add("Balance", sessionBalances.Balance);
                RepParams.Add("Total", sessionBalances.Balance + sessionBalances.VisaInMoney);
                RepParams.Add("CasherBoxValue", session.CasherFinalValue?.ToString() ?? "0");
                RepParams.Add("Difference", (session.Difference ?? 0).ToString());

                RepParams.Add("Title", reportTitle);

                var reportName = POSLanguageHelper.IsEnglish ? "AllDetails_EN.rpt" : "AllDetails.rpt";
                OneClickPOS.FrmReports.PrepareReport.PrintAutomatic(
                    null,
                    recieptPrinter,
                    reportName,
                   reportTitle,
                    RepParams,
                    null);
            }
        }


        class SaleBillsDto
        {
            public int? TakeAwayCount { get; set; }
            public decimal? TakeAwayTotal { get; set; }
            public int? DeliveryCount { get; set; }
            public decimal? DeliveryService { get; set; }
            public decimal? DeliveryTotal { get; set; }
            public int? SalaCount { get; set; }
            public decimal? SalaTotal { get; set; }
            public int? SalesCount { get; set; }
            public int? SalesAgelCount { get; set; }
            public decimal? SaleFinalTotals { get; set; }
            public decimal? SalesTotalDiscounts { get; set; }
            public decimal? SalesTotalService { get; set; }
            public decimal? SalePaidTotals { get; set; }
            public decimal? SalePaidVisaTotals { get; set; }
            public decimal? SaleRestTotals { get; set; }
            public decimal? SaleTaxTotals { get; set; }
            public int? SalesRefundCount { get; set; }
            public decimal? SalesRefundFinalTotals { get; set; }
            public decimal? SalesRefundPaidTotals { get; set; }
            public decimal? SalesRefundRestTotals { get; set; }
            public decimal? SalesRefundTaxTotals { get; set; }
        }

        class PurchaseBillsDto
        {
            public int? PurchasesCount { get; set; }
            public decimal? PurchasesFinalTotals { get; set; }
            public decimal? PurchasesPaidTotals { get; set; }
            public decimal? PurchasesRestTotals { get; set; }
            public decimal? PurchasesTaxTotals { get; set; }
            public int? PurchasesRefundCount { get; set; }
            public decimal? PurchasesRefundFinalTotals { get; set; }
            public decimal? PurchasesRefundPaidTotals { get; set; }
            public decimal? PurchasesRefundRestTotals { get; set; }
            public decimal? PurchasesRefundTaxTotals { get; set; }
        }

        class ExpencesDto
        {
            public int? ExpencesCount { get; set; }
            public decimal? ExpencesTotal { get; set; }
        }

        class ClientPaymentsDto
        {
            public int? PaidCount { get; set; }
            public decimal? ClientpaidTotal { get; set; }
            public int? ReciveCount { get; set; }
            public decimal? ClientRecieveTotal { get; set; }
        }

        class BoxDto
        {
            public int? BoxInCount { get; set; }
            public int? BoxOutCount { get; set; }
            public decimal? BoxInTotal { get; set; }
            public decimal? BoxOutTotal { get; set; }
        }

        class EmployeeDto
        {
            public decimal? EmpSalaries { get; set; }
            public decimal? EmpAdvances { get; set; }
            public decimal? EmpPayments { get; set; }
            public decimal? EmpPrizes { get; set; }
        }




        public static void printDeliveryAccountReport(string sessionId, string deliveryId, DateTime? startDate = null, DateTime? endDate = null)
        {
            Entities db = new Entities(Program.CS);
            string where = "";
            string currancyName = db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? Messages.EgyptianPound;
            string deliveryName = "";
            if (deliveryId != null)
            {
                deliveryName = db.tbl_deliverymen.FirstOrDefault(p => p.Id == deliveryId).de_name;
                where += $" and tbl_SaleBills.DeliveryManId = N'{deliveryId}' ";
            }
            if (sessionId != null)
                where += $" and tbl_SaleBills.Session_Id = N'{sessionId}' ";

            if (startDate != null)
                where += $"and tbl_SaleBills.Date >= '{((DateTime)startDate).ToString("yyyy/MM/dd")}' ";

            if (endDate != null)
                where += $"and tbl_SaleBills.Date <= '{((DateTime)endDate).ToString("yyyy/MM/dd")}' ";

            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            string Query = $@"SELECT        tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.FinalValue, tbl_SaleBills.type, tbl_users.user_name, tbl_SaleBills.CashPaid, tbl_SaleBills.ChargingCost, tbl_SaleBills.VisaPaid, 
                         tbl_SaleBills.Client_Address,case when tbl_SaleBills.CollectedFromDeliver = 1 then N'تم التحصيل' else N'لم يتم التحصيل'end as status
FROM            tbl_SaleBills INNER JOIN
                         tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id
WHERE       ( (tbl_SaleBills.IsDeleted <> 1) OR
                         (tbl_SaleBills.IsDeleted IS NULL)) {where}
                             ORDER BY tbl_SaleBills.Count";

            string reportName = "Delivery_Report_AR.rpt";
            string reportTitle = "الحساب اليومي للديلفري";
            
            if (POSLanguageHelper.IsEnglish)
            {
                reportName = "Delivery_Report_EN.rpt";
                reportTitle = "Daily delivery Services";
            }

            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sessionId);
            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("DeliveryName", deliveryName);
            pairs.Add("SessionNo", session?.No ?? 0);
            pairs.Add("MachineNo", session?.tbl_cashier_machines.Name ?? "");
            pairs.Add("CurrencyName", currancyName);

            var table = d.GetDataTable(Query);


            decimal total = 0;
            decimal collectedCash = 0;
            decimal uncollectedCash = 0;
            decimal collectedVisa = 0;
            decimal uncollectedVisa = 0;
            foreach (DataRow item in table.Rows)
            {
                total += decimal.Parse(item["FinalValue"].ToString());
                if (item["status"].ToString() == "تم التحصيل")
                {
                    collectedCash += Convert.ToDecimal(item["CashPaid"] != DBNull.Value ? item["CashPaid"] : 0);
                    collectedVisa += Convert.ToDecimal(item["VisaPaid"] != DBNull.Value ? item["VisaPaid"] : 0);
                }
                else
                {
                    uncollectedCash += Convert.ToDecimal(item["CashPaid"] != DBNull.Value ? item["CashPaid"] : 0);
                    uncollectedVisa += Convert.ToDecimal(item["VisaPaid"] != DBNull.Value ? item["VisaPaid"] : 0);
                }
            }
            pairs.Add("TotalBills", total);
            pairs.Add("UnCollected", uncollectedCash);
            pairs.Add("Collected", collectedCash);
            pairs.Add("UnCollectedVisa", uncollectedVisa);
            pairs.Add("CollectedVisa", collectedVisa);
            OneClickPOS.FrmReports.PrepareReport.PrintAutomatic(Query, RecieptPrinter, reportName, reportTitle, pairs, null);
        }

        public static void printCaptainAccountReport(string sessionId, string salaCaptinId, string lang = "")
        {
            Entities db = new Entities(Program.CS);
            string captainName = "";
            if (salaCaptinId != null)
            {
                captainName = db.tbl_SalaCaptain.FirstOrDefault(p => p.Id == salaCaptinId).sc_Name;
            }
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            string Query = $@"SELECT        tbl_SaleBills.Date, tbl_SaleBills.Count, tbl_SaleBills.Client_Name, tbl_SaleBills.FinalValue, tbl_SaleBills.type, tbl_users.user_name, tbl_SaleBills.CashPaid, tbl_SaleBills.Service, tbl_SaleBills.VisaPaid, 
                         tbl_SaleBills.ChargingCost
                         FROM            tbl_SaleBills INNER JOIN
                         tbl_users ON tbl_SaleBills.User_Id = tbl_users.Id
                                  WHERE        (tbl_SaleBills.SalaCaptinId = N'{salaCaptinId}') AND (tbl_SaleBills.Session_Id = N'{sessionId}')
                                  ORDER BY tbl_SaleBills.Count ";

            string reportName = "CaptinDailyOrders_AR.rpt";
            string reportTitle = "الحسات اليومي لكابتن الصالة";
            if (lang.ToLower() == "en")
            {
                reportName = "CaptinDailyOrders_EN.rpt";
                reportTitle = "Daily captain services";
            }
            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sessionId);
            Dictionary<string, object> pairs = new Dictionary<string, object>();
            pairs.Add("CaptinName", captainName);
            pairs.Add("StartDate", session.DateFrom);
            pairs.Add("EndDate", session.DateTo == null ? "" : session.DateTo.Value.ToString());

            //OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, pairs, null);
            OneClickPOS.FrmReports.PrepareReport.PrintAutomatic(Query, RecieptPrinter, reportName, reportTitle, pairs, null);
        }

        public static void printStockTransferDetails(string transferId)
        {
            Entities db = new Entities(Program.CS);

            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();
            string Query = $@"SELECT tble_stock_transfers.No, tbl_stores.store_name AS [From Store], stores_to.store_name AS [To Store], tbl_branches.branch_name, tbl_users.user_name, tble_stock_transfers.branch_id, tble_stock_transfers.user_id, 
                            tble_stock_transfers.Date_Time, tble_stock_transfers.store_to_manager, tble_stock_transfers.store_from_manager, tble_stock_transfers.store_to_id, tble_stock_transfers.store_from_id
                            FROM tble_stock_transfers LEFT OUTER JOIN
                            tbl_branches ON tble_stock_transfers.branch_id = tbl_branches.Id LEFT OUTER JOIN
                            tbl_users ON tble_stock_transfers.user_id = tbl_users.Id LEFT OUTER JOIN
                            tbl_stores AS stores_to ON tble_stock_transfers.store_to_id = stores_to.Id LEFT OUTER JOIN
                            tbl_stores ON tble_stock_transfers.store_from_id = tbl_stores.Id
                            where  1=1 and tble_stock_transfers.Id = '{transferId}' ";

            string reportName = POSLanguageHelper.IsEnglish ? "Transfer_store_EN.rpt" : "Transfer_store_AR.rpt";
            string reportTitle = POSLanguageHelper.IsEnglish ? "Inventory Transfer Report" : "تقرير تحويل مخزني";

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, new Dictionary<string, object>(), null);
        }

        public static void printemployeeconsumption(OneClickData.Models.tbl_employees_consumption_details empconsumptiondetails)
        {


            Entities db = new Entities(Program.CS);

            empconsumptiondetails = db.tbl_employees_consumption_details.FirstOrDefault(p => p.Id == empconsumptiondetails.Id);

            string Query = "";

            Query = $@"select tbl_product.Name , Quantity , tbl_employees_consumption_details.Price , Convert(float,(Quantity * Price)) AS Total
                       from tbl_employees_consumption_details INNER JOIN  tbl_product ON tbl_employees_consumption_details.ProductId = tbl_product.Id 
                       where ConsumptionId = N'{empconsumptiondetails.ConsumptionId}'";

            var DtRowCount = d.GetDataTable(Query).Rows.Count;
            if (DtRowCount == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ReviewInvoice);
            }

            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            Dictionary<string, object> RepParams = new Dictionary<string, object>();
            var IsCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).IsCountPerSession;
            RepParams.Add("BillCode", empconsumptiondetails.tbl_employees_consumptions?.No);
            RepParams.Add("SessionNo", empconsumptiondetails.tbl_employees_consumptions.tbl_casher_sessions?.No);
            RepParams.Add("MachineNo", empconsumptiondetails.tbl_employees_consumptions.tbl_casher_sessions.tbl_cashier_machines.Name);

            RepParams.Add("EmpName", empconsumptiondetails.tbl_employees_consumptions.tbl_employees.EmpName);


            string ReportName = "EmpConsumption.rpt";




            var dtCompany = d.GetDataTable("select top 1 * from tbl_company");
            string companyName = dtCompany.Rows[0]["branch_name"].ToString();
            string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
            string LogoUrl = Directory.GetCurrentDirectory() + "/Images/logo.jpg";
            if (!File.Exists(LogoUrl))
            {
                LogoUrl = "";
            }
            string HeaderSlideUrl = Directory.GetCurrentDirectory() + "/Images/header.jpg";/* dtCompany.Rows[0]["HeaderSlideUrl"].ToString();*/
            var dtBranch = d.GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
            string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
            string branch_address = dtBranch.Rows[0]["branch_address"].ToString();
            string Date = DateTime.Now.ToLongDateString();
            var dtUser = d.GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
            string UserName = dtUser.Rows[0]["user_name"].ToString();

            Calendar umAlQura = new UmAlQuraCalendar();

            try
            {
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + ReportName);
                DataTable DTReport = new DataTable();
                if (Query != null)
                {
                    DTReport = d.GetDataTable(Query);
                    RepDoc.SetDataSource(DTReport);
                }
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? Messages.ContactNumbers + Environment.NewLine + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? Messages.VisitAddress + Environment.NewLine + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Messages.Invoice);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                Dictionary<string, object> Controls = RepParams;
                if (Controls != null)
                {
                    foreach (var item in Controls)
                    {
                        try
                        {
                            RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch
                        {

                        }
                    }
                }
                int rowsInReport = RepDoc.Rows.Count;
                int SentRows = DTReport.Rows.Count;
                if (rowsInReport != SentRows)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringPrintingTryAgain);
                    return;
                }
                if (RecieptPrinter != null && RecieptPrinter != "")
                {

                    try
                    {
                        System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                        p.PrinterName = RecieptPrinter;
                        p.Copies = (short)1;
                        System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                        {
                            PrinterSettings = p
                        };
                        RepDoc.PrintToPrinter(p, ps, false);
                        RepDoc.Close();
                        RepDoc.Dispose();


                    }
                    catch
                    {
                        string[] Drivers = Environment.GetLogicalDrives();
                        string Path = Drivers[0] + "Z Restaurant PDF Reports";
                        if (!File.Exists(Path))
                        {
                            Directory.CreateDirectory(Path);

                        }
                        RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                        var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                        System.Diagnostics.Process.Start(filepath);
                    }
                }
                else
                {
                    string[] Drivers = Environment.GetLogicalDrives();
                    string Path = Drivers[0] + "Z Restaurant PDF Reports";
                    if (!File.Exists(Path))
                    {
                        Directory.CreateDirectory(Path);

                    }
                    RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                    var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                    System.Diagnostics.Process.Start(filepath);
                }

                RepDoc.Close();
                RepDoc.Dispose();
                //new frmCrystalReportViewerNEw(RepDoc).Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }



            //OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, new Dictionary<string, object>(), null);
        }


        public static void printAttendance(OneClickData.Models.tbl_attendance attendancedetails)
        {
            string attendtime = null;

            OneClickData.Models.Entities db = new OneClickData.Models.Entities(OneClickPOS.Program.CS);

            attendancedetails = db.tbl_attendance.FirstOrDefault(p => p.Id == attendancedetails.Id);
            attendtime = attendancedetails.AttendTime.ToString(@"hh\:mm");
            string Query = "";

            Query = $@"select tbl_attendance.No ,Date , AttendTime , EmpName , tbl_users.user_name
                       from tbl_attendance INNER JOIN  tbl_employees ON tbl_attendance.EmployeeId = tbl_employees.Id 
					   INNER JOIN  tbl_users ON tbl_attendance.UserId = tbl_users.Id 
                       where tbl_attendance.Id = N'{attendancedetails.Id}'";

            var DtRowCount = d.GetDataTable(Query).Rows.Count;
            if (DtRowCount == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ReviewInvoice);
            }

            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={OneClickPOS.Program.Machine.Id}").Rows[0][0].ToString();

            Dictionary<string, object> RepParams = new Dictionary<string, object>();
            var IsCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == OneClickPOS.Program.currentBranch.Id).IsCountPerSession;
            //RepParams.Add("No", attendancedetails.No);
            RepParams.Add("Date", attendancedetails.Date);
            RepParams.Add("AttendTime", attendtime);

            //RepParams.Add("EmpName", attendancedetails.tbl_employees.EmpName);
            //RepParams.Add("UserName", attendancedetails.tbl_users.user_name);


            string ReportName = POSLanguageHelper.IsEnglish ? "EmpAttendance_EN.rpt" : "EmpAttendance.rpt";




            var dtCompany = d.GetDataTable("select top 1 * from tbl_company");
            string companyName = dtCompany.Rows[0]["branch_name"].ToString();
            string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
            string LogoUrl = Directory.GetCurrentDirectory() + "/Images/logo.jpg";
            if (!File.Exists(LogoUrl))
            {
                LogoUrl = "";
            }
            string HeaderSlideUrl = Directory.GetCurrentDirectory() + "/Images/header.jpg";/* dtCompany.Rows[0]["HeaderSlideUrl"].ToString();*/
            var dtBranch = d.GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
            string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
            string branch_address = dtBranch.Rows[0]["branch_address"].ToString();
            string Date = DateTime.Now.ToLongDateString();
            var dtUser = d.GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
            string UserName = dtUser.Rows[0]["user_name"].ToString();

            Calendar umAlQura = new UmAlQuraCalendar();

            try
            {
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + ReportName);
                DataTable DTReport = new DataTable();
                if (Query != null)
                {
                    DTReport = d.GetDataTable(Query);
                    RepDoc.SetDataSource(DTReport);
                }
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? Messages.ContactNumbers + "\n " + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? Messages.VisitAddress + "\n " + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Messages.Invoice);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                Dictionary<string, object> Controls = RepParams;
                if (Controls != null)
                {
                    foreach (var item in Controls)
                    {
                        try
                        {
                            RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                int rowsInReport = RepDoc.Rows.Count;
                int SentRows = DTReport.Rows.Count;
                if (rowsInReport != SentRows)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringPrintingTryAgain);
                    return;
                }
                if (RecieptPrinter != null && RecieptPrinter != "")
                {

                    try
                    {
                        System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                        p.PrinterName = RecieptPrinter;
                        p.Copies = (short)1;
                        System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                        {
                            PrinterSettings = p
                        };
                        RepDoc.PrintToPrinter(p, ps, false);
                        RepDoc.Close();
                        RepDoc.Dispose();


                    }
                    catch
                    {
                        string[] Drivers = Environment.GetLogicalDrives();
                        string Path = Drivers[0] + "Z Restaurant PDF Reports";
                        if (!File.Exists(Path))
                        {
                            Directory.CreateDirectory(Path);

                        }
                        RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                        var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                        System.Diagnostics.Process.Start(filepath);
                    }
                }
                else
                {
                    string[] Drivers = Environment.GetLogicalDrives();
                    string Path = Drivers[0] + "Z Restaurant PDF Reports";
                    if (!File.Exists(Path))
                    {
                        Directory.CreateDirectory(Path);

                    }
                    RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                    var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                    System.Diagnostics.Process.Start(filepath);
                }

                RepDoc.Close();
                RepDoc.Dispose();
                //new frmCrystalReportViewerNEw(RepDoc).Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }



            //OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, new Dictionary<string, object>(), null);
        }

        public static void printPayment(string Id)
        {
            Entities db = new Entities(Program.CS);
            var obj = db.tbl_client_payments.FirstOrDefault(p => p.Id == Id);

            var cdobj = db.ClientsDiscounts.FirstOrDefault(p => p.ClientPaymentId == Id);

            decimal disPercent = 0;
            if (cdobj != null)
            {
                disPercent = cdobj.Value / (obj.RecievedFrom + cdobj.Value) * 100;
            }

            ReportDocument RepDoc = new ReportDocument();
            Functions d = new Functions();
            var reportName = POSLanguageHelper.IsEnglish ? "PaymentBoon_EN.rpt" : "PaymentBoon.rpt";
            try
            {

                decimal lastBalance = d.GetCustomerDepits(uow.SysK, obj.Client_Id).removeZeros();
                decimal clientBalance = lastBalance + obj.RecievedFrom - obj.Paidto + cdobj?.Value ?? 0;
                decimal vendorBalance = lastBalance - obj.Paidto + obj.RecievedFrom;
                RepDoc.Load(Directory.GetCurrentDirectory() + "\\rpt\\" + reportName);
                RepDoc.SetParameterValue("CustomerName", obj.tbl_clients?.client_name ?? "");
                RepDoc.SetParameterValue("No", obj.No);
                RepDoc.SetParameterValue("Date", obj.Date_Time.ToString());
                RepDoc.SetParameterValue("RecievedFrom", obj.RecievedFrom);
                RepDoc.SetParameterValue("PaidTo", obj.Paidto);
                RepDoc.SetParameterValue("BalanceBefore", obj.tbl_clients?.Is_customer == true ? clientBalance : vendorBalance * -1);
                RepDoc.SetParameterValue("Balance", obj.tbl_clients?.Is_customer == true ? lastBalance : lastBalance * -1);

                RepDoc.SetParameterValue("DisPer", disPercent.removeZeros());



                {
                    new OneClickPOS.ReportMaker.frmCrystalReportViewer(RepDoc).Show();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message + "          " + ex.InnerException?.Message);
            }
        }

        public static void printSalaryPrizePunishmentsExpensesReport(string sissionId)
        {
            Entities db = new Entities(Program.CS);

            bool isEn = POSLanguageHelper.IsEnglish;
            string advanceText = isEn ? "Advance" : "سلفة";
            string salaryText = isEn ? "Salary" : "راتب";
            string prizeText = isEn ? "Bonus" : "حافز";
            string punishmentText = isEn ? "Deduction" : "جزاء";

            string Query = $@" declare @SessionId nvarchar(50) = N'{sissionId}'
 
                             select ROW_NUMBER() OVER(ORDER BY Date ASC) AS Row#,Date,Serial,Discription,EmpName,Value 
                             
                             from
                             (
							 SELECT tbl_employee_advences.No AS 'Serial', Date, CONVERT(varchar(20),Value) as 'Value', tbl_employees.EmpName AS 'EmpName' , N'{advanceText}' AS 'Discription'
                             FROM tbl_employee_advences INNER JOIN tbl_employees ON  tbl_employees.ID = tbl_employee_advences.EmployeeId
                             WHERE (SessionId =  @SessionId)
                                
                             UNION

							 SELECT tbl_salary.No AS 'Serial', ReceveDate, CONVERT(varchar(20),ReceveValue) as 'Value', tbl_employees.EmpName AS 'EmpName' , N'{salaryText}' AS 'Discription'
                             FROM tbl_salary INNER JOIN tbl_employees ON  tbl_employees.ID = tbl_salary.EmployeeId
                             WHERE (SessionId =  @SessionId)

							 UNION

							 SELECT tbl_prizes_punishments.No AS 'Serial', Date, CONVERT(varchar(20),Value) as 'Value', tbl_employees.EmpName AS 'EmpName' , N'{prizeText}' AS 'Discription'
                             FROM tbl_prizes_punishments INNER JOIN tbl_employees ON  tbl_employees.ID = tbl_prizes_punishments.EmployeeId
                             WHERE (SessionId =  @SessionId) and IsPrize = 1

							  UNION

							 SELECT tbl_prizes_punishments.No AS 'Serial', Date, CONVERT(varchar(20),Value) as 'Value', tbl_employees.EmpName AS 'EmpName' , N'{punishmentText}' AS 'Discription'
                             FROM tbl_prizes_punishments INNER JOIN tbl_employees ON  tbl_employees.ID = tbl_prizes_punishments.EmployeeId
                             WHERE (SessionId =  @SessionId) and IsPrize <> 1

                             
                             )x ";

            var session = db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sissionId);
            string RecieptPrinter = d.GetDataTable($"Select top 1 Reciept_Printer_Name from tbl_cashier_machines where Id={Program.Machine.Id}").Rows[0][0].ToString();

            string reportName = POSLanguageHelper.IsEnglish ? "EmpExpensesSalaries_EN.rpt" : "EmpExpensesSalaries.rpt";
            string reportTitle = Messages.EmployeesSalariesAndAdvances;

            Dictionary<string, object> RepParams = new Dictionary<string, object>();

            RepParams.Add("UserName", session.tbl_users.user_name);
            RepParams.Add("StartDate", session.DateFrom.ToString());
            RepParams.Add("EndDate", session.DateTo.ToString());
            RepParams.Add("SessionNo", session.No);
            RepParams.Add("MachineNo", session.tbl_cashier_machines.Name);
            RepParams.Add("Title", reportTitle);

            OneClickPOS.FrmReports.PrepareReport.ViewReport(Query, /*RecieptPrinter,*/ reportName, reportTitle, RepParams, null);

        }



    }
}
