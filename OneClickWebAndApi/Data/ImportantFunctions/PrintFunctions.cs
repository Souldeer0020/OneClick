using CrystalDecisions.CrystalReports.Engine;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Exceptions;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Data.ImportantFunctions
{
    public static class PrintFunctions
    {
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

    }
}
