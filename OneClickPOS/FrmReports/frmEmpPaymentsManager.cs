using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System.Collections.Generic;
using System.Windows.Forms;
using System;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmpPaymentsManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmpPaymentsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadAllClients();


            cmpCasher.DisplayMember = "Name";
            cmpCasher.ValueMember = "Id";
            cmpCasher.DataSource = dropDownBusiness.LoadUsers();

            #endregion

            cmbLang.SelectedIndex = 0;
        }

        private void frmEmpPaymentsManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees_payments", "تقرير سداد موظف", "عرض", "عرض سجل رصيد الصنف", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;

            string empId = chNameClient.Checked ? cmbClient.SelectedValue?.ToString() : null;
            string userId = chCahser.Checked ? cmpCasher.SelectedValue?.ToString() : null;

            var data = new EmployeesBusiness(uow)
                .GetEmployeesPaymentsReport(fromDate, toDate, empId, userId, cmbLang.SelectedIndex);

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
