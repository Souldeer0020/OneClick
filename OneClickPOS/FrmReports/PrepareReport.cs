using CrystalDecisions.CrystalReports.Engine;
using One_Click.ReportMaker;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickPOS.FrmReports
{
    public class PrepareReport
    {
        private static string[] SubReportName = new string[10];
        public static string path = Directory.GetCurrentDirectory() + "/rpt/";

        public static async void ViewReport(string query, string ReportName, string Title, Dictionary<string, object> Controls, object dataSource = null)
        {
            var dtCompany = GetDataTable("select top 1 * from tbl_company");
            string companyName = dtCompany.Rows[0]["branch_name"].ToString();
            string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
            string LogoUrl = dtCompany.Rows[0]["LogoUrl"].ToString();
            string HeaderSlideUrl = dtCompany.Rows[0]["HeaderSlideUrl"].ToString();

            var dtBranch = GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
            string BranchMobile = dtBranch.Rows[0]["branch_mobile"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile2"].ToString();
            string branch_address = dtBranch.Rows[0]["branch_address"].ToString(); ;
            string Date = DateTime.Now.ToLongDateString();
            var dtUser = GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
            string UserName = dtUser.Rows[0]["user_username"].ToString();

            Calendar umAlQura = new UmAlQuraCalendar();

            try
            {
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + ReportName);
                Program.printCounter++;

                if (dataSource != null)
                {
                    RepDoc.SetDataSource(dataSource);
                }

                if (query != null)
                {
                    DataTable DTReport = GetDataTable(query);
                    RepDoc.SetDataSource(DTReport);
                }
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile);
                RepDoc.SetParameterValue("CompanyAddress", branch_address);
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", Title);
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);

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

                string[] Drivers = Environment.GetLogicalDrives();
                string Path = Drivers[0] + "Z Restaurant PDF Reports";
                if (!File.Exists(Path))
                {
                    Directory.CreateDirectory(Path);

                }
                new ReportMaker.frmCrystalReportViewer(RepDoc).Show();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        public static async void PrintAutomatic(
                                    string query,
                                    string printername,
                                    string ReportName,
                                    string Title,
                                    Dictionary<string, object> Controls,
                                    DataTable DTSubReport = null,
                                    int CopiesNumber = 1,
                                    ReportDocument CashedReport = null)
        {
            try
            {
                string UserName, companyName, BranchMobile, branch_address, LogoUrl, HeaderSlideUrl;

                companyName = Program.currentCompany.branch_name;
                branch_address = Program.currentBranch.branch_address;
                BranchMobile = Program.currentBranch.branch_phone + " - " + Program.currentBranch.branch_mobile;
                UserName = Program.CurrentUser.user_name;
                string Date = DateTime.Now.ToLongDateString();
                string pathh = Directory.GetCurrentDirectory();
                LogoUrl = Path.Combine(pathh, "Images", "logo.jpg");
                HeaderSlideUrl = Path.Combine(pathh, "Images", "header.jpg");
                if (!File.Exists(LogoUrl)) LogoUrl = "";

                ReportDocument RepDoc = null;
                if (CashedReport != null)
                {
                    RepDoc = CashedReport;
                }
                else
                {
                    RepDoc = new ReportDocument();
                    RepDoc.Load(path + ReportName);
                }

                if (DTSubReport != null)
                {
                    RepDoc.SetDataSource(DTSubReport);
                }
                else if (!string.IsNullOrEmpty(query))
                {
                    DataTable DTReport = GetDataTable(query);
                    if (DTReport != null)
                    {
                        foreach (DataColumn col in DTReport.Columns)
                            col.ReadOnly = false;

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

                // إعدادات التقرير
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? "يمكنكم الاتصال علي الأرقام التالية " + "\n " + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? "يمكنكم زيارتنا في العنوان التالي " + "\n " + branch_address : "");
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
                            // دي أسرع لإنها بتتعامل مباشرة مع الكولكشن
                            var param = parameterFields[item.Key];
                            if (param != null)
                                RepDoc.SetParameterValue(item.Key, item.Value);
                        }
                        catch { }
                    }
                }

                if (!string.IsNullOrEmpty(printername))
                {
                    try
                    {

                        var p = new System.Drawing.Printing.PrinterSettings
                        {
                            PrinterName = printername,
                            Copies = (short)CopiesNumber
                        };
                        var ps = new System.Drawing.Printing.PageSettings { PrinterSettings = p };

                        RepDoc.PrintToPrinter(p, ps, false);
                        if (CashedReport == null)
                        {
                            RepDoc.Close();
                            RepDoc.Dispose();
                        }
                    }
                    catch
                    {
                        string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                        Directory.CreateDirectory(reportPath);
                        new ReportMaker.frmCrystalReportViewer(RepDoc).Show();
                    }
                }
                else
                {
                    string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                    Directory.CreateDirectory(reportPath);
                    new ReportMaker.frmCrystalReportViewer(RepDoc).Show();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ReportName + "\n" + ex.Message + "\n" + ex.InnerException);
            }
        }

        public static DataTable GetDataTable(string SQL)
        {

            DataTable dt = new DataTable();
            using (SqlConnection Conn = new SqlConnection(Program.CS))
            {
                if (Conn.State != ConnectionState.Open)
                    Conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(SQL, Conn))
                {

                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}
