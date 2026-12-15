using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickPOS.FrmReports;

namespace OneClickPOS.Vendors
{
    public partial class FrmVendorDiscountsManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        int currentPageNumber = 1;
        int totalPagesNumber = 1;

        public FrmVendorDiscountsManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            panel1.BackColor = ImportantFunctions.color;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            cmbCasher.DisplayMember = "Name";
            cmbCasher.ValueMember = "Id";
            cmbCasher.DataSource = dropDownBusiness.LoadUsers();

            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        #region Events

        private void FrmVendorDiscountsManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("VendorsDiscounts", "سجل خصم الموردين", "عرض", "عرض سجل خصم الموردين", null, null, null);
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var bus = CreateVendorsBusiness();

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new VendorDiscountsSM();

                // Filters
                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text)
                    && int.TryParse(numNoFrom.Text, out int from))
                    sm.FromNum = from;

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text)
                    && int.TryParse(numNoTo.Text, out int to))
                    sm.ToNum = to;

                if (CBCasher.Checked && cmbCasher.SelectedValue != null)
                    sm.CasherId = cmbCasher.SelectedValue.ToString();

                if (cbBranch.Checked && cmbBranches.SelectedValue != null)
                {
                    sm.BranchId = Convert.ToInt32(cmbBranches.SelectedValue);
                }
                else
                {
                    sm.BranchId = null;
                }

                var result = await bus.GetVendorDiscounts(dto, sm);

                // Binding
                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = null;
                dgvDetails.DataSource = result.Data;

                // Pagination
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // Buttons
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private VendorBusiness CreateVendorsBusiness()
        {
            return new VendorBusiness(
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

            var f = new frmAddVendorDiscount().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                frmAddVendorDiscount f = new frmAddVendorDiscount(s);
                f.ShowDialog();
                ShowData(currentPageNumber);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string deleteMessage = "هل تريد حذف هذا الصف؟".GetLocalized("Are you sure you want to delete this row?");
            if (DevExpress.XtraEditors.XtraMessageBox.Show(deleteMessage, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();

                    var bus = CreateVendorsBusiness();

                    await bus.DeleteVendorDiscountAsync(id, Program.Casher_Id);

                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // إعادة تحميل البيانات
                    ShowData(currentPageNumber);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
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

        private void lblRowCount_Click(object sender, EventArgs e)
        {

        }

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                bool hasAllBranchesAccess =
                    userBusiness.IsAdmin(Program.Casher_Id) ||
                    Program.CurrentUserPermissions.Contains(286);

                var sm = new VendorDiscountsSM();

                if (CBNoFrom.Checked && !string.IsNullOrWhiteSpace(numNoFrom.Text)
                    && int.TryParse(numNoFrom.Text.Trim(), out int from))
                    sm.FromNum = from;

                if (CBNoTo.Checked && !string.IsNullOrWhiteSpace(numNoTo.Text)
                    && int.TryParse(numNoTo.Text.Trim(), out int to))
                    sm.ToNum = to;

                if (CBCasher.Checked && cmbCasher.SelectedValue != null)
                    sm.CasherId = cmbCasher.SelectedValue.ToString();

                if (hasAllBranchesAccess)
                {
                    if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                        int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
                    {
                        sm.BranchId = bId;
                    }
                    else
                    {
                        sm.BranchId = null;
                    }
                }
                else
                {
                    sm.BranchId = Program.currentBranch?.Id;
                }

                string search = txtSearch?.Text?.Trim() ?? "";
                bool isArabic = true;

                var bus = CreateVendorsBusiness();
                var data = await bus.GetVendorDiscountsReportAsync(sm, search, isArabic);

                OneClickPOS.FrmReports.PrepareReport.ViewReport(
                    null,
                    data.ReportName,
                    data.ReportTitle,
                    data.Pairs ?? new Dictionary<string, object>(),
                    data.DataTable
                );
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
    }
}
