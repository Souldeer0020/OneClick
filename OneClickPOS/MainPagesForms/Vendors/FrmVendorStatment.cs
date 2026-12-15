using CrystalDecisions.CrystalReports.Engine;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System.IO;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Vendors
{
    public partial class FrmVendorStatment : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        string VendorId = null;

        public FrmVendorStatment()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            d = new ImportantFunctions(uow);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

        }

        #region Events

        private void FrmVendorStatment_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", "كشف حساب مورد", "عرض", "عرض كشف حساب مورد", null, null, null);
        }

        private void FrmVendorStatment_Click(object sender, EventArgs e)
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

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var frm = new Customrs.frmAllClients(false);
            frm.ShowDialog();
            if (frm.selectedId != null)
            {
                cmbSupplier.SelectedValue = frm.selectedId;
                frm.selectedId = null;
                frm.Dispose();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedValue != null)
            {
                VendorId = (string)cmbSupplier.SelectedValue;
                if (VendorId != null)
                {

                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value.Date : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value.Date.AddDays(1) : null;
                    BeforPrint(start, end);
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedValue != null)
            {
                print();
            }
        }

        #endregion

        #region Methods

        public void BeforPrint(DateTime? startDate, DateTime? endDate, bool? Print = false)
        {
            string reportName = POSLanguageHelper.IsEnglish ? "CRVendorStatement-EN.rpt" : "CRVendorStatement.rpt";

            var vendorBusiness = CreateVendorBusiness();
            var data = vendorBusiness.GetVendorStatement(VendorId, startDate, endDate);

            string path = Directory.GetCurrentDirectory() + "/rpt/";
            ReportDocument RepDoc = new ReportDocument();

            RepDoc.Load(path + reportName);
            RepDoc.SetDataSource(data.Rows);

            RepDoc.SetParameterValue("CompanyName", data.CompanyName);
            RepDoc.SetParameterValue("BranchAddress", data.BranchAddress);
            RepDoc.SetParameterValue("BranchMobile", data.BranchMobile);
            RepDoc.SetParameterValue("ClientName", data.ClientName);
            RepDoc.SetParameterValue("ClientPhone", data.ClientPhone);
            RepDoc.SetParameterValue("ClientAddress", data.ClientAddress);
            RepDoc.SetParameterValue("ClientCode", data.ClientCode);
            RepDoc.SetParameterValue("BillDate", data.BillDate);
            RepDoc.SetParameterValue("ImageUrl", data.ImageUrl);

            RepDoc.SetParameterValue("totalDepits", d.formatdecimals(data.TotalDebits));
            RepDoc.SetParameterValue("TotalCredits", d.formatdecimals(data.TotalCredits));
            RepDoc.SetParameterValue("totalBalnce", d.formatdecimals(data.Balance));

            CRClientStatement.ReportSource = RepDoc;
            CRClientStatement.Refresh();

            if (Print == true)
            {
                var printername = Program.Machine.Reciept_Printer_Name;

                if (!string.IsNullOrEmpty(printername))
                {
                    var p = new System.Drawing.Printing.PrinterSettings { PrinterName = printername, Copies = 1 };
                    var ps = new System.Drawing.Printing.PageSettings { PrinterSettings = p };

                    RepDoc.PrintToPrinter(p, ps, false);
                }
            }
        }

        public void print()
        {
            if (cmbSupplier.SelectedValue != null)
            {
                VendorId = (string)cmbSupplier.SelectedValue;
                if (VendorId != null)
                {
                    DateTime? start = CBDateFrom.Checked ? (DateTime?)dtpFrom.Value : null;
                    DateTime? end = CBDateTo.Checked ? (DateTime?)dtpTo.Value : null;
                    BeforPrint(start, end, true);
                }
            }
        }

        private void InitializeDropDowns()
        {
            cmbSupplier.DisplayMember = "Name";
            cmbSupplier.ValueMember = "Id";
            cmbSupplier.DataSource = dropDownBusiness.LoadAllVendors();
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadSuppliersForSelectedBranch()
        {
            if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                var suppliersList = dropDownBusiness.LoadAllSupplier(branchId)?.ToList();

                if (suppliersList != null && suppliersList.Any())
                {
                    cmbSupplier.DisplayMember = "Name";
                    cmbSupplier.ValueMember = "Id";
                    cmbSupplier.DataSource = suppliersList;
                    cmbSupplier.SelectedIndex = 0;
                }
                else
                {
                    cmbSupplier.DataSource = null;
                    cmbSupplier.SelectedIndex = -1;
                }
            }
            else
            {
                cmbSupplier.DataSource = null;
                cmbSupplier.SelectedIndex = 0;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadSuppliersForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private VendorBusiness CreateVendorBusiness()
        {
            return new VendorBusiness(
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

        private void CRClientStatement_Load(object sender, EventArgs e)
        {

        }
    }
}