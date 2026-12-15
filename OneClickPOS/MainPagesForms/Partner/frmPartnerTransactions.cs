using System;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Partners
{
    public partial class frmPartnerTransactions : Form
    {
        private UnitOfWork uow;
        private PartnersBusiness partnersBusiness;
        private ImportantFunctions d;
        private string targetPartnerId;

        public frmPartnerTransactions(string partnerId, string partnerName)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            partnersBusiness = new PartnersBusiness(uow);
            d = new ImportantFunctions(uow);

            targetPartnerId = partnerId;

            panel1.BackColor = ImportantFunctions.color;
            lblTitle.ForeColor = ImportantFunctions.foreColor;
            lblTitle.Text = string.Format(Messages.PartnerTransactionsTitle, partnerName);

            txtAmount.KeyPress += ImportantFunctions.textBox1_KeyPress;

            LoadLookups();
        }

        private void LoadLookups()
        {
            var types = new[]
            {
                new { Id = 1, Name = Messages.CapitalDeposit },
                new { Id = 2, Name = Messages.PersonalWithdrawals },
                new { Id = 3, Name = Messages.ProfitDistribution },
                new { Id = 4, Name = Messages.Adjustment }
            };
            cmbTrxType.DataSource = types;
            cmbTrxType.DisplayMember = "Name";
            cmbTrxType.ValueMember = "Id";

            d.MoneySafes(ref cmbMoneySafe);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal.TryParse(txtAmount.Text.Trim(), out decimal amount);
            if (amount <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterValidAmount, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            var dto = new PartnerTrxDTO
            {
                PartnerId = targetPartnerId,
                TrxDate = dtpDate.Value.Date,
                TrxType = Convert.ToInt32(cmbTrxType.SelectedValue),
                Amount = amount,
                Notes = txtNotes.Text.Trim(),
                UserId = Program.CurrentUser.Id,
                Session_Id = (string)Program.Session_Id
            };

            if (cmbMoneySafe.SelectedValue != null)
            {
                dto.safes = new System.Collections.Generic.List<SafesDTO>
                {
                    new SafesDTO { SafeId = cmbMoneySafe.SelectedValue.ToString() }
                };
            }

            try
            {
                await partnersBusiness.AddPartnerTransactionAsync(dto);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TransactionRecordedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}