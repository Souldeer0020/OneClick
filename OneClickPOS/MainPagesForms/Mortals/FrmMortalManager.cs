using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Mortals
{
    public partial class FrmMortalManager : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        public FrmMortalManager()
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

            #region Load Dropdowns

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

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Number,
                Width = 100,
                Name = "number",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StoreName,
                Width = 180,
                Name = "store_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Date,
                Width = 150,
                Name = "DateString",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StoreManager,
                Width = 100,
                Name = "storeManager",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.BranchManager,
                Width = 150,
                Name = "branchManager",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.FirstWitness,
                Width = 150,
                Name = "firstWittness",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.SecondWitness,
                Width = 150,
                Name = "secondWitness",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Branch,
                Width = 200,
                Name = "BranchName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.UserName,
                Width = 150,
                Name = "user_name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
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

        #region Events

        private async void FrmMortalManager_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("Mortals", "سجل ادارة الهالك", "عرض", "سجل ادارة الهالك ", null, null, null);

            await ShowData();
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

        private async Task ShowData()
        {
            try
            {
                dataGridView1.Rows.Clear();

                var sm = new MortalSM();

                if (CBCasher.Checked && cmbCasher.SelectedIndex != -1 && cmbCasher.SelectedValue != null)
                    sm.CashierId = cmbCasher.SelectedValue.ToString();

                if (CBStore.Checked && cmbStore.SelectedIndex != -1 && cmbStore.SelectedValue != null)
                    sm.StoreId = cmbStore.SelectedValue.ToString();

                sm.BranchId = GetSelectedBranchId();

                if (CBDateFrom.Checked)
                    sm.FromDate = dtpFrom.Value;

                if (CBDateTo.Checked)
                    sm.ToDate = dtpTo.Value;

                var result = await CreateMortalsBusiness().GetAsync(
                    new PaginationDTO
                    {
                        Page = 1,
                        PageSize = 100000
                    },
                    sm);

                var data = result.Data.ToList();

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    string search = txtSearch.Text.Trim();

                    data = data.Where(x =>
                            x.No.ToString() == search ||
                            (!string.IsNullOrEmpty(x.StoreName) &&
                             x.StoreName.Contains(search)))
                        .ToList();
                }

                foreach (var item in data)
                {
                    dataGridView1.Rows.Add(
                        item.Id,
                        item.No,
                        item.StoreName,
                        $"{item.Date} - {item.Time}",
                        item.StoreManager,
                        item.BranchManager,
                        item.FirstWittness,
                        item.SecondWitness,
                        item.BranchName,
                        item.UserName);
                }

                lblRowCount.Text = dataGridView1.Rows.Count.ToString();

                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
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
            if (cbBranch.Checked && cmbBranches.SelectedValue != null)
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
                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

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

        private void LoadStoresForSelectedBranch()
        {
            try
            {
                if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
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

        private MortalsBusiness CreateMortalsBusiness()
        {
            return new MortalsBusiness(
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

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmMortalAddEdit().ShowDialog();
            await ShowData();
        }

        private async void btnDetails_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (ImportantFunctions.CheckPermission(sender) == false)
                    return;

                string id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                var f = new frmMortalAddEdit(id).ShowDialog();
                await ShowData();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            if (dataGridView1.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.SelectRow,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteWaste,
                Messages.Attention,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            bool result = await CreateMortalsBusiness().DeleteAsync(id);

            if (result)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Delete,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await ShowData();
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            FrmReports.frmInventoryAdjustmentcs f = new FrmReports.frmInventoryAdjustmentcs();
            f.ShowDialog();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await ShowData();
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
    }
}