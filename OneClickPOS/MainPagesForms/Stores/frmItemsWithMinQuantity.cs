using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using Extension;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Stores
{
    public partial class frmItemsWithMinQuantity : Form
    {
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private UserBusiness userBusiness;
        private ImportantFunctions d;

        public frmItemsWithMinQuantity()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            #region Load DropDowns

            LoadBranches();

            #endregion

            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Barcode,
                Width = 100,
                Name = "Barcode",
                DataPropertyName = "Barcode",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ItemName,
                Width = 120,
                Name = "ItemName",
                DataPropertyName = "ItemName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ComponentName,
                Width = 120,
                Name = "ComponentName",
                DataPropertyName = "ComponentName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Unit,
                Width = 120,
                Name = "unitName",
                DataPropertyName = "UnitName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.OpeningBalance,
                Width = 90,
                Name = "open_balance",
                DataPropertyName = "OpenBalance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.IncomingQuantity,
                Width = 100,
                Name = "stock_in",
                DataPropertyName = "StockIn",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.OutgoingQuantity,
                Width = 100,
                Name = "stock_out",
                DataPropertyName = "StockOut",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CurrentBalance,
                Width = 120,
                Name = "Stock",
                DataPropertyName = "Balance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.MinimumLimit,
                Width = 90,
                Name = "MinQuantity",
                DataPropertyName = "MinQuantity",
                SortMode = DataGridViewColumnSortMode.Automatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Unit,
                Width = 120,
                Name = "unitId",
                SortMode = DataGridViewColumnSortMode.Automatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                CellTemplate = new DataGridViewTextBoxCell() { },
                Visible = false,
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.StoreName,
                Width = 120,
                Name = "StoreName",
                DataPropertyName = "StoreName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Branch,
                Width = 200,
                Name = "BranchName",
                DataPropertyName = "BranchName",
                SortMode = DataGridViewColumnSortMode.Automatic,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells,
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

        private void frmItemsWithMinQuantity_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_items", "عرض كشكول النواقص", "عرض كشكول النواقص", "عرض كشكول النواقص", null, null, null);
        }

        private void frmItemsWithMinQuantity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                this.Close();
            }
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowData();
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

        private void ShowData()
        {
            try
            {
                var bus = CreateStoreBusiness();

                var dto = new MinQuantitySM
                {
                    BranchId = GetSelectedBranchId(),
                    BranchName = cbBranch.Checked && cmbBranches.SelectedIndex != -1 ? cmbBranches.Text : Messages.AllBranches,

                    StoreId = CBStores.Checked && cmbStores.SelectedIndex != -1 && cmbStores.SelectedValue != null
                        ? cmbStores.SelectedValue.ToString()
                        : null,

                    StoreName = CBStores.Checked && cmbStores.SelectedIndex != -1
                        ? cmbStores.Text
                        : Messages.AllStores,

                    Search = txtSearch.Text,
                    Type = cmbType.SelectedIndex
                };

                var result = bus.GetShortageItems(dto);

                dgDetails.AutoGenerateColumns = false;
                dgDetails.DataSource = result;

                lblRowCount.Text = result.Rows.Count.ToString();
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

        private StoreBusiness CreateStoreBusiness()
        {
            return new StoreBusiness(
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

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            btnCustomSearch.Enabled = false;
            ShowData();
            btnCustomSearch.Enabled = true;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable source = dgDetails.ToDataTable();
            ReportMaker.PrepareReport.ViewReport(
                query: null,
                ReportName: POSLanguageHelper.IsEnglish ? "ItemsWithMinQuantity_EN.rpt" : "ItemsWithMinQuantity.rpt",
                Title: Messages.Shortcomings,
                Controls: null,
                dataSource: source);
        }

        #endregion

        #region TextBoxes

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData();
            }
        }

        #endregion
    }
}