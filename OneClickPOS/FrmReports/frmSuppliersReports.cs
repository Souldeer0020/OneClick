using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmSuppliersReports : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        VendorBusiness vendorBusiness;

        public frmSuppliersReports()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);
            vendorBusiness = new VendorBusiness(uow);

            cmbLang.SelectedIndex = 0;
        }

        private void frmSuppliersReports_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", "تقرير الموردين", "عرض", "عرض تقرير الموردين", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var sm = new VendorSM();

            if (chfrom.Checked)
                sm.FromNum = (int)numericUpDownfrom.Value;

            if (chTo.Checked)
                sm.ToNum = (int)numericUpDownto.Value;

            var data = vendorBusiness.GetSuppliersReport(sm); 

            string reportName = "Suppliers_AR.rpt";
            string reportTitle = "تقرير الموردين";

            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "Suppliers_EN.rpt";
                reportTitle = "Suppliers Report";
            }

            var pairs = new Dictionary<string, object>();

            pairs.Add("CompanyName", data.CompanyName);
            pairs.Add("BranchAddress", data.BranchAddress);
            pairs.Add("BranchMobile", data.BranchMobile);

            PrepareReport.ViewReport(
                null,
                reportName,
                reportTitle,
                pairs,
                data.Rows.ToArray()
            );
        }
    }
}
