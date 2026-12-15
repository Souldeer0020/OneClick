using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Vendors
{
    public partial class FrmConsolidatedVendorStatement : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        public FrmConsolidatedVendorStatement()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            LoadBranches();
            cmbLang.SelectedIndex = 0;
            #endregion
        }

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

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string clientId = (string)cmbSupplier.SelectedValue;
            if (clientId != null)
            {
                DateTime? startDate = cbFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
                DateTime? endDate = cbToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date.AddDays(1) : null;

                BeforPrint(clientId, startDate, endDate);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectCustomerName);
            }
        }

        public void BeforPrint(string VendorId, DateTime? startDate, DateTime? endDate)
        {
            var vendorBusiness = CreateVendorBusiness();

            var data = vendorBusiness.GetVendorReport(VendorId, startDate, endDate);

            Dictionary<string, object> pairs = new Dictionary<string, object>();

            pairs.Add("CompanyName", data.CompanyName);
            pairs.Add("BranchAddress", data.BranchAddress);
            pairs.Add("BranchMobile", data.BranchMobile);
            pairs.Add("ClientName", data.ClientName);
            pairs.Add("ClientCode", data.ClientNo);

            pairs.Add("StartDate", data.StartDate);
            pairs.Add("EndDate", data.EndDate);

            pairs.Add("totalDepits", data.TotalDebits.showThousandSeperatorToStr());
            pairs.Add("TotalCredits", data.TotalCredits.showThousandSeperatorToStr());
            pairs.Add("TotalBalnce", data.Balance.showThousandSeperatorToStr());

            string reportName = "ConsolidatedVendorStatement.rpt";
            string reportTitle = "كشف حساب مورد";
          
            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "ConsolidatedVendorStatement_EN.rpt";
                reportTitle = "Supplier Statement Accounts";
            }

            PrepareReport.ViewReport(null, reportName, reportTitle, pairs, data.Rows.ToArray());
        }

        #endregion

        #region Methods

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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranches, ex.Message));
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

        private void FrmConsolidatedVendorStatement_Load(object sender, EventArgs e)
        {

        }

        private void cbToDate_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
