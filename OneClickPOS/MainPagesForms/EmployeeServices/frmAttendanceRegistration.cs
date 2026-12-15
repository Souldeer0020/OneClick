using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using System.Threading.Tasks;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices 
{
    public partial class frmAttendanceRegistration : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        public bool print;

        public frmAttendanceRegistration(string id = null, string type = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            if (cbNotCheck.Checked)
                cbNextDay.Enabled = false;
            else
                cbNextDay.Enabled = true;

            #region Load DropDowns

            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();

            LoadBranches();

            #endregion

            bool isEdit = false;

            if (!string.IsNullOrEmpty(id))
            {
                lblId.Text = id;
            }

            if (!string.IsNullOrEmpty(id) && !string.IsNullOrEmpty(type) && type.Contains(Messages.EditKeyword))
            {
                lblState.Text = Messages.EditAttendanceData;
                isEdit = true;
            }
            else
            {
                lblState.Text = Messages.AddAttendanceData;

                LoadMaxAttendanceNo();
            }

            if (isEdit)
            {
                GetData();
            }
        }

        #region Methods

        private async void GetData()
        {
            string id = lblId.Text;

            var bus = CreateEmployeesBusiness();
            var advence = await bus.GetEmployeeAttendanceByIdAsync(id);

            if (advence == null) return;

            cmbBranches.SelectedValue = advence.BranchId;
            cmbEmployees.SelectedValue = advence.EmployeeId;
            dtpDate.Value = advence.Date ?? DateTime.Now;
            numNo.Value = advence.No;

            if (!string.IsNullOrWhiteSpace(advence.AttendTime))
            {
                dtpAttend.Value = DateTime.Today + DateTime.Parse(advence.AttendTime).TimeOfDay;
            }

            if (!string.IsNullOrWhiteSpace(advence.LeaveTime))
            {
                dtpLeave.Value = DateTime.Today + DateTime.Parse(advence.LeaveTime).TimeOfDay;

                cbNotCheck.Checked = false;
            }
            else
            {
                cbNotCheck.Checked = true;
            }

            cbNextDay.Checked = advence.IsLeaveInNextDay ?? false;
        }

        private void Reset()
        {

            LoadMaxAttendanceNo();
            ImportantFunctions.emptyTextBoxes(panel1);
        }

        private async void LoadMaxAttendanceNo()
        {
            var bus = CreateEmployeesBusiness();
            numNo.Value = await bus.GetEmployeeAttendanceNoAsync();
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
            print = false;

            // تجهيز DTO من بيانات الفورم
            var dto = new AttendanceDTO
            {
                EmployeeId = cmbEmployees.SelectedValue?.ToString(),
                Date = dtpDate.Value,
                AttendTime = dtpAttend.Value.TimeOfDay,
                LeaveTime = cbNotCheck.Checked ? (TimeSpan?)null : dtpLeave.Value.TimeOfDay,
                IsLeaveInNextDay = cbNextDay.Checked,
                BranchId = (int)cmbBranches.SelectedValue
            };

            string id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null;

            try
            {
                var bus = CreateEmployeesBusiness();

                // استدعاء الفنكشن Async
                tbl_attendance entity = await bus.AddEditAttendanceAsync(id, dto);

                if (entity != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        lblState.Text.Contains(Messages.EditKeyword) ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // طباعة في الخلفية لتجنب تجميد UI
                    if (print)
                    {
                        _ = Task.Run(() => ReportFunctions.printAttendance(entity));
                    }

                    // إعادة ضبط الفورم أو إغلاقه حسب الحالة
                    if (!lblState.Text.Contains(Messages.EditKeyword))
                        Reset();
                    else
                        this.Close();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        lblState.Text.Contains(Messages.EditKeyword) ? Messages.AttendanceDataNotFoundForEdit : Messages.EmployeeAttendanceAlreadyRecorded,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorDuringSaving, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private async void btnSavePrint_Click(object sender, EventArgs e)
        {
            print = true;
            // تجهيز DTO من بيانات الفورم
            var dto = new AttendanceDTO
            {
                EmployeeId = cmbEmployees.SelectedValue?.ToString(),
                Date = dtpDate.Value,
                AttendTime = dtpAttend.Value.TimeOfDay,
                LeaveTime = cbNotCheck.Checked ? (TimeSpan?)null : dtpLeave.Value.TimeOfDay,
                IsLeaveInNextDay = cbNextDay.Checked
            };

            string id = lblState.Text.Contains(Messages.EditKeyword) ? lblId.Text : null;

            try
            {
                var bus = CreateEmployeesBusiness();

                // استدعاء الفنكشن Async
                tbl_attendance entity = await bus.AddEditAttendanceAsync(id, dto);

                if (entity != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        lblState.Text.Contains(Messages.EditKeyword) ? Messages.DataUpdatedSuccessfully : Messages.AddedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // طباعة في الخلفية لتجنب تجميد UI
                    if (print)
                    {
                        _ = Task.Run(() => ReportFunctions.printAttendance(entity));
                    }

                    // إعادة ضبط الفورم أو إغلاقه حسب الحالة
                    if (!lblState.Text.Contains(Messages.EditKeyword))
                        Reset();
                    else
                        this.Close();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        lblState.Text.Contains(Messages.EditKeyword) ? Messages.AttendanceDataNotFoundForEdit : Messages.EmployeeAttendanceAlreadyRecorded,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorDuringSaving, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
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

        private void cbNotCheck_CheckedChanged(object sender, EventArgs e)
        {
            dtpLeave.Enabled = !cbNotCheck.Checked;

            if (cbNotCheck.Checked)
                cbNextDay.Enabled = false;
            else
                cbNextDay.Enabled = true;
        }

        private void cbNextDay_CheckedChanged(object sender, EventArgs e)
        {
            dtpLeave.Enabled = !cbNotCheck.Checked;

            if (cbNextDay.Checked)
                cbNotCheck.Enabled = false;
            else
                cbNotCheck.Enabled = true;
        }

        #endregion
        
    }
}
