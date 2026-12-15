using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmComponentReport : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        ComponentBusiness componentBusiness;

        public frmComponentReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);
            componentBusiness = new ComponentBusiness(uow);

            cmbLang.SelectedIndex = 0;
        }

        private void frmComponentReport_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_component", "تقرير الخامات", "عرض", "عرض تقرير الخامات", null, null, null);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            int? fromNo = chfrom.Checked ? (int?)numericUpDownfrom.Value : null;
            int? toNo = chTo.Checked ? (int?)numericUpDownto.Value : null;

            var data = componentBusiness.GetComponentReport(
                fromNo,
                toNo,
                cmbLang.SelectedIndex
            );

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
