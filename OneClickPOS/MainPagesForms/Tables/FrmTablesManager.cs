using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickBusiness.SearchModel;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using OneClickPOS.MainPagesForms;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainCodes
{
    public partial class frmTablesManager : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        TableBusiness tableBusiness;
        ImportantFunctions d;

        public frmTablesManager()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);

            userBusiness = new UserBusiness(uow);
            dropDownBusiness = new DropDownBusiness(uow);
            tableBusiness = new TableBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion
        }

        private async void frmTablesManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_Tables", "شاشة الطاولات", "عرض", "عرض شاشة الطاولات", null, null, null);
            await ShowData();
        }

        #region Buttons

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmTablesAddEdit().ShowDialog();
            await ShowData();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow != null)
            {
                string s = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();
                frmTablesAddEdit f = new frmTablesAddEdit((s));
                f.ShowDialog();
                await ShowData();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            if (dgvDetails.CurrentRow == null)
            {
                XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (XtraMessageBox.Show(
                Messages.ConfirmDeleteRow,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string id = dgvDetails.CurrentRow.Cells["Id"].Value.ToString();


                var tableBusiness = CreateTableBusiness();
                var deletedTable = await tableBusiness.DeleteTableAsync(id);

                if (deletedTable == null)
                {
                    XtraMessageBox.Show(Messages.ItemNotFound, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ===== اللوج هنا فقط =====
                d.InsertIntoLog(
                    "tbl_Tables",
                    "شاشة الطاولات",
                    "حذف",
                    "حذف الطاولة رقم " + deletedTable.No,
                    null,
                    null,
                    deletedTable.Id
                );

                XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Delete, MessageBoxButtons.OK, MessageBoxIcon.Information);
                await ShowData();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
           await ShowData();
        }

        #endregion

        #region Methods

        private async Task ShowData()
        {
            try
            {
                if (cmbBranches.SelectedValue == null)
                {
                    XtraMessageBox.Show(Messages.MustSelectBranch);
                    return;
                }

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 1000,
                    Search = txtSearch.Text
                };

                var sm = new TableSM
                {
                    BranchId = int.Parse(cmbBranches.SelectedValue.ToString()),
                    HallId = cmbTableCategories.SelectedValue?.ToString()
                };

                // Filters
                if (CBNoFrom.Checked && int.TryParse(numNoFrom.Text, out int noFrom))
                    sm.TableNoFrom = noFrom;

                if (CBNoTo.Checked && int.TryParse(numNoTo.Text, out int noTo))
                    sm.TableNoTo = noTo;

                if (CBChairCountFrom.Checked && int.TryParse(numChairCountFrom.Text, out int chairFrom))
                    sm.ChairNoFrom = chairFrom;

                if (CBChairCountTo.Checked && int.TryParse(numChairCountTo.Text, out int chairTo))
                    sm.ChairNoTo = chairTo;

                var tableBusiness = CreateTableBusiness();
                var result = await tableBusiness.GetAllAsync(dto, sm);

                dgvDetails.AutoGenerateColumns = false;
                dgvDetails.DataSource = result.Data;
                
                lblRowCount.Text = result.TotalCounts.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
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

                cmbBranches.Enabled = hasAccess;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private TableBusiness CreateTableBusiness()
        {
            return new TableBusiness(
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

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                await ShowData();
            }
        }

        #endregion

        #region DropDowns

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBranches.SelectedValue != null)
            {
                int BranchId = int.Parse(cmbBranches.SelectedValue.ToString());

                cmbTableCategories.DisplayMember = "Name";
                cmbTableCategories.ValueMember = "Id";
                cmbTableCategories.DataSource = dropDownBusiness.LoadTableCategoryBranch(BranchId);
            }
            else
            {
                cmbTableCategories.DataSource = null;
                cmbTableCategories.SelectedIndex = -1;
            }
        }

        private async void cmbTableCategories_SelectedValueChanged(object sender, EventArgs e)
        {
            await ShowData();
        }

        #endregion

        #region DataGridVew

        private void dgvDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDetails.Columns[e.ColumnIndex].Name == "colIsAvailable")
            {
                var row = dgvDetails.Rows[e.RowIndex].DataBoundItem as TableVM;

                if (row != null)
                {
                    e.Value = row.IsAvailable ? Messages.Available : Messages.NotAvailable;
                    e.FormattingApplied = true;
                }
            }
        }
        
        #endregion#
        
    }
}
