using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickPOS.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Reports
{
    public partial class frmProfitsRpt : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        private ImportantFunctions d;

        public frmProfitsRpt()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            #region Load DropDowns

            LoadBranches();

            #endregion

        }

        private void frmProfitsRpt_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("Profits", "عرض سجل ارباح فترة", "عرض سجل ارباح فترة", "عرض سجل ارباح فترة", null, null, null);
        }

        #region Buttons

        private async void BtnViewReport_Click(object sender, EventArgs e)
        {
            var sm = new ProfitAndLossSM
            {
                dateFrom = dtpFrom.Value,
                dateTo = dtpTo.Value,
                BranchId = (cbBranch.Checked && cmbBranches.SelectedValue != null)
                    ? Convert.ToInt32(cmbBranches.SelectedValue)
                    : (int?)null
            };

            var profitAndLossBusiness = CreateProfitAndLossBusiness();
            var vm = await profitAndLossBusiness.GetProfitAndLoss(sm);

            lblTotalSales.Text = d.formatdecimals(vm.TotalSales).ToString();
            lblTotalSalesRefund.Text = d.formatdecimals(vm.TotalSalesRefund).ToString();
            lblSaelsBalance.Text = d.formatdecimals(vm.salesBalance).ToString();

            lblStockBeforeCost.Text = d.formatdecimals(vm.StockBeforCost).ToString();
            lblPurchasesTotal.Text = d.formatdecimals(vm.TotalPurchases).ToString();
            lblPurchasesRefundTotal.Text = d.formatdecimals(vm.TotalPurchasesRefund).ToString();
            lblPurchasesBalances.Text = d.formatdecimals(vm.PurchasesBalance).ToString();

            lblAllStockCost.Text = d.formatdecimals(vm.AllStockCost).ToString();
            lblStockCost.Text = d.formatdecimals(vm.StockCostAfter).ToString();
            lblSalesCost.Text = d.formatdecimals(vm.SalesCost).ToString();
            lblProfet.Text = d.formatdecimals(vm.Profet).ToString();

            lblInput.Text = d.formatdecimals(vm.TotalInput).ToString();
            lblOutput.Text = d.formatdecimals(vm.TotalOutput).ToString();
            lblFinalProfet.Text = d.formatdecimals(vm.FinalBalanec).ToString();

            lblDateFrom.Text = sm.dateFrom.Value.ToLongDateString();
            lblDateTo.Text = sm.dateTo.Value.ToLongDateString();
        }

        #endregion

        #region Methods

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private ProfitAndLossBusiness CreateProfitAndLossBusiness()
        {
            return new ProfitAndLossBusiness(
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