using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickBusiness.VM;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using Extension;
using System;
using OneClickBusiness.Resources;
using System.Globalization;

namespace OneClickPOS.Mortals
{
    public partial class frmMortalAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        int timer = 0;
        string CurrentBillId = null;
        int? CurrentBillNo = null;

        public frmMortalAddEdit(string MortalId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            panel3.BackColor = ImportantFunctions.color;
            panel5.BackColor = ImportantFunctions.color;
            panel1.BackColor = ImportantFunctions.color;
            panel6.BackColor = ImportantFunctions.color;
            panel7.BackColor = ImportantFunctions.color;
            label12.ForeColor = ImportantFunctions.foreColor;

            txtCurrentBillNum.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtInventoryNumber.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtBarcodeFrom.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtBarcodeTo.KeyPress += ImportantFunctions.textBox1_KeyPress;
            dgvDetails.CellFormatting += dgvDetails_CellFormatting;

            #region LoadDropdowns

            LoadBranches();

            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = dropDownBusiness.LoadCategories();

            cmbComponentCategory.DisplayMember = "Name";
            cmbComponentCategory.ValueMember = "Id";
            cmbComponentCategory.DataSource = dropDownBusiness.LoadComponentCategories();

            #endregion

            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Number,
                Width = 100,
                Name = "i",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Barcode,
                Width = 100,
                Name = "Barcode",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ItemName,
                Width = 100,
                Name = "Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CurrentBalance,
                Width = 100,
                Name = "Balance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Waste,
                Width = 100,
                Name = "MortalCount",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.PurchasePrice,
                Width = 100,
                Name = "ItemPrice",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Total,
                Width = 100,
                Name = "TotalPrice",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Type,
                Width = 100,
                Name = "Type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.UnitName,
                Width = 100,
                Name = "Expr1",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { },
                Visible = false,
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.NewBalance,
                Width = 100,
                Name = "NewBalance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                ReadOnly = true,
                CellTemplate = new DataGridViewTextBoxCell() { }

            });

            Reset();

            if (!string.IsNullOrWhiteSpace(MortalId))
            {
                LoadMortal(MortalId);

                DisableControls();
            }

            txtInventoryNumber.Text = numNo.Value.ToString();
        }

        private void frmMortalAddEdit_Load(object sender, EventArgs e)
        {
            cmbCategory.SelectedIndex = 0;
            cmbStore.SelectedIndex = 0;
            if (cmbStore.SelectedValue != null)
            {
                string storeId = cmbStore.SelectedValue.ToString();
                txtStoreManager.Text = uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId).store_resident;
                txtBranchManager.Text = uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId).tbl_branches.branch_manager;
            }
        }

        #region Mehods

        public async void Reset()
        {
            ImportantFunctions.emptyTextBoxes(panel4);

            CurrentBillId = null;

            dgvDetails.Rows.Clear();

            txtWittness1.Clear();
            txtWittness2.Clear();

            btnPrint.Visible = false;

            timer1.Start();
            timer1.Interval = 1000;

            int nextNo = await CreateMortalsBusiness().GetNoAsync();

            numNo.Value = nextNo;
            CurrentBillNo = nextNo;
            txtCurrentBillNum.Text = nextNo.ToString();
            txtInventoryNumber.Text = nextNo.ToString();
            txtInventoryNumber.Focus();

            string storeId = cmbStore.SelectedValue?.ToString();

            if (!string.IsNullOrEmpty(storeId))
            {
                var store = uow.db.tbl_stores.FirstOrDefault(x => x.Id == storeId);

                if (store != null)
                {
                    txtStoreManager.Text = store.store_resident;
                    txtBranchManager.Text = store.tbl_branches.branch_manager;
                }
            }

            ImportantFunctions.setAutoCompleteTextBox(txtFindProductName, "Name", "tbl_product", "Deleted <> 1");
            ImportantFunctions.setAutoCompleteTextBox(txtFindComponent, "Name", "tbl_component", "IsDeleted <> 1");
            ImportantFunctions.setAutoCompleteTextBox(txtProduct, "Name", "tbl_product", "Deleted <> 1");
            ImportantFunctions.setAutoCompleteTextBox(txtComponent, "Name", "tbl_component", "IsDeleted <> 1");
        }

        private async void ViewControls()
        {
            int max = await CreateMortalsBusiness().GetNoAsync();

            if (int.Parse(txtCurrentBillNum.Text) > max)
            {
                btnSave.Visible = true;

                dgvDetails.Rows.Clear();

                txtInventoryNumber.Clear();
                txtWittness1.Clear();
                txtWittness2.Clear();
                txtStoreManager.Clear();
                txtBranchManager.Clear();

                numNo.Value = max + 1;
            }
            else
            {
                btnSave.Visible = false;
            }

            btnNext.Enabled = true;
        }

        public void GetByInventory(MortalVM mortal)
        {
            if (mortal == null)
                return;

            CurrentBillId = mortal.Id;
            CurrentBillNo = mortal.No;

            numNo.Value = mortal.No;
            txtCurrentBillNum.Text = mortal.No.ToString();
            txtInventoryNumber.Text = mortal.ExternalNumber?.ToString() ?? "";

            var value = mortal.Date + " " + mortal.Time;

            DateTime date;

            if (!DateTime.TryParseExact(
                    value,
                    "dd/MM/yyyy hh:mm tt",
                    new CultureInfo("ar-EG"),
                    DateTimeStyles.None,
                    out date))
            {
                if (!DateTime.TryParseExact(
                        value,
                        "dd/MM/yyyy hh:mm tt",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out date))
                {
                    throw new FormatException("Invalid date: " + value);
                }
            }

            dtpDate.Value = date;

            txtBranchManager.Text = mortal.BranchManager;
            txtStoreManager.Text = mortal.StoreManager;

            cmbStore.SelectedValue = mortal.StoreId;

            txtWittness1.Text = mortal.FirstWittness;
            txtWittness2.Text = mortal.SecondWitness;

            dgvDetails.Rows.Clear();

            foreach (var item in mortal.Details.OrderBy(x => x.No))
            {
                string id = item.Type == "صنف"
                    ? item.ProductId
                    : item.ComponentId;

                dgvDetails.Rows.Add(
                    id,
                    item.No,
                    item.Barcode,
                    item.ProductName,
                    item.CurrentBalance ?? 0,
                    item.MortalCount ?? 0,
                    item.ItemPrice ?? 0,
                    item.TotalPrice ?? 0,
                    item.Type,
                    item.UnitName,
                    item.LastBalance ?? 0);
            }

            btnPrint.Visible = true;
        }

        public bool CheckItemExist(string item_id)
        {

            foreach (DataGridViewRow item in dgvDetails.Rows)
            {
                if (item.Cells[0].Value != null)
                {
                    if (item.Cells[0].Value.ToString() == item_id)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private async void LoadMortal(string mortalId)
        {
            try
            {
                var mortal = await CreateMortalsBusiness().GetByIdAsync(mortalId);

                if (mortal != null)
                    GetByInventory(mortal);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void FillGrid(List<MortalItemVM> items)
        {
            int i = dgvDetails.Rows.Count + 1;

            foreach (var item in items)
            {
                if (CheckItemExist(item.Id))
                    continue;

                dgvDetails.Rows.Add(
                    item.Id,
                    i++,
                    item.Barcode,
                    item.Name,
                    item.Balance,
                    0,
                    item.PurchasePrice,
                    item.PurchasePrice,
                    item.Type,
                    item.UnitName,
                    item.Balance);
            }

            panel1.Hide();
        }

        private void DisableControls()
        {
            pnlDetails.Enabled = false;
            btnShowPanel.Visible = false;
            btnClearItem.Visible = false;
            btnClearAll.Visible = false;
            btnSave.Visible = false;
            btnClose.Visible = false;
            txtFindProductName.Enabled = false;
            txtFindComponent.Enabled = false;
            dgvDetails.Enabled = false;
            btnReset.Enabled = false;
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

                LoadStoresForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
                cmbStore.DataSource = dropDownBusiness.LoadStores(branchId);

                if (cmbStore.Items.Count > 0)
                {
                    cmbStore.SelectedIndex = 0;
                }
            }
            else
            {
                cmbStore.DataSource = null;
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

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = dgvDetails.ToDataTable();

                Dictionary<string, object> pairs = new Dictionary<string, object>();
                string storeId = cmbStore.SelectedValue.ToString();
                if (storeId != null)
                {
                    tbl_stores store = uow.db.tbl_stores.Find(storeId,uow.SysK);
                    pairs.Add("StoreName", store.store_name);
                    pairs.Add("BranchName", store.tbl_branches.branch_name);
                }
                else
                {
                    pairs.Add("StoreName", "");
                    pairs.Add("BranchName", "");
                }
                var reportName = "MortalDetails.rpt";
                var reportTitle = "قائمة الجرد";

                if (POSLanguageHelper.IsEnglish)
                {
                    reportName = "MortalDetails_EN.rpt";
                    reportTitle = "Inventory List";
                }

                ReportMaker.PrepareReport.ViewReport(null, reportName, reportTitle, pairs, dt);
            }
            catch (Exception ex) { }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private async void btnPrevious_Click(object sender, EventArgs e)
        {
            var mortal = await CreateMortalsBusiness().GetPreviousAsync(CurrentBillNo.Value);

            if (mortal != null)
                GetByInventory(mortal);
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (!CurrentBillNo.HasValue)
                return;

            var mortal = await CreateMortalsBusiness().GetNextAsync(CurrentBillNo.Value);

            if (mortal != null)
                GetByInventory(mortal);
        }

        private async void btnLast_Click(object sender, EventArgs e)
        {
            var mortal = await CreateMortalsBusiness().GetLastAsync();

            if (mortal != null)
                GetByInventory(mortal);
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var bus = CreateMortalsBusiness();

                if (dgvDetails.Rows.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.FillInventoryContent);
                    return;
                }

                var dto = new AddMortalDto
                {
                    ExternalNumber = string.IsNullOrWhiteSpace(txtInventoryNumber.Text)
                        ? (int?)null
                        : int.Parse(txtInventoryNumber.Text),

                    RealDate = dtpDate.Value,
                    StoreId = cmbStore.SelectedValue.ToString(),
                    BranchId = (int)cmbBranches.SelectedValue,
                    BranchManager = txtBranchManager.Text,
                    StoreManager = txtStoreManager.Text,
                    Witness1 = txtWittness1.Text,
                    Witness2 = txtWittness2.Text,

                    Items = new List<AddMortalItemDto>()
                };
                foreach (DataGridViewRow row in dgvDetails.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    decimal mortalCount = Convert.ToDecimal(row.Cells["MortalCount"].Value ?? 0);

                    if (mortalCount <= 0)
                        continue;

                    string type = row.Cells["Type"].Value.ToString();
                    string itemId = row.Cells["Id"].Value.ToString();

                    string unitId = bus.GetUnitId(
                            type == "صنف" ? itemId : null,
                            type == "خامة" ? itemId : null);

                    dto.Items.Add(new AddMortalItemDto
                    {
                        ProductId = type == "صنف" ? itemId : null,
                        ComponentId = type == "خامة" ? itemId : null,
                        UnitId = unitId,
                        CurrentBalance = Convert.ToDecimal(row.Cells["Balance"].Value),
                        MortalCount = mortalCount,
                        ItemPrice = Convert.ToDecimal(row.Cells["ItemPrice"].Value),
                        TotalPrice = Convert.ToDecimal(row.Cells["TotalPrice"].Value),
                        LastBalance = Convert.ToDecimal(row.Cells["NewBalance"].Value)
                    });
                }
                if (!dto.Items.Any())
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.FillInventoryContent);
                    return;
                }

                await bus.AddMortalAsync(dto);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.Saved,
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Reset();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShowPanel_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            panel1.Visible = true;
        }

        private void btnClosePanel_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            int i = dgvDetails.Rows.Count + 1;

            string CategoryId = cmbCategory.SelectedValue.ToString();
            string ComponentCategoryId = cmbComponentCategory.SelectedValue?.ToString();

            var bus = CreateMortalsBusiness();

            if (rbAllProduct.Checked)
            {
                var items = await bus.GetAllProductsAsync(cmbStore.SelectedValue.ToString());
                FillGrid(items);
            }
            else if (rbAllComponent.Checked)
            {
                var items = await bus.GetAllComponentsAsync(cmbStore.SelectedValue.ToString());
                FillGrid(items);
            }
            else if (rbCategory.Checked)
            {
                var items = await bus.GetProductsByCategoryAsync(cmbStore.SelectedValue.ToString(), CategoryId);
                FillGrid(items);
            }
            else if (rbComponentCategory.Checked)
            {
                var items = await bus.GetComponentsByCategoryAsync(cmbStore.SelectedValue.ToString(), ComponentCategoryId);
                FillGrid(items);
            }
            else if (rbBadcodeFromto.Checked)
            {
                var items = await bus.GetProductsByBarcodeAsync(
                    cmbStore.SelectedValue.ToString(),
                    txtBarcodeFrom.Text,
                    txtBarcodeTo.Text);

                FillGrid(items);
            }
            else if (rbNameOrderd.Checked)
            {
                var items = await bus.GetProductsByNameAsync(
                    cmbStore.SelectedValue.ToString(),
                    int.Parse(txtCount.Text));

                FillGrid(items);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            dgvDetails.Rows.Clear();
        }

        private void btnClearItem_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvDetails.SelectedRows)
            {
                if (!row.IsNewRow)
                    dgvDetails.Rows.Remove(row);
            }

            // إعادة الترقيم
            for (int i = 0; i < dgvDetails.Rows.Count; i++)
            {
                dgvDetails.Rows[i].Cells["i"].Value = i + 1;
            }
        }

        #endregion

        #region TextBoxes

        private void txtProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            if (string.IsNullOrWhiteSpace(txtProduct.Text))
                return;

            var pr = uow.db.tbl_product
                .OrderBy(p => p.No)
                .FirstOrDefault(p => p.Name == txtProduct.Text);

            if (pr == null)
                return;

            int rowIndex = -1;

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == pr.Id)
                {
                    rowIndex = row.Index;
                    break;
                }
            }

            if (rowIndex == -1)
            {
                var inventoryBusiness = CreateInventoryBusiness();

                decimal balance = inventoryBusiness.GetItemStockInfo(pr.Id, cmbStore.SelectedValue.ToString()).Balance;

                dgvDetails.Rows.Add(
                    pr.Id,
                    dgvDetails.Rows.Count + 1,
                    pr.Barcode,
                    pr.Name,
                    balance,
                    0,
                    pr.PurchasePrice,
                    pr.PurchasePrice,
                    "صنف",
                    pr.tbl_units.Name,
                    balance);
            }

            txtProduct.Clear();
            txtProduct.Focus();
        }

        private void txtComponent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            if (string.IsNullOrWhiteSpace(txtComponent.Text))
                return;

            var pr = uow.db.tbl_component.OrderBy(p => p.No).FirstOrDefault(p => p.Name == txtComponent.Text);

            if (pr == null)
                return;

            int rowIndex = -1;

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == pr.Id)
                {
                    rowIndex = row.Index;
                    break;
                }
            }

            if (rowIndex == -1)
            {
                var inventoryBusiness = CreateInventoryBusiness();

                decimal balance = inventoryBusiness.GetComponentStockInfo(pr.Id, cmbStore.SelectedValue.ToString()).Balance;

                dgvDetails.Rows.Add(
                    pr.Id,
                    dgvDetails.Rows.Count + 1,
                    pr.Barcode,
                    pr.Name,
                    balance,
                    0,
                    pr.PurchasePrice,
                    pr.PurchasePrice,
                    "خامة",
                    pr.tbl_units.Name,
                    balance);
            }

            txtComponent.Clear();
            txtComponent.Focus();
        }

        private void txtCurrentBillNum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    int num = int.Parse(txtCurrentBillNum.Text);
                    ViewControls();
                }
                catch (Exception ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithSpace, ex.Message));
                }
            }
        }

        private void txtFindProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            if (string.IsNullOrWhiteSpace(txtFindProductName.Text))
                return;

            var pr = uow.db.tbl_product
                .OrderBy(p => p.No)
                .FirstOrDefault(p => p.Name == txtFindProductName.Text);

            if (pr == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ItemNotFound);
                return;
            }

            // التحقق هل الصنف موجود مسبقاً في الجريد
            int rowIndex = -1;
            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == pr.Id)
                {
                    rowIndex = row.Index;
                    break;
                }
            }

            // إذا لم يكن موجوداً في الجريد، يتم إضافته
            if (rowIndex == -1)
            {
                var inventoryBusiness = CreateInventoryBusiness();
                decimal balance = inventoryBusiness.GetItemStockInfo(pr.Id, cmbStore.SelectedValue.ToString()).Balance;

                dgvDetails.Rows.Add(
                    pr.Id,
                    dgvDetails.Rows.Count + 1,
                    pr.Barcode,
                    pr.Name,
                    balance,
                    0,
                    pr.PurchasePrice,
                    pr.PurchasePrice,
                    "صنف",
                    pr.tbl_units.Name,
                    balance);
            }
            else
            {
                // إذا كان مضافاً من قبل، يتم تحديده والذهاب إليه مباشرة
                dgvDetails.ClearSelection();
                dgvDetails.FirstDisplayedScrollingRowIndex = rowIndex;
                dgvDetails.Rows[rowIndex].Selected = true;
            }

            txtFindProductName.Clear();
            txtFindProductName.Focus();
        }

        private void txtFindComponent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            if (string.IsNullOrWhiteSpace(txtFindComponent.Text))
                return;

            var pr = uow.db.tbl_component
                .OrderBy(p => p.No)
                .FirstOrDefault(p => p.Name == txtFindComponent.Text);

            if (pr == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ComponentNotFound);
                return;
            }

            // التحقق هل الخامة موجودة مسبقاً في الجريد
            int rowIndex = -1;
            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.Cells[0].Value != null &&
                    row.Cells[0].Value.ToString() == pr.Id)
                {
                    rowIndex = row.Index;
                    break;
                }
            }

            // إذا لم تكن موجودة في الجريد، يتم إضافتها كـ "خامة"
            if (rowIndex == -1)
            {
                var inventoryBusiness = CreateInventoryBusiness();
                decimal balance = inventoryBusiness.GetComponentStockInfo(pr.Id, cmbStore.SelectedValue.ToString()).Balance;

                dgvDetails.Rows.Add(
                    pr.Id,
                    dgvDetails.Rows.Count + 1,
                    pr.Barcode,
                    pr.Name,
                    balance,
                    0,
                    pr.PurchasePrice,
                    pr.PurchasePrice,
                    "خامة",
                    pr.tbl_units.Name,
                    balance);
            }
            else
            {
                // إذا كانت مضافة مسبقاً، يتم تحديد السطر والذهاب إليه
                dgvDetails.ClearSelection();
                dgvDetails.FirstDisplayedScrollingRowIndex = rowIndex;
                dgvDetails.Rows[rowIndex].Selected = true;
            }

            txtFindComponent.Clear();
            txtFindComponent.Focus();
        }

        #endregion

        #region Events

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CurrentBillId != null)
            {
                if (timer >= 3)
                {
                    CurrentBillId = null;
                    timer = 0;
                }
                else
                {
                    timer += 1;
                }
            }
        }

        private void dgvDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5)
            {
                try
                {
                    decimal NewQ = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells["MortalCount"].Value);
                    decimal MainQ = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells["Balance"].Value);
                    decimal itemPrice = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells["ItemPrice"].Value);
                    dgvDetails.Rows[e.RowIndex].Cells["ItemPrice"].Value = itemPrice;
                    dgvDetails.Rows[e.RowIndex].Cells["MortalCount"].Value = NewQ.ToString();
                    dgvDetails.Rows[e.RowIndex].Cells["TotalPrice"].Value = (NewQ * itemPrice);
                    dgvDetails.Rows[e.RowIndex].Cells["NewBalance"].Value = (MainQ - NewQ);
                }
                catch (Exception ex) { }
            }
        }

        private void cmbStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStore.SelectedValue != null)
            {
                string storeId = cmbStore.SelectedValue.ToString();
                txtStoreManager.Text = uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId).store_resident;
                txtBranchManager.Text = uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId).tbl_branches.branch_manager;
                dgvDetails.Rows.Clear();
            }
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStoresForSelectedBranch();
        }

        private void dgvDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvDetails.Columns[e.ColumnIndex].Name == "Type" && e.Value != null)
            {
                string rawType = e.Value.ToString();

                if (rawType == "صنف")
                {
                    e.Value = Messages.Item; 
                    e.FormattingApplied = true;
                }
                else if (rawType == "خامة")
                {
                    e.Value = Messages.Component; 
                    e.FormattingApplied = true;
                }
            }
        }
        #endregion

    }
}
