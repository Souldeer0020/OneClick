using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Exceptions;
using System.Linq;
using OneClickBusiness.Resources;

namespace OneClickPOS.Vendors
{
    public partial class FrmVendorsAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        private bool isEdit;

        public FrmVendorsAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtPhone.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtOpenBalance.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            LoadBranches();

            #endregion

            this.isEdit = !string.IsNullOrEmpty(id);

            if (isEdit)
            {
                lblId.Text = id;
                lblState.Text = Messages.EditSupplier;
                GetData();
            }
            else
            {
                lblState.Text = Messages.AddNewSupplier;

                LoadNextVendorNo();
            }

            txtName.Focus();
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ImportantFunctions.CheckValid(panel2))
                    return;

                var dto = new VendorDTO
                {
                    Id = isEdit ? lblId.Text : null,
                    Name = txtName.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text,
                    Notes = txtNotes.Text,
                    OpenBalance = Convert.ToDecimal(txtOpenBalance.Text),
                    TradeNo = txtTradeName.Text,
                    Resident = txtResident.Text,
                    BranchId = (int)cmbBranches.SelectedValue,
                    ClientAndVendor = cbClientAndVendor.Checked
                };

                try
                {
                    var vendorBusiness = CreateVendorBusiness();
                    bool result = await vendorBusiness.AddEditVendorAsync(dto);

                    if (result)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            lblState.Text.Contains(Messages.EditKeyword) ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                            Messages.Save,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        if (!lblState.Text.Contains(Messages.EditKeyword))
                        {
                            ImportantFunctions.emptyTextBoxes(panel2);
                            Reset();
                        }
                        else
                        {
                            this.Close();
                        }
                    }
                }
                catch (ConflictException ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        ex.Message,
                        Messages.Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorSavingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Methods

        private void Reset()
        {
            LoadNextVendorNo();

            ImportantFunctions.emptyTextBoxes(panel2);
            txtOpenBalance.Text = "0";
            txtName.Focus();
        }

        private async void GetData()
        {
            try
            {
                if (string.IsNullOrEmpty(lblId.Text))
                    return;

                var vendorBusiness = CreateVendorBusiness();

                var vendor = await vendorBusiness.GetVendorByIdAsync(lblId.Text);

                if (vendor == null)
                    return;

                txtName.Text = vendor.Name ?? "";
                txtPhone.Text = vendor.Phone ?? "";
                txtAddress.Text = vendor.Address ?? "";
                txtTradeName.Text = vendor.TradeNo ?? "";
                txtResident.Text = vendor.Resident ?? "";
                numericUpDown1.Value = vendor.No ?? 0;
                txtNotes.Text = vendor.Notes ?? "";
                txtOpenBalance.Text = (vendor.OpenBalance ?? 0).removeZeros().ToString();
                cmbBranches.SelectedValue = vendor.BranchId;
                cbClientAndVendor.Checked = vendor.ClientAndVendor ?? false;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorFetchingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void LoadNextVendorNo()
        {
            var vendorBusiness = CreateVendorBusiness();
            numericUpDown1.Value = await vendorBusiness.GetVendorNoAsync();
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private VendorBusiness CreateVendorBusiness()
        {
            return new VendorBusiness(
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

        #region TextBoxes

        private void txtOpenBalance_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOpenBalance.Text))
            {
                txtOpenBalance.Text = "0";
            }
        }

        private void txtOpenBalance_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOpenBalance.Text))
            {
                txtOpenBalance.Text = "0";
            }
        }

        #endregion

        private void lblState_Click(object sender, EventArgs e)
        {

        }
    }
}
