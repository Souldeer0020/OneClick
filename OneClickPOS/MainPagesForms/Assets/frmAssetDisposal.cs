using System;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Assets
{
    public partial class frmAssetDisposal : Form
    {
        private UnitOfWork uow;
        private AssetsBusiness assetsBusiness;
        private ImportantFunctions d;
        private string targetAssetId;

        public frmAssetDisposal(string assetId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            assetsBusiness = new AssetsBusiness(uow);
            d = new ImportantFunctions(uow);

            targetAssetId = assetId;

            panel1.BackColor = ImportantFunctions.color;
            lblTitle.ForeColor = ImportantFunctions.foreColor;

            txtSaleAmount.KeyPress += ImportantFunctions.textBox1_KeyPress;

            LoadLookups();
        }

        private void LoadLookups()
        {
            try
            {
                var types = new[]
                {
                    new { Id = 1, Name = Messages.assetSell },
                    new { Id = 2, Name = Messages.sabotageExcution },
                    new { Id = 3, Name = Messages.lostStolen }
                };
                cmbDisposalType.DataSource = types;
                cmbDisposalType.DisplayMember = "Name";
                cmbDisposalType.ValueMember = "Id";

                d.MoneySafes(ref cmbMoneySafe);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.errorOccuredWhileLoading + ex.Message);
            }
        }

        private void cmbDisposalType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int type = Convert.ToInt32(cmbDisposalType.SelectedValue ?? 1);
            bool isSale = (type == 1);

            txtSaleAmount.Enabled = isSale;
            cmbMoneySafe.Enabled = isSale;
            if (!isSale)
            {
                txtSaleAmount.Text = "0";
                cmbMoneySafe.SelectedIndex = -1;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal.TryParse(txtSaleAmount.Text.Trim(), out decimal saleAmount);
            int disposalType = Convert.ToInt32(cmbDisposalType.SelectedValue);

            if (disposalType == 1 && saleAmount <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.enterValidSellingPrice, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSaleAmount.Focus();
                return;
            }

            var dto = new AssetDisposalDTO
            {
                AssetId = targetAssetId,
                DisposalDate = dtpDate.Value.Date,
                DisposalType = disposalType,
                SaleAmount = saleAmount,
                SafeId = (disposalType == 1 && cmbMoneySafe.SelectedValue != null) ? cmbMoneySafe.SelectedValue.ToString() : null,
                Notes = txtNotes.Text.Trim()
            };

            try
            {
                await assetsBusiness.DisposeAssetAsync(dto);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.assetExcludedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void frmAssetDisposal_Load(object sender, EventArgs e)
        {

        }

        private void labelType_Click(object sender, EventArgs e)
        {

        }
    }
}