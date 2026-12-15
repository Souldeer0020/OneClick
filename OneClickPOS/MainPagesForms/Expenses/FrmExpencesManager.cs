using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using System.Linq;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmExpencesManager : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmExpencesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Dropdowns

            cmbCasher.DisplayMember = "Name";
            cmbCasher.ValueMember = "Id";
            cmbCasher.DataSource = dropDownBusiness.LoadUsers();

            cmbExpencesType.DisplayMember = "Name";
            cmbExpencesType.ValueMember = "Id";
            cmbExpencesType.DataSource = dropDownBusiness.LoadExpensesSide();

            LoadBranches();

            #endregion

            // أول اليوم 00:00:00
            dtpFrom.Value = DateTime.Today; 

            // آخر اليوم 23:59:59
            dtpTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            ShowData(currentPageNumber);
        }

        private void FrmExpencesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_expences", " سجل المصروفات", "عرض", "عرض سجل المصروفات", null, null, null);
        }

        #region Buttons

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OpenDrawerFirst);
            }
            else
            {
                var f = new frmExpenceAddEdit().ShowDialog();

                ShowData(currentPageNumber);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.OpenDrawerFirst);
            }
            else
            {
                if (dataGridView1.CurrentRow != null)
                {
                    string s = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

                    frmExpenceAddEdit f = new frmExpenceAddEdit((s));
                    f.ShowDialog();
                    ShowData(currentPageNumber);
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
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

            if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmDeleteExpense, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // جلب Id من الصف المحدد
            string expenceId = dataGridView1.CurrentRow.Cells["Id"].Value.ToString();

            var bus = CreateExpensesBusiness();
            bool deleted = await bus.DeleteExpenceAsync(expenceId);
            if (deleted)
            {
                // تسجيل اللوج
                var clName = dataGridView1.CurrentRow.Cells["expence_name"].Value.ToString();
                var clNo = dataGridView1.CurrentRow.Cells["No"].Value.ToString();
                d.InsertIntoLog("tbl_expences", "سجل المصروفات", "حذف", $"حذف بيان مصروف باسم {clName} رقم المصروف {clNo}", null, null, expenceId);

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);

                // إعادة تحميل البيانات
                ShowData(currentPageNumber);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringDeleting, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmExpencesReport f = new FrmReports.frmExpencesReport();
            f.ShowDialog();
        }

        private void btnReport80_Click(object sender, EventArgs e)
        {
            FrmReports.frmExpencesReportSmall f = new FrmReports.frmExpencesReportSmall();
            f.ShowDialog();
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPageNumber = 1;
            ShowData(currentPageNumber);
        }

        private void btnLastPage_Click(object sender, EventArgs e)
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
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
                    Search = txtSearch.Text
                };

                var sm = new ExpencesSM();

                // فلترة الأرقام
                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text))
                    sm.FromNum = int.Parse(numNoFrom.Text);

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text))
                    sm.ToNum = int.Parse(numNoTo.Text);

                // فلترة التاريخ
                if (CBFrom.Checked)
                    sm.FromDate = dtpFrom.Value;

                if (CBTo.Checked)
                    sm.ToDate = dtpTo.Value;

                // فلترة الكاشير
                if (CBCasher.Checked && cmbCasher.SelectedValue != null)
                    sm.CasherId = cmbCasher.SelectedValue.ToString();

                // فلترة النوع
                if (cbSide.Checked && cmbExpencesType.SelectedValue != null)
                    sm.ExpencesSideId = cmbExpencesType.SelectedValue.ToString();

                // فلترة الفرع
                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                }
                else
                {
                    sm.BranchId = null;
                }

                var bus = CreateExpensesBusiness();
                var result = await bus.GetAllAsync(dto, sm);

                // Binding
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = result.Data;

                // تنسيق القيمة
                if (dataGridView1.Columns["Value"] != null)
                    dataGridView1.Columns["Value"].DefaultCellStyle.Format = "0.0";

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // Summary
                lblTotal.Text = result.Summary.TotalExpences.ToString();

                // 🔹 Buttons
                btnFirst.Enabled = currentPageNumber > 1;
                btnPrevious.Enabled = currentPageNumber > 1;
                btnNext.Enabled = currentPageNumber < totalPagesNumber;
                btnLastPage.Enabled = currentPageNumber < totalPagesNumber;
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
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();
                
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
        }

        private ExpensesBusiness CreateExpensesBusiness()
        {
            return new ExpensesBusiness(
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
