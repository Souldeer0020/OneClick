using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmpSalaries : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmpSalaries()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbLang.SelectedIndex = 0;

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();


            cmpCasher.DisplayMember = "Name";
            cmpCasher.ValueMember = "Id";
            cmpCasher.DataSource = dropDownBusiness.LoadUsers();

           
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int? fromNo = chfrom.Checked ? (int?)numericUpDownfrom.Value : null;
            int? toNo = chTo.Checked ? (int?)numericUpDownto.Value : null;

            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;

            string empId = chNameEmployees.Checked ? cmbEmployees.SelectedValue?.ToString() : null;
            string userId = chCahser.Checked ? cmpCasher.SelectedValue?.ToString() : null;
            var data = new EmployeesBusiness(uow)
                .GetSalariesReport(fromNo, toNo, fromDate, toDate, empId, userId, cmbLang.SelectedIndex);
           
            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                new Dictionary<string, object>(),
                null);
        }
    }
}
