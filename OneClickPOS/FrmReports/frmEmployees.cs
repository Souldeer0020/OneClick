using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmployees : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmployees()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbLang.SelectedIndex = 0;

            #region Load DrowDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            #endregion

        }

        private void frmEmployees_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees", "تقرير الموظفين", "عرض", "عرض تقرير الموظفين", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int? fromNo = chfrom.Checked ? (int?)numericUpDownfrom.Value : null;
            int? toNo = chTo.Checked ? (int?)numericUpDownto.Value : null;
            string empId = chNameEmployees.Checked ? cmbEmployees.SelectedValue?.ToString() : null;

            var data = new EmployeesBusiness(uow)
                .GetEmployeesReport(fromNo, toNo, empId, cmbLang.SelectedIndex);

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
