using System.Collections.Generic;
using OneClickBusiness.Resources;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.VM;

namespace OneClickPOS.EmployeeServices
{
    public partial class FrmEmployeeReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        EmployeesBusiness employeesBusiness;
        ImportantFunctions d;

        public FrmEmployeeReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            employeesBusiness = new EmployeesBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

            ShowData();
        }

        #region Events

        private void FrmEmployeeReport_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees", "عرض سجل ارصده الموظفين", "عرض", "عرض سجل ارصده الموظفين", null, null, null);
        }

        //GridView
        private void dgvEmployees_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvEmployees.Rows[e.RowIndex];

            if (!dgvEmployees.Columns.Contains("check")) return;

            bool isChecked = false;
            var cellValue = row.Cells["check"].Value;
            if (cellValue != null && cellValue != DBNull.Value)
                isChecked = Convert.ToBoolean(cellValue);

            if (isChecked)
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
            }
            else
            {
                row.DefaultCellStyle.BackColor = (e.RowIndex % 2 == 0)
                    ? Color.PowderBlue
                    : dgvEmployees.AlternatingRowsDefaultCellStyle.BackColor;
            }
        }

        private void dgvEmployees_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEmployees.Columns[e.ColumnIndex].Name == "check")
            {
                dgvEmployees.InvalidateRow(e.RowIndex);
            }
        }

        private void dgvEmployees_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvEmployees.IsCurrentCellDirty && dgvEmployees.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvEmployees.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        //TextBox
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        //CheckBox
        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        //DropDown
        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion

        #region Methods

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Where(p => p.SysK == uow.SysK && p.IsDeleted != true)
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
                        cmbEmps.DisplayMember = "Name";
                        cmbEmps.ValueMember = "Id";
                        cmbEmps.DataSource = employeesList;
                        cmbEmps.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbEmps.DataSource = null;
                        cmbEmps.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbEmps.DataSource = null;
                    cmbEmps.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingEmployees, ex.Message));
            }
        }

        private void InitializeDropDowns()
        {
            cmbEmps.DisplayMember = "Name";
            cmbEmps.ValueMember = "Id";
            cmbEmps.DataSource = dropDownBusiness.LoadEmployessAsync();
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

        private EmployeeReportFilterDTO GetCurrentFilter()
        {
            int? branchId = null;
            if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
            {
                branchId = bId;
            }

            return new EmployeeReportFilterDTO
            {
                BranchId = branchId,
                EmployeeId = (cbEmp.Checked && cmbEmps.SelectedValue != null) ? cmbEmps.SelectedValue.ToString() : null,
                EmployeeName = txtSearch.Text?.Trim(),
                StartDate = cbFrom.Checked ? dateTimePickerFrom.Value.Date : (DateTime?)null,
                EndDate = cbto.Checked ? dateTimePickerTo.Value.Date : (DateTime?)null
            };
        }

        private void ShowData()
        {
            try
            {
                btnCustomSearch.Enabled = false;
                btnSearch.Enabled = false;

                var filter = GetCurrentFilter();

                var empBusiness = new EmployeesBusiness(uow);
                var reportData = empBusiness.GetEmployeeBalancesReport(filter, 0);

                // قراءة الجدول مباشرة من الخاصية الجديدة
                DataTable dt = reportData.DataTable;

                dgvEmployees.AutoGenerateColumns = true;
                dgvEmployees.DataSource = dt;

                if (dgvEmployees.Columns["ID"] != null)
                    dgvEmployees.Columns["ID"].Visible = false;

                ConfigureColumn("EmpName", Messages.EmployeeName, 300);
                ConfigureColumn("BranchName", Messages.TheBranch, 200);
                ConfigureColumn("TotalDepits", Messages.TotalDebit, 150, "N2");
                ConfigureColumn("TotalCredits", Messages.TotalCredit, 150, "N2");
                ConfigureColumn("Balance", Messages.Balance, 150, "N2");

                foreach (DataGridViewRow row in dgvEmployees.Rows)
                {
                    if (row.Cells["Balance"]?.Value != DBNull.Value && row.Cells["Balance"]?.Value != null)
                    {
                        decimal balance = Convert.ToDecimal(row.Cells["Balance"].Value);
                        if (balance < 0)
                            row.Cells["Balance"].Style.ForeColor = Color.Red;
                    }
                }

                lblTotalDep.Text = reportData.Pairs.ContainsKey("TotalDepits") ? reportData.Pairs["TotalDepits"].ToString() : "0.00";
                lblTotalCred.Text = reportData.Pairs.ContainsKey("TotalCredits") ? reportData.Pairs["TotalCredits"].ToString() : "0.00";
                lblTotalBalance.Text = reportData.Pairs.ContainsKey("TotalBalance") ? reportData.Pairs["TotalBalance"].ToString() : "0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorFetchingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCustomSearch.Enabled = true;
                btnSearch.Enabled = true;
            }
        }

        private void ConfigureColumn(string columnName, string headerText, int width, string format = null)
        {
            if (dgvEmployees.Columns[columnName] != null)
            {
                dgvEmployees.Columns[columnName].HeaderText = headerText;
                dgvEmployees.Columns[columnName].Width = width;
                if (!string.IsNullOrEmpty(format))
                {
                    dgvEmployees.Columns[columnName].DefaultCellStyle.Format = format;
                }
            }
        }

        #endregion

        #region Buttons

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            cbEmp.Checked = false;
            cbFrom.Checked = false;
            cbto.Checked = false;
            ShowData();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEmployees.DataSource == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoDataToPrint);
                    return;
                }

                DataTable dt = (DataTable)dgvEmployees.DataSource;

                if (dt.Rows.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoDataToPrint);
                    return;
                }

                var filter = GetCurrentFilter();
                var empBusiness = new EmployeesBusiness(uow);

                int langIndex = 0; // 0 عربي / 1 إنجليزي
              
                if (POSLanguageHelper.IsEnglish)
                {
                    langIndex = 1;
                }

                var reportData = empBusiness.GetEmployeeBalancesReport(filter, langIndex);

                // تمرير المعطيات الجاهزة للتقرير مباشرة
                PrepareReport.ViewReport(null, reportData.ReportName, reportData.ReportTitle, reportData.Pairs, dt);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnEmployeeStatement_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show(Messages.SelectEmployeeFirst);
                return;
            }

            var empId = dgvEmployees.CurrentRow.Cells["ID"].Value?.ToString();

            if (string.IsNullOrEmpty(empId))
            {
                MessageBox.Show(Messages.InvalidEmployeeSelected);
                return;
            }

            FrmEmployeeStatment frm = new FrmEmployeeStatment(empId);
            frm.ShowDialog();
        }

        #endregion
    }
}