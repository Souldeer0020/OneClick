using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OneClickPOS.Accounts
{
    public partial class frmTreasuryAndSessions : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmTreasuryAndSessions()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel3.BackColor = ImportantFunctions.color;
            label12.ForeColor = ImportantFunctions.foreColor;

            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Now;

            ShowData();
        }

        private void frmTreasuryAndSessions_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog(null, " فتح شاشة الخزينة", "فتح", "فتح شاشة الخزينة", null, null, null);
        }

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                string reportName = "IncomeOutCome80mm.rpt";
                Dictionary<String, object> pairs = new Dictionary<string, object>();

                pairs.Add("startDate", dtpFrom.Value.ToString("yyyy-MM-dd"));
                pairs.Add("EndDate", dtpTo.Value.ToString("yyyy-MM-dd"));

                // الرصيد الإفتتاحي
                pairs.Add("LastBalance", txtPreBalance.Text);

                // الأيرادات
                pairs.Add("Sales", txtSaleBills.Text);
                pairs.Add("RefundPurchases", txtRefundPurchase.Text);
                pairs.Add("ClientPayments", txtCustomerPayments.Text);
                pairs.Add("InBox", txtBoxIn.Text);
                pairs.Add("EmpExpenses", txtEmployeePayments.Text);
                pairs.Add("TotalIncome", txtTotalInput.Text);

                // المصروفات
                pairs.Add("Purchases", txtPurchasebills.Text);
                pairs.Add("RefundSales", txtRefundSale.Text);
                pairs.Add("SupPayment", txtVendorsPayMents.Text);
                pairs.Add("OutBox", txtBoxOut.Text);
                pairs.Add("Expenses", txtExpences.Text);
                pairs.Add("EmpPrizes", txtEmploeesAdvanceAndPrize.Text);
                pairs.Add("EmpSalary", txtEmployeeSalary.Text);
                pairs.Add("TotalOutCome", txtTotalOutput.Text);

                // الرصيد النهائي
                pairs.Add("CurrentBalance", txtFinalBalance.Text);

                if (POSLanguageHelper.IsEnglish)
                {
                    reportName = "IncomeOutCome80mm_EN.rpt";
                }

                ReportMaker.PrepareReport.ViewReport(null, reportName, Messages.SafeReport, pairs, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorPrintingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Methods

        public async void ShowData()
        {
            try
            {
                var sm = new RevenuesExpensesSM
                {
                    dateFrom = dtpFrom.Value,
                    dateTo = dtpTo.Value
                };

                var business = CreateRevenuesExpensesBusiness();
                var result = await business.GetRevenuesExpenses(sm);

                txtPreBalance.Text = (result.PreBalance ?? 0).ToString("N2");

                txtSaleBills.Text = (result.SaleBills ?? 0).ToString("N2");
                txtRefundPurchase.Text = (result.RefundPurchase ?? 0).ToString("N2");
                txtCustomerPayments.Text = (result.ClientPayments ?? 0).ToString("N2");
                txtBoxIn.Text = (result.BoxIn ?? 0).ToString("N2");
                txtEmployeePayments.Text = (result.EmployeePayments ?? 0).ToString("N2");
                txtTotalInput.Text = (result.TotalInput ?? 0).ToString("N2");

                txtPurchasebills.Text = (result.PurchaseBills ?? 0).ToString("N2");
                txtRefundSale.Text = (result.RefundSaleBills ?? 0).ToString("N2");
                txtVendorsPayMents.Text = (result.VendorPayments ?? 0).ToString("N2");
                txtBoxOut.Text = (result.BoxOut ?? 0).ToString("N2");
                txtExpences.Text = (result.Expenses ?? 0).ToString("N2");
                txtEmployeeSalary.Text = (result.EmployeeSalaries ?? 0).ToString("N2");
                txtEmploeesAdvanceAndPrize.Text = (result.EmployeesAdvanceAndPrize ?? 0).ToString("N2");
                txtTotalOutput.Text = (result.TotalOutput ?? 0).ToString("N2");

                txtFinalBalance.Text = (result.FinalBalance ?? 0).ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private RevenuesExpensesBusiness CreateRevenuesExpensesBusiness()
        {
            return new RevenuesExpensesBusiness(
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

    }
}
