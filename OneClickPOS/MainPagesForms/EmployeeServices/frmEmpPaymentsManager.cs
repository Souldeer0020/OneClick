using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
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
    public partial class frmEmpPaymentsManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public frmEmpPaymentsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            #region Load DropDowns
            
            LoadBranches();

            #endregion
            
            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            
            ShowData(currentPageNumber);
        }

        #region Events

        private void frmEmpPaymentsManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employee_payments", "سجل سداد الموظفين", "عرض سجل سداد الموظفين", "عرض سجل سداد الموظفين", null, null, null);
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
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorFetchingBranch + ex.Message);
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
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingEmployees, ex.Message) );
            }
        }

        private async void ShowData(int pageNumber)
        {
            try
            {
                var employeesBusiness = CreateEmployeesBusiness();

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new AdvanceSM();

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
                else
                {
                    sm.BranchId = null;
                }

                var result = await employeesBusiness.GetEmployeesPayments(dto, sm);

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
            {
                new frmEmployeePaymentsData().ShowDialog();
                ShowData(currentPageNumber);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            frmEmployeePaymentsData f = new frmEmployeePaymentsData(s, "تعديل");
            f.ShowDialog();
            ShowData(currentPageNumber);
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dataGridView1.CurrentRow == null)
            {
                XtraMessageBox.Show(Messages.SelectRow);
                return;
            }

            if (XtraMessageBox.Show(Messages.ConfirmDeleteClientPayment, Messages.Warning, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string id = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            btnDelete.Enabled = false; // افترض اسم الزر button1 = btnDelete

            try
            {
                EmployeesBusiness bus = new EmployeesBusiness(uow);
                bool success = await bus.DeleteEmployeePaymentAsync(id);

                if (success)
                {
                    XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowData(currentPageNumber); // تحديث الداتا
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"{Messages.paymentCantBeDeleted}\n" + ex.Message);
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            FrmReports.frmEmpPaymentsManager frm = new FrmReports.frmEmpPaymentsManager();
            frm.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
