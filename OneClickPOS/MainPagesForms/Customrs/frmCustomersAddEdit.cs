using OneClickBusiness.Exceptions;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Customrs
{
    public partial class frmCustomersAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        private bool IsEdit = false;

        public frmCustomersAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            txtPhone.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtOpenBalance.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            LoadBranches();

            #endregion

            if (!string.IsNullOrEmpty(id))
            {
                lblId.Text = id;
                IsEdit = true;
            }

            lblState.Text = IsEdit
                ? Messages.EditClientData
                : Messages.AddClientData;

            numNo.Value = 1;

            this.Load += frmCustomersAddEdit_Load;
        }

        #region Events

        private async void frmCustomersAddEdit_Load(object sender, EventArgs e)
        {
            try
            {
                if (IsEdit)
                {
                    GetData();
                }
                else
                {
                    using (var uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id))
                    {
                        var bus = CreateClientsBusiness();

                        numNo.Value = await bus.GetClientNoAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ImportantFunctions.CheckValid(panel2))
                    return;
                
                decimal openBalanceValue = 0;
                if (!string.IsNullOrWhiteSpace(txtOpenBalance.Text))
                {
                    decimal.TryParse(txtOpenBalance.Text, out openBalanceValue);
                }

                int branchId = 0;
                if (cmbBranches.SelectedValue != null)
                {
                    int.TryParse(cmbBranches.SelectedValue.ToString(), out branchId);
                }

                var dto = new ClientDTO
                {
                    Id = IsEdit ? lblId.Text : null,
                    Name = txtName.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text,
                    Notes = txtNotes.Text,
                    OpenBalance = openBalanceValue,
                    BranchId = branchId,
                    ClientAndVendor = cbClientAndVendor.Checked,
                    Phones = dgvPhones.Rows.Cast<DataGridViewRow>()
                                .Where(r => !r.IsNewRow && r.Cells[1].Value != null)
                                .Select(r => new ClientPhoneDTO
                                {
                                    Id = string.IsNullOrWhiteSpace(r.Cells["Id"].Value?.ToString())
                                    || r.Cells["Id"].Value?.ToString() == "0"
                                    ? null
                                    : r.Cells["Id"].Value.ToString(),
                                    PhoneNo = r.Cells[1].Value?.ToString()
                                }).ToList(),
                    Addresses = dgvAddresses.Rows.Cast<DataGridViewRow>()
                                .Where(r => !r.IsNewRow && r.Cells[1].Value != null)
                                .Select(r => new ClientAddressDTO
                                {
                                    Id = string.IsNullOrWhiteSpace(r.Cells["AddressId"].Value?.ToString())
                                    || r.Cells["AddressId"].Value?.ToString() == "0"
                                    ? null
                                    : r.Cells["AddressId"].Value.ToString(),
                                    Address = r.Cells[1].Value?.ToString()
                                }).ToList(),
                };


                var bus = CreateClientsBusiness();
                bool result = await bus.AddEditClientAsync(dto);

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        IsEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    if (!IsEdit)
                    {
                        ImportantFunctions.emptyTextBoxes(panel2);
                        await Reset();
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
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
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

        private async void btnAddPhoneNo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtClientPhones.Text))
                    return;

                var bus = CreateClientsBusiness();

                if (await bus.IsPhoneExists(txtClientPhones.Text))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.PhoneNumberAlreadyRegistered,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                dgvPhones.Rows.Add("0", txtClientPhones.Text);

                txtClientPhones.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        private void btnAddBranch_Click(object sender, EventArgs e)
        {
            if (txtClientAddresses.Text != "")
            {
                dgvAddresses.Rows.Add("0", txtClientAddresses.Text);

                txtClientAddresses.Text = "";
            }
        }

        #endregion

        #region Methods

        private async void GetData()
        {
            try
            {
                string id = lblId.Text;

                if (string.IsNullOrEmpty(id))
                    return;

                var bus = CreateClientsBusiness();
                
                var client = await bus.GetClientById(id);

                if (client == null)
                    return;

                // 📝 تعبئة البيانات الأساسية
                txtName.Text = client.Name ?? "";
                txtPhone.Text = client.Phone ?? "";
                txtAddress.Text = client.Address ?? "";
                txtNotes.Text = client.Notes ?? "";
                txtOpenBalance.Text = client.OpenBalance.ToString();
                cmbBranches.SelectedValue = client.BranchId;
                cbClientAndVendor.Checked = client.ClientAndVendor ?? false;
                // 📝 رقم العميل (لو عندك)
                numNo.Value = client.ClientNo > 0 ? client.ClientNo : 0;

                // 📝 تعبئة جدول الهواتف
                dgvPhones.Rows.Clear();
                if (client.Phones != null && client.Phones.Any())
                {
                    foreach (var phone in client.Phones)
                    {
                        dgvPhones.Rows.Add(phone.Id ?? "0", phone.PhoneNo ?? "");
                    }
                }

                // 📝 تعبئة جدول العناوين
                dgvAddresses.Rows.Clear();
                if (client.Addresses != null && client.Addresses.Any())
                {
                    foreach (var addr in client.Addresses)
                    {
                        dgvAddresses.Rows.Add(addr.Id ?? "0", addr.Address ?? "");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingData, ex.Message));
            }
        }

        private async Task Reset()
        {
            var bus = CreateClientsBusiness();

            numNo.Value = await bus.GetClientNoAsync();

            ImportantFunctions.emptyTextBoxes(panel2);
            txtName.Focus();

            dgvPhones.Rows.Clear();
            dgvAddresses.Rows.Clear();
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private ClientsBusiness CreateClientsBusiness()
        {
            return new ClientsBusiness(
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

        private void txtOpenBalance_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOpenBalance.Text))
            {
                txtOpenBalance.Text = "0";
            }
        }

        private void txtOpenBalance_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOpenBalance.Text))
            {
                txtOpenBalance.Text = "0";
            }
        }

        #endregion

       
    }
}
