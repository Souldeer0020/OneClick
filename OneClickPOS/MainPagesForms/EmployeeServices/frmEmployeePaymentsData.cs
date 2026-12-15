using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmEmployeePaymentsData : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        public frmEmployeePaymentsData(string id = null, string type = null)
        { 
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            LoadBranches();

            #endregion

            if (!string.IsNullOrEmpty(id))
            {
                // تعديل
                lblId.Text = id;
                lblState.Text = Messages.EditEmployeePaymentData;

                GetData();
            }
            else
            {
                // إضافة
                lblState.Text = Messages.AddNewEmployeePayment;

                LoadNextNo();
            }

            MustUseSafe();
        }

        #region Methods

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

                //LoadEmployeesForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        //private void LoadEmployeesForSelectedBranch()
        //{
        //    try
        //    {
        //        if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
        //        {
        //            var employeesList = dropDownBusiness.LoadEmployessAsync(branchId);

        //            if (employeesList != null && employeesList.Any())
        //            {
        //                cmbEmployees.DisplayMember = "Name";
        //                cmbEmployees.ValueMember = "Id";
        //                cmbEmployees.DataSource = employeesList;
        //                cmbEmployees.SelectedIndex = -1;
        //            }
        //            else
        //            {
        //                cmbEmployees.DataSource = null;
        //                cmbEmployees.SelectedIndex = -1;
        //            }
        //        }
        //        else
        //        {
        //            cmbEmployees.DataSource = null;
        //            cmbEmployees.SelectedIndex = -1;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء تحميل الموظفين: " + ex.Message);
        //    }
        //}

        private async void GetData()
        {
            var bus = CreateEmployeesBusiness();

            var payment = await bus.GetEmployeePaymentByIdAsync(lblId.Text);

            if (payment == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PaymentStatementNotFound, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            cmbBranches.SelectedValue = payment.BranchId;
            cmbEmployees.SelectedValue = payment.EmployeeId;
            txtValue.Text = (payment.Value ?? 0).removeZeros().ToString();
            txtNotes.Text = payment.Notes;
            dateTimePicker1.Value = payment.Date ?? DateTime.Now;
            numNo.Value = payment.No ?? 1;

            if (!string.IsNullOrEmpty(payment.SafeId))
            {
                cbUseMoneySafe.Checked = true;
                cmbMoneySafe.Enabled = true;
                cmbMoneySafe.SelectedValue = payment.SafeId;
                if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                {
                    if (payment.SafeId == Program.Machine?.DefaultMainSafeId)
                    {
                        rdbMainSafe.Checked = true;
                        cmbMoneySafe.Enabled = false;
                    }
                    else if (payment.SafeId == Program.Machine?.DefaultInstaSafeId)
                    {
                        rdbInstaSafe.Checked = true;
                        cmbMoneySafe.Enabled = false;
                    }
                    else if (payment.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
                    {
                        rdbVodafoneCashSafe.Checked = true;
                        cmbMoneySafe.Enabled = false;
                    }
                    else
                    {
                        rdbOther.Checked = true;
                        cmbMoneySafe.Enabled = true;
                    }
                }
                else
                {
                    cmbMoneySafe.Enabled = true;
                }
            }
            else
            {
                cbUseMoneySafe.Checked = false;
                cmbMoneySafe.SelectedIndex = -1;
                cmbMoneySafe.Enabled = false;
            }
        }

        private async void Reset()
        {
            var bus = CreateEmployeesBusiness();

            numNo.Value = await bus.GetEmployeePaymentNoAsync();

            ImportantFunctions.emptyTextBoxes(panel1);
            txtNotes.Text = "";
            txtValue.Text = "0";
            txtValue.Focus();
        }

        private async void LoadNextNo()
        {
            var bus = CreateEmployeesBusiness();

            numNo.Value = await bus.GetEmployeePaymentNoAsync();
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
                label11.Hide();
            }
        }

        private EmployeesBusiness CreateEmployeesBusiness()
        {
            return new EmployeesBusiness(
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

        #region CheckBoxes

        private void cbUseMoneySafe_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafe.Checked == false)
            {
                cmbMoneySafe.SelectedIndex = -1;
            }
            cmbMoneySafe.Enabled = cbUseMoneySafe.Checked;
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtValue.Text) || !decimal.TryParse(txtValue.Text, out var value) || value <= 0)
                {
                    XtraMessageBox.Show(Messages.EnterPaymentValueGreaterThanZero, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new EmployeePaymentDto
                {
                    ID = lblId.Text,
                    EmployeeId = cmbEmployees.SelectedValue.ToString(),
                    Value = value,
                    Notes = txtNotes.Text,
                    Date = dateTimePicker1.Value,
                    BranchId = (int)cmbBranches.SelectedValue,
                    SessionId = Program.Session_Id
                };

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue != null)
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

                bool isEdit = lblState.Text.Contains(Messages.EditKeyword);

                btnSave.Enabled = false;

                var bus = CreateEmployeesBusiness();

                var success = await bus.AddEditEmployeePaymentAsync(dto, isEdit);

                if (success)
                {
                    XtraMessageBox.Show(isEdit ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (isEdit)
                        Close();
                    else
                        Reset();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSavingDataWithNewline, ex.Message, Environment.NewLine), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }
        
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var f = new frmAllEmployees();
            f.ShowDialog();

            if (f.selectedId != null)
            {
                cmbEmployees.SelectedValue = f.selectedId;
            }
            f.Dispose();
        }

        #endregion

        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadEmployeesForSelectedBranch();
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
