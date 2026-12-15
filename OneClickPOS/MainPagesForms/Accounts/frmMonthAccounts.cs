using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Accounts
{
    public partial class frmMonthAccounts : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        DateTime start;
        DateTime end;
        bool isSession = false;
        string sessionId = null;

        public frmMonthAccounts()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel3.BackColor = ImportantFunctions.color;
            label12.ForeColor = ImportantFunctions.foreColor;

            // أول اليوم 00:00:00
            dtpFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
        }

        private void frmTreasuryAndSessions_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog(null, " فتح شاشة الخزينة", "فتح", "فتح شاشة الخزينة", null, null, null);
        }

        #region Methods

        public async void ShowData()
        {
            try
            {
                picInOut.Visible = true;
                picSales.Visible = true;
                picSessions.Visible = true;

                dgvSessions.Rows.Clear();
                dgvItems.DataSource = null;
                dgvInOut.Rows.Clear();

                var sm = new DateSM
                {
                    FromDate = start,
                    ToDate = end
                };
                var langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;
                var moneySafeBusiness = CreateMoneySafesBusiness();
                var result = await moneySafeBusiness.GetMonthlySafeReportAsync(sm, isSession ? sessionId : null, langIndex);

                // ================= Sessions =================
                foreach (var s in result.CasherSessions)
                {
                    dgvSessions.Rows.Add(
                        s.Id,
                        s.No,
                        s.DateFrom,
                        s.DateTo,
                        s.UserName,
                        s.PreBalance,
                        s.FinalBalance
                    );
                }

                // ================= InOut =================
                foreach (var item in result.BoxInOut)
                {
                    dgvInOut.Rows.Add(
                        "",
                        item.Side,
                        item.Value,
                        item.Date,
                        item.Type,
                        item.Safe
                    );
                }

                // ================= Items =================
                dgvItems.AutoGenerateColumns = true;
                dgvItems.DataSource = result.SoldItems;

                SetupItemsGrid(); // ⭐ أهم جزء

                // ================= Totals =================
                txtTotalIn.Text = result.TotalIn.ToString();
                txtTotalOut.Text = result.TotalOut.ToString();
                txtTotalSales.Text = result.TotalSales.ToString();
                txtFinal.Text = result.Final.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                picInOut.Visible = false;
                picSales.Visible = false;
                picSessions.Visible = false;
            }
        }

        private void SetupItemsGrid()
        {
            if (dgvItems.Columns.Count == 0) return;

            dgvItems.Columns["No"].HeaderText = Messages.ItemNumber;
            dgvItems.Columns["Barcode"].HeaderText = Messages.Barcode;
            dgvItems.Columns["Name"].HeaderText = Messages.ItemName;
            dgvItems.Columns["Categoryname"].HeaderText = Messages.Category;
            dgvItems.Columns["PriceList"].HeaderText = Messages.Price;
            dgvItems.Columns["Quantity"].HeaderText = Messages.Quantity;
            dgvItems.Columns["TotalPBeforeDis"].HeaderText = Messages.Total;
            dgvItems.Columns["AvgPrice"].HeaderText = Messages.AveragePrice;
            dgvItems.Columns["ProductUnitName"].HeaderText = Messages.Unit;

            // إخفاء أعمدة لو مش محتاجها
            if (dgvItems.Columns.Contains("DiscountValue"))
                dgvItems.Columns["DiscountValue"].Visible = false;

            if (dgvItems.Columns.Contains("TotalCost"))
                dgvItems.Columns["TotalCost"].Visible = false;

            if (dgvItems.Columns.Contains("TotalPrice"))
                dgvItems.Columns["TotalPrice"].Visible = false;

            // Auto Size
            foreach (DataGridViewColumn col in dgvItems.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            dgvItems.Refresh();
        }

        private MoneySafesBusiness CreateMoneySafesBusiness()
        {
            return new MoneySafesBusiness(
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

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            start = dtpFrom.Value.Date;
            end = dtpTo.Value.Date.AddDays(1);

            ShowData();
        }

        #endregion

        #region DataGridView

        private void dgvSessions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isSession)
            {
                sessionId = dgvSessions.CurrentRow?.Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(sessionId))
                {
                    ShowData();
                }
            }
        }

        #endregion

        #region RadioButtons

        private void rbAllTime_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAllTime.Checked)
            {
                isSession = false;
                //showData();
            }
            else
            {
                isSession = true;
                //dgvSessions_CellClick(null, null);
            }
        }

        #endregion

    }
}
