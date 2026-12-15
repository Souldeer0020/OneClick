using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmEmpPrizesPunishments : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmEmpPrizesPunishments()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbLang.SelectedIndex = 0;

            #region Load DropDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            cmpCasher.DisplayMember = "Name";
            cmpCasher.ValueMember = "Id";
            cmpCasher.DataSource = dropDownBusiness.LoadUsers();

            #endregion
        }

        private void frmEmpPrizesPunishments_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_prizes_punishments", "تقرير الحوافز والجزاءات", "عرض", "عرض تقرير الحوافز والجزاءات", null, null, null);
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
                .GetPrizesPunishmentsReport(fromNo, toNo, fromDate, toDate, empId, userId, cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                data.Pairs,
                null
            );
        }
    }
}
