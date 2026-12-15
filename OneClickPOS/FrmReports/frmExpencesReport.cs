using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using System;

namespace OneClickPOS.FrmReports
{
    public partial class frmExpencesReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        public frmExpencesReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);

            #region Load DropDowns
            
            cmbLang.SelectedIndex = 0;
            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadExpensesSide();

            #endregion
        }

        #region Methods

        private ExpensesBusiness CreateExpensesBusiness()
        {
            return new ExpensesBusiness(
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
            int? fromNo = chfrom.Checked ? (int?)numericUpDownfrom.Value : null;
            int? toNo = chTo.Checked ? (int?)numericUpDownto.Value : null;
            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;
            string sideId = chNameClient.Checked ? cmbClient.SelectedValue?.ToString() : null;

            var data = CreateExpensesBusiness().GetExpencesReport(fromNo, toNo, fromDate, toDate, sideId, cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                new Dictionary<string, object>(),
                null);
        }

        #endregion

    }
}
