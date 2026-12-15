using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;

namespace OneClickPOS.FrmReports
{
    public partial class frmTransfer_Store : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmTransfer_Store()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbLang.SelectedIndex = 0;
            cmbTransfer.DisplayMember = "Name";
            cmbTransfer.ValueMember = "Id";
            cmbTransfer.DataSource = dropDownBusiness.LoadStockTransferNo();

            #endregion
        }

        private void frmTransfer_Store_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tble_stock_transfers", "تقرير التحويل المخزني", "عرض", "عرض تقرير التحويل المخزني", null, null, null);
        }

        #region Methods

        private StoreBusiness CreateStoreBusiness()
        {
            return new StoreBusiness(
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

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = chFromDate.Checked
        ? (DateTime?)dateTimePickerFrom.Value.Date
        : null;

            DateTime? toDate = chToDate.Checked
                ? (DateTime?)dateTimePickerTo.Value.Date
                : null;

            string transferId = chNumTrans.Checked
                ? cmbTransfer.SelectedValue?.ToString()
                : null;

            var bus = CreateStoreBusiness();

            var data = bus.GetTransferStoreReport(
                    fromDate,
                    toDate,
                    transferId,
                    cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                new Dictionary<string, object>(),
                null
            );
        }

        #endregion
        
    }
}
