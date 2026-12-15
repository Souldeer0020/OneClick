using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.Sync;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static OneClickBusiness.Sync.ServerChanges;

namespace OneClickPOS.MainPagesForms
{
    public partial class Casher_Report : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        SessionBusiness sessionbus;
        
        string id = null;
        public Casher_Report(string id)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            sessionbus = new SessionBusiness(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            panel2.BackColor = ImportantFunctions.color;
            label1.ForeColor = ImportantFunctions.foreColor;
            panel6.BackColor = ImportantFunctions.color;
            panel12.BackColor = ImportantFunctions.color;
            panel15.BackColor = ImportantFunctions.color;
            panel18.BackColor = ImportantFunctions.color;
            panel9.BackColor = ImportantFunctions.color;
            panel27.BackColor = ImportantFunctions.color;
            panel21.BackColor = ImportantFunctions.color;
            panel24.BackColor = ImportantFunctions.color;

            this.id = id;
        }

        public class SessionTotals
        {
            public decimal PaidCash { get; set; }
            public decimal PaidVisa { get; set; }
            public int PersonCount { get; set; }
        }

        private async void Casher_Report_Load(object sender, EventArgs e)
        {
            try
            {
                var sessionbus = new SessionBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
                var data = await sessionbus.GetSessionReportExact(id);

                if (data == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ShiftNotFound, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ================= BASIC =================
                lblSessionno.Text = data.SessionNo;
                lblCasherName.Text = data.CasherName;
                lblMachineNo.Text = data.MachineName;
                lblBranchName.Text = data.BranchName;
                lblOpenBalance.Text = data.OpenBalance;

                lblFinalTotal.Text = data.FinalTotal;

                lblStartDate.Text = data.StartDate;
                lblEndDate.Text = data.EndDate;

                lblDiference.Text = data.Diference;
                lblCasherFinalValue.Text = data.CasherFinalValue;

                if (string.IsNullOrWhiteSpace(data.CasherFinalValue))
                {
                    lblCasherFinalValue.Visible = false;
                    label59.Visible = false;
                }

                lblStatus.Text = data.Status;

                btnDone.Enabled = data.Status == Messages.SessionIsOngoing;
                btnReCalc.Enabled = data.Status == Messages.SessionClosed;

                // ================= COLORS =================
                if (string.IsNullOrWhiteSpace(data.Diference))
                {
                    lblDiference.Visible = false;
                    label53.Visible = false;
                }
                else if (decimal.TryParse(data.Diference, out decimal diff))
                {
                    lblDiference.ForeColor =
                        diff > 0 ? Color.Green :
                        diff < 0 ? Color.Red :
                        lblDiference.ForeColor;
                }

                // ================= SALES =================
                lblSaleBillsCount.Text = data.SalesCount.ToString();
                lblSaleBillsTotals.Text = data.SaleFinalTotals.ToString();
                lblSaleBillsPaid.Text = data.SalePaidTotals.ToString();
                lblSaleBillsRest.Text = data.SaleRestTotals.ToString();
                lblSaleBillsTax.Text = data.SaleTaxTotals.ToString();

                // ================= SALES REFUND =================
                lblSalesRefundCount.Text = data.SalesRefundCount.ToString();
                lblSalesRefundTotal.Text = data.SalesRefundFinalTotals.ToString();
                lblSaleRefundBillPAids.Text = data.SalesRefundPaidTotals.ToString();
                lblSalesRefundBillsRest.Text = data.SalesRefundRestTotals.ToString();
                lblSalesRefundTax.Text = data.SalesRefundTaxTotals.ToString();

                // ================= PURCHASES =================
                lblPurchaseBillsCount.Text = data.PurchasesCount.ToString();
                lblPurchasesBillsTotal.Text = data.PurchasesFinalTotals.ToString();
                lblPurchasesPaid.Text = data.PurchasesPaidTotals.ToString();
                lblPurchasesRest.Text = data.PurchasesRestTotals.ToString();
                lblPurchasesTaxTotal.Text = data.PurchasesTaxTotals.ToString();

                // ================= PURCHASES REFUND =================
                lblPurchasesRefundBillsCount.Text = data.PurchasesRefundCount.ToString();
                lblPurchasesRefundTotals.Text = data.PurchasesRefundFinalTotals.ToString();
                lblPurchasesRefundPaid.Text = data.PurchasesRefundPaidTotals.ToString();
                lblPurchasesRefundRest.Text = data.PurchasesRefundRestTotals.ToString();
                lblPurchasesRefundTax.Text = data.PurchasesRefundTaxTotals.ToString();

                // ================= EXPENSES =================
                lblExpencesCount.Text = data.ExpencesCount.ToString();
                lblExpencesTotal.Text = data.ExpencesTotal.ToString();

                // ================= EXTRA =================
                lblPaidCAsh.Text = data.PaidCAsh;
                lblPaidVisa.Text = data.PaidVis;
                lblPersonCount.Text = data.PersonCount;

                // ================= CLIENT PAYMENTS =================
                lblPaidCount.Text = data.PaidCount.ToString();
                lblTotalClientPaid.Text = data.ClientPaidTotal.ToString();

                lblReciveCount.Text = data.RecieveCount.ToString();
                lblTotalClientRecieved.Text = data.ClientRecieveTotal.ToString();

                // ================= BOX IN / OUT =================
                lblBoxInNo.Text = data.BoxInCount.ToString();
                lblBoxInTotals.Text = data.BoxInTotal.ToString();

                lblBoxOutNo.Text = data.BoxOutCount.ToString();
                lblBoxOutTotals.Text = data.BoxOutTotal.ToString();

                // ================= EMPLOYEES =================
                lblTotalAdvance.Text = data.EmpAdvances.ToString();
                lblTotalEmpPayments.Text = data.EmpPayments.ToString();
                lblTotalSalaries.Text = data.EmpSalaries.ToString();
                lblTotalPrizes.Text = data.EmpPrizes.ToString();







                var Machine = uow.db.tbl_cashier_machines.Find(Program.Machine.Id,Program.SysK); 
                var DefaultMainSafes = Machine.DefaultMainSafeId; 
                var DefaultInstaSafes = Machine.DefaultInstaSafeId; 
                var DefaultVodafoneSafes = Machine.DefaultVodafoneCashSafeId;
                // حساب قيم الخزن لكل قسم

                var MainSafes_Result = sessionbus.Get_SasfeBalance(DefaultMainSafes,id);
                var Insta_Result = sessionbus.Get_SasfeBalance(DefaultInstaSafes, id);
                var Vodafone_Result = sessionbus.Get_SasfeBalance(DefaultVodafoneSafes, id);


                label106.Text = MainSafes_Result.TotalBalance.ToString();
                label108.Text = Insta_Result.TotalBalance.ToString();
                label110.Text = Vodafone_Result.TotalBalance.ToString();

                // المشتريات
                labelVodafone.Text = Vodafone_Result.Purchase_Balence.ToString();
                labelInsta.Text = Insta_Result.Purchase_Balence.ToString();
                labelMain.Text = MainSafes_Result.Purchase_Balence.ToString();

                // مرتجع المشتريات
                label73.Text = Vodafone_Result.PurchaseRefund_Balence.ToString();
                label71.Text = Insta_Result.PurchaseRefund_Balence.ToString();
                label69.Text = MainSafes_Result.PurchaseRefund_Balence.ToString();

                // المبيعات
                label67.Text = Vodafone_Result.Sale_Balence.ToString();
                label64.Text = Insta_Result.Sale_Balence.ToString();
                label60.Text = MainSafes_Result.Sale_Balence.ToString();

                // مرتجع المبيعات
                label79.Text = Vodafone_Result.SaleRefund_Balence.ToString();
                label77.Text = Insta_Result.SaleRefund_Balence.ToString();
                label75.Text = MainSafes_Result.SaleRefund_Balence.ToString();

                // المصروفات
                label85.Text = Vodafone_Result.Expenses_Balence.ToString();
                label83.Text = Insta_Result.Expenses_Balence.ToString();
                label81.Text = MainSafes_Result.Expenses_Balence.ToString();

                // الرواتب
                label91.Text = Vodafone_Result.SalariesAndAdvance_Balence.ToString();
                label89.Text = Insta_Result.SalariesAndAdvance_Balence.ToString();
                label87.Text = MainSafes_Result.SalariesAndAdvance_Balence.ToString();

                // سداد العملاءوالموردين
                label97.Text = Vodafone_Result.PaymentClientsAndVendors_Balence.ToString();
                label95.Text = Insta_Result.PaymentClientsAndVendors_Balence.ToString();
                label93.Text = MainSafes_Result.PaymentClientsAndVendors_Balence.ToString();

                // سحب وايداع من الصندوق
                label103.Text = Vodafone_Result.BoxInAndOut_Balence.ToString();
                label101.Text = Insta_Result.BoxInAndOut_Balence.ToString();
                label99.Text = MainSafes_Result.BoxInAndOut_Balence.ToString();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingReport, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Buttons

        private void btnPurchaseReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printPurchaseBillReport(id);
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printSaleBillReport(id);
        }

        private void btnRefundPurchaseBillReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printRefundPurchaseReport(id);
        }

        private void btnRefundSaleBillReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printRefundSaleReport(id);
        }

        private void btnExpencesReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printExpencesReport(id);
        }

        private void btnClientsPaymentsReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printClientsPaymentsReport(id);
        }

        private void btnBoxInOutReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printBoxInOutReport(id);
        }

        private void btnSummary_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.PrintAllDetailsReport(id);
        }

        private async void btnDone_Click(object sender, EventArgs e)
        {
            if (Program.CurrentUser.Is_Admin != true && Program.CurrentUser.Is_SuperAdmin != true)
                return;

            try
            {
                var result = await sessionbus.CloseSessionWithDetailsAsync(id, Program.Casher_Id);

                if (!result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ShiftNotClosedYet);
                    return;
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ShiftClosedSuccessfully);

                // إعادة تحميل البيانات
                Casher_Report_Load(null, null);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorClosingShift);
            }
        }

        private void btnEmployeeReport_Click(object sender, EventArgs e)
        {
            ReportMaker.ReportFunctions.printSalaryPrizePunishmentsExpensesReport(id);
        }

        private async void btnReCalc_Click(object sender, EventArgs e)
        {
            try
            {
                var result = await sessionbus.RecalculateSessionAsync(id, Program.Casher_Id);

                if (!result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.RecalculateFailed);
                    return;
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BalanceUpdatedSuccessfully);

                // إعادة تحميل البيانات
                Casher_Report_Load(null, null);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringRecalculate);
            }
        }

        #endregion

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
