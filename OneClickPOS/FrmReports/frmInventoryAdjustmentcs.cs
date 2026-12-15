using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System;

namespace OneClickPOS.FrmReports
{
    public partial class frmInventoryAdjustmentcs : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmInventoryAdjustmentcs()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = dropDownBusiness.LoadBranches();

            #endregion

            cmbLang.SelectedIndex = 0; 
            cmbBranch.SelectedIndex = 0;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            int? fromNo = chfrom.Checked ? (int?)numericUpDownfrom.Value : null;
            int? toNo = chTo.Checked ? (int?)numericUpDownto.Value : null;
            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;
            string storeId = chStore.Checked ? cmbStores.SelectedValue?.ToString() : null;
            string branchId = cmbBranch.SelectedValue?.ToString();

            var data = new InventorySettlementBusiness(uow).GetInventorySettlementReport(fromNo, toNo, fromDate, toDate, branchId ,storeId, cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                new Dictionary<string, object>(),
                null);
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbBranch.SelectedValue == null)
                    return;
                
                if (cmbBranch.SelectedValue is DataRowView)
                    return;
                
                if (!int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                    return;
                
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);
                
                if (stores == null)
                {
                    cmbStores.DataSource = null;
                    return;
                }

                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = stores;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل المخازن\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
