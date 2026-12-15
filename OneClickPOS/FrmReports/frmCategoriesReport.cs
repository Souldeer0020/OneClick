using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmCategoriesREPORT : Form
    {
        private UnitOfWork uow;
        CategoryBusiness categoryBusiness;
        ImportantFunctions d;

        public frmCategoriesREPORT()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            categoryBusiness = new CategoryBusiness(uow);
            d = new ImportantFunctions(uow);

            cmbLang.SelectedIndex = 0;
        }
        
        private void btnPrint_Click(object sender, EventArgs e)
        {
            int? fromNo = chfrom.Checked ? (int?)numericUpDownfrom.Value : null;
            int? toNo = chTo.Checked ? (int?)numericUpDownto.Value : null;

            var data = new CategoryBusiness(uow)
                .GetCategoriesReport(fromNo, toNo, cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                new Dictionary<string, object>(),
                null
            );
        }

        private void frmCategoriesREPORT_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_categories", "تقرير الاقسام", "عرض", "عرض تقرير الاقسام", null, null, null);
        }
    }
}
