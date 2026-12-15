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
namespace OneClickPOS.Stores
{
    public partial class FrmStockManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmStockManager()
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

            cmbType.SelectedIndex = 0;

            #region LoadDropdowns

            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        #region Events

        private void FrmStockManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog(null, "سجل رصيد المخزن", "عرض", "عرض سجل رصيد المخزن", null, null, null);
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData(currentPageNumber);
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

        #region Helpers

        private int? GetSelectedBranchId()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                return branchId;
            }
            return null;
        }

        #endregion

        #region Methods

        private async void ShowData(int pageNumber)
        {
            try
            {
                var bus = CreateInventoryBusiness();

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new StoreBalanceSM
                {
                    Type = cmbType.SelectedIndex,
                    ShowMinQuantityOnly = cbMinQ.Checked,
                    ShowZeroBalance = cbZeroBalance.Checked
                };

                if (CBStores.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null)
                    sm.StoreId = cmbStores.SelectedValue.ToString();

                sm.BranchId = GetSelectedBranchId();

                var result = await bus.GetStoreBalanceAsync(dto, sm);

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

                // Summary 🔥
                lblTotal.Text = (result.Summary.CurrentBalance ?? 0).ToString("0.000");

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

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
                {
                    var storesList = dropDownBusiness.LoadStores(branchId);

                    if (storesList != null && storesList.Any())
                    {
                        cmbStores.DisplayMember = "Name";
                        cmbStores.ValueMember = "Id";
                        cmbStores.DataSource = storesList;
                        cmbStores.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbStores.DataSource = null;
                        cmbStores.SelectedIndex = -1;
                    }
                }
                else
                {
                    cmbStores.DataSource = null;
                    cmbStores.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
            }
        }

        private void InitializeDropDowns()
        {
            var storesList = dropDownBusiness.LoadStores();
            if (storesList != null && storesList.Any())
            {
                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = storesList;
                cmbStores.SelectedIndex = 0;
            }
            else
            {
                cmbStores.DataSource = null;
                cmbStores.SelectedIndex = -1;
            }
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
            {
                LoadStoresForSelectedBranch();
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private InventoryBusiness CreateInventoryBusiness()
        {
            return new InventoryBusiness(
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

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(currentPageNumber);
            }
        }

        #endregion

        #region Buttons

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

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPageNumber = totalPagesNumber;
            ShowData(currentPageNumber);
        }

        #endregion

        #region DataGridView

        private void dgvDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetails.CurrentRow != null && dgvDetails.CurrentRow.Index != -1)
            {
                string UnitId = dgvDetails.CurrentRow.Cells["unitId"].Value.ToString();
                decimal Quantity = Convert.ToDecimal(dgvDetails.CurrentRow.Cells["Stock"].Value.ToString());
                new OneClickPOS.Stores.frmBalanceInMultiUnits(Quantity, UnitId).ShowDialog();
            }
        }

        private void dgvDetails_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.Type == ScrollEventType.EndScroll)
                DevExpress.XtraEditors.XtraMessageBox.Show("Test");
        }

        #endregion

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                bool hasAllBranchesAccess =
                    userBusiness.IsAdmin(Program.Casher_Id) ||
                    Program.CurrentUserPermissions.Contains(286);

                var sm = new StoreBalanceSM
                {
                    Type = cmbType.SelectedIndex,
                    ShowMinQuantityOnly = cbMinQ.Checked,
                    ShowZeroBalance = cbZeroBalance.Checked,
                    BranchId = hasAllBranchesAccess
                        ? GetSelectedBranchId()
                        : Program.currentBranch?.Id
                };

                if (CBStores.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null)
                {
                    sm.StoreId = cmbStores.SelectedValue.ToString();
                }

                string search = txtSearch?.Text?.Trim() ?? "";
                SortingDto sortingDto = null;
                bool isArabic = true;

                using (var reportUow = new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id))
                {
                    var reportsBusiness = new ReportsBusiness(reportUow);
                    var data = await reportsBusiness.GetStoreBalanceReportAsync(sm, search, sortingDto, isArabic);

                    OneClickPOS.FrmReports.PrepareReport.ViewReport(
                        null,
                        data.ReportName,
                        data.ReportTitle,
                        data.Pairs ?? new Dictionary<string, object>(),
                        data.DataTable
                    );
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
    }
}