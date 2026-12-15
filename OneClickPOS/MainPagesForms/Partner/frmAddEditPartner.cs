using System;
using System.Data.Entity;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickPOS.Data;

namespace OneClickPOS.Partners
{
    public partial class frmAddEditPartner : Form
    {
        private UnitOfWork uow;
        private PartnersBusiness partnersBusiness;
        private string partnerId = null;
        private bool isEdit = false;

        public frmAddEditPartner(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            partnersBusiness = new PartnersBusiness(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblTitle.ForeColor = ImportantFunctions.foreColor;

            txtShare.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtOpenBal.KeyPress += ImportantFunctions.textBox1_KeyPress;

            partnerId = id;
            isEdit = !string.IsNullOrEmpty(id);

            if (isEdit)
            {
                lblTitle.Text = Messages.EditPartnerData;
                LoadData();
            }
            else
            {
                lblTitle.Text = Messages.AddNewPartner;
                txtCode.Text = "P-01";
            }
        }

        private async void LoadData()
        {
            try
            {
                var p = await uow.db.Partners.FirstOrDefaultAsync(x => x.Id == partnerId && x.SysK == Program.SysK);
                if (p != null)
                {
                    txtCode.Text = p.PartnerCode;
                    txtName.Text = p.PartnerName;
                    txtPhone.Text = p.Phone;
                    txtShare.Text = p.SharePercentage.ToString("G29");
                    txtOpenBal.Text = p.OpenBalance.ToString("G29");
                    txtNotes.Text = p.Notes;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message));
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterPartnerName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            decimal.TryParse(txtShare.Text.Trim(), out decimal share);
            decimal.TryParse(txtOpenBal.Text.Trim(), out decimal openBal);

            var dto = new PartnerDTO
            {
                Id = partnerId,
                PartnerCode = txtCode.Text.Trim(),
                PartnerName = txtName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                SharePercentage = share,
                OpenBalance = openBal,
                Notes = txtNotes.Text.Trim(),
                UserId = Program.CurrentUser.Id
            };

            try
            {
                await partnersBusiness.AddEditPartnerAsync(dto);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Done, MessageBoxButtons.OK, MessageBoxIcon.Information);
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