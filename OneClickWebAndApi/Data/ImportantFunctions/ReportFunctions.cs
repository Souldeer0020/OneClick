using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer;
using Extension;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using OneClickBusiness.Helpers;
using OneClickBusiness.Resources;
using OneClickBusiness.VM;
using OneClickData.Models;
using OneClickWebAndApi.Data.Const;
using OneClickWebAndApi.Data.ReportsDTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
namespace OneClickWebAndApi.Data.ImportantFunctions
{
    public class ReportFunctions
    {
        #region PrintBoon Methods
        private static string path = AppDomain.CurrentDomain.BaseDirectory + "/rpt/";
        private static string GetConnectionString()
        {
            var dataSource = HttpContext.Current?.Request?.Headers["X-Data-Source"];

            return string.Equals(dataSource, DataSources.Local, StringComparison.OrdinalIgnoreCase)
                ? ConfigurationManager.ConnectionStrings["WaiterEntities"].ConnectionString
                : ConfigurationManager.ConnectionStrings["Entities"].ConnectionString;
        }
        private static Dictionary<string, object> BuildReportParameters(
        tbl_SaleBills bill,
        string sessionNo,
        bool isCountPerSession,
        int printerCount,
        string machineName)
        {
            return new Dictionary<string, object>
            {
                ["BillCode"] = (isCountPerSession
                    ? bill.CountPerSession?.ToString()
                    : bill.Count.ToString()) ?? "",

                ["ClientName"] = bill.Client_Name ?? "",
                ["SessionNo"] = sessionNo,
                ["MachineNo"] = machineName,
                ["Type"] = bill.type ?? "",
                ["total"] = (bill.FinalValue ?? 0).ToString(),
                ["TableName"] = bill.tbl_Tables?.Name ?? "",
                ["SalaName"] = bill.tbl_Tables?.TablesCategory?.Name ?? "",
                ["TableNo"] = bill.tbl_Tables != null
                    ? $"طاولة رقم : {bill.tbl_Tables.No} - {bill.tbl_Tables.Name}"
                    : "",
                ["subBill"] = bill.KitchenPrinted == true ? "ملحق" : "",
                ["SalaCaptain"] = bill.tbl_SalaCaptain?.sc_Name ?? "",
                ["Final"] = bill.FinalValue ?? 0,
                ["ClientPhone"] = bill.Client_Phone ?? "",
                ["BillNotes"] = bill.Notes ?? "",
                ["ClientAddress"] = bill.Client_Address ?? "",
                ["CategoryName"] = "",
                ["MoreThanOnePrinter"] = printerCount > 1 ? "1" : "0"
            };
        }
        private static List<tbl_sale_bill_transactions> GetOtherProducts(
        Entities db,
        string billId,
        string sysK)
        {
            return db.tbl_sale_bill_transactions
                .Where(p =>
                    p.sale_bill_Id == billId &&
                    p.SysK == sysK &&
                    p.RelatedTransactionId == null &&
                    p.tbl_product != null &&
                    p.tbl_product.tbl_categories != null &&
                    !p.tbl_product.tbl_categories.tbl_CategoriesGroupItem
                        .Any(x => x.IsDeleted != true && x.SysK == sysK))
                .ToList();
        }
        private static DataTable GetKitchenPrinters(
        string connectionString,
        string billId,
        string sysK)
        {
            const string sql = @"
            SELECT
                g.GroupId,
                cg.PrinterName,
                COUNT(*) AS CategoryCount,
                MAX(c.category_name) AS CategoryName
            FROM tbl_sale_bill_transactions t
            INNER JOIN tbl_product p
                ON t.Product_Id = p.Id
               AND t.SysK = p.SysK
            INNER JOIN tbl_categories c
                ON p.Category_Id = c.Id
               AND p.SysK = c.SysK
            INNER JOIN tbl_CategoriesGroupItem g
                ON p.Category_Id = g.CategoryId
               AND p.SysK = g.SysK
            INNER JOIN tbl_CategoriesGroup cg
                ON g.GroupId = cg.Id
               AND g.SysK = cg.SysK
            WHERE
                ISNULL(g.IsDeleted,0) <> 1
                AND t.RelatedTransactionId IS NULL
                AND t.sale_bill_Id = @BillId
                AND t.SysK = @SysK
            GROUP BY
                g.GroupId,
                cg.PrinterName";

            return Functions.GetDataTableStatic(
                sql,
                connectionString,
                new SqlParameter("@BillId", billId),
            new SqlParameter("@SysK", sysK));
        }

        private static (
        DataTable Company,
        DataTable Branch,
        DataTable User) LoadReportData(
            string connectionString,
            string sysK,
            int? branchId,
            string userId)
        {
            var company = Functions.GetDataTableStatic(
                "select top 1 * from tbl_company Where SysK = @SysK",
                connectionString,
                new SqlParameter("@SysK", sysK));

            var branch = Functions.GetDataTableStatic(
                "select top 1 * from tbl_branches where Id=@BranchId And SysK=@SysK",
                connectionString,
                new SqlParameter("@BranchId", branchId),
                new SqlParameter("@SysK", sysK));

            var user = Functions.GetDataTableStatic(
                "select top 1 * from tbl_users where Id=@UserId And SysK=@SysK",
                connectionString,
                new SqlParameter("@UserId", userId),
                new SqlParameter("@SysK", sysK));

            return (company, branch, user);
        }

        private static void PrintGroupedKitchenTickets(
        DataTable printers,
        tbl_SaleBills bill,
        string connectionString,
        string sysK,
        Dictionary<string, object> repParams,
        DataTable dtCompany,
        DataTable dtBranch,
        DataTable dtUser,
        int? branchId,
        string userId)
        {
            foreach (DataRow row in printers.Rows)
            {
                if (row["GroupId"] == DBNull.Value)
                    continue;

                string printerId = row["GroupId"].ToString();
                string printerName = row["PrinterName"].ToString();
                int groupCount = Convert.ToInt32(row["CategoryCount"]);

                if (groupCount == 1)
                    repParams["CategoryName"] = row["CategoryName"].ToString();
                else
                    repParams["CategoryName"] = "";

                var dt = Functions.GetDataTableStatic(
                    GetGroupedKitchenQuery(),
                    connectionString,
                    new SqlParameter("@BillId", bill.Id),
                    new SqlParameter("@SysK", sysK),
                    new SqlParameter("@Printer", printerId));

                if (dt.Rows.Count == 0)
                    continue;

                PrintAutomatic(
                    dt,
                    printerName,
                    "KitchenBoon.rpt",
                    "بون التجهيز",
                    repParams,
                    dtCompany,
                    dtBranch,
                    dtUser,
                    null,
                    1);
            }
        }
        private static void PrintUngroupedKitchenTickets(
        List<tbl_sale_bill_transactions> otherProducts,
        tbl_SaleBills bill,
        string connectionString,
        string sysK,
        int? machineId,
        Dictionary<string, object> repParams,
        DataTable dtCompany,
        DataTable dtBranch,
        DataTable dtUser)
        {
            if (otherProducts == null || otherProducts.Count == 0)
                return;

            repParams["CategoryName"] = "";

            string kitchenPrinter = Functions.GetDataTableStatic(
                @"SELECT TOP 1 KitchenPrinter
          FROM tbl_cashier_machines
          WHERE Id = @MachineId
            AND SysK = @SysK",
                connectionString,
                new SqlParameter("@MachineId", machineId),
                new SqlParameter("@SysK", sysK))
                .Rows[0][0]
                ?.ToString();

            var dt = Functions.GetDataTableStatic(
                GetUngroupedKitchenQuery(),
                connectionString,
                new SqlParameter("@BillId", bill.Id),
                new SqlParameter("@SysK", sysK));

            if (dt.Rows.Count == 0)
                return;

            PrintAutomatic(
                dt,
                kitchenPrinter,
                "KitchenBoon.rpt",
                "بون التجهيز",
                repParams,
                dtCompany,
                dtBranch,
                dtUser,
                null,
                1);
        }
        private static string GetGroupedKitchenQuery()
        {
            return $@";WITH Additions AS (
                            SELECT
                                SysK,
                                RelatedTransactionId,
                                Name,
                                Quantity,
                                UnitPrice,
                                TotalPrice,
                                QuantityToPrint,
                                IsDeleted,
                                ROW_NUMBER() OVER (PARTITION BY RelatedTransactionId ORDER BY Id ASC) AS rn
                            FROM tbl_sale_bill_transactions
                            WHERE RelatedTransactionId IS NOT NULL AND SysK = @SysK
                              AND QuantityToPrint <> 0   -- فقط الإضافات التي لها كمية للطباعة
                        )

                        SELECT 
                            x.Id,
                            x.No,
                            -- اسم الصنف الأساسي: نضيف (ملغي) لو IsDeleted = 1
                            CASE WHEN x.IsDeleted = 1 THEN N'**ملغي**' + x.Name  ELSE x.Name END AS Name,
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
                            CASE WHEN a1.IsDeleted = 1 THEN  N'**ملغي**' + a1.Name  ELSE a1.Name END AS FirstAdditionName,
                            a1.Quantity AS FirstAdditionQuantity,
                            a1.UnitPrice AS FirstAdditionUPrice,
                            a1.TotalPrice AS FirstAdditionTPrice,

                            -- إضافة الثانية
                            CASE WHEN a2.IsDeleted = 1 THEN   N'**ملغي**' + a2.Name  ELSE a2.Name END AS SecondAdditionName,
                            a2.Quantity AS SecondAdditionQuantity,
                            a2.UnitPrice AS SecondAdditionUPrice,
                            a2.TotalPrice AS SecondAdditionTPrice,

                            -- إضافة الثالثة
                            CASE WHEN a3.IsDeleted = 1 THEN N'**ملغي**' + a3.Name  ELSE a3.Name END AS ThirdAdditionName,
                            a3.Quantity AS ThirdAdditionQuantity,
                            a3.UnitPrice AS ThirdAdditionUPrice,
                            a3.TotalPrice AS ThirdAdditionTPrice,

                            -- إضافة الرابعة
                            CASE WHEN a4.IsDeleted = 1 THEN  N'**ملغي**' + a4.Name ELSE a4.Name END AS FourthAdditionName,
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
                                
                                CASE WHEN t.IsDeleted = 1 OR t.QuantityToPrint < 0 THEN N'ملغي' ELSE '' END AS deleted,
                                p.Category_Id, 
                                c.category_name, 
                                p.Notes AS productNotes,
                                t.IsDeleted
                            FROM tbl_sale_bill_transactions t
                            INNER JOIN tbl_product p ON t.Product_Id = p.Id And t.SysK = p.SysK
                            INNER JOIN tbl_categories c ON p.Category_Id = c.Id And p.SysK = c.SysK
                            INNER JOIN tbl_CategoriesGroupItem g ON c.Id = g.CategoryId And c.SysK = g.SysK
                            WHERE t.sale_bill_Id = @BillId And t.SysK =  @SysK
                              AND t.RelatedTransactionId IS NULL
                              AND ISNULL(g.IsDeleted, 0) <> 1
                              AND g.GroupId = @Printer
                              AND(
                                  t.QuantityToPrint <> 0
                                  OR EXISTS(
                                      SELECT 1
                                      FROM tbl_sale_bill_transactions a
                                      WHERE a.RelatedTransactionId = t.Id
                                        AND a.QuantityToPrint <> 0 And a.SysK = t.SysK
                                  )
                              )
                        ) x
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1 
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2 
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3 
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4 

                        ORDER BY x.No;";
        }

        private static string GetUngroupedKitchenQuery()
        {
            return $@";WITH Additions AS (
                            SELECT 
                                Sysk,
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
                              AND QuantityToPrint <> 0 And SysK = @SysK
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
                        LEFT JOIN tbl_product p ON x.Product_Id = p.Id AND x.SysK = p.SysK
                        LEFT JOIN tbl_categories c ON p.Category_Id = c.Id AND p.SysK = c.SysK
                        LEFT JOIN Additions a1 ON a1.RelatedTransactionId = x.Id AND a1.rn = 1
                        LEFT JOIN Additions a2 ON a2.RelatedTransactionId = x.Id AND a2.rn = 2
                        LEFT JOIN Additions a3 ON a3.RelatedTransactionId = x.Id AND a3.rn = 3
                        LEFT JOIN Additions a4 ON a4.RelatedTransactionId = x.Id AND a4.rn = 4
                        WHERE 
                            x.sale_bill_Id = @BillId And x.SysK = @SysK
                            AND x.RelatedTransactionId IS NULL
                            AND (
                                x.QuantityToPrint <> 0
                                OR EXISTS (
                                    SELECT 1
                                    FROM tbl_sale_bill_transactions a
                                    WHERE a.RelatedTransactionId = x.Id
                                      AND a.QuantityToPrint <> 0 AND a.SysK = x.SysK
                                )
                            )
                            AND p.Category_Id NOT IN (
                                SELECT CategoryId
                                FROM tbl_CategoriesGroupItem
                                WHERE ISNULL(IsDeleted, 0) <> 1 And SysK =  @SysK
                            )
                        ORDER BY x.No;";
        }
        private static string GetCurrentMachinePrinter(
         string connectionString,
         string machineName,
         string sysK)
        {
            return Functions.GetDataTableStatic(
                @"SELECT TOP 1 KitchenPrinter
          FROM tbl_cashier_machines
          WHERE Name = @MachineName
            AND SysK = @SysK",
                connectionString,
                new SqlParameter("@MachineName", machineName),
                new SqlParameter("@SysK", sysK))
                .Rows[0][0]
                ?.ToString();
        }

        private static string GetKitchenPrinter(
        string connectionString,
        int? machineId,
        string sysK)
        {
            return Functions.GetDataTableStatic(
                @"SELECT TOP 1 KitchenPrinter
          FROM tbl_cashier_machines
          WHERE Id = @MachineId
            AND SysK = @SysK",
                connectionString,
                new SqlParameter("@MachineId", machineId),
                new SqlParameter("@SysK", sysK))
                .Rows[0][0]
                ?.ToString();
        }

        #endregion

        public static string PrintBoon(tbl_SaleBills bill, string sysK, int? machineId = null, string machineName = null, int? branchId = null, string userId = null)
        {
            var dataSource = HttpContext.Current?.Request?.Headers["X-Data-Source"];

            string connectionString = GetConnectionString();

            Entities db = new Entities(connectionString);
            string serverMachineName = "Server-Machine";      // ConfigurationManager.AppSettings["MachineName"];
            if (string.IsNullOrEmpty(serverMachineName) == false)
            {
                bill = db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id && p.SysK == sysK);

                string SessionNo = bill.tbl_casher_sessions.No.Value.ToString();

                var IsCountPerSession = db.tbl_branches.FirstOrDefault(p => p.Id == bill.BranchId && p.SysK == sysK).IsCountPerSession;

                var dtPrinter = GetKitchenPrinters(
                    connectionString,
                    bill.Id,
                    sysK);

                var otherProducts = GetOtherProducts(
                    db,
                    bill.Id,
                    sysK);

                int printerCount = dtPrinter.Rows.Count + (otherProducts.Count > 0 ? 1 : 0);

                var reportData = LoadReportData(
                    connectionString,
                    sysK,
                    branchId,
                    userId);


                var repParams = BuildReportParameters(
                bill,
                SessionNo,
                IsCountPerSession == true,
                printerCount,
                machineName);

                PrintGroupedKitchenTickets(
                dtPrinter,
                bill,
                connectionString,
                sysK,
                repParams,
                reportData.Company,
                reportData.Branch,
                reportData.User,
                branchId,
                userId);

                PrintUngroupedKitchenTickets(
                    otherProducts,
                    bill,
                    connectionString,
                    sysK,
                    machineId,
                    repParams,
                    reportData.Company,
                    reportData.Branch,
                    reportData.User);

                bill.KitchenPrinted = true;
                db.SaveChanges();
                return GetCurrentMachinePrinter(
                    connectionString,
                    serverMachineName,
                    sysK);
            }
            return null;

        }

        public static void PrintAutomatic(DataTable DTReport, string printername, string ReportName, string Title, Dictionary<string, object> Controls, DataTable dtCompany, DataTable dtBranch, DataTable dtUser, DataTable DTSubReport = null, int CopiesNumber = 1)
        {
            var header = BuildReportHeader(dtCompany, dtBranch, dtUser);

            FormatNumericColumns(DTReport);

            var report = CreateReport(ReportName, DTReport, DTSubReport);

            ApplyReportParameters(report, header, Title, Controls);

            PrintReport(report, printername, CopiesNumber);

        }

        public static void PrintAutomatic(
                            UnitOfWork uow,
                            string query,
                            string printername,
                            string ReportName,
                            string Title,
                            Dictionary<string, object> Controls,
                            DataTable DTSubReport = null,
                            int CopiesNumber = 1,
                            ReportDocument CashedReport = null)
        {
            ReportDocument RepDoc = null;
            bool isCached = CashedReport != null;

            try
            {
                var CurrentUser = uow.db.tbl_users.FirstOrDefault(u => u.SysK == uow.SysK && u.Id == uow.UserId);
                string path = AppDomain.CurrentDomain.BaseDirectory + "/rpt/";
                Functions f = new Functions();

                string companyName = CurrentUser.tbl_branches.branch_name;
                string branch_address = CurrentUser.tbl_branches.branch_address;
                string BranchMobile = CurrentUser.tbl_branches.branch_phone + " - " + CurrentUser.tbl_branches.branch_mobile;
                string UserName = CurrentUser.user_name;
                string Date = DateTime.Now.ToLongDateString();

                string LogoUrl = Path.Combine(path, "Images", "logo.jpg");
                string HeaderSlideUrl = Path.Combine(path, "Images", "header.jpg");
                if (!System.IO.File.Exists(LogoUrl)) LogoUrl = "";

                // تجهيز كائن التقرير
                if (isCached)
                {
                    RepDoc = CashedReport;
                }
                else
                {
                    RepDoc = new ReportDocument();
                    string fullReportPath = Path.Combine(path, ReportName);
                    RepDoc.Load(fullReportPath);
                }

                // ربط البيانات
                if (DTSubReport != null)
                {
                    RepDoc.SetDataSource(DTSubReport);
                }
                else if (!string.IsNullOrEmpty(query))
                {
                    DataTable DTReport = f.GetDataTable(query);
                    if (DTReport != null)
                    {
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
                }

                // تعيين المعاملات Parameter Values
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? "يمكنكم الاتصال علي الأرقام التالية \n " + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? "يمكنكم زيارتنا في العنوان التالي \n " + branch_address : "");
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Title);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

                if (Controls != null && Controls.Count > 0)
                {
                    var parameterFields = RepDoc.DataDefinition.ParameterFields;
                    foreach (var item in Controls)
                    {
                        try
                        {
                            var param = parameterFields[item.Key];
                            if (param != null)
                                RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch { }
                    }
                }

                // الطباعة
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
                    string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                    Directory.CreateDirectory(reportPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                if (!isCached && RepDoc != null)
                {
                    RepDoc.Close();
                    RepDoc.Dispose();
                }
            }
        }

        public static ReportDTO PrintPurchaseBillReport(string billId, UnitOfWork uow)
        {
            Functions f = new Functions();

            var currencyBranch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == uow.BranchId && p.SysK == uow.SysK);
            string currencyName = currencyBranch?.LogoUrl ?? "جنيه";

            var bill = uow.db.tbl_purchase_bills.Find(billId, uow.SysK);

            string query = $@"select x.Id,ISNULL( x.ProductName,x.ComponentName) as Name, x.Quantity,x.UnitPrice,x.DiscountValue,x.TotalPrice from (
                            SELECT tbl_Purchase_Bill_Transactions.Id, tbl_Purchase_Bill_Transactions.Bill_Id, tbl_Purchase_Bill_Transactions.Quantity, tbl_Purchase_Bill_Transactions.No, tbl_Purchase_Bill_Transactions.UnitPrice, 
                                   tbl_Purchase_Bill_Transactions.TotalBeforeDiscont, tbl_Purchase_Bill_Transactions.DiscountPercent, tbl_Purchase_Bill_Transactions.DiscountValue, tbl_Purchase_Bill_Transactions.TotalPrice, tbl_Purchase_Bill_Transactions.SysK,
                                   tbl_Purchase_Bill_Transactions.UnitId, tbl_component.Name AS ComponentName, tbl_product.Name AS ProductName, tbl_units.Name AS UnitName
                            FROM   tbl_Purchase_Bill_Transactions INNER JOIN
                         tbl_units ON tbl_Purchase_Bill_Transactions.UnitId = tbl_units.Id And tbl_Purchase_Bill_Transactions.SysK = tbl_units.SysK LEFT OUTER JOIN
                         tbl_component ON tbl_Purchase_Bill_Transactions.Component_Id = tbl_component.Id And tbl_Purchase_Bill_Transactions.SysK = tbl_component.SysK LEFT OUTER JOIN
                         tbl_product ON tbl_Purchase_Bill_Transactions.ItemId = tbl_product.Id And tbl_Purchase_Bill_Transactions.SysK = tbl_product.SysK

						 )x
						 where x.Bill_Id='{bill.Id}' And x.SysK = '{uow.SysK}'
						 order by No";
            var DtRowCount = f.GetDataTable(query).Rows.Count;
            if (DtRowCount == 0)
            {
                throw new BadRequestException("يرجي مراجعة الفاتورة");
            }

            string taxNum = currencyBranch.email ?? "";
            Dictionary<string, object> RepParams = new Dictionary<string, object>();
            var IsCountPerSession = currencyBranch.IsCountPerSession;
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

            RepParams.Add("CurrencyName", currencyName);
            RepParams.Add("Paid", bill.Paid);
            RepParams.Add("Rest", bill.Rest);

            RepParams.Add("ClientName", bill.tbl_clients?.client_name ?? "");
            RepParams.Add("ClientPhone", bill.tbl_clients?.client_phone ?? "");

            string reportName = "PurchaseBill.rpt";


            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = "",
                Pairs = RepParams
            };
        }

        public static ReportDTO PrintStockTransferDetails(string transferId, UnitOfWork uow)
        {
            string query = $@"
                     SELECT
                         tble_stock_transfers.No,
                         tbl_stores.store_name AS [From Store],
                         stores_to.store_name AS [To Store],
                         tbl_branches.branch_name,
                         tbl_users.user_name,
                         tble_stock_transfers.branch_id,
                         tble_stock_transfers.user_id,
                         tble_stock_transfers.Date_Time,
                         tble_stock_transfers.store_to_manager,
                         tble_stock_transfers.store_from_manager,
                         tble_stock_transfers.store_to_id,
                         tble_stock_transfers.store_from_id
                     FROM tble_stock_transfers

                     LEFT JOIN tbl_branches
                         ON tble_stock_transfers.branch_id = tbl_branches.Id
                         AND tble_stock_transfers.SysK = tbl_branches.SysK

                     LEFT JOIN tbl_users
                         ON tble_stock_transfers.user_id = tbl_users.Id
                         AND tble_stock_transfers.SysK = tbl_users.SysK

                     LEFT JOIN tbl_stores AS stores_to
                         ON tble_stock_transfers.store_to_id = stores_to.Id
                         AND tble_stock_transfers.SysK = stores_to.SysK

                     LEFT JOIN tbl_stores
                         ON tble_stock_transfers.store_from_id = tbl_stores.Id
                         AND tble_stock_transfers.SysK = tbl_stores.SysK

                     WHERE tble_stock_transfers.Id = '{transferId}'
                       AND tble_stock_transfers.SysK = '{uow.SysK}'
                 ";

            return new ReportDTO
            {
                Query = query,
                ReportName = "Transfer_store_AR.rpt",
                ReportTitle = "تقرير تحويل مخزني",
                Pairs = new Dictionary<string, object>()
            };
        }

        public static ReportDTO PrintBillCollecting(string billId, UnitOfWork uow)
        {
            var bill = uow.db.tbl_SaleBills
                .FirstOrDefault(p =>
                    p.Id == billId &&
                    p.SysK == uow.SysK);

            if (bill == null)
                throw new BadRequestException(Messages.InvoiceNotFound);

            var repParams = new Dictionary<string, object>
            {
                ["No"] = bill.Count,
                ["Date"] = bill.Date,
                ["Deliver"] = bill.tbl_deliverymen?.de_name ?? "",
                ["Type"] = bill.type ?? "",
                ["Total"] = bill.Paid,
                ["Customer"] = bill.Client_Name ?? "",
                ["Address"] = bill.Client_Address ?? ""
            };

            return new ReportDTO
            {
                Query = null,
                ReportName = "CollectingBoon.rpt",
                ReportTitle = "",
                Pairs = repParams
            };
        }

        public static ReportDTO PrintVendorPaymentBon(string id, UnitOfWork uow)
        {
            var obj = uow.db.tbl_client_payments
                .FirstOrDefault(p =>
                    p.Id == id &&
                    p.SysK == uow.SysK);

            if (obj == null)
                throw new BadRequestException(Messages.PaymentTransactionNotFound);

            var cdobj = uow.db.ClientsDiscounts
                .FirstOrDefault(p =>
                    p.ClientPaymentId == id &&
                    p.SysK == uow.SysK);

            decimal disPercent = 0;

            if (cdobj != null)
            {
                disPercent =
                    cdobj.Value /
                    (obj.RecievedFrom + cdobj.Value) *
                    100;
            }

            OneClickData.Functions d = new OneClickData.Functions();

            decimal lastBalance =
                d.GetCustomerDepits(
                    uow.SysK,
                    obj.Client_Id)
                .removeZeros();

            decimal clientBalance =
                lastBalance +
                obj.RecievedFrom -
                obj.Paidto +
                (cdobj?.Value ?? 0);

            decimal vendorBalance =
                lastBalance -
                obj.Paidto +
                obj.RecievedFrom;

            var repParams = new Dictionary<string, object>
            {
                ["CustomerName"] = obj.tbl_clients?.client_name ?? "",
                ["No"] = obj.No,
                ["Date"] = obj.Date_Time.ToString(),
                ["RecievedFrom"] = obj.RecievedFrom,
                ["PaidTo"] = obj.Paidto,

                ["BalanceBefore"] =
                    obj.tbl_clients?.Is_customer == true
                        ? clientBalance
                        : vendorBalance * -1,

                ["Balance"] =
                    obj.tbl_clients?.Is_customer == true
                        ? lastBalance
                        : lastBalance * -1,

                ["DisPer"] = disPercent.removeZeros()
            };

            return new ReportDTO
            {
                Query = null,
                ReportName = "PaymentBoon.rpt",
                ReportTitle = "",
                Pairs = repParams
            };
        }

        public static ReportDTO PrintItemsWithMinQuantity(
            IEnumerable<ShortageVM> source)
        {
            var dt = CreateShortagesDataTable();

            foreach (var item in source)
            {
                var row = dt.NewRow();

                row["Barcode"] = item.Barcode ?? "";
                row["ItemName"] = item.ProductName ?? "";
                row["ComponentName"] = item.ComponentName ?? "";
                row["UnitName"] = item.UnitName ?? "";
                row["open_balance"] = item.OpenBalance ?? 0m;
                row["stock_in"] = item.StockIn ?? 0m;
                row["stock_out"] = item.StockOut ?? 0m;
                row["Stock"] = item.Balance ?? 0m;
                row["MinQuantity"] = item.MinQuantity ?? 0m;
                row["StoreName"] = item.StoreName ?? "";

                dt.Rows.Add(row);
            }

            return new ReportDTO
            {
                Query = null,
                ReportName = "ItemsWithMinQuantity.rpt",
                ReportTitle = "النواقص",
                Pairs = null,
                DataTable = dt
            };
        }

        public static DataTable CreateShortagesDataTable()
        {
            var dt = new DataTable();

            dt.Columns.Add("Barcode", typeof(string));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("ComponentName", typeof(string));
            dt.Columns.Add("UnitName", typeof(string));
            dt.Columns.Add("open_balance", typeof(decimal));
            dt.Columns.Add("stock_in", typeof(decimal));
            dt.Columns.Add("stock_out", typeof(decimal));
            dt.Columns.Add("Stock", typeof(decimal));
            dt.Columns.Add("MinQuantity", typeof(decimal));
            dt.Columns.Add("StoreName", typeof(string));

            return dt;
        }

        public static ReportDTO PrintIncomeOutCome(
            DateTime startDate,
            DateTime endDate,
            string lastBalance,
            string sales,
            string refundPurchases,
            string clientPayments,
            string inBox,
            string empExpenses,
            string totalIncome,
            string purchases,
            string refundSales,
            string supPayment,
            string outBox,
            string expenses,
            string empPrizes,
            string empSalary,
            string totalOutCome,
            string currentBalance)
        {
            var repParams = new Dictionary<string, object>
            {
                ["startDate"] = startDate.ToString("yyyy-MM-dd"),
                ["EndDate"] = endDate.ToString("yyyy-MM-dd"),
                ["LastBalance"] = lastBalance,
                ["Sales"] = sales,
                ["RefundPurchases"] = refundPurchases,
                ["ClientPayments"] = clientPayments,
                ["InBox"] = inBox,
                ["EmpExpenses"] = empExpenses,
                ["TotalIncome"] = totalIncome,
                ["Purchases"] = purchases,
                ["RefundSales"] = refundSales,
                ["SupPayment"] = supPayment,
                ["OutBox"] = outBox,
                ["Expenses"] = expenses,
                ["EmpPrizes"] = empPrizes,
                ["EmpSalary"] = empSalary,
                ["TotalOutCome"] = totalOutCome,
                ["CurrentBalance"] = currentBalance
            };

            var dt = new System.Data.DataTable();
            dt.Columns.Add("StartDate", typeof(DateTime));
            dt.Columns.Add("EndDate", typeof(DateTime));
            dt.Columns.Add("LastBalance", typeof(decimal));
            dt.Columns.Add("Sales", typeof(decimal));
            dt.Columns.Add("RefundPurchases", typeof(decimal));
            dt.Columns.Add("ClientPayments", typeof(decimal));
            dt.Columns.Add("InBox", typeof(decimal));
            dt.Columns.Add("EmpExpenses", typeof(decimal));
            dt.Columns.Add("TotalIncome", typeof(decimal));
            dt.Columns.Add("Purchases", typeof(decimal));
            dt.Columns.Add("RefundSales", typeof(decimal));
            dt.Columns.Add("SupPayment", typeof(decimal));
            dt.Columns.Add("OutBox", typeof(decimal));
            dt.Columns.Add("Expenses", typeof(decimal));
            dt.Columns.Add("EmpPrizes", typeof(decimal));
            dt.Columns.Add("EmpSalary", typeof(decimal));
            dt.Columns.Add("TotalOutCome", typeof(decimal));
            dt.Columns.Add("CurrentBalance", typeof(decimal));

            dt.Rows.Add(
                startDate,
                endDate,
                decimal.Parse(lastBalance),
                decimal.Parse(sales),
                decimal.Parse(refundPurchases),
                decimal.Parse(clientPayments),
                decimal.Parse(inBox),
                decimal.Parse(empExpenses),
                decimal.Parse(totalIncome),
                decimal.Parse(purchases),
                decimal.Parse(refundSales),
                decimal.Parse(supPayment),
                decimal.Parse(outBox),
                decimal.Parse(expenses),
                decimal.Parse(empPrizes),
                decimal.Parse(empSalary),
                decimal.Parse(totalOutCome),
                decimal.Parse(currentBalance)
            );

            return new ReportDTO
            {
                Query = null,
                ReportName = "IncomeOutCome80mm.rpt",
                ReportTitle = "تقرير الخزينة",
                Pairs = repParams,
                DataTable = dt 
            };
        }

        #region Session Details
        public static ReportDTO PrintPurchaseBillsReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "PurchaseBills.rpt" : "PurchaseBills-EN.rpt";
            string reportTitle = isArabic ? "فواتير الشراء" : "Purchase Bills";

            string query = $@"
                    SELECT
                        No,
                        Date,
                        CONVERT(varchar(20), FinalValue) AS FinalValue,
                        CONVERT(varchar(20), VatValue) AS VatValue,
                        CONVERT(varchar(20), Paid) AS Paid
                    FROM tbl_purchase_bills
                    WHERE Session_Id = N'{sessionId}'
                      AND SysK = N'{uow.SysK}'
                      AND (IsDeleted <> 1 OR IsDeleted IS NULL)
                      AND Is_Refund <> 1
                    ORDER BY No";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }
        public static ReportDTO PrintSaleBillsReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "SaleBills.rpt" : "SaleBills_EN.rpt";
            string reportTitle = isArabic ? "فواتير البيع" : "Sale Bills";

            string query = $@"
                    SELECT
                        Count,
                        Date,
                        CONVERT(varchar(20), FinalValue) AS FinalValue,
                        CONVERT(varchar(20), VatValue) AS VatValue,
                        CONVERT(varchar(20), CashPaid) AS Paid
                    FROM tbl_SaleBills
                    WHERE Session_Id = N'{sessionId}'
                      AND SysK = N'{uow.SysK}'
                      AND IsDeleted != 'true'
                      AND Is_Refund != 'true'
                    ORDER BY Count";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }
        public static ReportDTO PrintRefundPurchaseReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "PurchaseBillsRefund.rpt" : "PurchaseBillsRefund_EN.rpt";
            string reportTitle = isArabic ? "مرتجع فواتير الشراء" : "Purchase Bills Refund";

            string query = $@"
                    SELECT
                        No,
                        Date,
                        CONVERT(varchar(20), FinalValue) AS FinalValue,
                        CONVERT(varchar(20), VatValue) AS VatValue,
                        CONVERT(varchar(20), Paid) AS Paid
                    FROM tbl_purchase_bills
                    WHERE Session_Id = N'{sessionId}'
                      AND SysK = N'{uow.SysK}'
                      AND IsDeleted != 'true'
                      AND Is_Refund = 'true'
                    ORDER BY No";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }

        public static ReportDTO PrintRefundSaleReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "SaleBillsRefund.rpt" : "SaleBillsRefund_EN.rpt";
            string reportTitle = isArabic ? "مرتجع فواتير البيع" : "Sale Bills Refund";

            string query = $@"
                    SELECT
                        Count,
                        Date,
                        CONVERT(varchar(20), FinalValue) AS FinalValue,
                        CONVERT(varchar(20), VatValue) AS VatValue,
                        CONVERT(varchar(20), Paid) AS Paid
                    FROM tbl_SaleBills
                    WHERE Session_Id = N'{sessionId}'
                      AND SysK = N'{uow.SysK}'
                      AND IsDeleted != 'true'
                      AND Is_Refund = 'true'
                    ORDER BY Count";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }
        public static ReportDTO PrintExpensesReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "Expences.rpt" : "Expences-EN.rpt";
            string reportTitle = isArabic ? "المصروفات" : "Expenses";

            string query = $@"
                    SELECT
                        No,
                        Date_Time,
                        CONVERT(varchar(20), Value) AS Value,
                        Name
                    FROM tbl_expences
                    WHERE Session_Id = N'{sessionId}'
                      AND SysK = N'{uow.SysK}'
                    ORDER BY No";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }

        public static ReportDTO PrintSalaryPrizePunishmentsExpensesReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "EmpExpensesSalaries.rpt" : "EmpExpensesSalaries_EN.rpt";
            string reportTitle = isArabic ? "سلف وراتب الموظفين" : "Employee Advances & Salaries";

            string advanceLabel = isArabic ? "سلفة" : "Advance";
            string salaryLabel = isArabic ? "راتب" : "Salary";
            string prizeLabel = isArabic ? "حافز" : "Prize";
            string punishmentLabel = isArabic ? "جزاء" : "Deduction";

            string query = $@"
                    DECLARE @SessionId nvarchar(50) = N'{sessionId}';

                    SELECT
                        ROW_NUMBER() OVER (ORDER BY Date ASC) AS Row#,
                        Date,
                        Serial,
                        Discription,
                        EmpName,
                        Value
                    FROM
                    (
                        SELECT
                            tbl_employee_advences.No AS Serial,
                            Date,
                            CONVERT(varchar(20), Value) AS Value,
                            tbl_employees.EmpName AS EmpName,
                            N'{advanceLabel}' AS Discription
                        FROM tbl_employee_advences
                        INNER JOIN tbl_employees
                            ON tbl_employees.ID = tbl_employee_advences.EmployeeId
                        WHERE SessionId = @SessionId
                          AND tbl_employee_advences.SysK = N'{uow.SysK}'
                          AND tbl_employees.SysK = N'{uow.SysK}'

                        UNION

                        SELECT
                            tbl_salary.No AS Serial,
                            ReceveDate,
                            CONVERT(varchar(20), ReceveValue) AS Value,
                            tbl_employees.EmpName AS EmpName,
                            N'{salaryLabel}' AS Discription
                        FROM tbl_salary
                        INNER JOIN tbl_employees
                            ON tbl_employees.ID = tbl_salary.EmployeeId
                        WHERE SessionId = @SessionId
                          AND tbl_salary.SysK = N'{uow.SysK}'
                          AND tbl_employees.SysK = N'{uow.SysK}'

                        UNION

                        SELECT
                            tbl_prizes_punishments.No AS Serial,
                            Date,
                            CONVERT(varchar(20), Value) AS Value,
                            tbl_employees.EmpName AS EmpName,
                            N'{prizeLabel}' AS Discription
                        FROM tbl_prizes_punishments
                        INNER JOIN tbl_employees
                            ON tbl_employees.ID = tbl_prizes_punishments.EmployeeId
                        WHERE SessionId = @SessionId
                          AND IsPrize = 1
                          AND tbl_prizes_punishments.SysK = N'{uow.SysK}'
                          AND tbl_employees.SysK = N'{uow.SysK}'

                        UNION

                        SELECT
                            tbl_prizes_punishments.No AS Serial,
                            Date,
                            CONVERT(varchar(20), Value) AS Value,
                            tbl_employees.EmpName AS EmpName,
                            N'{punishmentLabel}' AS Discription
                        FROM tbl_prizes_punishments
                        INNER JOIN tbl_employees
                            ON tbl_employees.ID = tbl_prizes_punishments.EmployeeId
                        WHERE SessionId = @SessionId
                          AND IsPrize <> 1
                          AND tbl_prizes_punishments.SysK = N'{uow.SysK}'
                          AND tbl_employees.SysK = N'{uow.SysK}'

                    ) x
                    ORDER BY Date ASC;";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }
        public static ReportDTO PrintClientsPaymentsReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "ClientsPayments.rpt" : "ClientsPayments_EN.rpt";
            string reportTitle = isArabic ? "سداد العملاء والموردين" : "Clients & Vendors Payments";

            string vendorType = isArabic ? "مورد" : "Vendor";
            string customerType = isArabic ? "عميل" : "Customer";
            string bothType = isArabic ? "م/ع" : "V/C";

            string query = $@"
                    SELECT
                        tbl_client_payments.No,
                        tbl_client_payments.Date_Time,
                        CONVERT(varchar(20), tbl_client_payments.Paidto) AS Paidto,
                        CONVERT(varchar(20), tbl_client_payments.RecievedFrom) AS RecievedFrom,
                        tbl_clients.client_name,
                        CASE
                            WHEN tbl_clients.Is_vendor = 1
                                 AND tbl_clients.Is_customer = 0 THEN N'{vendorType}'

                            WHEN tbl_clients.Is_vendor = 0
                                 AND tbl_clients.Is_customer = 1 THEN N'{customerType}'

                            WHEN tbl_clients.Is_vendor = 1
                                 AND tbl_clients.Is_customer = 1 THEN N'{bothType}'
                        END AS Type

                    FROM tbl_client_payments

                    INNER JOIN tbl_clients
                        ON tbl_client_payments.Client_Id = tbl_clients.Id
                        AND tbl_client_payments.SysK = tbl_clients.SysK

                    WHERE tbl_client_payments.Session_Id = N'{sessionId}'
                      AND tbl_client_payments.SysK = N'{uow.SysK}'
                      AND tbl_clients.Is_Deleted != 'true'

                    ORDER BY tbl_client_payments.No";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }

        public static ReportDTO PrintBoxInOutReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            bool isArabic = LocalizationHelper.IsArabic;

            string reportName = isArabic ? "BoxInOut.rpt" : "BoxInOut_EN.rpt";
            string reportTitle = isArabic ? "سحب وإيداع الصندوق" : "Box In / Out";

            string depositLabel = isArabic ? "إيداع" : "Deposit";
            string withdrawLabel = isArabic ? "سحب" : "Withdraw";

            string query = $@"
                    SELECT
                        No,
                        Date,
                        CONVERT(varchar(20), Value) AS Value,
                        side,
                        CASE
                            WHEN Is_In = 1 THEN N'{depositLabel}'
                            WHEN Is_In = 0 THEN N'{withdrawLabel}'
                        END AS Is_In
                    FROM tbl_box_inout
                    WHERE Session_Id = N'{sessionId}'
                      AND SysK = N'{uow.SysK}'
                    ORDER BY No";

            var repParams = new Dictionary<string, object>
            {
                ["UserName"] = session.tbl_users?.user_name ?? "",
                ["StartDate"] = session.DateFrom.ToString(),
                ["EndDate"] = session.DateTo.ToString(),
                ["SessionNo"] = session.No,
                ["MachineNo"] = session.tbl_cashier_machines?.Name ?? "",
                ["Title"] = reportTitle
            };

            return new ReportDTO
            {
                Query = query,
                ReportName = reportName,
                ReportTitle = reportTitle,
                Pairs = repParams
            };
        }
        public static async Task<ReportDTO> PrintAllDetailsReport(string sessionId, UnitOfWork uow)
        {
            var session = uow.db.tbl_casher_sessions
                .FirstOrDefault(p =>
                    p.Id == sessionId &&
                    p.SysK == uow.SysK);

            if (session == null)
                throw new BadRequestException(Messages.SessionNotFound);

            // =========================
            // Sale Bills
            // =========================
            var saleBills = uow.db.tbl_SaleBills
                .Where(p =>
                    p.Session_Id == sessionId &&
                    p.SysK == uow.SysK &&
                    p.IsDeleted != true &&
                    p.IsDone == true)
                .ToList();

            var saleData = new SaleBillsDto
            {
                TakeAwayCount = saleBills.Count(p =>
                    p.type == "تيك اواي" && p.is_refund != true),

                TakeAwayTotal = saleBills
                    .Where(p => p.type == "تيك اواي" && p.is_refund != true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                DeliveryCount = saleBills.Count(p =>
                    p.type == "دليفري" && p.is_refund != true),

                DeliveryService = saleBills
                    .Where(p => p.type == "دليفري" && p.is_refund != true)
                    .Sum(p => (decimal?)p.ChargingCost) ?? 0,

                DeliveryTotal = saleBills
                    .Where(p => p.type == "دليفري" && p.is_refund != true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                SalaCount = saleBills.Count(p =>
                    p.type == "صالة" && p.is_refund != true),

                SalaTotal = saleBills
                    .Where(p => p.type == "صالة" && p.is_refund != true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                SalesCount = saleBills.Count(p =>
                    p.paymentTypeId == 1 && p.is_refund != true),

                SalesAgelCount = saleBills.Count(p =>
                    p.paymentTypeId == 2 && p.is_refund != true),

                SaleFinalTotals = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                SalesTotalDiscounts = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.DiscountValue) ?? 0,

                SalesTotalService = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.Service) ?? 0,

                SalePaidTotals = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.CashPaid) ?? 0,

                SalePaidVisaTotals = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.VisaPaid) ?? 0,

                SaleRestTotals = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.RestPaid) ?? 0,

                SaleTaxTotals = saleBills
                    .Where(p => p.is_refund != true)
                    .Sum(p => (decimal?)p.VatValue) ?? 0,

                SalesRefundCount = saleBills.Count(p => p.is_refund == true),

                SalesRefundFinalTotals = saleBills
                    .Where(p => p.is_refund == true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                SalesRefundPaidTotals = saleBills
                    .Where(p => p.is_refund == true)
                    .Sum(p => (decimal?)p.Paid) ?? 0,

                SalesRefundRestTotals = saleBills
                    .Where(p => p.is_refund == true)
                    .Sum(p => (decimal?)p.Rest) ?? 0,

                SalesRefundTaxTotals = saleBills
                    .Where(p => p.is_refund == true)
                    .Sum(p => (decimal?)p.VatValue) ?? 0
            };

            // =========================
            // Purchase Bills
            // =========================
            var purchaseBills = uow.db.tbl_purchase_bills
                .Where(p =>
                    p.Session_Id == sessionId &&
                    p.SysK == uow.SysK &&
                    p.IsDeleted != true)
                .ToList();

            var purchaseData = new PurchaseBillsDto
            {
                PurchasesCount = purchaseBills.Count(p => p.Is_Refund != true),

                PurchasesFinalTotals = purchaseBills
                    .Where(p => p.Is_Refund != true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                PurchasesPaidTotals = purchaseBills
                    .Where(p => p.Is_Refund != true)
                    .Sum(p => (decimal?)p.Paid) ?? 0,

                PurchasesRestTotals = purchaseBills
                    .Where(p => p.Is_Refund != true)
                    .Sum(p => (decimal?)p.Rest) ?? 0,

                PurchasesTaxTotals = purchaseBills
                    .Where(p => p.Is_Refund != true)
                    .Sum(p => (decimal?)p.VatValue) ?? 0,

                PurchasesRefundCount = purchaseBills.Count(p => p.Is_Refund == true),

                PurchasesRefundFinalTotals = purchaseBills
                    .Where(p => p.Is_Refund == true)
                    .Sum(p => (decimal?)p.FinalValue) ?? 0,

                PurchasesRefundPaidTotals = purchaseBills
                    .Where(p => p.Is_Refund == true)
                    .Sum(p => (decimal?)p.Paid) ?? 0,

                PurchasesRefundRestTotals = purchaseBills
                    .Where(p => p.Is_Refund == true)
                    .Sum(p => (decimal?)p.Rest) ?? 0,

                PurchasesRefundTaxTotals = purchaseBills
                    .Where(p => p.Is_Refund == true)
                    .Sum(p => (decimal?)p.VatValue) ?? 0
            };

            // =========================
            // Expenses
            // =========================
            var expData = new ExpencesDto
            {
                ExpencesCount = uow.db.tbl_expences.Count(p =>
                    p.Session_Id == sessionId &&
                    p.SysK == uow.SysK &&
                    p.IsDeleted != true),

                ExpencesTotal = uow.db.tbl_expences
                    .Where(p =>
                        p.Session_Id == sessionId &&
                        p.SysK == uow.SysK &&
                        p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value) ?? 0
            };

            // =========================
            // Client Payments
            // =========================
            var clientPayments = uow.db.tbl_client_payments
                .Where(p =>
                    p.Session_Id == sessionId &&
                    p.SysK == uow.SysK &&
                    p.IsDeleted != true)
                .ToList();

            var clientData = new ClientPaymentsDto
            {
                PaidCount = clientPayments.Count(p => p.Paidto > 0),

                ClientpaidTotal = clientPayments
                    .Sum(p => (decimal?)p.Paidto) ?? 0,

                ReciveCount = clientPayments.Count(p => p.RecievedFrom > 0),

                ClientRecieveTotal = clientPayments
                    .Sum(p => (decimal?)p.RecievedFrom) ?? 0
            };

            // =========================
            // Box In / Out
            // =========================
            var boxData = new BoxDto
            {
                BoxInCount = uow.db.tbl_box_inout.Count(p =>
                    p.Session_Id == sessionId &&
                    p.SysK == uow.SysK &&
                    p.Is_In &&
                    p.IsDeleted != true),

                BoxOutCount = uow.db.tbl_box_inout.Count(p =>
                    p.Session_Id == sessionId &&
                    p.SysK == uow.SysK &&
                    !p.Is_In &&
                    p.IsDeleted != true),

                BoxInTotal = uow.db.tbl_box_inout
                    .Where(p =>
                        p.Session_Id == sessionId &&
                        p.SysK == uow.SysK &&
                        p.Is_In &&
                        p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value) ?? 0,

                BoxOutTotal = uow.db.tbl_box_inout
                    .Where(p =>
                        p.Session_Id == sessionId &&
                        p.SysK == uow.SysK &&
                        !p.Is_In &&
                        p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value) ?? 0
            };

            // =========================
            // Employees
            // =========================
            var empData = new OneClickWebAndApi.Data.ReportsDTO.EmployeeDto
            {
                EmpAdvances = uow.db.tbl_employee_advences
                    .Where(p =>
                        p.SessionId == sessionId &&
                        p.SysK == uow.SysK &&
                        p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value) ?? 0,

                EmpPayments = uow.db.tbl_employees_payments
                    .Where(p =>
                        p.SessionId == sessionId &&
                        p.SysK == uow.SysK &&
                        p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value) ?? 0,

                EmpPrizes = uow.db.tbl_prizes_punishments
                    .Where(p =>
                        p.SessionId == sessionId &&
                        p.SysK == uow.SysK &&
                        p.IsDeleted != true)
                    .Sum(p => (decimal?)p.Value) ?? 0,

                EmpSalaries = (
                    from g in uow.db.tbl_given_salaries
                    join s in uow.db.tbl_salary
                        on g.SalaryId equals s.Id
                    where g.SessionId == sessionId
                       && g.SysK == uow.SysK
                       && g.IsDeleted != true
                       && s.IsDeleted != true
                    select (decimal?)s.NetSalary
                ).Sum() ?? 0
            };

            // =========================
            // Session Totals
            // =========================
            var sessionBusiness = new SessionBusiness(uow);

            var sessionBalances =
                await sessionBusiness.GetSessionTotalAsync(
                    sessionId,
                    uow.SysK);

            // =========================
            // Currency
            // =========================
            var currencyName = uow.db.tbl_branches
                .FirstOrDefault(p =>
                    p.Id == uow.BranchId &&
                    p.SysK == uow.SysK)
                ?.LogoUrl ?? "جنيه";

            // =========================
            // DataTable (ده هيحل مشكلة البطء)
            // =========================
            var dt = new DataTable();

            // Columns
            dt.Columns.Add("TakeAwayCount", typeof(int));
            dt.Columns.Add("TakeAwayTotal", typeof(decimal));
            dt.Columns.Add("DeliveryCount", typeof(int));
            dt.Columns.Add("DeliveryService", typeof(decimal));
            dt.Columns.Add("DeliveryTotal", typeof(decimal));
            dt.Columns.Add("SalaCount", typeof(int));
            dt.Columns.Add("SalaTotal", typeof(decimal));
            dt.Columns.Add("SalesCount", typeof(int));
            dt.Columns.Add("SalesAgelCount", typeof(int));
            dt.Columns.Add("SaleFinalTotals", typeof(decimal));
            dt.Columns.Add("SalesTotalDiscounts", typeof(decimal));
            dt.Columns.Add("SalesTotalService", typeof(decimal));
            dt.Columns.Add("SalePaidTotals", typeof(decimal));
            dt.Columns.Add("SalePaidVisaTotals", typeof(decimal));
            dt.Columns.Add("SaleRestTotals", typeof(decimal));
            dt.Columns.Add("SaleTaxTotals", typeof(decimal));
            dt.Columns.Add("SalesRefundCount", typeof(int));
            dt.Columns.Add("SalesRefundFinalTotals", typeof(decimal));
            dt.Columns.Add("SalesRefundPaidTotals", typeof(decimal));
            dt.Columns.Add("SalesRefundRestTotals", typeof(decimal));
            dt.Columns.Add("SalesRefundTaxTotals", typeof(decimal));

            dt.Columns.Add("PurchasesCount", typeof(int));
            dt.Columns.Add("PurchasesFinalTotals", typeof(decimal));
            dt.Columns.Add("PurchasesPaidTotals", typeof(decimal));
            dt.Columns.Add("PurchasesRestTotals", typeof(decimal));
            dt.Columns.Add("PurchasesTaxTotals", typeof(decimal));
            dt.Columns.Add("PurchasesRefundCount", typeof(int));
            dt.Columns.Add("PurchasesRefundFinalTotals", typeof(decimal));
            dt.Columns.Add("PurchasesRefundPaidTotals", typeof(decimal));
            dt.Columns.Add("PurchasesRefundRestTotals", typeof(decimal));
            dt.Columns.Add("PurchasesRefundTaxTotals", typeof(decimal));

            dt.Columns.Add("ExpencesCount", typeof(int));
            dt.Columns.Add("ExpencesTotal", typeof(decimal));

            dt.Columns.Add("ReciveCount", typeof(int));
            dt.Columns.Add("TotalClientRecived", typeof(decimal));
            dt.Columns.Add("PaidCount", typeof(int));
            dt.Columns.Add("TotalClientPaid", typeof(decimal));

            dt.Columns.Add("BoxInCount", typeof(int));
            dt.Columns.Add("BoxInTotal", typeof(decimal));
            dt.Columns.Add("BoxOutCount", typeof(int));
            dt.Columns.Add("BoxOutTotal", typeof(decimal));

            dt.Columns.Add("EmpSalaries", typeof(decimal));
            dt.Columns.Add("EmpAdvances", typeof(decimal));
            dt.Columns.Add("EmpPayments", typeof(decimal));
            dt.Columns.Add("EmpPrizes", typeof(decimal));

            dt.Columns.Add("OpenBalance", typeof(decimal));
            dt.Columns.Add("TotalIn", typeof(decimal));
            dt.Columns.Add("TotalInVisa", typeof(decimal));
            dt.Columns.Add("TotalOut", typeof(decimal));
            dt.Columns.Add("Balance", typeof(decimal));
            dt.Columns.Add("Total", typeof(decimal));
            dt.Columns.Add("CasherBoxValue", typeof(string));
            dt.Columns.Add("Difference", typeof(string));

            // Row
            var row = dt.NewRow();
            row["TakeAwayCount"] = saleData.TakeAwayCount ?? 0;
            row["TakeAwayTotal"] = saleData.TakeAwayTotal ?? 0;
            row["DeliveryCount"] = saleData.DeliveryCount ?? 0;
            row["DeliveryService"] = saleData.DeliveryService ?? 0;
            row["DeliveryTotal"] = saleData.DeliveryTotal ?? 0;
            row["SalaCount"] = saleData.SalaCount ?? 0;
            row["SalaTotal"] = saleData.SalaTotal ?? 0;
            row["SalesCount"] = saleData.SalesCount ?? 0;
            row["SalesAgelCount"] = saleData.SalesAgelCount ?? 0;
            row["SaleFinalTotals"] = saleData.SaleFinalTotals ?? 0;
            row["SalesTotalDiscounts"] = saleData.SalesTotalDiscounts ?? 0;
            row["SalesTotalService"] = saleData.SalesTotalService ?? 0;
            row["SalePaidTotals"] = saleData.SalePaidTotals ?? 0;
            row["SalePaidVisaTotals"] = saleData.SalePaidVisaTotals ?? 0;
            row["SaleRestTotals"] = saleData.SaleRestTotals ?? 0;
            row["SaleTaxTotals"] = saleData.SaleTaxTotals ?? 0;
            row["SalesRefundCount"] = saleData.SalesRefundCount ?? 0;
            row["SalesRefundFinalTotals"] = saleData.SalesRefundFinalTotals ?? 0;
            row["SalesRefundPaidTotals"] = saleData.SalesRefundPaidTotals ?? 0;
            row["SalesRefundRestTotals"] = saleData.SalesRefundRestTotals ?? 0;
            row["SalesRefundTaxTotals"] = saleData.SalesRefundTaxTotals ?? 0;

            row["PurchasesCount"] = purchaseData.PurchasesCount ?? 0;
            row["PurchasesFinalTotals"] = purchaseData.PurchasesFinalTotals ?? 0;
            row["PurchasesPaidTotals"] = purchaseData.PurchasesPaidTotals ?? 0;
            row["PurchasesRestTotals"] = purchaseData.PurchasesRestTotals ?? 0;
            row["PurchasesTaxTotals"] = purchaseData.PurchasesTaxTotals ?? 0;
            row["PurchasesRefundCount"] = purchaseData.PurchasesRefundCount ?? 0;
            row["PurchasesRefundFinalTotals"] = purchaseData.PurchasesRefundFinalTotals ?? 0;
            row["PurchasesRefundPaidTotals"] = purchaseData.PurchasesRefundPaidTotals ?? 0;
            row["PurchasesRefundRestTotals"] = purchaseData.PurchasesRefundRestTotals ?? 0;
            row["PurchasesRefundTaxTotals"] = purchaseData.PurchasesRefundTaxTotals ?? 0;

            row["ExpencesCount"] = expData.ExpencesCount ?? 0;
            row["ExpencesTotal"] = expData.ExpencesTotal ?? 0;

            row["ReciveCount"] = clientData.ReciveCount ?? 0;
            row["TotalClientRecived"] = clientData.ClientRecieveTotal ?? 0;
            row["PaidCount"] = clientData.PaidCount ?? 0;
            row["TotalClientPaid"] = clientData.ClientpaidTotal ?? 0;

            row["BoxInCount"] = boxData.BoxInCount ?? 0;
            row["BoxInTotal"] = boxData.BoxInTotal ?? 0;
            row["BoxOutCount"] = boxData.BoxOutCount ?? 0;
            row["BoxOutTotal"] = boxData.BoxOutTotal ?? 0;

            row["EmpSalaries"] = empData.EmpSalaries ?? 0;
            row["EmpAdvances"] = empData.EmpAdvances ?? 0;
            row["EmpPayments"] = empData.EmpPayments ?? 0;
            row["EmpPrizes"] = empData.EmpPrizes ?? 0;

            row["OpenBalance"] = sessionBalances.openBalance;
            row["TotalIn"] = sessionBalances.InMoney;
            row["TotalInVisa"] = sessionBalances.VisaInMoney;
            row["TotalOut"] = sessionBalances.OutMoney;
            row["Balance"] = sessionBalances.Balance;
            row["Total"] = sessionBalances.Balance + sessionBalances.VisaInMoney;
            row["CasherBoxValue"] = session.CasherFinalValue?.ToString() ?? "0";
            row["Difference"] = (session.Difference ?? 0).ToString();

            dt.Rows.Add(row);

            // =========================
            // Report Parameters
            // =========================
            var repParams = new Dictionary<string, object>
            {
                ["CurrancyName"] = currencyName,

                ["UserName"] = session.tbl_users?.user_name ?? "",

                ["StartDate"] =
                    session.DateFrom?.ToString("yyyy-MM-dd HH:mm") ?? "",

                ["EndDate"] =
                    session.DateTo?.ToString("yyyy-MM-dd HH:mm") ?? "",

                ["SessionNo"] = session.No,

                ["MachineNo"] =
                    session.tbl_cashier_machines?.Name ?? "",

                // Sale Bills
                ["TakeAwayCount"] = saleData.TakeAwayCount ?? 0,
                ["TakeAwayTotal"] = saleData.TakeAwayTotal ?? 0,
                ["DeliveryCount"] = saleData.DeliveryCount ?? 0,
                ["DeliveryService"] = saleData.DeliveryService ?? 0,
                ["DeliveryTotal"] = saleData.DeliveryTotal ?? 0,
                ["SalaCount"] = saleData.SalaCount ?? 0,
                ["SalaTotal"] = saleData.SalaTotal ?? 0,

                ["SaleBillsNo"] = saleData.SalesCount ?? 0,
                ["SaleBillsNoAgel"] = saleData.SalesAgelCount ?? 0,
                ["SaleBillTotal"] = saleData.SaleFinalTotals ?? 0,
                ["SaleTaxTotal"] = saleData.SaleTaxTotals ?? 0,
                ["SaleBillPaid"] = saleData.SalePaidTotals ?? 0,
                ["SaleBillPaidVisa"] = saleData.SalePaidVisaTotals ?? 0,
                ["TotalService"] = saleData.SalesTotalService ?? 0,
                ["SaleBillRest"] = saleData.SaleRestTotals ?? 0,
                ["salesTotalDiscounts"] = saleData.SalesTotalDiscounts ?? 0,

                ["RefundSaleBillsNo"] = saleData.SalesRefundCount ?? 0,
                ["RefundSaleBillsTotal"] = saleData.SalesRefundFinalTotals ?? 0,
                ["RefundSalesTaxTotal"] = saleData.SalesRefundTaxTotals ?? 0,
                ["RefundSaleBillPaid"] = saleData.SalesRefundPaidTotals ?? 0,
                ["RefundSaleBillReset"] = saleData.SalesRefundRestTotals ?? 0,

                // Purchase Bills
                ["PurchaseBillsNo"] = purchaseData.PurchasesCount ?? 0,
                ["PurchaseBillTotal"] = purchaseData.PurchasesFinalTotals ?? 0,
                ["PurchaseTaxTotal"] = purchaseData.PurchasesTaxTotals ?? 0,
                ["PurchaseBillPaid"] = purchaseData.PurchasesPaidTotals ?? 0,
                ["PurchaseBillRest"] = purchaseData.PurchasesRestTotals ?? 0,

                ["RefundPurchaseBillsNo"] =
                    purchaseData.PurchasesRefundCount ?? 0,

                ["RefundPurchaseBillsTotal"] =
                    purchaseData.PurchasesRefundFinalTotals ?? 0,

                ["RefundPurchaseTaxTotal"] =
                    purchaseData.PurchasesRefundTaxTotals ?? 0,

                ["RefundPurchaseBillPaid"] =
                    purchaseData.PurchasesRefundPaidTotals ?? 0,

                ["RefundPurchaseBillReset"] =
                    purchaseData.PurchasesRefundRestTotals ?? 0,

                // Expenses
                ["ExpencesNo"] = expData.ExpencesCount ?? 0,
                ["ExpencesTotal"] = expData.ExpencesTotal ?? 0,

                // Client Payments
                ["ReciveCount"] = clientData.ReciveCount ?? 0,
                ["TotalClientRecived"] = clientData.ClientRecieveTotal ?? 0,
                ["PaidCount"] = clientData.PaidCount ?? 0,
                ["TotalClientPaid"] = clientData.ClientpaidTotal ?? 0,

                // Box
                ["BoxOutNo"] = boxData.BoxOutCount ?? 0,
                ["BoxOutTotal"] = boxData.BoxOutTotal ?? 0,
                ["BoxInNo"] = boxData.BoxInCount ?? 0,
                ["BoxInTotal"] = boxData.BoxInTotal ?? 0,

                // Employees
                ["EmpSalaries"] = empData.EmpSalaries ?? 0,
                ["EmpAdvances"] = empData.EmpAdvances ?? 0,
                ["EmpPayments"] = empData.EmpPayments ?? 0,
                ["EmpPrizes"] = empData.EmpPrizes ?? 0,

                // Session
                ["OpenBalance"] = sessionBalances.openBalance,
                ["TotalIn"] = sessionBalances.InMoney,
                ["TotalInVisa"] = sessionBalances.VisaInMoney,
                ["TotalOut"] = sessionBalances.OutMoney,
                ["Balance"] = sessionBalances.Balance,
                ["Total"] =
                    sessionBalances.Balance +
                    sessionBalances.VisaInMoney,

                ["CasherBoxValue"] =
                    session.CasherFinalValue?.ToString() ?? "0",

                ["Difference"] =
                    (session.Difference ?? 0).ToString(),

                ["Title"] = "تفاصيل الوردية"
            };

            return new ReportDTO
            {
                Query = null,
                ReportName = "AllDetails.rpt",
                ReportTitle = "تفاصيل الوردية",
                Pairs = repParams,
                DataTable = dt 
            };
        }
        #endregion

        #region PrintAutomatic Methods
        private static ReportHeaderInfo BuildReportHeader(
         DataTable dtCompany,
         DataTable dtBranch,
         DataTable dtUser)
        {
            string logoPath = HttpContext.Current.Server.MapPath("~/Images/logo.jpg");
            if (!File.Exists(logoPath))
                logoPath = "";

            return new ReportHeaderInfo
            {
                CompanyName = dtCompany.Rows[0]["branch_name"].ToString(),

                CompanyPhone =
                    dtBranch.Rows[0]["branch_phone"] + " - " +
                    dtBranch.Rows[0]["branch_mobile"],

                CompanyAddress =
                    dtBranch.Rows[0]["branch_address"].ToString(),

                UserName =
                    dtUser.Rows[0]["user_name"].ToString(),

                LogoPath = logoPath,

                HeaderImagePath =
                    HttpContext.Current.Server.MapPath("~/Images/header.jpg"),

                ReportDate =
                    DateTime.Now.ToLongDateString()
            };
        }

        private static void ApplyReportParameters(
        ReportDocument repDoc,
        ReportHeaderInfo header,
        string title,
        Dictionary<string, object> controls)
        {
            repDoc.SetParameterValue("CompanyName", header.CompanyName);

            repDoc.SetParameterValue(
                "CompanyPhone",
                header.CompanyPhone.Length > 4
                    ? "يمكنكم الاتصال علي الأرقام التالية \n " + header.CompanyPhone
                    : "");

            repDoc.SetParameterValue(
                "CompanyAddress",
                header.CompanyAddress.Length > 4
                    ? "يمكنكم زيارتنا في العنوان التالي \n " + header.CompanyAddress
                    : "");

            repDoc.SetParameterValue("ImageUrl", header.LogoPath);
            repDoc.SetParameterValue("HeaderSlideUrl", header.HeaderImagePath);
            repDoc.SetParameterValue("Title", title);
            repDoc.SetParameterValue("ReportDate", header.ReportDate);
            repDoc.SetParameterValue("UserName", header.UserName);

            if (controls == null)
                return;

            foreach (var item in controls)
            {
                try
                {
                    repDoc.SetParameterValue(item.Key, item.Value ?? "");
                }
                catch
                {
                    // التقرير لا يحتوي هذا الـ Parameter
                }
            }
        }

        private static ReportDocument CreateReport(
        string reportName,
        DataTable dtReport,
        DataTable dtSubReport)
        {
            var report = new ReportDocument();

            report.Load(Path.Combine(path, reportName));

            if (dtSubReport != null)
                report.SetDataSource(dtSubReport);
            else if (dtReport != null)
                report.SetDataSource(dtReport);

            return report;
        }

        private static readonly string[] NumericColumns =
        {
            "QuantityToPrint",
            "UnitPrice",
            "TotalPrice",
            "FirstAdditionQuantity",
            "FirstAdditionUPrice",
            "FirstAdditionTPrice",
            "SecondAdditionQuantity",
            "SecondAdditionUPrice",
            "SecondAdditionTPrice",
            "ThirdAdditionQuantity",
            "ThirdAdditionUPrice",
            "ThirdAdditionTPrice",
            "FourthAdditionQuantity",
            "FourthAdditionUPrice",
            "FourthAdditionTPrice"
        };

        private static void FormatNumericColumns(DataTable table)
        {
            foreach (string colName in NumericColumns)
            {
                if (!table.Columns.Contains(colName))
                    continue;

                table.Columns[colName].ReadOnly = false;

                foreach (DataRow row in table.Rows)
                {
                    if (!decimal.TryParse(row[colName]?.ToString(), out decimal value))
                        continue;

                    row[colName] = value % 1 == 0
                        ? ((int)value).ToString()
                        : value.ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        private static void PrintReport(
        ReportDocument report,
        string printerName,
        int copiesNumber)
        {
            if (string.IsNullOrWhiteSpace(printerName))
            {
                EnsurePdfDirectory();
                return;
            }

            try
            {
                var printer = new System.Drawing.Printing.PrinterSettings
                {
                    PrinterName = printerName,
                    Copies = (short)copiesNumber
                };

                var pageSettings = new System.Drawing.Printing.PageSettings
                {
                    PrinterSettings = printer
                };

                report.PrintToPrinter(printer, pageSettings, false);
            }
            catch
            {
                EnsurePdfDirectory();
            }
            finally
            {
                report.Close();
                report.Dispose();
            }
        }

        private static void EnsurePdfDirectory()
        {
            string folder = Path.Combine(
                Environment.GetLogicalDrives()[0],
                "Z Restaurant PDF Reports");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        #endregion }

        public class ReportHeaderInfo
        {
            public string CompanyName { get; set; }
            public string CompanyPhone { get; set; }
            public string CompanyAddress { get; set; }
            public string UserName { get; set; }

            public string LogoPath { get; set; }
            public string HeaderImagePath { get; set; }

            public string ReportDate { get; set; }
        }
    }
}