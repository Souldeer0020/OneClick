using OneClickBusiness.Common.Enums;
using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System;
using System.Linq;
using OneClickBusiness.Resources;
using System.Collections.Generic;
using OneClickPOS.FrmReports;

namespace OneClickPOS.Inventory
{
    public partial class FrmReceiptPermissions : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmReceiptPermissions()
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

            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        #region Helpers

        private int? GetSelectedBranchId()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null &&
                int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
        }

        #endregion

        #region Events

        private void FrmReceiptPermissions_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_stock_Inventory", " سجل اذن الأستلام", "عرض", "عرض سجل اذن الأستلام", null, null, null);
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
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

                var sm = new VoucherSM
                {
                    Type = VoucherType.Receipt, // استلام
                };

                // 📅 From
                if (CBDateFrom.Checked)
                    sm.FromDate = dtpFrom.Value.Date;

                // 📅 To
                if (CBDateTo.Checked)
                    sm.ToDate = dtpTo.Value.Date;

                // 🏬 Store
                if (CBStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                    sm.StoreId = cmbStore.SelectedValue.ToString();

                // 🏢 Branch
                sm.BranchId = GetSelectedBranchId();

                var bus = CreateInventoryVoucherBusiness();
                var result = await bus.GetVouchers(dto, sm);

                // =========================
                // 📊 Binding
                // =========================
                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = null;
                dgvDetails.DataSource = result.Data;

                // =========================
                // 🔢 Pagination
                // =========================
                currentPageNumber = result.PageNumber;
                totalPagesNumber = result.TotalPages;

                lblCurrentPage.Text = result.TotalCounts == 0 ? "0" : currentPageNumber.ToString();
                lblLastPage.Text = result.TotalCounts == 0 ? "0" : totalPagesNumber.ToString();
                lblRowCount.Text = result.TotalCounts.ToString();

                // =========================
                // 🔘 Buttons
                // =========================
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

        private void InitializeDropDowns()
        {
            var storesList = dropDownBusiness.LoadStores();
            if (storesList != null && storesList.Any())
            {
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = storesList;
                cmbStore.SelectedIndex = 0;
            }
            else
            {
                cmbStore.DataSource = null;
                cmbStore.SelectedIndex = -1;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (CBBranch.Checked && cmbBranch.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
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
                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";
                cmbBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                if (Program.currentBranch != null)
                {
                    cmbBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranch.Enabled = hasAccess;
                CBBranch.Enabled = hasAccess;
                CBBranch.Checked = true;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch,ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                {
                    var storesList = dropDownBusiness.LoadStores(branchId);

                    if (storesList != null && storesList.Any())
                    {
                        cmbStore.DisplayMember = "Name";
                        cmbStore.ValueMember = "Id";
                        cmbStore.DataSource = storesList;
                        cmbStore.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbStore.DataSource = null;
                        cmbStore.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbStore.DataSource = null;
                    cmbStore.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private InventoryVoucherBusiness CreateInventoryVoucherBusiness()
        {
            return new InventoryVoucherBusiness(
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

        private void btnShow_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            string Id = null;

            try
            {
                Id = dgvDetails.CurrentRow.Cells["Id"].Value?.ToString();
            }
            catch (Exception)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.noPermissionSelected);
            }

            if (Id != null)
            {
                frmPermissionDetails f = new frmPermissionDetails(Id);
                f.ShowDialog();
            }
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        #endregion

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

                var sm = new VoucherSM
                {
                    Type = VoucherType.Receipt,
                    BranchId = hasAllBranchesAccess
                        ? GetSelectedBranchId()
                        : Program.currentBranch?.Id
                };

                if (CBDateFrom.Checked)
                    sm.FromDate = dtpFrom.Value.Date;

                if (CBDateTo.Checked)
                    sm.ToDate = dtpTo.Value.Date;

                if (CBStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                    sm.StoreId = cmbStore.SelectedValue.ToString();

                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                var bus = CreateInventoryVoucherBusiness();
                var data = await bus.GetVouchersReportAsync(sm, search, sortingDto, isArabic);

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