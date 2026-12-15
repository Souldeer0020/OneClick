using OneClickBusiness.SearchModel;
using DevExpress.XtraSplashScreen;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Drawing;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmSalariesManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;
        private Functions f;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public frmSalariesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            // إعداد السنوات والشهور
            List<int> years = new List<int>();
            for (int i = 2020; i <= DateTime.Now.Year; i++)
                years.Add(i);

            cmbYear.DataSource = years;
            cmbYear.SelectedIndex = years.Count - 1;
            cmbMonth.SelectedIndex = DateTime.Now.Month;

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            
            SetupGridColumns();
            LoadBranches();
        }
        
        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void frmSalariesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_salary", "سجل رواتب الموظفين", "عرض", "عرض سجل رواتب الموظفين", null, null, null);
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text.Trim()
                };

                var sm = new SalarySM
                {
                    Month = cmbMonth.SelectedIndex,
                    Year = int.Parse(cmbYear.Text)
                };

                if (CBEmployee.Checked && cmbEmployee.SelectedValue != null)
                    sm.EmployeeId = cmbEmployee.SelectedValue.ToString();

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                else
                    sm.BranchId = null;

                if (rbDone.Checked)
                    sm.IsReceived = true;
                else if (rbNotDone.Checked)
                    sm.IsReceived = false;

                var bus = CreateEmployeesBusiness();
                var result = await bus.GetEmployeeSalaries(dto, sm);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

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

        private void SetupGridColumns()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            void AddColumn(string name, string header, int width, DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = header,
                    Width = width,
                    SortMode = DataGridViewColumnSortMode.Automatic,
                    DataPropertyName = name,
                    DefaultCellStyle = new DataGridViewCellStyle { Alignment = alignment }
                };
                dataGridView1.Columns.Add(col);
            }

            AddColumn("Id", "Id", 50);
            AddColumn("No", Messages.SalaryNumber, 80, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("EmployeeName", Messages.EmployeeName, 180);
            AddColumn("StandardValue", Messages.BasicSalary, 120, DataGridViewContentAlignment.MiddleRight);
            AddColumn("NetSalary", Messages.NetSalary, 120, DataGridViewContentAlignment.MiddleRight);
            AddColumn("ExtraValue", Messages.Additions, 80, DataGridViewContentAlignment.MiddleRight);
            AddColumn("DiscountValue", Messages.Deductions, 80, DataGridViewContentAlignment.MiddleRight);
            AddColumn("RecievedSalary", Messages.PaidValue, 120, DataGridViewContentAlignment.MiddleRight);
            AddColumn("SalaryTypeName", Messages.SalaryType, 100);
            AddColumn("DueDate", Messages.DueDate, 120, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("RecivedDate", Messages.DeliveryDate, 120, DataGridViewContentAlignment.MiddleCenter);
            AddColumn("BranchName", Messages.Branch, 200);

            dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void InitializeDropDowns()
        {
            cmbEmployee.DisplayMember = "Name";
            cmbEmployee.ValueMember = "Id";
            cmbEmployee.DataSource = dropDownBusiness.LoadEmployessAsync();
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
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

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
                        cmbEmployee.DisplayMember = "Name";
                        cmbEmployee.ValueMember = "Id";
                        cmbEmployee.DataSource = employeesList;
                        cmbEmployee.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbEmployee.DataSource = null;
                        cmbEmployee.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbEmployee.DataSource = null;
                    cmbEmployee.SelectedIndex = 0;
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

        private async void btnShowSalaries_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMonth.SelectedIndex <= 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectMonthFirst, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SplashScreenManager.ShowDefaultWaitForm(Messages.Loading, Messages.PleaseWait);

                int month = cmbMonth.SelectedIndex;
                int year = int.Parse(cmbYear.Text);

                var bus = CreateEmployeesBusiness();
                await bus.GenerateSalariesAsync(month, year, Program.Session_Id);

                currentPageNumber = 1;
                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorGeneratingSalaries, ex.Message));
            }
            finally
            {
                SplashScreenManager.CloseDefaultWaitForm();
            }
        }

        private void btnPaySalary_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dataGridView1.CurrentRow != null)
            {
                string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();
                var existItem = uow.db.tbl_salary.FirstOrDefault(x => x.IsDeleted != true && x.Id == s && x.SysK == Program.SysK);
                if (existItem != null)
                {
                    frmGiveSalary f = new frmGiveSalary(s);
                    f.ShowDialog();
                    ShowData(currentPageNumber);
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRowFirst, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => ShowData(currentPageNumber);

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRowFirst, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string message = dataGridView1.SelectedRows.Count == 1 ? Messages.ConfirmDeleteSingleItem : Messages.ConfirmDeleteMultipleItems;
            if (DevExpress.XtraEditors.XtraMessageBox.Show(message, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var bus = CreateEmployeesBusiness();

                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    string id = row.Cells["Id"].Value.ToString();
                    await bus.DeleteSalaryAsync(id);
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringDeletingWithNewline, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnSearchEmployee_Click(object sender, EventArgs e)
        {
            var f = new frmAllEmployees();
            f.ShowDialog();

            if (f.selectedId != null)
            {
                cmbEmployee.SelectedValue = f.selectedId;
            }
            f.Dispose();
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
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

        #endregion

        #region TextBoxes & Filters

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                currentPageNumber = 1;
                ShowData(currentPageNumber);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void rbDone_CheckedChanged(object sender, EventArgs e)
        {
            btnPaySalary.Enabled = !rbDone.Checked;
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void rbNotDone_CheckedChanged(object sender, EventArgs e)
        {
            btnPaySalary.Enabled = !rbDone.Checked;
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void CBEmployee_CheckedChanged(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBEmployee.Checked)
            {
                currentPageNumber = 1;
                ShowData(currentPageNumber);
            }
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        #endregion
        
    }
}