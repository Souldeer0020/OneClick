using CrystalDecisions.CrystalReports.Engine;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System.Linq;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Customrs
{
    public partial class frmCustomerStatment : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        string ClientId = null;

        public frmCustomerStatment()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(uow.CS);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

        }

        #region Events

        private void frmCustomerStatment_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", "كشف حساب عميل", "عرض", "عرض كشف حساب عميل", null, null, null);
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

        #endregion

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var frm = new frmAllClients(true);
            frm.ShowDialog();
            if (frm.selectedId != null)
            {
                cmbClient.SelectedValue = frm.selectedId;
                frm.selectedId = null;
                frm.Dispose();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedValue != null)
            {
                ClientId = (string)cmbClient.SelectedValue;
                if (ClientId != null)
                {

                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value.Date.AddDays(1) : null;
                    BeforPrint(start, end);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedValue != null)
            {
                print();
            }
        }

        #endregion

        #region Methods

        public void print()
        {
            if (cmbClient.SelectedValue != null)
            {
                ClientId = (string)cmbClient.SelectedValue;
                if (ClientId != null)
                {
                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value : null;
                    BeforPrint(start, end, true);
                }
            }
        }

        public void BeforPrint(DateTime? startDate, DateTime? endDate, bool? Print = false)
        {
            string reportName = "ClientStatement.rpt";

            var bus = CreateClientsBusiness();

            string lang = "ar";
         
            if (POSLanguageHelper.IsEnglish)
            {
                lang = "en";
                reportName = "ClientStatement_EN.rpt";
            }

            var data = bus.GetClientStatement(ClientId, startDate, endDate, lang);

            string path = Directory.GetCurrentDirectory() + "/rpt/";
            ReportDocument RepDoc = new ReportDocument();

            RepDoc.Load(path + reportName);

            RepDoc.SetDataSource(data.Rows);

            RepDoc.SetParameterValue("CompanyName", data.CompanyName);
            RepDoc.SetParameterValue("BranchAddress", data.BranchAddress);
            RepDoc.SetParameterValue("BranchMobile", data.BranchMobile);

            RepDoc.SetParameterValue("ClientName", data.ClientName);
            RepDoc.SetParameterValue("ClientCode", data.ClientCode);
            RepDoc.SetParameterValue("ClientAddress", data.ClientAddress);
            RepDoc.SetParameterValue("ClientPhone", data.ClientPhone);

            RepDoc.SetParameterValue("StartDate", data.StartDate);
            RepDoc.SetParameterValue("EndDate", data.EndDate);

            RepDoc.SetParameterValue("ImageUrl", data.ImageUrl);

            RepDoc.SetParameterValue("totalDepits", d.formatdecimals(data.TotalDepits));
            RepDoc.SetParameterValue("TotalCredits", d.formatdecimals(data.TotalCredits));
            RepDoc.SetParameterValue("TotalBalnce", d.formatdecimals(data.Balance));

            RepDoc.SetParameterValue("TotalSales", data.TotalSales);
            RepDoc.SetParameterValue("TotalRefundedSales", data.TotalRefundedSales);
            RepDoc.SetParameterValue("NetSales", data.NetSales);

            CRClientStatement.ReportSource = RepDoc;
            CRClientStatement.Refresh();

            if (Print == true)
            {
                var printername = Program.Machine.Reciept_Printer_Name;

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
                    catch (Exception ex)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
                    }
                }
            }
        }

        private void InitializeDropDowns()
        {
            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadAllClients();
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);
                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranches, ex.Message));
            }
        }

        private void LoadCustomersForSelectedBranch()
        {
            if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                var clientsList = dropDownBusiness.LoadAllClients(branchId)?.ToList();

                if (clientsList != null && clientsList.Any())
                {
                    cmbClient.DisplayMember = "Name";
                    cmbClient.ValueMember = "Id";
                    cmbClient.DataSource = clientsList;
                    cmbClient.SelectedIndex = 0;
                }
                else
                {
                    cmbClient.DataSource = null;
                    cmbClient.SelectedIndex = -1;
                }
            }
            else
            {
                cmbClient.DataSource = null;
                cmbClient.SelectedIndex = 0;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadCustomersForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private ClientsBusiness CreateClientsBusiness()
        {
            return new ClientsBusiness(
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

        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion

    }
}
