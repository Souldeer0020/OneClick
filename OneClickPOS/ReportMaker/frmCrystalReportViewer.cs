using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Windows.Forms;

namespace OneClickPOS.ReportMaker
{
    public partial class frmCrystalReportViewer : Form
    {
        ReportDocument rpt = null;
        public frmCrystalReportViewer(ReportDocument rpt)
        {
            InitializeComponent();

            this.rpt = rpt;
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmCrystalReportViewer_Load(object sender, EventArgs e)
        {
            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Zoom(100);
            crystalReportViewer1.ShowPrintButton = true;
            crystalReportViewer1.PrintReport();
        }
        

        private void frmCrystalReportViewer_FormClosing(object sender, FormClosingEventArgs e)
        {
            rpt.Close();
            rpt.Dispose();
        }
    }
}
