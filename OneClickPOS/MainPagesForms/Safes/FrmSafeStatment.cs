using CrystalDecisions.CrystalReports.Engine;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.IO;
using System;

namespace OneClickPOS.Safes
{
    public partial class FrmSafeStatment : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string MoneySafeId = null;

        public FrmSafeStatment()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            cmbSafe.DisplayMember = "Name";
            cmbSafe.ValueMember = "Id";
            cmbSafe.DataSource = dropDownBusiness.LoadMoneySafes();

            #endregion

            dtpFrom.Value = dtpTo.Value = DateTime.Now;
        }

        #region Buttons

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbSafe.SelectedValue != null)
            {
                MoneySafeId = (string)cmbSafe.SelectedValue;
                if (MoneySafeId != null)
                {
                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value.Date.AddDays(1) : null;

                    BeforPrint(start, end);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cmbSafe.SelectedValue != null)
            {
                print();
            }
        }

        #endregion

        #region Methods

        public void BeforPrint(DateTime? startDate, DateTime? endDate, bool? Print = false)
        {
            var lang = POSLanguageHelper.IsEnglish ? "en" : "ar";

            string reportName = lang == "en" ? "SafeStatement_EN.rpt" : "SafeStatement.rpt";

            var moneySafeBusiness = CreateMoneySafesBusiness();
            var data = moneySafeBusiness.GetSafeStatement(MoneySafeId, startDate, endDate, lang);

            string path = Directory.GetCurrentDirectory() + "/rpt/";
            ReportDocument RepDoc = new ReportDocument();

            RepDoc.Load(path + reportName);

            // ✅ الداتا جاية جاهزة من Business
            RepDoc.SetDataSource(data.Rows);

            RepDoc.SetParameterValue("CompanyName", data.CompanyName);
            RepDoc.SetParameterValue("ImageUrl", data.ImageUrl ?? "");
            RepDoc.SetParameterValue("BranchAddress", data.BranchAddress);
            RepDoc.SetParameterValue("BranchMobile", data.BranchMobile);

            RepDoc.SetParameterValue("MoneySafeName", data.SafeName);

            RepDoc.SetParameterValue("StartDate", data.StartDate);
            RepDoc.SetParameterValue("EndDate", data.EndDate);

            RepDoc.SetParameterValue("totalDepits", d.formatdecimals(data.TotalDepits));
            RepDoc.SetParameterValue("TotalCredits", d.formatdecimals(data.TotalCredits));
            RepDoc.SetParameterValue("TotalBalnce", d.formatdecimals(data.FinalBalance));

            CRSafeStatment.ReportSource = RepDoc;
            CRSafeStatment.Refresh();

            if (Print == true)
            {
                string printername = Program.Machine.Reciept_Printer_Name;

                if (!string.IsNullOrEmpty(printername))
                {
                    try
                    {
                        var p = new System.Drawing.Printing.PrinterSettings
                        {
                            PrinterName = printername,
                            Copies = 1
                        };

                        var ps = new System.Drawing.Printing.PageSettings
                        {
                            PrinterSettings = p
                        };

                        RepDoc.PrintToPrinter(p, ps, false);
                    }
                    catch { }
                }
            }
        }

        public void print()
        {
            if (cmbSafe.SelectedValue != null)
            {
                MoneySafeId = (string)cmbSafe.SelectedValue;
                if (MoneySafeId != null)
                {
                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value.Date.AddDays(1) : null;

                    BeforPrint(start, end, true);
                }
            }
        }

        private void frmClientStatment_Click(object sender, EventArgs e)
        {
            if (Program.Machine != null && Program.Machine.Reciept_Printer_Name != null && Program.Machine.Reciept_Printer_Name != "")
            {
                System.Drawing.Printing.PrinterSettings p = new System.Drawing.Printing.PrinterSettings();
                p.PrinterName = Program.Machine.Reciept_Printer_Name;
                p.Copies = 1;
                System.Drawing.Printing.PageSettings ps = new System.Drawing.Printing.PageSettings()
                {
                    PrinterSettings = p
                };

            }
        }

        private MoneySafesBusiness CreateMoneySafesBusiness()
        {
            return new MoneySafesBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

        private void FrmSafeStatment_Load(object sender, EventArgs e)
        {

        }
    }
}
