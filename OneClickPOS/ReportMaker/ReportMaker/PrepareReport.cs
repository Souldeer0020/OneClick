 using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using OneClickBusiness.Base;
using OneClickBusiness.Resources;
using OneClickPOS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.ReportMaker
{
    public class PrepareReport
    {
        private static string[] SubReportName = new string[10];
        public static string path = Directory.GetCurrentDirectory() + "/rpt/";

        public static async void ViewReport(string query, /*string printername, */string ReportName, string Title, Dictionary<string, object> Controls, object dataSource = null)
        {
            //await Task.Factory.StartNew(() =>
            //{
                var dtCompany = GetDataTable("select top 1 * from tbl_company");
                string companyName = dtCompany.Rows[0]["branch_name"].ToString();
                string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
                string LogoUrl = dtCompany.Rows[0]["LogoUrl"].ToString();
                string HeaderSlideUrl = dtCompany.Rows[0]["HeaderSlideUrl"].ToString();

                var dtBranch = GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
                //string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
                string BranchMobile = dtBranch.Rows[0]["branch_mobile"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile2"].ToString();
                string branch_address = dtBranch.Rows[0]["branch_address"].ToString(); ;
                string Date = DateTime.Now.ToLongDateString();
                var dtUser = GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
                string UserName = dtUser.Rows[0]["user_name"].ToString();

                Calendar umAlQura = new UmAlQuraCalendar();

                try
                {
                    ReportDocument RepDoc = new ReportDocument();
                    RepDoc.Load(path + ReportName/*,OpenReportMethod.OpenReportByTempCopy*/);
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

                    //var xx = RepDoc.ParameterFields[2].Name;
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
                    new frmCrystalReportViewer(RepDoc).Show();
                }
                catch (Exception ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
                }
            //});
        }

        //public async static Task PrintAutomatic(string query, string printername, string ReportName, string Title, Dictionary<string, object> Controls, DataTable DTSubReport = null, int CopiesNumber = 1, int? branchId = null, string userId = null)
        //{
        //    var dtCompany = GetDataTable("select top 1 * from tbl_company");
        //    string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
        //    string companyName = dtCompany.Rows[0]["branch_name"].ToString();
        //    string LogoUrl = Directory.GetCurrentDirectory() + "/Images/logo.jpg";
        //    string HeaderSlideUrl = Directory.GetCurrentDirectory() + "/Images/header.jpg";
        //    if (!File.Exists(LogoUrl))
        //    {
        //        LogoUrl = "";
        //    }

        //    var dtBranch = GetDataTable($"select top 1 * from tbl_branches where Id={branchId ?? Program.branch_Id }");
        //    string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
        //    string branch_address = dtBranch.Rows[0]["branch_address"].ToString();

        //    var dtUser = GetDataTable($"select top 1 * from tbl_users where Id='{userId ?? Program.Casher_Id }'");
        //    string UserName = dtUser.Rows[0]["user_name"].ToString();
        //    string Date = DateTime.Now.ToLongDateString();

        //    ReportDocument RepDoc = new ReportDocument();

        //    try
        //    {
        //        await Task.Factory.StartNew(() =>
        //        {
        //            RepDoc.Load(path + ReportName);
        //            if (branchId == null)
        //                Program.printCounter++;
        //            if (DTSubReport != null)
        //            {
        //                RepDoc.SetDataSource(DTSubReport);
        //            }

        //            if (query != null)
        //            {
        //                DataTable DTReport = GetDataTable(query);
        //                for (int i = 0; i < DTReport.Rows.Count; i++)
        //                {
        //                    for (int j = 0; j < DTReport.Columns.Count; j++)
        //                    {
        //                        decimal num = 0;
        //                        if (decimal.TryParse(DTReport.Rows[i][j].ToString(), out num) == true)
        //                        {
        //                            if (num % 1 == 0)
        //                            {
        //                                int newNum = (int)num;
        //                                DTReport.Rows[i][j] = newNum.ToString();

        //                            }
        //                            else
        //                            {
        //                                DTReport.Rows[i][j] = num.ToString();
        //                            }
        //                        }
        //                    }
        //                }
        //                RepDoc.SetDataSource(DTReport);
        //            }
        //            RepDoc.SetParameterValue("CompanyName", companyName);
        //            RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? "يمكنكم الاتصال علي الأرقام التالية " + "\n " + BranchMobile : "");
        //            RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? "يمكنكم زيارتنا في العنوان التالي " + "\n " + branch_address : "");
        //            RepDoc.SetParameterValue("ImageUrl", LogoUrl);
        //            RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
        //            RepDoc.SetParameterValue("Title", Title);
        //            RepDoc.SetParameterValue("ReportDate", Date);
        //            RepDoc.SetParameterValue("UserName", UserName);

        //            if (Controls != null)
        //            {
        //                foreach (var item in Controls)
        //                {
        //                    try
        //                    {
        //                        RepDoc.SetParameterValue(item.Key, item.Value);
        //                    }
        //                    catch { }
        //                }
        //            }
        //        });

        //        if (printername != null && printername != "")
        //        {
        //            try
        //            {
        //                //await Task.Factory.StartNew(() =>
        //                //{
        //                    System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
        //                    p.PrinterName = printername;
        //                    p.Copies = (short)CopiesNumber;
        //                    System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
        //                    {
        //                        PrinterSettings = p
        //                    };
        //                    RepDoc.PrintToPrinter(p, ps, false);
        //                    RepDoc.Close();
        //                    RepDoc.Dispose();
        //                //});
        //            }
        //            catch
        //            {
        //                string[] Drivers = Environment.GetLogicalDrives();
        //                string Path = Drivers[0] + "Z Restaurant PDF Reports";
        //                if (!File.Exists(Path))
        //                {
        //                    Directory.CreateDirectory(Path);

        //                }
        //                new frmCrystalReportViewerNEw(RepDoc).Show();
        //            }
        //        }
        //        else
        //        {
        //            string[] Drivers = Environment.GetLogicalDrives();
        //            string Path = Drivers[0] + "Z Restaurant PDF Reports";
        //            if (!File.Exists(Path))
        //            {
        //                Directory.CreateDirectory(Path);

        //            }
        //            new frmCrystalReportViewerNEw(RepDoc).Show();
        //        }
        //        RepDoc.Close();
        //        RepDoc.Dispose();
        //    }
        //    catch (Exception ex)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show(ReportName + "\n" + ex.Message + "\n" + ex.InnerException);
        //    }
        //}

     //   public static async void PrintAutomatic(
     //string query,
     //string printername,
     //string ReportName,
     //string Title,
     //Dictionary<string, object> Controls,
     //DataTable DTSubReport = null,
     //int CopiesNumber = 1,
     //int? branchId = null,
     //string userId = null)
     //   {
     //       var dtCompany = GetDataTable("select top 1 * from tbl_company");
     //       string mobile = dtCompany.Rows[0]["branch_phone"] + " - " + dtCompany.Rows[0]["branch_mobile"];
     //       string companyName = dtCompany.Rows[0]["branch_name"].ToString();
     //       string LogoUrl = Path.Combine(Directory.GetCurrentDirectory(), "Images", "logo.jpg");
     //       string HeaderSlideUrl = Path.Combine(Directory.GetCurrentDirectory(), "Images", "header.jpg");
     //       if (!File.Exists(LogoUrl)) LogoUrl = "";

     //       var dtBranch = GetDataTable($"select top 1 * from tbl_branches where Id={branchId ?? Program.branch_Id}");
     //       string BranchMobile = dtBranch.Rows[0]["branch_phone"] + " - " + dtBranch.Rows[0]["branch_mobile"];
     //       string branch_address = dtBranch.Rows[0]["branch_address"].ToString();

     //       var dtUser = GetDataTable($"select top 1 * from tbl_users where Id='{userId ?? Program.Casher_Id}'");
     //       string UserName = dtUser.Rows[0]["user_name"].ToString();
     //       string Date = DateTime.Now.ToLongDateString();

     //       using (ReportDocument RepDoc = new ReportDocument())
     //       {
     //           try
     //           {
     //               RepDoc.Load(path + ReportName);

     //               if (branchId == null)
     //                   Program.printCounter++;

     //               if (DTSubReport != null)
     //                   RepDoc.SetDataSource(DTSubReport);

     //               if (!string.IsNullOrEmpty(query))
     //               {
     //                   DataTable DTReport = GetDataTable(query);
     //                   if (DTReport != null)
     //                   {
     //                       foreach (DataRow row in DTReport.Rows)
     //                       {
     //                           for (int j = 0; j < DTReport.Columns.Count; j++)
     //                           {
     //                               if (decimal.TryParse(row[j]?.ToString(), out decimal num))
     //                                   row[j] = (num % 1 == 0) ? ((int)num).ToString() : num.ToString();
     //                           }
     //                       }
     //                       RepDoc.SetDataSource(DTReport);
     //                   }
     //               }

     //               // إعدادات التقرير
     //               RepDoc.SetParameterValue("CompanyName", companyName);
     //               RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? "يمكنكم الاتصال علي الأرقام التالية " + "\n " + BranchMobile : "");
     //               RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? "يمكنكم زيارتنا في العنوان التالي " + "\n " + branch_address : "");
     //               RepDoc.SetParameterValue("ImageUrl", LogoUrl);
     //               RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
     //               RepDoc.SetParameterValue("Title", Title);
     //               RepDoc.SetParameterValue("ReportDate", Date);
     //               RepDoc.SetParameterValue("UserName", UserName);

     //               //if (Controls != null && Controls.Count > 0)
     //               //{
     //               //    foreach (var item in Controls)
     //               //    {
     //               //        try { RepDoc.SetParameterValue(item.Key, item.Value); } catch { }
     //               //    }
     //               //}
     //               if (Controls != null && Controls.Count > 0)
     //               {
     //                   var parameterFields = RepDoc.DataDefinition.ParameterFields;
     //                   foreach (var item in Controls)
     //                   {
     //                       try
     //                       {
     //                           // دي أسرع لإنها بتتعامل مباشرة مع الكولكشن
     //                           var param = parameterFields[item.Key];
     //                           if (param != null)
     //                               RepDoc.SetParameterValue(item.Key, item.Value);
     //                       }
     //                       catch { }
     //                   }
     //               }

                  
     //               if (!string.IsNullOrEmpty(printername))
     //               {
     //                   try
     //                   {
     //                       await Task.Factory.StartNew(() =>
     //                       {
     //                           var p = new System.Drawing.Printing.PrinterSettings
     //                           {
     //                               PrinterName = printername,
     //                               Copies = (short)CopiesNumber
     //                           };
     //                           var ps = new System.Drawing.Printing.PageSettings { PrinterSettings = p };

     //                           RepDoc.PrintToPrinter(p, ps, false);
     //                       });
     //                   }
     //                   catch
     //                   {
     //                       string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
     //                       Directory.CreateDirectory(reportPath);
     //                       new frmCrystalReportViewerNEw(RepDoc).Show();
     //                   }
     //               }
     //               else
     //               {
     //                   string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
     //                   Directory.CreateDirectory(reportPath);
     //                   new frmCrystalReportViewerNEw(RepDoc).Show();

     //               }
     //           }
     //           catch (Exception ex)
     //           {
     //               DevExpress.XtraEditors.XtraMessageBox.Show(
     //                   ReportName + "\n" + ex.Message + "\n" + ex.InnerException);
     //           }
     //       }
     //   }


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
                        foreach (DataRow row in DTReport.Rows)
                        {
                            for (int j = 0; j < DTReport.Columns.Count; j++)
                            {
                                if (decimal.TryParse(row[j]?.ToString(), out decimal num))
                                {
                                    // لو الرقم بدون كسور → خليه Decimal بدون تحويل لـ string
                                    if (num % 1 == 0)
                                        row[j] = decimal.Truncate(num);
                                    else
                                        row[j] = num; // خلي الرقم عشري كما هو
                                }
                            }
                        }

                        // ابعت البيانات للتقرير
                        RepDoc.SetDataSource(DTReport);
                    }
                }




                // إعدادات التقرير
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile.Length > 4 ? Messages.ContactNumbers + Environment.NewLine + BranchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branch_address.Length > 4 ? Messages.VisitAddress + Environment.NewLine + branch_address : "");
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
                        //await Task.Run(() =>
                        //{
                            //try
                            //{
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
                            //}
                            //catch
                            //{
                            //    string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                            //    Directory.CreateDirectory(reportPath);
                            //    new frmCrystalReportViewerNEw(RepDoc).Show();
                            //}
                        //});
                    }
                    catch
                    {
                        string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                        Directory.CreateDirectory(reportPath);
                        new frmCrystalReportViewer(RepDoc).Show();
                    }
                }
                else
                {
                    string reportPath = Path.Combine(Path.GetTempPath(), "ZRestaurantPDFReports");
                    Directory.CreateDirectory(reportPath);
                    new frmCrystalReportViewer(RepDoc).Show();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ReportName + "\n" + ex.Message + "\n" + ex.InnerException);
            }
        }

        public class BarcodeData
        {
            public string Name { get; set; }      
            public string Barcode { get; set; }   
            public decimal Price { get; set; }    
            public int Copies { get; set; }       
            public string ImagePath { get; set; } 
            public string StartDate {get; set; }
            public string EndDate { get; set; }
        }

        public static void PrintBarcode(BarcodeData barcode, bool WithOutPrice = false)
        {
            try
            {
                string reportName = Data.POSLanguageHelper.IsEnglish ? "Barcode_40x20_EN.rpt" : "Barcode_40x20.rpt";
                double widthSize = 3.8;
                double heightSize = 2.5;
                string printername = Program.Machine.Barcode_Printer_Name;
                int barcodeSizeType = Program.Machine.BarcodeSize ?? 1;

                if (barcodeSizeType == 1)
                    reportName = "Barcode_40x20x2.rpt";

                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + reportName);
                RepDoc.SetParameterValue("Name", $"{barcode.Name}");
                RepDoc.SetParameterValue("StartDate", barcode.StartDate);
                RepDoc.SetParameterValue("EndDate", barcode.EndDate);

                string ReportName = Guid.NewGuid().ToString();

                if (printername != null && printername != "")
                {
                    try
                    {
                        int Width = int.Parse((Math.Round((widthSize * 0.393701) * 100, 0, MidpointRounding.AwayFromZero)).ToString());
                        int Height = int.Parse((Math.Round((heightSize * 0.393701) * 100, 0, MidpointRounding.AwayFromZero)).ToString());
                        System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                        p.PrinterName = printername;
                        p.Copies = (short)barcode.Copies;
                        System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                        {
                            PrinterSettings = p,
                            PaperSize = new System.Drawing.Printing.PaperSize { Height = Height, Width = Width },
                            Margins = new System.Drawing.Printing.Margins { Bottom = 0, Left = 1, Right = 1, Top = 0 }
                        };
                        RepDoc.PrintToPrinter(p, ps, false);
                        RepDoc.Close();
                        RepDoc.Dispose();
                    }
                    catch
                    {
                        new frmCrystalReportViewer(RepDoc).Show();
                    }
                }
                else
                {
                    new frmCrystalReportViewer(RepDoc).Show();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, "Barcode Print Error");
            }
        }

        public static async Task CreateInventoryformAsync(string printername, string storeId = null)
        {
            string ReportName = "";
            var dtCompany = GetDataTable("select top 1 * from tbl_company");
            string companyName = dtCompany.Rows[0]["branch_name"].ToString();
            string mobile = dtCompany.Rows[0]["branch_phone"].ToString() + " - " + dtCompany.Rows[0]["branch_mobile"].ToString();
            string LogoUrl = dtCompany.Rows[0]["LogoUrl"].ToString();
            string HeaderSlideUrl = dtCompany.Rows[0]["HeaderSlideUrl"].ToString();

            var dtBranch = GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id }");
            string BranchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
            string branch_address = dtBranch.Rows[0]["branch_address"].ToString();
            string Date = DateTime.Now.ToLongDateString();
            var dtUser = GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id }'");
            string UserName = dtUser.Rows[0]["user_name"].ToString();

            Calendar umAlQura = new UmAlQuraCalendar();
            string query = @"SELECT        tbl_product.Id, tbl_product.Name, tbl_product.PriceList, tbl_product.Deleted, tbl_product.Barcode, tbl_product.No, tbl_categories.category_name, 0.00 AS Balance, tbl_product.Category_Id
                            FROM tbl_product INNER JOIN
                            tbl_categories ON tbl_product.Category_Id = tbl_categories.Id
                            WHERE(tbl_product.Deleted <> 1) OR
                            (tbl_product.Deleted IS NULL)";
            try
            {
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + "");
                Program.printCounter++;
                if (query != null)
                {
                    UnitOfWork  uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
                    Data.ImportantFunctions d = new Data.ImportantFunctions(uow);
                    DataTable DTReport = GetDataTable(query);
                    for (int i = 0; i < DTReport.Rows.Count; i++)
                    {
                        string Id = DTReport.Rows[i]["Id"].ToString();
                        // ✓ صحيح
                        var stockInfo = await d.GetItemStockInfoAsync(Id);
                        DTReport.Rows[i]["Balance"] = stockInfo.Balance;
                    }
                    RepDoc.SetDataSource(DTReport);
                }
                RepDoc.SetParameterValue("CompanyName", companyName);
                RepDoc.SetParameterValue("CompanyPhone", BranchMobile);
                RepDoc.SetParameterValue("CompanyAddress", branch_address);
                RepDoc.SetParameterValue("ImageUrl", LogoUrl);
                RepDoc.SetParameterValue("HeaderSlideUrl", HeaderSlideUrl);
                RepDoc.SetParameterValue("Title", "جرد مخزون");
                RepDoc.SetParameterValue("ReportDate", Date);
                RepDoc.SetParameterValue("UserName", UserName);
                RepDoc.SetParameterValue("StoreName", UserName);
                RepDoc.SetParameterValue("UserName", UserName);

                var xx = RepDoc.ParameterFields[2].Name;

                if (printername != null && printername != "")
                {
                    try
                    {
                        System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                        p.PrinterName = printername;
                        p.Copies = 1;
                        System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                        {
                            PrinterSettings = p
                        };
                        RepDoc.PrintToPrinter(p, ps, false);
                        RepDoc.Close();
                        //RepDoc.Dispose();
                    }
                    catch
                    {
                        string[] Drivers = Environment.GetLogicalDrives();
                        string Path = Drivers[0] + "Z Restaurant PDF Reports";
                        if (!File.Exists(Path))
                        {
                            Directory.CreateDirectory(Path);

                        }
                        new frmCrystalReportViewer(RepDoc).Show();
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
                    new frmCrystalReportViewer(RepDoc).Show();

                    //RepDoc.ExportToDisk(ExportFormatType.PortableDocFormat, Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf");
                    //var filepath = Path + "/" + Program.Casher_Id + "_" + ReportName.Split('.')[0] + ".pdf";
                    //System.Diagnostics.Process.Start(filepath);
                }

            }
            catch (Exception ex)
            {
               DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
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
