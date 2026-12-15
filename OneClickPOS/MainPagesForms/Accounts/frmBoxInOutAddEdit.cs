using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Accounts
{
    public partial class frmBoxInOutAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmBoxInOutAddEdit(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region LoadDropdowns

            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            #endregion

            lblState.Text = Messages.WithdrawAndDepositStatus;
            txtTotal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            MustUseSafe();
        }
        private void MustUseSafe()
        {
            d.MoneySafes(ref cmbMoneySafe);

            if (cmbMoneySafe.Items.Count > 0)
                cmbMoneySafe.SelectedIndex = 0;

            if (uow.db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK).UseMoneySafeWhileSaleing ?? false)
            {
                if (uow.db.tbl_branches.Find(Program.currentBranch.Id, Program.SysK).MustUseMoneySafeForTrx ?? false)
                {
                    gbSafesType.Visible = true;
                    rdbMainSafe.Checked = true;

                    cbUseMoneySafe.Enabled = false;
                    cbUseMoneySafe.Checked = true;

                    cmbMoneySafe.Enabled = false;

                    if (cmbMoneySafe.Items.Count > 0)
                        cmbMoneySafe.SelectedIndex = 0;

                    cmbMoneySafe.DropDownStyle = ComboBoxStyle.DropDownList;
                    rdbMainSafe_CheckedChanged(null, null);
                }
                else
                {
                    gbSafesType.Hide();
                }
            }
            else
            {
                gbSafesType.Hide();
                cmbMoneySafe.Hide();
                cbUseMoneySafe.Hide();
                cmbMoneySafe.Hide();
            }
        }
        
        #region Events

        private async void frmBoxInOutAddEdit_Load(object sender, EventArgs e)
        {
            await ResetForm();
            await LoadSessionData();
        }

        private void rdbMainSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbMainSafe.Checked)
            {
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultMainSafeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbInstaSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbInstaSafe.Checked)
            {
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultInstaSafeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbVodafoneCashSafe_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbVodafoneCashSafe.Checked)
            {
                cmbMoneySafe.SelectedValue = Program.Machine?.DefaultVodafoneCashSafeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        #endregion

        #region Methods

        private async Task LoadSessionData()
        {
            try
            {
                var sessionBusiness = CreateSessionBusiness();

                if (Program.Session_Id == null)
                {
                    if (DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.ConfirmStartShift,
                        Messages.Attention,
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                       await  d.StartNewSessionAsync();

                        if (Program.Session_Id == null)
                        {
                            this.Close();
                            return;
                        }
                    }
                    else
                    {
                        this.Close();
                        return;
                    }
                }

                var session = uow.db.tbl_casher_sessions
                    .FirstOrDefault(p => p.Id == Program.Session_Id && p.SysK == uow.SysK);

                if (session != null && session.Status != false)
                {
                    var result = await sessionBusiness.GetSessionTotalAsync(Program.Session_Id, Program.SysK);

                    decimal balance = result.Balance;
                    txtTotal.Text = balance.removeZeros().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async Task ResetForm()
        {
            try
            {
                var boxInOutBusiness = CreateBoxInOutBusiness();
                int no = await boxInOutBusiness.GetNoAsync();
                numericUpDown1.Value = no;

                d.zeroTextBoxes(panel2);

                txtSide.Text = "";
                txtValue.Text = "";
                txtTotal.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private bool ValidateInputs(out decimal total, out decimal value)
        {
            total = 0;
            value = 0;

            if (!decimal.TryParse(txtTotal.Text, out total))
            {
                MessageBox.Show(Messages.InvalidBalanceValue);
                return false;
            }

            if (!decimal.TryParse(txtValue.Text, out value))
            {
                MessageBox.Show(Messages.InvalidAmountValue);
                return false;
            }

            if (value <= 0)
            {
                MessageBox.Show(Messages.AmountMustBeGreaterThanZero);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSide.Text))
            {
                MessageBox.Show(Messages.EnterStatement);
                txtSide.Focus();
                return false;
            }

            if (Out.Checked && value > total)
            {
                MessageBox.Show(Messages.WithdrawAmountExceedsDrawerBalance);
                return false;
            }

            return true;
        }

        private async Task reset()
        {
            try
            {
                var boxInOutBusiness = CreateBoxInOutBusiness();
                int no = await boxInOutBusiness.GetNoAsync();
                numericUpDown1.Value = no;

                d.zeroTextBoxes(panel2);
                txtSide.Text = "";
                txtTotal.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private BoxInOutBusiness CreateBoxInOutBusiness()
        {
            return new BoxInOutBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private SessionBusiness CreateSessionBusiness()
        {
            return new SessionBusiness(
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

        private async void btnSave_Click(object sender, EventArgs e)
        {
            var boxInOutBusiness = CreateBoxInOutBusiness();

            try
            {
                if (!Out.Checked && !In.Checked)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectOperationType);
                    return;
                }

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseSelectSafe);
                    return;
                }

                if (!ImportantFunctions.CheckValid(panel2))
                    return;

                decimal total = decimal.Parse(txtTotal.Text);
                decimal value = decimal.Parse(txtValue.Text);

                // Validation UI فقط
                if (Out.Checked && value > total)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.WithdrawAmountExceedsDrawerBalance);
                    return;
                }

                var dto = new BoxInOutDTO
                {
                    Date = DateTime.Now,
                    Is_In = !Out.Checked,
                    Value = value,
                    Side = txtSide.Text
                };

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue != null && (dto.Value > 0))
                {
                    dto.safes = new List<SafesDTO>()
                    {
                        new SafesDTO()
                        {
                            SafeId = cmbMoneySafe.SelectedValue.ToString(),
                        }
                    };
                }
                else
                {
                    dto.safes = new List<SafesDTO>();
                }

                await boxInOutBusiness.AddBoxInOut(dto);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OperationCompletedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region CheckBox

        private void cbUseMoneySafe_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafe.Checked == false)
            {
                cmbMoneySafe.SelectedIndex = -1;
            }
            cmbMoneySafe.Enabled = cbUseMoneySafe.Checked;
        }

        #endregion

        #region RadioButtons

        private void Out_CheckedChanged(object sender, EventArgs e)
        {
            lblState.Text = Messages.WithdrawFromDrawer;
        }

        private void In_CheckedChanged(object sender, EventArgs e)
        {
            lblState.Text = Messages.DepositInDrawer;
        }

        private void rdbOther_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbOther.Checked)
            {
                cmbMoneySafe.Enabled = true;
                cmbMoneySafe.Focus();
            }
            else
                cmbMoneySafe.Enabled = false;
        }

        #endregion


    }
}
