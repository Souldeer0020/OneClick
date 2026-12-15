using OneClickBusiness.Business;
using DevExpress.XtraEditors;
using OneClickBusiness.DTOS;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using OneClickData;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmEmployeeManage : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public frmEmployeeManage()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            #region Dropdowns

            LoadBranches();

            #endregion

            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            ShowData(currentPageNumber);
        }

        private void frmEmployeeManage_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_employees", "سجل الموظفين", "عرض سجل الموظفين", "عرض سجل الموظفين", null, null, null);
        }

        #region Methods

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

                int? branchId = (cbBranch.Checked && cmbBranches.SelectedValue != null)
                    ? (int?)Convert.ToInt32(cmbBranches.SelectedValue)
                    : null;

                var result = await employeesBusiness.GetAllEmployeeAsync(dto, branchId);

                // Binding
                dgDetails.AutoGenerateColumns = false;
                dgDetails.DataSource = null;
                dgDetails.DataSource = result.Data;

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

        private void LoadBranches()
        {
            try
            {
                // 1. إلغاء اشتراك الأحداث مؤقتاً لتجنب إطلاق الأحداث أثناء التحميل
                cmbBranches.SelectedIndexChanged -= cmbBranches_SelectedIndexChanged;
                cbBranch.CheckedChanged -= cbBranch_CheckedChanged;

                // 2. تعبئة البيانات وتحديد الخصائص بالترتيب الصحيح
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
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
            finally
            {
                // 3. إحياء الأحداث مرة أخرى بعد اكتمال الضبط
                cmbBranches.SelectedIndexChanged += cmbBranches_SelectedIndexChanged;
                cbBranch.CheckedChanged += cbBranch_CheckedChanged;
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

            new frmEmployeeDataa().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgDetails.CurrentRow != null)
            {
                string s = dgDetails.CurrentRow.Cells["Id"].Value.ToString();

                frmEmployeeDataa f = new frmEmployeeDataa(s);
                f.ShowDialog();
                ShowData(currentPageNumber);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            FrmReports.frmEmployeeData frm = new FrmReports.frmEmployeeData();
            frm.ShowDialog();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            try
            {
                if (dgDetails.CurrentRow == null)
                {
                    XtraMessageBox.Show(Messages.SelectRow);
                    return;
                }

                if (XtraMessageBox.Show(Messages.ConfirmDeleteEmployee, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                string id = dgDetails.CurrentRow.Cells["Id"].Value.ToString();

                btnDelete.Enabled = false; // افترض اسم الزر button1 = btnDelete

                var dto = new EmployeeDeleteDto
                {
                    ID = id
                };

                var employeesBusiness = CreateEmployeesBusiness();
                bool success = await employeesBusiness.DeleteEmployeeAsync(dto);

                if (success)
                {
                    XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowData(currentPageNumber);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.CannotDeleteEmployeeLinked, ex.Message, Environment.NewLine));
            }
            finally
            {
                btnDelete.Enabled = true;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            FrmReports.frmEmployees frm = new FrmReports.frmEmployees();
            frm.ShowDialog();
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

        #region Texts

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region Events

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        #endregion

    }
}
