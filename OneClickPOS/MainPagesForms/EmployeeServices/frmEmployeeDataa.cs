using static OneClickPOS.Data.ImportantFunctions;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using OneClickData;
using System.IO;
using System;
using System.Linq;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmEmployeeDataa : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        public frmEmployeeDataa(string id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            #region DropDowns

            LoadBranches();

            #endregion

            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            txtMobile.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPhone.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtIdNumber.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtSalary.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountDay.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtWeeklyVacation.KeyPress += ImportantFunctions.textBox1_KeyPress;
            cmbSalaryType.SelectedIndex = 0;

            cmbMonthly.DataSource = LookUps.DaysInMonth;
            cmbWeeklyDay.DataSource = POSLanguageHelper.IsEnglish ? LookUps.DaysInWeekEN : LookUps.DaysInWeek;

            if (!string.IsNullOrEmpty(id))
            {
                // تعديل
                lblId.Text = id;
                lblState.Text = Messages.EditEmployeeData;

                GetData();
            }
            else
            {
                // إضافة
                lblState.Text = Messages.AddNewEmployee;

                SetNextEmployeeNo();

                cmbRelegion.SelectedIndex = 0;
                txtSocialState.SelectedIndex = 0;
            }
        }

        #region Methods

        private async void GetData()
        {
            try
            {
                string id = lblId.Text;

                // ================== جلب الموظف ==================

                var employeesBusiness = CreateEmployeesBusiness();
                var cl = await employeesBusiness.GetEmployeeByIdAsync(id);

                if (cl == null)
                {
                    XtraMessageBox.Show(Messages.EmployeeNotFound);
                    return;
                }

                // ================== بيانات أساسية ==================
                txtName.Text = cl.EmpName ?? string.Empty;
                txtPhone.Text = cl.Phone ?? string.Empty;
                txtMobile.Text = cl.Mobile ?? string.Empty;
                txtAddress.Text = cl.Address ?? string.Empty;
                txtIdNumber.Text = cl.IDNumber ?? string.Empty;
                txtBirthPlace.Text = cl.BirthPlace ?? string.Empty;
                dateTimePicker1.Value = cl.BirthDate ?? DateTime.Now;
                numericUpDown1.Value = cl.No.HasValue ? cl.No.Value : 1;
                // ================== ComboBoxes ==================
                if (!string.IsNullOrEmpty(cl.Religion))
                {
                    int relIndex = cmbRelegion.Items.IndexOf(cl.Religion);
                    cmbRelegion.SelectedIndex = relIndex >= 0 ? relIndex : 0;
                }
                else
                {
                    cmbRelegion.SelectedIndex = 0;
                }

                if (!string.IsNullOrEmpty(cl.SocialState))
                {
                    int ssIndex = txtSocialState.Items.IndexOf(cl.SocialState);
                    txtSocialState.SelectedIndex = ssIndex >= 0 ? ssIndex : 0;
                }
                else
                {
                    txtSocialState.SelectedIndex = 0;
                }

                cmbBranches.SelectedValue = cl.BranchId;
                SetSelectedIndex(cmbSalaryType, cl.Salary_Type_id);
                SetSelectedIndex(cmbMonthly, cl.SalaryDayInMonth);
                SetSelectedIndex(cmbWeeklyDay, cl.SalaryDayInWeek);

                cbActive.Checked = !cl.NotActive ?? true;

                // ================== الحسابات ==================
                txtSalary.Text = (cl.SalaryValue ?? 0).removeZeros().ToString();
                txtDiscountDay.Text = cl.UnAttendDayPrice.removeZeros().ToString();
                txtDiscountHour.Text = cl.UnAttendHourPrice.ToString();
                txtOverTimeHour.Text = cl.HourOverPrice.ToString();
                txtWeeklyVacation.Text = cl.WeeklyVacationCount.ToString();
                txtHoursPerDay.Text = (cl.WorkHoursPerDay == 0 ? 8 : cl.WorkHoursPerDay).ToString();
                txtNotes.Text = cl.Notes ?? string.Empty;

                // ================== الصورة ==================
                if (cl.EmployeeImage != null && cl.EmployeeImage.Length > 0)
                {
                    using (var ms = new MemoryStream(cl.EmployeeImage))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.ErrorFetchingEmployeeData, ex.Message, Environment.NewLine));
            }
        }

        private async void SetNextEmployeeNo()
        {
            var bus = CreateEmployeesBusiness();

            numericUpDown1.Value = await bus.GetEmployeeNoAsync();
        }

        private void SetSelectedIndex(System.Windows.Forms.ComboBox comboBox, int index)
        {
            if (comboBox.Items.Count == 0)
                return;

            comboBox.SelectedIndex = index >= 0 && index < comboBox.Items.Count ? index : 0;
        }

        private async void Rest()
        {
            var bus = CreateEmployeesBusiness();

            numericUpDown1.Value = await bus.GetEmployeeNoAsync();

            // =================== مسح الحقول ===================
            ImportantFunctions.emptyTextBoxes(panel1);

            // =================== إعادة ضبط باقي العناصر ===================
            pictureBox1.Image = null;

            if (cmbRelegion.Items.Count > 0)
                cmbRelegion.SelectedIndex = 0;

            if (txtSocialState.Items.Count > 0)
                txtSocialState.SelectedIndex = 0;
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

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    XtraMessageBox.Show(Messages.EnterEmployeeName);
                    return;
                }

                byte[] imageBytes = null;

                if (pictureBox1.Image != null)
                {
                    using (Bitmap bmp = new Bitmap(pictureBox1.Image))
                    using (MemoryStream ms = new MemoryStream())
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        imageBytes = ms.ToArray();
                    }
                }

                var dto = new EmployeeDto
                {
                    ID = lblId.Text,
                    EmpName = txtName.Text.Trim(),
                    IDNumber = txtIdNumber.Text?.Trim(),
                    Address = txtAddress.Text?.Trim(),
                    BirthDate = dateTimePicker1.Value,
                    BirthPlace = txtBirthPlace.Text?.Trim(),
                    Mobile = txtMobile.Text?.Trim(),
                    Phone = txtPhone.Text?.Trim(),
                    Religion = cmbRelegion.SelectedItem?.ToString(),
                    SocialState = txtSocialState.SelectedItem?.ToString(),
                    WorkHoursPerDay = int.TryParse(txtHoursPerDay.Text, out var h) ? h : 0,
                    Salary_Value = decimal.TryParse(txtSalary.Text, out var s) ? s.removeZeros() : 0,
                    UnAttendDayPrice = decimal.TryParse(txtDiscountDay.Text, out var d) ? d.removeZeros() : 0,
                    UnAttendHourPrice = decimal.TryParse(txtDiscountHour.Text, out var uh) ? uh : 0,
                    HourOverPrice = decimal.TryParse(txtOverTimeHour.Text, out var oh) ? oh : 0,
                    WeeklyVacationCount = int.TryParse(txtWeeklyVacation.Text, out var w) ? w : 0,
                    Salary_Type_id = cmbSalaryType.SelectedIndex,
                    BranchId = (int)cmbBranches.SelectedValue,
                    Notes = txtNotes.Text?.Trim(),
                    EmployeeImage = imageBytes,
                    SalaryDayInMonth = cmbMonthly.SelectedIndex,
                    SalaryDayInWeek = cmbWeeklyDay.SelectedIndex,
                    NotActive = !cbActive.Checked
                };

                bool isEdit = lblState.Text.Contains(Messages.EditKeyword);

                btnSave.Enabled = false;

                var employeesBusiness = CreateEmployeesBusiness();
                var success = await employeesBusiness.AddEditEmployeeAsync(dto, isEdit);

                if (success && isEdit == true)
                {
                    XtraMessageBox.Show(Messages.DataUpdatedSuccessfully);
                    Close();
                }
                else if (success && isEdit == false)
                {
                    XtraMessageBox.Show(Messages.SavedSuccessfully);
                    Rest();
                }
                else
                {
                    XtraMessageBox.Show(Messages.ErrorDuringSaving);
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

        private void btnAddImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.ShowDialog();
            if (dialog.FileName != "")
            {
                pictureBox1.ImageLocation = dialog.FileName;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        #endregion

    }
}
