using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmployeeConsumptions : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmployeeConsumptions()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadEmployessAsync();

            cmpCasher.DisplayMember = "Name";
            cmpCasher.ValueMember = "Id";
            cmpCasher.DataSource = dropDownBusiness.LoadUsers();

            #endregion

            cmbLang.SelectedIndex = 0;
        }

        private void frmEmployeeConsumptions_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees_consumptions", "تقرير استهلاك الموظفين", "عرض", "عرض تقرير استهلاك الموظفين", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;

            string empId = chNameClient.Checked ? cmbClient.SelectedValue?.ToString() : null;
            string casherId = chCahser.Checked ? cmpCasher.SelectedValue?.ToString() : null;

            var data = new EmployeesBusiness(uow)
                .GetEmployeeConsumptionsReport(fromDate, toDate, empId, casherId, cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                new Dictionary<string, object>(),
                null
            );
        }
    }
}
