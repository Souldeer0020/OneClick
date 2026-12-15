using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickData.Extentions;
using OneClickPOS.Data;
using OneClickPOS.FrmReports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Customrs
{
    public partial class frmConsolidatedClientStatement : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        ClientsBusiness bus;

        public frmConsolidatedClientStatement()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            bus = new ClientsBusiness(uow);

            #region Load DropDowns
            cmbLang.SelectedIndex = 0;
            LoadBranches();

            #endregion
        }

        #region Events

        private void frmConsolidatedClientStatement_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", "كشف حساب عميل مجمع", "عرض", "عرض كشف حساب عميل مجمع", null, null, null);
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

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string clientId = (string)cmbClient.SelectedValue;
            if (clientId != null)
            {
                DateTime? startDate = cbFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
                DateTime? endDate = cbToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date.AddDays(1) : null;

                BeforPrint(clientId, startDate, endDate);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectClientName);
            }
        }

        #endregion

        #region Methods

        public void BeforPrint(string ClientId, DateTime? startDate, DateTime? endDate)
        {
            string lang = cmbLang.SelectedIndex == 0 ? "ar" : "en";

            var data = bus.GetClientStatementSummary(ClientId, startDate, endDate, lang);

            Dictionary<string, object> pairs = new Dictionary<string, object>();

            pairs.Add("CompanyName", data.CompanyName);
            pairs.Add("BranchAddress", data.BranchAddress);
            pairs.Add("BranchMobile", data.BranchMobile);

            pairs.Add("ClientName", data.ClientName);
            pairs.Add("ClientCode", data.ClientCode);
            pairs.Add("ClientAddress", data.ClientAddress);
            pairs.Add("ClientPhone", data.ClientPhone);

            pairs.Add("StartDate", data.StartDate);
            pairs.Add("EndDate", data.EndDate);

            pairs.Add("totalDepits", data.TotalDepits.showThousandSeperatorToStr());
            pairs.Add("TotalCredits", data.TotalCredits.showThousandSeperatorToStr());
            pairs.Add("TotalBalnce", data.TotalBalance.showThousandSeperatorToStr());

            pairs.Add("TotalSales", data.TotalSales);
            pairs.Add("TotalRefundedSales", data.TotalRefundedSales);
            pairs.Add("NetSales", data.NetSales);

            string reportName = "ConsolidatedClientStatement.rpt";
            string reportTitle = "كشف حساب عميل";

            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "ConsolidatedClientStatement_EN.rpt";
                reportTitle = "Customer Account Statement";
            }

            PrepareReport.ViewReport(null, reportName, reportTitle, pairs, data.Rows.ToArray());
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

        private void LoadClientsForSelectedBranch()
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
                LoadClientsForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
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
