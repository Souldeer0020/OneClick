using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Inventory
{
    public partial class FrmInventoryManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmInventoryManager()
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

            var usersList = dropDownBusiness.LoadUsers();
            if (usersList != null && usersList.Any())
            {
                cmbCasher.DisplayMember = "Name";
                cmbCasher.ValueMember = "Id";
                cmbCasher.DataSource = usersList;
                cmbCasher.SelectedIndex = 0;
            }
            else
            {
                cmbCasher.DataSource = null;
                cmbCasher.SelectedIndex = -1;
            }

            LoadBranches();

            #endregion

            ShowData(currentPageNumber);
        }

        #region Events

        private void FrmInventoryManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_Inventory_adjustment", "سجل ادارة الجرد", "عرض", "سجل ادارة الجرد ", null, null, null);
        }

        private void CBBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        private void CBStore_CheckedChanged(object sender, EventArgs e)
        {
            cmbStore.Enabled = CBStore.Checked;
            ShowData(1);
        }

        private void cmbStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBStore.Checked)
            {
                ShowData(1);
            }
        }

        #endregion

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

        #region Methods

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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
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
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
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

        private async void ShowData(int pageNumber)
        {
            try
            {
                var bus = CreateInventorySettlementBusiness();

                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new InventorySettlementSM();

                // Filters
                if (CBCasher.Checked && cmbCasher.SelectedIndex != -1 && cmbCasher.SelectedValue != null)
                    sm.CashierId = cmbCasher.SelectedValue.ToString();

                if (CBStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                    sm.StoreId = cmbStore.SelectedValue.ToString();

                sm.BranchId = GetSelectedBranchId();

                if (CBDateFrom.Checked)
                    sm.FromDate = dtpFrom.Value.Date;

                if (CBDateTo.Checked)
                    sm.ToDate = dtpTo.Value.Date;

                var result = await bus.GetInventorySettlement(dto, sm);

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
                btnLast.Enabled = currentPageNumber < totalPagesNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

        private InventorySettlementBusiness CreateInventorySettlementBusiness()
        {
            return new InventorySettlementBusiness(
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

            var f = new frmInventoryAddEdit().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow != null)
            {
                if (ImportantFunctions.CheckPermission(sender) == false)
                    return;

                string id = dgvDetails.CurrentRow.Cells[0].Value.ToString();
                var f = new frmInventoryAddEdit(id).ShowDialog();
                ShowData(currentPageNumber);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteInventory, Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string inventory_Id = dgvDetails.CurrentRow.Cells[0].Value.ToString();

            var bus = CreateInventoryBusiness();
            bool deleted = await bus.DeleteInventoryAdjustmentAsync(inventory_Id);

            if (deleted)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.DeletedSuccessfully,
                    Messages.Delete, MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ShowData(currentPageNumber);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorDuringDeleting);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmInventoryAdjustmentcs f = new FrmReports.frmInventoryAdjustmentcs();
            f.ShowDialog();
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData(1);
        }

        private void btnPrintInventoryComponent_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmInventoryComponentReport f = new FrmReports.frmInventoryComponentReport();
            f.ShowDialog();
        }

        private void btnPrintInventoryProduct_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmInventoryReport f = new FrmReports.frmInventoryReport();
            f.ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(1);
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
                ShowData(1);
            }
        }

        #endregion

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}