using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmSuppliersPaymentsReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        VendorBusiness vendorBusiness;
        ImportantFunctions d;

        public frmSuppliersPaymentsReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            vendorBusiness = new VendorBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbSuppliers.DisplayMember = "Name";
            cmbSuppliers.ValueMember = "Id";
            cmbSuppliers.DataSource = dropDownBusiness.LoadAllSupplier();

            #endregion
            
            cmbLang.SelectedIndex = 0;
        }

        private void frmSuppliersPaymentsReport_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_client_payments", "تقرير سداد الموردين", "عرض", "عرض تقرير سداد الموردين", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var sm = new SuppliersPaymentsSM();

            if (chfrom.Checked)
                sm.FromNo = (int)numericUpDownfrom.Value;

            if (chTo.Checked)
                sm.ToNo = (int)numericUpDownto.Value;

            if (chFromDate.Checked)
                sm.FromDate = dateTimePickerFrom.Value;

            if (chToDate.Checked)
                sm.ToDate = dateTimePickerTo.Value;

            if (chNameSuppliers.Checked)
                sm.SupplierId = cmbSuppliers.SelectedValue?.ToString();

            var data = vendorBusiness.GetSuppliersPaymentsReport(sm);

            string reportName = "SuppliersPaymentsReport_AR.rpt";
            string reportTitle = "تقرير سداد الموردين";

            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "SuppliersPaymentsReport_EN.rpt";
                reportTitle = "payment Suppliers Report";
            }

            var pairs = new Dictionary<string, object>();

            pairs.Add("CompanyName", data.CompanyName);
            pairs.Add("BranchAddress", data.BranchAddress);
            pairs.Add("BranchMobile", data.BranchMobile);

            pairs.Add("TotalPaid", data.TotalPaid);
            pairs.Add("TotalReceived", data.TotalReceived);

            PrepareReport.ViewReport(null, reportName, reportTitle, pairs, data.Rows.ToArray());
        }
    }
}
