using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickData.Extentions;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Sessions
{
    public partial class frmSessionDetails : Form
    {
        private UnitOfWork uow;
        SessionBusiness sessionbus;
        ImportantFunctions d;

        string sessionId = null;
        int langIndex = 0;
        DataTable data = null;

        public frmSessionDetails(string sessionId = null)
        {
            InitializeComponent();
            langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            d = new ImportantFunctions(uow);

            if (sessionId == null)
            {
                this.sessionId = Program.Session_Id;

            }
            else
            {
                this.sessionId = sessionId;
            }

            dgDetails.CellFormatting += dgDetails_CellFormatting;
        }

        private async void frmSessionDetails_Load(object sender, EventArgs e)
        {
            await ShowData();

            var sessionNo = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == sessionId)?.No;
            d.InsertIntoLog("tbl_casher_sessions", "تفاصيل الوردية", "عرض تفاصيل الوردية", "عرض تفاصيل الوردية رقم" + " : " + sessionNo, null, null, Program.Session_Id);
        }

        #region Methods

        private async Task ShowData()
        {
            var bus = CreateSessionBusiness();

            var data = await bus.GetSessionDetails(sessionId);

            if (data == null)
                return;

            // ================= SUMMARY =================

            lblAllSales.Text = data.SaleFinalTotals.removeZerosToStr();
            lblPaidCAsh.Text = data.PaidCAsh;
            lblPaidVisa.Text = data.PaidVis;
            lblAgel.Text = data.SaleRestTotals.removeZerosToStr();

            lblAllRefundSales.Text = data.SalesRefundFinalTotals.removeZerosToStr();
            lblRefundSales.Text = data.SalesRefundPaidTotals.removeZerosToStr();
            lblAgelRefund.Text = data.SalesRefundRestTotals.removeZerosToStr();

            lblPurchases.Text = data.PurchasesPaidTotals.removeZerosToStr();
            lblTotalPurchases.Text = data.PurchasesFinalTotals.removeZerosToStr();

            lblRefundPurchaes.Text = data.PurchasesRefundFinalTotals.removeZerosToStr();
            lblTotalRefundPurchases.Text = data.PurchasesRefundPaidTotals.removeZerosToStr();

            lblClientPayments.Text = data.ClientRecieveTotal.removeZerosToStr();
            lblVenorPayments.Text = data.ClientPaidTotal.removeZerosToStr();

            lblTotalExpences.Text = data.ExpencesTotal.removeZerosToStr();

            lblBoxIn.Text = data.BoxInTotal.removeZerosToStr();
            lblBoxOut.Text = data.BoxOutTotal.removeZerosToStr();

            lblActualValSession.Text = data.ExpectedBalance.removeZerosToStr();
            lblActualValCashier.Text = data.ActualBalance.removeZerosToStr();
            lblTakenAmount.Text = data.TakenAmount.removeZerosToStr();
            lblSessionFinal.Text = data.SessionFinal.removeZerosToStr();

            // ================= TEMP VALUES =================

            lblDiscountBills.Text = data.Discounts.removeZerosToStr();
            lblPaidBank.Text = data.PaidBank.removeZerosToStr();
            lblTotalPurchasesVISA.Text = "0";
            lblTotalRefundVisa.Text = data.RefundSalesVisa.removeZerosToStr();

            // ================= GRID =================

            var gridData = bus.GetSessionDetailsRows(sessionId);

            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = gridData;

            foreach (DataGridViewColumn col in dgDetails.Columns)
            {
                if (col.Name == "Final"
                    || col.Name == "Creditor"
                    || col.Name == "Depitor"
                    || col.Name == "Balance")
                {
                    col.DefaultCellStyle.Format = "0.####";
                }
            }

            dgDetails.Refresh();
        }

        private SessionBusiness CreateSessionBusiness()
        {
            return new SessionBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        #endregion

        #region Buttons

        private void btnMoneySafesReport_Click(object sender, EventArgs e)
        {
            try
            {
                if (sessionId != null)
                {
                    var sessionbus = CreateSessionBusiness();

                    var report = sessionbus.GetMoneySafeSessionReport(sessionId, langIndex);

                    if (report == null)
                    {
                        XtraMessageBox.Show(Messages.NoDataToPrint);
                        return;
                    }

                    PrepareReport.ViewReport(
                        null,
                        report.ReportName,
                        report.ReportTitle,
                        report.Pairs,
                        report.DataTable);
                }
            }
            catch (Exception ex) { }
        }

        private async void btnPrintSessionDetails_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return;

            btnPrintSessionDetails.Enabled = false;

            try
            {
                var bus = CreateSessionBusiness();
                var report = await bus.GetPrintAllDetailsReportAsync(sessionId, langIndex);

                PrepareReport.ViewReport(
                    report.Query,
                    report.ReportName,
                    report.ReportTitle,
                    report.Pairs,
                    report.DataTable);
            }
            finally
            {
                btnPrintSessionDetails.Enabled = true;
            }
        }

        #endregion

        #region Events

        private void dgDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string colName = dgDetails.Columns[e.ColumnIndex].DataPropertyName;

            if (colName == "Final"
                || colName == "Creditor"
                || colName == "Depitor"
                || colName == "Balance")
            {
                if (e.Value != null &&
                    decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    e.Value = value.removeZerosToStr();
                    e.FormattingApplied = true;
                }
            }
        }


        #endregion

        private void lblPaidBank_Click(object sender, EventArgs e)
        {

        }
    }
}
