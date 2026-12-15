using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OneClickPOS.Safes
{
    public partial class frmSafeSettlement : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmSafeSettlement()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            if (uow.db.tbl_MoneySafes.Count() == 0)
            {
                return;
            }

            #region Load DropDowns

            cmbMainSafe.DisplayMember = "Name";
            cmbMainSafe.ValueMember = "Id";
            cmbMainSafe.DataSource = dropDownBusiness.LoadMoneySafes();

            #endregion
        }

        #region Buttons

        private async void btnAddSafe_Click(object sender, EventArgs e)
        {
            if (cmbMainSafe.SelectedValue == null)
                return;

            string safeId = cmbMainSafe.SelectedValue.ToString();

            bool exist = dgvDetails.Rows.Cast<DataGridViewRow>().Any(x => x.Cells[dgvtId.Name].Value?.ToString() == safeId);

            if (exist)
                return;

            DateTime date = cbToDate.Checked ? dtpTo.Value.Date.AddDays(1) : DateTime.Now.AddDays(1);

            var moneySafeBusiness = CreateMoneySafesBusiness();
            decimal balance = await moneySafeBusiness.GetSafeBalanceAsync(safeId, date);

            dgvDetails.Rows.Add(safeId, dgvDetails.RowCount + 1, cmbMainSafe.Text, balance, 0, 0, 0);

            CalculateTotal();
        }

        private async void btnLoadAllSafes_Click(object sender, EventArgs e)
        {
            DateTime date =
                cbToDate.Checked
                ? dtpTo.Value.Date.AddDays(1)
                : DateTime.Now.AddDays(1);

            var moneySafeBusiness = CreateMoneySafesBusiness();
            var safes = await moneySafeBusiness.LoadAllSafesAsync(date);

            dgvDetails.Rows.Clear();

            int counter = 1;

            foreach (var safe in safes)
            {
                dgvDetails.Rows.Add(
                    safe.SafeId,
                    counter++,
                    safe.SafeName,
                    safe.Balance,
                    0,
                    0,
                    0);
            }

            CalculateTotal();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var list = new List<SafeSettlementRowDTO>();

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.IsNewRow)
                    continue;

                try
                {
                    decimal increase =
                        Convert.ToDecimal(
                        row.Cells[dgvtIncrease.Name].Value ?? 0);

                    decimal decrease =
                        Convert.ToDecimal(
                        row.Cells[dgvtDecrease.Name].Value ?? 0);

                    if (increase == 0 && decrease == 0)
                        continue;

                    list.Add(new SafeSettlementRowDTO
                    {
                        SafeId =
                            row.Cells[dgvtId.Name].Value.ToString(),

                        Increase = increase,

                        Decrease = decrease
                    });

                    row.DefaultCellStyle.BackColor =
                        Color.LightGreen;
                }
                catch
                {
                    row.DefaultCellStyle.BackColor =
                        Color.LightCoral;
                }
            }

            if (list.Count == 0)
            {
                MessageBox.Show(Messages.NoDataToSave, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var moneySafeBusiness = CreateMoneySafesBusiness();
                await moneySafeBusiness.SaveSettlementAsync(list, cbToDate.Checked ? dtpTo.Value : DateTime.Now);

                MessageBox.Show(Messages.SavedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvDetails.Rows.Clear();

                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Methods

        private void CalculateTotal()
        {
            decimal total = dgvDetails.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .Sum(r =>
                {
                    decimal.TryParse(r.Cells[dgvtBalance.Name].Value?.ToString(),out decimal val);
                    return val;
                });

            lblTotalCurrentAmount.Text =
                total.ToString();
        }

        private int getNO()
        {
            int No = 1;
            var NoList = uow.db.tbl_MoneySafeTrxs.Select(x => x.No).ToList();
            if (NoList.Count > 0)
            {
                No += NoList.Max(x => x);
            }

            return No;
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

        #region DateTimePicker

        private async void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            DateTime date =
                cbToDate.Checked
                ? dtpTo.Value.Date.AddDays(1)
                : DateTime.Now.AddDays(1);

            var moneySafeBusiness = CreateMoneySafesBusiness();
            var safes = await moneySafeBusiness.LoadAllSafesAsync(date);

            var dict =
                safes.ToDictionary(x => x.SafeId, x => x.Balance);

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string safeId =
                    row.Cells[dgvtId.Name].Value.ToString();

                if (dict.ContainsKey(safeId))
                {
                    row.Cells[dgvtBalance.Name].Value =
                        dict[safeId];
                }
            }

            CalculateTotal();
        }

        #endregion

        #region CheckBoxes

        private void cbToDate_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToDate.Checked)
            {
                btnAllSafes.Enabled = false;
            }
            else
            {
                btnAllSafes.Enabled = true;
            }
            dtpTo_ValueChanged(null, null);
        }

        #endregion

        #region DataGridView

        private void dgvDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvtRealBalance.Index)
            {
                try
                {
                    decimal NewQ = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells[dgvtRealBalance.Name].Value);
                    decimal MainQ = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells[dgvtBalance.Name].Value);

                    dgvDetails.Rows[e.RowIndex].Cells[dgvtRealBalance.Name].Value = NewQ;
                    dgvDetails.Rows[e.RowIndex].Cells[dgvtIncrease.Name].Value = NewQ - MainQ > 0 ? Math.Round(NewQ, 3) - Math.Round(MainQ, 3) : 0;
                    dgvDetails.Rows[e.RowIndex].Cells[dgvtDecrease.Name].Value = MainQ - NewQ > 0 ? Math.Round(MainQ, 3) - Math.Round(NewQ, 3) : 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        #endregion

    }
}
