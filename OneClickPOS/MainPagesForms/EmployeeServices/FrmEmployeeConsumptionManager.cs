using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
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
    public partial class FrmEmployeeConsumptionManager : Form
    {
        private UnitOfWork uow;
        private EmployeesBusiness bus;
        UserBusiness userBusiness;  
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmEmployeeConsumptionManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            bus = new EmployeesBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            panel3.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            #region Load DropDowns
            
            cmbCasher.DisplayMember = "Name";
            cmbCasher.ValueMember = "Id";
            cmbCasher.DataSource = dropDownBusiness.LoadUsers();
            
            cmbSessions.DisplayMember = "Name";
            cmbSessions.ValueMember = "Id";
            cmbSessions.DataSource = dropDownBusiness.LoadAllSessions();

            LoadBranches();

            #endregion

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            
            ShowData(currentPageNumber);
        }

        #region Events

        private void FrmEmployeeConsumptionManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees_consumptions", "سجل استهلاك الموظفين", "عرض سجل استهلاك الموظفين", "عرض سجل استهلاك الموظفين", null, null, null);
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

        private void InitializeDropDowns()
        {
            cmbEmployees.DisplayMember = "Name";
            cmbEmployees.ValueMember = "Id";
            cmbEmployees.DataSource = dropDownBusiness.LoadEmployessAsync();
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

        private async void ShowData(int pageNumber)
        {
            try
            {
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var employeesBusiness = CreateEmployeesBusiness();

                var sm = new EmployeeConsumptionSM();

                // فلترة الكاشير
                if (CBCasher.Checked && cmbCasher.SelectedValue != null)
                    sm.userId = cmbCasher.SelectedValue.ToString();

                // فلترة الموظف
                if (CBEmp.Checked && cmbEmployees.SelectedValue != null)
                    sm.EmployeeId = cmbEmployees.SelectedValue.ToString();

                // فلترة التاريخ
                if (CBDateFrom.Checked)
                    sm.FromDate = dtpFrom.Value.Date;

                if (CBDateTo.Checked)
                    sm.ToDate = dtpTo.Value;

                // فلترة السيشن
                if (CBSelectSession.Checked && cmbSessions.SelectedValue != null)
                    sm.SessionId = cmbSessions.SelectedValue.ToString();

                // فلترة الفرع
                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                }
                else
                {
                    sm.BranchId = null;
                }

                var result = await employeesBusiness.GetAllEmployeesConsumptionAsync(dto, sm);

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

                // Summary 🔥
                lblTotal.Text = (result.Summary.Final ?? 0).ToString("0.00");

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

            new frmEmployeeConsumptionAddEdit().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            FrmEmployeeConsumptionDetail f = new FrmEmployeeConsumptionDetail(s);
            f.ShowDialog();
            ShowData(currentPageNumber);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteItem,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string consumptionId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            try
            {
                EmployeesBusiness bus = new EmployeesBusiness(uow);
                await bus.DeleteEmployeeConsumptionAsync(consumptionId);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ShowData(currentPageNumber);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            FrmReports.frmEmployeeConsumptions frm = new FrmReports.frmEmployeeConsumptions();
            frm.ShowDialog();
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
