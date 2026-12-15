using CrystalDecisions.CrystalReports.Engine;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System.IO;
using System;
using DevExpress.XtraEditors;
using OneClickBusiness.Resources;
using OneClickBusiness.Common;

namespace OneClickPOS.Customrs
{
    public partial class frmCustomerOrders : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        private static string path = Directory.GetCurrentDirectory() + "/rpt/";

        public frmCustomerOrders(tbl_clients tbl = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            ModernizeGridStyle(); // تحسين شكل الجريد
            DrawBillsGrid();

            if (tbl != null)
            {
                FillIncomingClient(tbl);
            }
        }

        private void frmCustomerOrders_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "سجل مبيعات عميل", "عرض", "عرض سجل مبيعات عميل", null, null, null);
        }

        #region UI Modernization

        // دالة لتحسين شكل الداتا جريد فيو وجعله مودرن
        private void ModernizeGridStyle()
        {
            dgvDetails.EnableHeadersVisualStyles = false;
            dgvDetails.BorderStyle = BorderStyle.None;
            dgvDetails.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetails.GridColor = Color.FromArgb(240, 240, 240);

            // تنسيق الهيدر
            dgvDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72); // لون كحلي مودرن
            dgvDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetails.ColumnHeadersDefaultCellStyle.Font = new Font("Cairo", 10, FontStyle.Bold);
            dgvDetails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetails.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, 5, 0, 5);

            // تنسيق الصفوف
            dgvDetails.RowsDefaultCellStyle.Font = new Font("Cairo", 9, FontStyle.Regular);
            dgvDetails.RowsDefaultCellStyle.BackColor = Color.White;
            dgvDetails.RowsDefaultCellStyle.ForeColor = Color.FromArgb(50, 50, 50);
            dgvDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgvDetails.RowTemplate.Height = 35;
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetails.RowHeadersVisible = false; // إخفاء عمود السهم
        }
        private void DrawBillsGrid()
        {
            // الحفاظ على الأعمدة الخاصة بك مع ضبط التنسيق
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceNumber,
                Width = 100,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Name = "bill_no",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceDate,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceTime,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 100,
                Name = "bill_time",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CashierName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "Casher_Id",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DeliveryManName,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 250,
                Name = "de_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Total,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "Total",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountPercentage,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "DiscountPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "DiscountValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterDiscount,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "TotalAfterDiscount",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxPercentage,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "VatPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "VatValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterTax,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "TotalAfterVat",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DeliveryService,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 120,
                Name = "ChargingCost",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.FinalValue,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "FinalValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Paid,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "Paid",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Remaining,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                Width = 150,
                Name = "Rest",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
        }
        #endregion

        #region Data Loading

        private void FillIncomingClient(tbl_clients tbl)
        {
            txtClientNo.Text = tbl.client_no.ToString();
            txtAddDate.Text = tbl.AddDate.Value.ToString("yyyy-MM-dd");
            txtClientName.Text = tbl.client_name;
            txtCustomerAddress.Text = tbl.client_address;
            txtEmail.Text = tbl.client_email;
            txtOpenBalance.Text = tbl.OpenBalance == null ? "0" : tbl.OpenBalance.Value.ToString();

            var bills = tbl.tbl_SaleBills.Where(p => p.IsDeleted != true).OrderByDescending(p => p.Count).ToList()
                    .Select(x => new
                    {
                        x.Id,
                        bill_no = x.Count,
                        DateString = x.Date.ToString("yyyy-MM-dd"),
                        bill_time = x.Date.ToShortTimeString(),
                        CasherId = x.tbl_users != null ? x.tbl_users.user_name : "",
                        de_name = x.DeliveryManId != null ? x.tbl_deliverymen.de_name : "",
                        Total = Math.Round(x.Total.Value, 2, MidpointRounding.AwayFromZero),
                        DiscountPercent = Math.Round(x.DiscountPercent.Value, 2, MidpointRounding.AwayFromZero),
                        DiscountValue = Math.Round(x.DiscountValue.Value, 2, MidpointRounding.AwayFromZero),
                        TotalAfterDiscount = Math.Round(x.TotalAfterDiscount.Value, 2, MidpointRounding.AwayFromZero),
                        VatPercent = Math.Round(x.VatPercent.Value, 2, MidpointRounding.AwayFromZero),
                        VatValue = Math.Round(x.VatValue.Value, 2, MidpointRounding.AwayFromZero),
                        TotalAfterVat = Math.Round(x.TotalAfterVat.Value, 2, MidpointRounding.AwayFromZero),
                        ChargingCost = Math.Round(x.ChargingCost.Value, 2, MidpointRounding.AwayFromZero),
                        FinalValue = Math.Round(x.FinalValue.Value, 2, MidpointRounding.AwayFromZero),
                        x.Paid,
                        x.Rest
                    }).ToList();

            dgvDetails.Rows.Clear();
            foreach (var item in bills)
            {
                dgvDetails.Rows.Add(item.Id, item.bill_no, item.DateString, item.bill_time, item.CasherId, item.de_name,
                    item.Total, item.DiscountPercent, item.DiscountValue, item.TotalAfterDiscount, item.VatPercent, item.VatValue,
                    item.TotalAfterVat, item.ChargingCost, item.FinalValue, item.Paid, item.Rest);
            }
        }

        #endregion

        #region Report Printing & Viewing

        public void printSaleBill(tbl_SaleBills bill)
        {
            string currancyName = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? Messages.EgyptianPound;
            bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);

            string query = "";
            string sqlIsDeletedCondition = "(IsDeleted IS NULL OR IsDeleted <> 1)";

            bool hasAdditions = bill.tbl_sale_bill_transactions.Any(p => p.RelatedTransactionId != null);

            // =====================================================
            // 1. بناء الاستعلام بشكل آمن (بدون SQL Injection)
            // =====================================================
            if (!hasAdditions)
            {
                query = $@"
                    SELECT x.*, '' AS FirstAdditionName, '' AS FirstAdditionQuantity, '' AS FirstAdditionUPrice, '' AS FirstAdditionTPrice,
                           '' AS SecondAdditionName, '' AS SecondAdditionQuantity, '' AS SecondAdditionUPrice, '' AS SecondAdditionTPrice,
                           '' AS ThirdAdditionName, '' AS ThirdAdditionQuantity, '' AS ThirdAdditionUPrice, '' AS ThirdAdditionTPrice,
                           '' AS FourthAdditionName, '' AS FourthAdditionQuantity, '' AS FourthAdditionUPrice, '' AS FourthAdditionTPrice
                    FROM (
                        SELECT Id, No, Name, CAST(UnitPrice AS float) AS UnitPrice, CAST(Quantity AS float) AS Quantity,
                               CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont, sale_bill_Id, Notes
                        FROM tbl_sale_bill_transactions
                        WHERE {sqlIsDeletedCondition} AND sale_bill_Id = @BillId
                    ) x
                    ORDER BY x.No;";
            }
            else
            {
                // تم دمج منطق الإضافات الموجود في الكود الأصلي للحفاظ على التوافق مع التقرير
                query = $@"
                    SELECT x.*, 
                    (SELECT TOP 1 Name FROM (SELECT Name, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionName,
                    (SELECT TOP 1 Quantity FROM (SELECT Quantity, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionQuantity,
                    (SELECT TOP 1 UnitPrice FROM (SELECT UnitPrice, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionUPrice,
                    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=1) AS FirstAdditionTPrice,
                    
                    (SELECT TOP 1 Name FROM (SELECT Name, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionName,
                    (SELECT TOP 1 Quantity FROM (SELECT Quantity, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionQuantity,
                    (SELECT TOP 1 UnitPrice FROM (SELECT UnitPrice, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionUPrice,
                    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=2) AS SecondAdditionTPrice,
                    
                    (SELECT TOP 1 Name FROM (SELECT Name, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionName,
                    (SELECT TOP 1 Quantity FROM (SELECT Quantity, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionQuantity,
                    (SELECT TOP 1 UnitPrice FROM (SELECT UnitPrice, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionUPrice,
                    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=3) AS ThirdAdditionTPrice,
                    
                    (SELECT TOP 1 Name FROM (SELECT Name, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionName,
                    (SELECT TOP 1 Quantity FROM (SELECT Quantity, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionQuantity,
                    (SELECT TOP 1 UnitPrice FROM (SELECT UnitPrice, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionUPrice,
                    (SELECT TOP 1 TotalBeforeDiscont FROM (SELECT TotalBeforeDiscont, ROW_NUMBER() OVER(ORDER BY Id ASC) AS _No FROM tbl_sale_bill_transactions WHERE RelatedTransactionId=x.Id) y WHERE _No=4) AS FourthAdditionTPrice
                    FROM (
                        SELECT Id, No, Name, CAST(UnitPrice AS float) AS UnitPrice, CAST(Quantity AS float) AS Quantity,
                               CAST(TotalBeforeDiscont AS float) AS TotalBeforeDiscont, sale_bill_Id, Notes
                        FROM tbl_sale_bill_transactions
                        WHERE {sqlIsDeletedCondition} AND sale_bill_Id = @BillId AND RelatedTransactionId IS NULL
                    ) x
                    ORDER BY x.No;";
            }

            // التحقق من عدد الصفوف
            var dtReport = GetDataTableSafe(query, bill.Id);
            var billType = POSLanguageHelper.IsEnglish ? Helper.ToEnglish(bill.type) : bill.type;
            var TrxCount = bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId == null).Count();
            if (dtReport.Rows.Count != TrxCount)
            {
                XtraMessageBox.Show(Messages.ReviewInvoice, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string taxNum = Program.CurrentUser.tbl_branches.email;
            var IsCountPerSession = uow.db.tbl_branches.FirstOrDefault(p => p.Id == (bill.BranchId ?? Program.currentBranch.Id)).IsCountPerSession;

            // =====================================================
            // 2. تجهيز باراميترات التقرير (مدموجة من printSaleBill2)
            // =====================================================
            Dictionary<string, object> RepParams = new Dictionary<string, object>
            {
                {"Printed", bill.Printed == true ? "1" : "0"},
                {"BillCode", (IsCountPerSession == true ? bill.CountPerSession?.ToString() : bill.Count.ToString()) ?? bill.Count.ToString()},
                {"SessionNo", bill.tbl_casher_sessions?.No},
                {"BillDate", bill.Date},
                {"MachineNo", bill.tbl_casher_sessions?.tbl_cashier_machines?.Name},
                {"Type", billType},
                {"Total", bill.Total},
                {"disP", bill.DiscountPercent == 0 ? 0 : bill.DiscountPercent.Value},
                {"disV", bill.DiscountValue},
                {"AfterDiscount", bill.TotalAfterDiscount},
                {"vatP", bill.VatPercent},
                {"vatV", bill.VatValue},
                {"AfterVat", bill.TotalAfterVat},
                {"Final", bill.FinalValue},
                {"Points", ""}, // يمكنك إضافة منطق النقاط من الدالة الأخرى إذا أردت
                {"CurrencyName", currancyName},
                {"Notes", bill?.Notes ?? ""},
                {"taxNum", taxNum.Length > 4 ? string.Format(Messages.TaxNumberLabel, taxNum) : ""},
                {"cashPaid", bill.IsDone == true ? bill.CashPaid?.ToString() : ""},
                {"VisaPaid", bill.IsDone == true ? bill.VisaPaid?.ToString("G29") : ""},
                {"Paid", bill.IsDone == true ? bill.Paid?.ToString("G29") : ""},
                {"cashRest", bill.IsDone == true ? bill.Rest?.ToString("G29") : ""},
                {"EntertainmentPercent", (bill.EntertainmentTaxValue ?? 0) == 0 ? 0 : Convert.ToInt32((bill.EntertainmentTaxValue / bill.Total) * 100)},
                {"EntertainmentV", bill.EntertainmentTaxValue ?? 0},
                {"BillNotes", Program.Machine?.BillNotes ?? ""},
                {"PayType", bill.VisaPaid == 0 ? "Cash" : (bill.VisaPaid != 0 && bill.CashPaid != 0) ? "Cash & Visa" : "Visa"}
            };

            // بيانات العميل والديون
            if (bill.Client_Id != null)
            {
                decimal depits = d.GetCustomerDepits(bill.Client_Id);
                decimal oldDepits = bill.paymentTypeId == 2 ? depits - (bill.Bill_Rest ?? 0) : 0;
                RepParams.Add("depits", depits > 0 || oldDepits > 0 ? depits.ToString("G29") : "");
                RepParams.Add("oldDepits", depits > 0 || oldDepits > 0 ? oldDepits.ToString("G29") : "");
            }
            else
            {
                RepParams.Add("depits", "");
                RepParams.Add("oldDepits", "");
            }

            // بيانات نوع الفاتورة (تيك اواي، دليفري، صالة)
            if (bill.type == "تيك اواي")
            {
                RepParams.Add("ClientName", bill.Client_Name ?? "");
                RepParams.Add("ClientPhone", bill.Client_Phone ?? "");
                RepParams.Add("ClientAddress", "");
                RepParams.Add("Delivery", "");
                RepParams.Add("DService", 0);
                RepParams.Add("service", 0); RepParams.Add("servicePer", 0);
                RepParams.Add("SalaName", ""); RepParams.Add("TableName", ""); RepParams.Add("TableNo", "");
                RepParams.Add("SalaCaptin", ""); RepParams.Add("AfterService", "");
            }
            else if (bill.type == "دليفري")
            {
                RepParams.Add("ClientName", bill.Client_Name ?? "");
                RepParams.Add("ClientPhone", bill.tbl_clients != null ? $"({bill.tbl_clients.client_no})-{bill.Client_Phone}" : bill.Client_Phone);
                RepParams.Add("ClientAddress", bill.Client_Address);
                RepParams.Add("Delivery", bill.tbl_deliverymen?.de_name ?? "");
                RepParams.Add("DService", bill.ChargingCost);
                RepParams.Add("TableNo", ""); RepParams.Add("service", 0); RepParams.Add("SalaName", "");
                RepParams.Add("TableName", ""); RepParams.Add("SalaCaptin", ""); RepParams.Add("servicePer", 0);
                RepParams.Add("AfterService", "");
            }
            else
            {
                RepParams.Add("ClientName", bill.Client_Name ?? "");
                RepParams.Add("ClientPhone", ""); RepParams.Add("ClientAddress", ""); RepParams.Add("Delivery", "");
                RepParams.Add("DService", 0);
                RepParams.Add("servicePer", (bill.TotalAfterDiscount == 0) ? 0 : Convert.ToInt32((bill.Service / bill.TotalAfterDiscount) * 100));
                RepParams.Add("service", bill.Service ?? 0);
                RepParams.Add("SalaName", bill.tbl_Tables?.TablesCategory?.Name ?? bill.RoomDevice?.Room?.Name ?? "");
                RepParams.Add("TableNo", bill.tbl_Tables?.No ?? bill.RoomDevice?.No ?? 0);
                RepParams.Add("TableName", bill.tbl_Tables?.Name ?? bill.RoomDevice?.Name ?? "");
                RepParams.Add("SalaCaptin", bill.tbl_SalaCaptain?.sc_Name ?? "");
                RepParams.Add("AfterService", bill.TotalAfterService?.ToString("G29") ?? "");
            }

            // عرض التقرير على الشاشة
            string reportName = "TakeawaySaleBill.rpt";

            if (POSLanguageHelper.IsEnglish)
            {
                reportName = "TakeawaySaleBill_EN.rpt";
            }

            LoadReportToViewer(reportName, Messages.Invoice, dtReport, RepParams);

            bill.Printed = true;
            uow.db.SaveChanges();
        }

        // دالة آمنة لجلب البيانات باستخدام Parameters
        public DataTable GetDataTableSafe(string SQL, string billId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection Conn = new SqlConnection(Program.CS))
            {
                using (SqlCommand cmd = new SqlCommand(SQL, Conn))
                {
                    cmd.Parameters.AddWithValue("@BillId", billId);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // دالة عرض التقرير على الـ Viewer (بديل PrintAutomatic)
        public void LoadReportToViewer(string ReportName, string Title, DataTable DTReport, Dictionary<string, object> Controls)
        {
            // تنظيف الذاكرة من أي تقرير سابق لمنع الـ Memory Leak
            if (crystalReportViewer1.ReportSource != null)
            {
                ((ReportDocument)crystalReportViewer1.ReportSource).Close();
                ((ReportDocument)crystalReportViewer1.ReportSource).Dispose();
                crystalReportViewer1.ReportSource = null;
            }

            try
            {
                ReportDocument RepDoc = new ReportDocument();
                RepDoc.Load(path + ReportName);

                if (DTReport != null)
                {
                    // تنسيق الأرقام العشرية (نفس منطقك القديم)
                    for (int i = 0; i < DTReport.Rows.Count; i++)
                    {
                        for (int j = 0; j < DTReport.Columns.Count; j++)
                        {
                            decimal num = 0;
                            if (decimal.TryParse(DTReport.Rows[i][j].ToString(), out num))
                            {
                                DTReport.Rows[i][j] = num % 1 == 0 ? ((int)num).ToString() : num.ToString();
                            }
                        }
                    }
                    RepDoc.SetDataSource(DTReport);
                }

                // بيانات الشركة (يتم جلبها مرة واحدة أفضل، لكن وضعناها هنا للحفاظ على هيكل الكود)
                var dtCompany = ImportantFunctions.GetDataTable("select top 1 * from tbl_company");
                var dtBranch = ImportantFunctions.GetDataTable($"select top 1 * from tbl_branches where Id={Program.currentBranch.Id}");
                var dtUser = ImportantFunctions.GetDataTable($"select top 1 * from tbl_users where Id='{Program.Casher_Id}'");

                RepDoc.SetParameterValue("CompanyName", dtCompany.Rows[0]["branch_name"].ToString());
                string branchMobile = dtBranch.Rows[0]["branch_phone"].ToString() + " - " + dtBranch.Rows[0]["branch_mobile"].ToString();
                string branchAddress = dtBranch.Rows[0]["branch_address"].ToString();
                RepDoc.SetParameterValue("CompanyPhone", branchMobile.Length > 4 ? Messages.ContactNumbers + " \n " + branchMobile : "");
                RepDoc.SetParameterValue("CompanyAddress", branchAddress.Length > 4 ? Messages.VisitAddress + " \n " + branchAddress : "");
                RepDoc.SetParameterValue("ImageUrl", dtCompany.Rows[0]["LogoUrl"].ToString());
                RepDoc.SetParameterValue("HeaderSlideUrl", dtCompany.Rows[0]["HeaderSlideUrl"].ToString());
                RepDoc.SetParameterValue("Title", Title);
                RepDoc.SetParameterValue("ReportDate", DateTime.Now.ToLongDateString());
                RepDoc.SetParameterValue("UserName", dtUser.Rows[0]["user_name"].ToString());

                foreach (var item in Controls)
                {
                    try { RepDoc.SetParameterValue(item.Key, item.Value); }
                    catch { /* تجاهل الباراميترات غير الموجودة بالتقرير */ }
                }

                crystalReportViewer1.ReportSource = RepDoc;
                crystalReportViewer1.Zoom(115);
                crystalReportViewer1.BackColor = Color.White;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorDisplayingReport, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private void dgvDetails_DoubleClick(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                string id = dgvDetails.CurrentRow.Cells["id"].Value.ToString();
                var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == id);
                if (bill != null)
                {
                    printSaleBill(bill);
                }
            }
        }
    }
}