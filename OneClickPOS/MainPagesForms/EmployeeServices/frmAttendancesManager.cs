using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.SearchModel;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmAttendancesManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public frmAttendancesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            panel3.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        #region Events

        private void frmAttendancesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_attendace", "سجل الحضور ", "عرض سجل الحضور ", "عرض سجل الحضور", null, null, null);
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var bus = new EmployeesBusiness(uow);

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new AttendanceSM();

                var employeesBusiness = CreateEmployeesBusiness();

                // فلترة الموظف
                if (CBEmpSearch.Checked && cmbEmployees.SelectedValue != null)
                    sm.EmployeeId = cmbEmployees.SelectedValue.ToString();

                // فلترة التاريخ
                if (CBFrom.Checked)
                    sm.FromDate = dtpFrom.Value.Date;

                if (CBTo.Checked)
                    sm.ToDate = dtpTo.Value;

                // فلترة الفرع
                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                }

                var result = await employeesBusiness.GetAttendances(dto, sm);

                // Binding
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblCount.Text = result.TotalCounts.ToString();

                // Buttons
                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLast.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InitializeDropDowns()
        {
            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadEmployeesForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadEmployeesForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var employeesList = dropDownBusiness.LoadEmployessAsync(branchId);

                    if (employeesList != null && employeesList.Any())
                    {
                        cmbEmployees.DisplayMember = "Name";
                        cmbEmployees.ValueMember = "Id";
                        cmbEmployees.DataSource = employeesList;
                        cmbEmployees.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbEmployees.DataSource = null;
                        cmbEmployees.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbEmployees.DataSource = null;
                    cmbEmployees.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingEmployees, ex.Message));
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmAttendanceRegistration().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
            frmAttendanceRegistration f = new frmAttendanceRegistration(s, Messages.EditKeyword);
            f.ShowDialog();
            ShowData(currentPageNumber);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Warning,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteItem,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string id = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                EmployeesBusiness bus = new EmployeesBusiness(uow);
                bool success = await bus.DeleteAttendanceAsync(id);

                if (success)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.DeletedSuccessfully,
                        Messages.Delete,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ShowData(currentPageNumber); // إعادة تحميل البيانات
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.AttendanceRecordNotFound,
                        Messages.Warning,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorDuringDeleting, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            FrmReports.frmEmpAttendance frm = new FrmReports.frmEmpAttendance();
            frm.ShowDialog();
        }

        private void btnCustomPrint_Click(object sender, EventArgs e)
        {
            // تحقق من وجود صف محدد
            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.SelectRowFirst,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // تحقق من الصلاحيات
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            // تأكيد الطباعة
            var confirm = DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmPrintAttendanceBoon,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                // قراءة الـ Id
                string id = dataGridView1.CurrentRow.Cells["Id"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(id))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.SelectValidRow,
                        Messages.Error,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                var lang = POSLanguageHelper.IsEnglish ? "en" : "ar";
                // استدعاء البيزنس
                var bus = new EmployeesBusiness(uow);
                var data = bus.GetAttendanceBoon(id, lang);

                // عرض/طباعة التقرير
                PrepareReport.ViewReport(
                    data.Query,
                    data.ReportName,
                    data.ReportTitle,
                    data.Pairs,
                    null
                );

                // إعادة تحميل البيانات
                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorDuringPrinting, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmAttendanceRegistration().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.SelectEmployeeFirst,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmRecordDeparture,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            var leaveCell = dataGridView1.CurrentRow.Cells["LeaveTime"].Value;
            if (leaveCell != null && !string.IsNullOrWhiteSpace(leaveCell.ToString()))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DepartureAlreadyRecorded,
                    Messages.Departure,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string id = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            var attendance = uow.db.tbl_attendance.FirstOrDefault(p => p.Id == id);
            if (attendance == null)
                return;

            DateTime now = DateTime.Now;

            // ===== Update =====
            attendance.LeaveTime = now.TimeOfDay;
            attendance.LastActionUserId = Program.Casher_Id;
            attendance.LastModifiedDate = now;

            if (attendance.Date.HasValue && now.Date > attendance.Date.Value.Date)
                attendance.IsLeaveInNextDay = true;

            uow.db.SaveChanges();

            // ===== ServerChanges =====
            var sc = new ServerChangeDTO
            {
                connectionStr = Program.CS,
                tableName = "tbl_attendance",
                action = ServerAction.Update,
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", attendance.Id) },
                machineId = Program.Machine.Id,
                synchronization = Program.sync,
                pos = Program.pos,
                SysK = Program.SysK
            };

            ServerChanges.SaveServerChanges(sc);

            // ===== Log =====
            f.InsertIntoLog(
                "tbl_attendance",
                "سجل الحضور",
                "تسجيل انصراف",
                $"تم تسجيل انصراف الموظف ({attendance.tbl_employees.EmpName}) في تمام الساعة ({attendance.LeaveTime.Value:hh\\:mm})",
                null,
                null,
                attendance.Id,
                Program.Casher_Id,
                Program.Session_Id,
                Program.SysK
            );

            DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.DepartureRecordedSuccessfully,
                Messages.Departure,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ShowData(currentPageNumber);
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentPageNumber > 1)
            {
                currentPageNumber--;
                ShowData(currentPageNumber);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPageNumber < totalPagesNumber)
            {
                currentPageNumber++;
                ShowData(currentPageNumber);
            }
        }

        private void btnLastPage_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
            ShowData(currentPageNumber);
        }

        #endregion

        #region Texts

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        #endregion

    }
}
