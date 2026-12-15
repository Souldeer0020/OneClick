using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;

namespace OneClickPOS.FrmReports
{
    public partial class frmClientReports : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        ClientsBusiness clientsBusiness;

        public frmClientReports()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);
            clientsBusiness = new ClientsBusiness(uow);

            cmbLang.SelectedIndex = 0;
        }

        private void frmClientReports_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_clients", "تقرير العملاء", "عرض", "عرض تقرير العملاء", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var sm = new ClientSM();

            if (chfrom.Checked)
                sm.FromNum = (int)numericUpDownfrom.Value;

            if (chTo.Checked)
                sm.ToNum = (int)numericUpDownto.Value;

            var data = clientsBusiness.GetClientsReport(sm); 

            string reportName = "Client_AR.rpt";
            string reportTitle = "تقرير العملاء";

            if (cmbLang.SelectedIndex == 1)
            {
                reportName = "Client_EN.rpt";
                reportTitle = "Clients Report";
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
