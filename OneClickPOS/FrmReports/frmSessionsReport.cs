using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;

namespace OneClickPOS.FrmReports 
{
    public partial class frmSessionsReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        
        public frmSessionsReport()
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmpCasher.DisplayMember = "Name";
            cmpCasher.ValueMember = "Id";
            cmpCasher.DataSource = dropDownBusiness.LoadUsers();

            cmpBranch.DisplayMember = "Name";
            cmpBranch.ValueMember = "Id";
            cmpBranch.DataSource = dropDownBusiness.LoadBranches();

            cmbLang.SelectedIndex = 0;

            #endregion

        }

        #region Buttons    

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int langIndex = cmbLang.SelectedIndex;
            string userId = chNameCasher.Checked ? cmpCasher.SelectedValue?.ToString() : null;
            int? branchId = chBranch.Checked && cmpBranch.SelectedValue != null ? Convert.ToInt32(cmpBranch.SelectedValue) :(int?) null;
          
            DateNumberSM sm = new DateNumberSM
             {
                 FromDate = chFromDate.Checked ? dateTimePickerFrom.Value : (DateTime?)null,

                 ToDate = chToDate.Checked ? dateTimePickerTo.Value : (DateTime?)null,

                 FromNum = chfrom.Checked ? (int?)numericUpDownfrom.Value : null,

                 ToNum = chTo.Checked ? (int?)numericUpDownto.Value : null,
             };

            var data = new SessionBusiness(uow)
                .GetSessionReport(sm, userId, langIndex, branchId);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                data.Pairs,
                null
            );
        }

        #endregion

    }
}
