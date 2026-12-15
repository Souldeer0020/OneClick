using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using System.Linq;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices 
{
    public partial class frmAdvenceData : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        public frmAdvenceData(string id = null, string type = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            panel3.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns
            
            cmbMoneySafe.DisplayMember = "Name";
            cmbMoneySafe.ValueMember = "Id";
            cmbMoneySafe.DataSource = dropDownBusiness.LoadMoneySafes();
            cmbMoneySafe.SelectedIndex = -1;

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();
            cmbEmployees.SelectedIndex = -1;

            LoadBranches();

            #endregion

            if (!string.IsNullOrEmpty(id))
            {
                // تعديل
                lblId.Text = id;
                lblState.Text = Messages.EditAdvanceData;
                GetData();
            }
            else
            {
                // إضافة
                lblState.Text = Messages.AddNewAdvance;
                GetMaxNo();
            }

            MustUseSafe();
        }

        #region Methods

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

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            //LoadEmployeesForSelectedBranch();
        }

        private async void GetMaxNo()
        {
            try
            {
                var bus = CreateEmployeesBusiness();
                numNo.Value = await bus.GetEmployeeAdvanceNoAsync();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingNextNumber, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void GetData()
        {
            string id = lblId.Text;

            try
            {
                var bus = CreateEmployeesBusiness();
                var advance = await bus.GetEmployeeAdvanceByIdAsync(id);

                cmbBranches.SelectedValue = advance.BranchId;
                cmbEmployees.SelectedValue = advance.EmployeeId ?? "";
                txtValue.Text = advance.Value?.removeZeros().ToString() ?? "0";
                txtNotes.Text = advance.Notes ?? "";
                dateTimePicker1.Value = advance.Date ?? DateTime.Now;
                dateTimePicker2.Value = advance.DueDate ?? DateTime.Now;
                numNo.Value = advance.No.HasValue ? advance.No.Value : 0;

                if (!string.IsNullOrEmpty(advance.SafeId))
                {
                    cbUseMoneySafe.Checked = true;
                    cmbMoneySafe.Enabled = true;
                    cmbMoneySafe.SelectedValue = advance.SafeId;

                    if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                    {
                        if (advance.SafeId == Program.Machine?.DefaultMainSafeId)
                        {
                            rdbMainSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (advance.SafeId == Program.Machine?.DefaultInstaSafeId)
                        {
                            rdbInstaSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (advance.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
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
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingAdvanceData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void Reset()
        {
            // تعيين الرقم التالي تلقائياً
            GetMaxNo();

            // تفريغ الحقول
            ImportantFunctions.emptyTextBoxes(panel1);
            txtNotes.Text = "";
            // إعادة قيمة txtValue للصفر مع التركيز
            txtValue.Text = "0";
            txtValue.Focus();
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
            if (string.IsNullOrEmpty(txtValue.Text) || decimal.Parse(txtValue.Text) <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectAdvanceValue, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EmployeeAdvanceDTO dto = new EmployeeAdvanceDTO
            {
                Id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null,
                EmployeeId = cmbEmployees.SelectedValue.ToString(),
                Value = decimal.Parse(txtValue.Text).removeZeros(),
                BranchId = (int)cmbBranches.SelectedValue,
                Notes = txtNotes.Text,
                Date = dateTimePicker1.Value,
                DueDate = dateTimePicker2.Value,
                UserId = Program.Casher_Id,
                SessionId = (string)Program.Session_Id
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

            try
            {
                var bus = CreateEmployeesBusiness();
                await bus.AddEditEmployeeAdvanceAsync(dto);
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    lblState.Text.Contains(Messages.EditKeyword) ? Messages.DataUpdatedSuccessfully : Messages.DataAddedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (!lblState.Text.Contains(Messages.EditKeyword))
                    Reset();
                else
                    this.Close();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringSaving, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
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
