using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmClientPaymentsReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmClientPaymentsReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbClient.DisplayMember = "Name";
            cmbClient.ValueMember = "Id";
            cmbClient.DataSource = dropDownBusiness.LoadAllClients();

            #endregion

            cmbLang.SelectedIndex = 0;
        }

        private void frmClientPaymentsReport_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_client_payments", "تقرير سداد العملاء", "عرض", "عرض تقرير سداد العملاء", null, null, null);
        }

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var sm = new PaymentCustomersSM();

            if (chfrom.Checked)
                sm.FromNum = (int)numericUpDownfrom.Value;

            if (chTo.Checked)
                sm.ToNum = (int)numericUpDownto.Value;

            if (chFromDate.Checked)
                sm.FromDate = dateTimePickerFrom.Value;

            if (chToDate.Checked)
                sm.ToDate = dateTimePickerTo.Value;

            if (chNameClient.Checked)
                sm.ClientId = cmbClient.SelectedValue?.ToString();

            var data = new ClientsBusiness(uow).GetClientPaymentsReport(sm);

            string reportName = "ClientPaymentsReport_AR.rpt";
            string reportTitle = "تقرير سداد";

            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "ClientPaymentsReport_EN.rpt";
                reportTitle = "Payment Report";
            }


            PrepareReport.ViewReport(
                null,
                reportName,
                reportTitle,
                null,
                data.Rows.ToArray()
            );
        }

        #endregion
        
    }
}
