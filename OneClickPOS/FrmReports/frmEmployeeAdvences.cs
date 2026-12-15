using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmployeeAdvences : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmployeeAdvences()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmpEmployee.DisplayMember = "Name";
            cmpEmployee.ValueMember = "Id";
            cmpEmployee.DataSource = dropDownBusiness.LoadEmployessAsync();

            #endregion

            cmbLang.SelectedIndex = 0;
        }

        private void frmEmployeeAdvences_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employee_advences", "تقرير سلف الموظفين", "عرض", "عرض تقرير سلف الموظفين", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = chFromDate.Checked ? (DateTime?)dateTimePickerFrom.Value.Date : null;
            DateTime? toDate = chToDate.Checked ? (DateTime?)dateTimePickerTo.Value.Date : null;
            string empId = chEmployee.Checked ? cmpEmployee.SelectedValue?.ToString() : null;

            var data = new EmployeesBusiness(uow)
                .GetEmployeeAdvancesReport(fromDate, toDate, empId, cmbLang.SelectedIndex);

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
