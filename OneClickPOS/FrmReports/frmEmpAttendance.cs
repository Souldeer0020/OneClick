using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmpAttendance : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmpAttendance()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            cmpCasher.DisplayMember = "Name";
            cmpCasher.ValueMember = "Id";
            cmpCasher.DataSource = dropDownBusiness.LoadUsers();
            cmbLang.SelectedIndex = 0;

            #endregion

        }

        private void frmEmpAttendance_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_attendance", "تقرير الحضور والأنصراف", "عرض", "عرض تقرير الحضور والأنصراف", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;

            string empId = chNameEmployees.Checked ? cmbEmployees.SelectedValue?.ToString() : null;
            string userId = chCahser.Checked ? cmpCasher.SelectedValue?.ToString() : null;

            var data = new EmployeesBusiness(uow)
                .GetEmployeeAttendanceReport(fromDate, toDate, empId, userId, cmbLang.SelectedIndex);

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
