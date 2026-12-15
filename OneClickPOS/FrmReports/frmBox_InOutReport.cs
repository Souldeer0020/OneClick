using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.SearchModel;
using OneClickData.Models;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.FrmReports
{
    public partial class frmBox_InOutReport : Form
    {
        private UnitOfWork uow;
        BoxInOutBusiness boxInOutBusiness;
        ImportantFunctions d;
        public frmBox_InOutReport()
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            boxInOutBusiness = new BoxInOutBusiness(uow);
            d = new ImportantFunctions(uow);
            InitializeComponent();
            cmbLang.SelectedIndex = 0;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            var sm = new DateNumberSM();

            if (chfrom.Checked)
                sm.FromNum = (int)numericUpDownfrom.Value;

            if (chTo.Checked)
                sm.ToNum = (int)numericUpDownto.Value;

            if (chFromDate.Checked)
                sm.FromDate = dateTimePickerFrom.Value;

            if (chToDate.Checked)
                sm.ToDate = dateTimePickerTo.Value;
          
            var data = new BoxInOutBusiness(uow)
                .GetBoxInOutReport(sm, cmbLang.SelectedIndex);
    

            PrepareReport.ViewReport(data.Query, /*RecieptPrinter,*/ data.ReportName, data.ReportTitle, data.Pairs, null);
        }
        
    }
}
