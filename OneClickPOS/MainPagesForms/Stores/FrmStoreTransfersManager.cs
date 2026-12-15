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

namespace OneClickPOS.Stores
{
    public partial class FrmStoreTransfersManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        private int currentPageNumber = 1;
        private int totalPagesNumber = 1;

        public FrmStoreTransfersManager()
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

        private void FrmStoreTransfersManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tble_stock_transfers", " سجل التحويل المخزني", "عرض", "عرض سجل التحويل المخزني الموردين", null, null, null);
        }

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
                var dto = new PaginationDTO
                {
                    Page = pageNumber,
                    PageSize = d.pageRowsCount,
                    Search = txtSearch.Text
                };

                var sm = new StoreTransferSM();

                // Filters
                if (CBNoFrom.Checked && int.TryParse(numNoFrom.Text, out int fromNum))
                    sm.FromNum = fromNum;

                if (CBNoTo.Checked && int.TryParse(numNoTo.Text, out int toNum))
                    sm.ToNum = toNum;

                if (CBDateFrom.Checked)
                    sm.FromDate = dtpFrom.Value.Date;

                if (CBDateTo.Checked)
                    sm.ToDate = dtpTo.Value.Date;

                if (CBStoreFrom.Checked && cmbStoreFrom.SelectedIndex != -1 && cmbStoreFrom.SelectedValue != null)
                    sm.StoreFrom = cmbStoreFrom.SelectedValue.ToString();

                if (CBStoresTo.Checked && cmbStoreTo.SelectedIndex != -1 && cmbStoreTo.SelectedValue != null)
                    sm.StoreTo = cmbStoreTo.SelectedValue.ToString();

                sm.BranchId = GetSelectedBranchId();

                var bus = CreateInventoryTransferBusiness();

                var result = await bus.GetStoreTransfers(dto, sm);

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

                cbBranch.Checked = true;
                cbBranch.Enabled = hasAccess;
                cmbBranches.Enabled = hasAccess;

                ConditionDropDownAndCheckBox();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStores(ComboBox cmb, int? branchId = null)
        {
            try
            {
                var data = dropDownBusiness.LoadStores(branchId);

                if (data != null && data.Any())
                {
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.DataSource = data;
                    cmb.SelectedIndex = 0;
                }
                else
                {
                    cmb.DataSource = null;
                    cmb.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingStores, ex.Message));
            }
        }

        private void InitializeDropDowns()
        {
            LoadStores(cmbStoreFrom, null);
            LoadStores(cmbStoreTo, null);
        }

        private void ConditionDropDownAndCheckBox()
        {
            if (cbBranch.Checked && cmbBranches.SelectedValue != null &&
                int.TryParse(cmbBranches.SelectedValue.ToString(), out int bId))
            {
                LoadStores(cmbStoreFrom, bId);
                LoadStores(cmbStoreTo, bId);
            }
            else
            {
                InitializeDropDowns();
            }
        }

        private InventoryTransferBusiness CreateInventoryTransferBusiness()
        {
            return new InventoryTransferBusiness(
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

            var f = new frmStockTransferAddEdit().ShowDialog();
            ShowData(currentPageNumber);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                var cellValue = dgvDetails.CurrentRow.Cells["Id"].Value;
                if (cellValue == null) return;

                string id = cellValue.ToString();

                var f = new frmStockTransferAddEdit(id).ShowDialog();
                ShowData(currentPageNumber);
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRowFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                var cellValue = dgvDetails.CurrentRow.Cells["Id"].Value;
                if (cellValue == null) return;

                string id = cellValue.ToString();
                new frmStockTransferDetails(id).ShowDialog();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRowFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = DevExpress.XtraEditors.XtraMessageBox.Show(
                            Messages.ConfirmDeleteItem,
                            Messages.ConfirmDelete,
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var cellValue = dgvDetails.CurrentRow.Cells["Id"].Value;
                if (cellValue == null) return;

                string id = cellValue.ToString();

                var bus = CreateInventoryTransferBusiness();

                bool deleted = await bus.DeleteStockTransferAsync(id);

                if (deleted)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.ConfirmDelete,
                        Messages.Delete,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ShowData(currentPageNumber);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmTransfer_Store f = new FrmReports.frmTransfer_Store();
            f.ShowDialog();
        }

        private void btnSearsh_Click(object sender, EventArgs e)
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

        #region TextBoxes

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
            ConditionDropDownAndCheckBox();
        }

        private void cbBranch_CheckedChanged(object sender, EventArgs e)
        {
            ConditionDropDownAndCheckBox();
        }

        #endregion
    }
}