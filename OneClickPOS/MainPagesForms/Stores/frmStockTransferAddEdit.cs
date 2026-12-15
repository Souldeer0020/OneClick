using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Stores
{
    public partial class frmStockTransferAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        List<ItemLookupVM> filteredItems = new List<ItemLookupVM>();
        List<ItemLookupVM> allItems;
        ItemLookupVM selectedItem;

        string transferId = null;
        private const string TYPE_PRODUCT = "صنف";
        private const string TYPE_COMPONENT = "خامة";
        public frmStockTransferAddEdit(string Id = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            this.MouseDown += HideList;
            AddMouseDownToControls(this);

            txtBill_Num.KeyPress += ImportantFunctions.textBox1_KeyPress;
            FillCMB();
            if (Id != null)
            {
                transferId = Id;
                GetData();
                lblState.Text = Messages.EditStockTransfer;
            }
            else
            {
                transferId = null;
                lblState.Text = Messages.AddStockTransfer;
                transferCount();
            }

            txtName.TextChanged += txtName_TextChanged;
            txtName.KeyDown += txtName_KeyDown;
            lstItems.KeyDown += lstItems_KeyDown;
            dgvDetails.CellFormatting += dgvDetails_CellFormatting;
        }

        private void frmStockTransferAddEdit_Load(object sender, EventArgs e)
        {
            LoadAllItems();
            d.InsertIntoLog("tble_stock_transfers", "سجل اضافة تحويل مخزني", "عرض", "عرض سجل اضافة تحويل مخزني", null, null, null);
        }

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(this) || dgvDetails.Rows.Count == 0)
                return;

            if (cmbToStore.SelectedValue == null || cmbFromStore.SelectedValue == null)
                return;

            if (cmbToStore.SelectedValue.ToString() == cmbFromStore.SelectedValue.ToString())
            {
                XtraMessageBox.Show(Messages.CannotTransferToSameStore);
                return;
            }

            try
            {
                // =========================
                // جمع بيانات الـ DTO
                // =========================
                var dto = new StockTransferDto
                {
                    Date = DtpDatee.Value,
                    Notes = txtNotes.Text,
                    StoreFromId = cmbFromStore.SelectedValue.ToString(),
                    StoreToId = cmbToStore.SelectedValue.ToString(),
                    Items = new List<StockTransferItemDto>()
                };

                for (int i = 0; i < dgvDetails.RowCount; i++)
                {
                    var row = dgvDetails.Rows[i];
                    var type = row.Cells[6].Value?.ToString();
                    var id = row.Cells[7].Value?.ToString();
                    var unitId = row.Cells[8].Value?.ToString();

                    decimal.TryParse(row.Cells[2].Value?.ToString(), out decimal qty);

                    // Skip لو مفيش بيانات
                    if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(id))
                        continue;

                    dto.Items.Add(new StockTransferItemDto
                    {
                        Type = type,
                        UnitId = unitId,
                        Quantity = qty,
                        ItemId = type == "صنف" ? id : null,
                        ComponentId = type == "خامة" ? id : null
                    });
                }

                // =========================
                // استدعاء AddEditStockTransferAsync
                // =========================
                var bus = CreateInventoryTransferBusiness();
                bool result = await bus.AddEditStockTransferAsync(transferId, dto);

                if (result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        transferId == null ? Messages.StockTransferAddedSuccessfully : Messages.StockTransferUpdatedSuccessfully,
                        Messages.Save,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    //DevExpress.XtraEditors.XtraMessageBox.Show(
                    //    "رقم اذن التحويل هو : " + dto.No + "\n" + " رجاء الاحتفاظ بهذا الرقم"
                    //);

                    if (transferId == null) clear();
                    else this.Close();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message));
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region TextBoxes

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddByBarcode(txtBarcode.Text);
                txtBarcode.Clear();
                e.SuppressKeyPress = true;
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lstItems.Visible = false;
                return;
            }

            string text = txtName.Text.ToLower();

            var words = text.Split(' ');

            var data = allItems;

            foreach (var word in words)
            {
                data = data.Where(x => x.Name.ToLower().Contains(word)).ToList();
            }

            if (data.Count > 0)
            {
                var first = data.Where(x => x.Name.StartsWith(txtName.Text)).ToList();
                var rest = data.Where(x => !first.Contains(x)).ToList();

                filteredItems = first.Concat(rest).ToList();

                lstItems.DataSource = null;
                lstItems.DataSource = filteredItems;
                lstItems.DisplayMember = "Name";

                lstItems.SelectedIndex = -1;   // مهم جدًا
                lstItems.Visible = true;
                lstItems.BringToFront();
            }
            else
            {
                lstItems.Visible = false;
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (!lstItems.Visible) return;

            if (e.KeyCode == Keys.Down)
            {
                if (lstItems.Items.Count > 0)
                {
                    lstItems.Focus();
                    lstItems.SelectedIndex = 0;
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }

            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (lstItems.Items.Count > 0)
                {
                    var item = (ItemLookupVM)(
                        lstItems.SelectedIndex >= 0
                        ? lstItems.SelectedItem
                        : lstItems.Items[0]
                    );

                    txtBarcode.Text = item.Barcode;
                    txtBarcode.Focus();
                    SendKeys.Send("{ENTER}");
                }
            }

            else if (e.KeyCode == Keys.Escape)
            {
                lstItems.Visible = false;
            }
        }

        private void lstItems_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedItem == null) return;

            var item = (ItemLookupVM)lstItems.SelectedItem;

            txtBarcode.Text = item.Barcode;

            // 👇 ده اللي بيشغل النظام كله
            txtBarcode.Focus();
            SendKeys.Send("{ENTER}");
        }

        private void lstItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (lstItems.SelectedItem == null) return;

                var item = (ItemLookupVM)lstItems.SelectedItem;

                txtBarcode.Text = item.Barcode;
                txtBarcode.Focus();
                SendKeys.Send("{ENTER}");
            }
        }

        #endregion

        #region DropDowns

        private async void cmbStoreFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFromStore.SelectedValue == null) return;

            foreach (DataGridViewRow item in dgvDetails.Rows)
            {
                if (item.IsNewRow) continue; // نتخطى الصف الفارغ

                var typeObj = item.Cells["type"].Value;
                var idObj = item.Cells["Id"].Value;
                var quantityObj = item.Cells["quantity"].Value;
                var priceObj = item.Cells["PriceList"].Value;

                if (typeObj == null || idObj == null || quantityObj == null || priceObj == null) continue;

                string type = typeObj.ToString();
                string id = idObj.ToString();
                decimal quantity = 0;
                decimal price = 0;

                decimal.TryParse(quantityObj.ToString(), out quantity);
                decimal.TryParse(priceObj.ToString(), out price);

                decimal balance = 0;

                try
                {
                    if (type == "صنف")
                    {
                        var stockInfo = await d.GetItemStockInfoAsync(id, cmbFromStore.SelectedValue.ToString());
                        balance = stockInfo?.Balance ?? 0;
                    }
                    else
                    {
                        var stockInfo = await d.GetComponentStockInfoAsync(id, cmbFromStore.SelectedValue.ToString());
                        balance = stockInfo?.Balance ?? 0;
                    }
                }
                catch
                {
                    balance = 0; // في حالة حدوث خطأ
                }

                // تعديل الكمية إذا كانت أكبر من الرصيد
                if (quantity > balance)
                {
                    quantity = balance;
                    item.Cells["quantity"].Value = Convert.ToInt32(quantity);
                }

                // حساب الإجمالي
                item.Cells["total"].Value = quantity * price;
            }

            itemsCount(); // تحديث عدد العناصر
        }

        private void cmbFromBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStoresForSelectedFromBranch();
        }

        private void cmbToBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStoresForSelectedToBranch();
        }

        #endregion

        #region Methods

        public void LoadAllItems()
        {
            var products = uow.db.tbl_product
                .Where(x => x.SysK == uow.SysK &&
                            x.Deleted != true && x.IsDeleted != true)
                .Select(x => new ItemLookupVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Barcode = x.Barcode,
                    Type = "صنف"
                }).ToList();

            var components = uow.db.tbl_component
                .Where(x => x.SysK == uow.SysK &&
                            x.IsDeleted != true)
                .Select(x => new ItemLookupVM
                {
                    Id = x.Id,
                    Name = x.Name,
                    Barcode = x.Barcode,
                    Type = "خامة"
                }).ToList();

            allItems = products.Concat(components).ToList();
        }

        private void AddItemToGrid(ItemLookupVM item)
        {
            if (item == null || cmbFromStore.SelectedValue == null)
                return;

            int rowIndex = -1;

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.Cells[7].Value?.ToString() == item.Id && row.Cells["type"].Value?.ToString() == item.Type)
                {
                    rowIndex = row.Index;
                    break;
                }
            }

            if (item.Type == "صنف")
            {
                var data = uow.db.tbl_product.SingleOrDefault(p => p.Id == item.Id && p.SysK == uow.SysK && p.Deleted != true && p.IsDeleted != true);

                if (data == null) return;

                if (rowIndex == -1)
                {
                    dgvDetails.Rows.Add(
                        data.Barcode,
                        data.Name,
                        1,
                        null,
                        data.PriceList,
                        data.PriceList,
                        "صنف",
                        data.Id,
                        data.UnitId);

                    DataGridViewComboBoxCell cmb =
                        (DataGridViewComboBoxCell)dgvDetails.Rows[dgvDetails.Rows.Count - 1].Cells[3];

                    var units = uow.db.tbl_units
                        .Where(p =>
                            p.Id == data.UnitId ||
                            p.ParentUnitId == data.UnitId ||
                            (p.ParentUnitId == data.tbl_units.ParentUnitId && p.ParentUnitId != null) ||
                            p.Id == data.tbl_units.ParentUnitId && p.IsDeleted != true)
                        .Distinct()
                        .ToList();

                    cmb.DataSource = units;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = data.UnitId;
                }
                else
                {
                    decimal q = Convert.ToDecimal(dgvDetails.Rows[rowIndex].Cells["quantity"].Value) + 1;
                    dgvDetails.Rows[rowIndex].Cells["quantity"].Value = q;
                    dgvDetails.Rows[rowIndex].Cells["total"].Value = q * data.PriceList;
                }
            }
            else
            {
                var data = uow.db.tbl_component.SingleOrDefault(p => p.Id == item.Id && p.SysK == uow.SysK && p.IsDeleted != true);

                if (data == null) return;

                if (rowIndex == -1)
                {
                    dgvDetails.Rows.Add(
                        data.Barcode,
                        data.Name,
                        1,
                        null,
                        data.Price,
                        data.Price,
                        "خامة",
                        data.Id,
                        data.UnitId);

                    DataGridViewComboBoxCell cmb =
                        (DataGridViewComboBoxCell)dgvDetails.Rows[dgvDetails.Rows.Count - 1].Cells[3];

                    var units = uow.db.tbl_units
                        .Where(p =>
                            p.Id == data.UnitId ||
                            p.ParentUnitId == data.UnitId ||
                            (p.ParentUnitId == data.tbl_units.ParentUnitId && p.ParentUnitId != null) ||
                            p.Id == data.tbl_units.ParentUnitId && p.IsDeleted != true)
                        .Distinct()
                        .ToList();

                    cmb.DataSource = units;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = data.UnitId;
                }
                else
                {
                    decimal q = Convert.ToDecimal(dgvDetails.Rows[rowIndex].Cells["quantity"].Value) + 1;
                    dgvDetails.Rows[rowIndex].Cells["quantity"].Value = q;
                    dgvDetails.Rows[rowIndex].Cells["total"].Value = q * data.Price;
                }
            }

            itemsCount();
            UpdateCounts();

            txtName.Clear();
            txtBarcode.Clear();
            selectedItem = null;
        }

        public void FillCMB()
        {
            LoadFromBranch();

            LoadToBranch();

            if (transferId != null)
            {
                var transferDetails = uow.db.tble_stock_transfers
                                     .FirstOrDefault(p =>
                                         p.Id == transferId &&
                                         p.SysK == uow.SysK &&
                                         p.IsDeleted != true);
                cmbFromStore.SelectedValue = transferDetails.store_from_id;
                cmbToStore.SelectedValue = transferDetails.store_to_id;
            }
        }

        private void LoadStoresByBranch(System.Windows.Forms.ComboBox cmbBranch, System.Windows.Forms.ComboBox cmbStore)
        {
            if (cmbBranch.SelectedValue == null) return;

            if (!int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                return;

            var stores = dropDownBusiness.LoadStoreByBranch(branchId);

            cmbStore.DisplayMember = "Name";
            cmbStore.ValueMember = "Id";
            cmbStore.DataSource = stores;
        }

        private async void GetData()
        {
            try
            {
                var bus = CreateInventoryTransferBusiness();

                var dto = await bus.GetStockTransferByIdAsync(transferId);

                if (dto == null)
                    return;

                DtpDatee.Value = dto.Date;
                txtBill_Num.Text = dto.No.ToString();

                cmbFromBranch.SelectedValue = dto.FromBranchId;
                LoadStoresForSelectedFromBranch();

                cmbToBranch.SelectedValue = dto.ToBranchId;
                LoadStoresForSelectedToBranch();

                cmbFromStore.SelectedValue = dto.StoreFromId;
                cmbToStore.SelectedValue = dto.StoreToId;

                txtNotes.Text = dto.Notes;

                dgvDetails.Rows.Clear();

                decimal total = 0;
                int productCount = 0;
                int componentCount = 0;

                foreach (var item in dto.Items)
                {
                    decimal itemTotal = Convert.ToDecimal(item.Quantity ?? 0) * (item.UnitPrice ?? 0);

                    dgvDetails.Rows.Add(
                        item.Barcode,
                        item.ItemName,
                        item.Quantity,
                        null,
                        (item.UnitPrice ?? 0).removeZeros(),
                        itemTotal,
                        item.ItemType,
                        item.ItemId,
                        item.UnitId
                    );

                    DataGridViewComboBoxCell cmb =
                        (DataGridViewComboBoxCell)dgvDetails.Rows[dgvDetails.Rows.Count - 1].Cells[3];

                    List<tbl_units> units;

                    if (item.ItemType == "صنف")
                    {
                        var product = uow.db.tbl_product.FirstOrDefault(x => x.Id == item.ItemId);

                        units = uow.db.tbl_units
                            .Where(p =>
                                p.Id == product.UnitId ||
                                p.ParentUnitId == product.UnitId ||
                                (p.ParentUnitId == product.tbl_units.ParentUnitId && p.ParentUnitId != null) ||
                                p.Id == product.tbl_units.ParentUnitId && p.IsDeleted != true)
                            .Distinct()
                            .ToList();
                    }
                    else
                    {
                        var component = uow.db.tbl_component.FirstOrDefault(x => x.Id == item.ItemId);

                        units = uow.db.tbl_units
                            .Where(p =>
                                p.Id == component.UnitId ||
                                p.ParentUnitId == component.UnitId ||
                                (p.ParentUnitId == component.tbl_units.ParentUnitId && p.ParentUnitId != null) ||
                                p.Id == component.tbl_units.ParentUnitId && p.IsDeleted != true)
                            .Distinct()
                            .ToList();
                    }

                    cmb.DataSource = units;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = item.UnitId;

                    total += itemTotal;

                    if (item.ItemType == "صنف")
                        productCount += (int)(item.Quantity ?? 0);
                    else
                        componentCount += (int)(item.Quantity ?? 0);
                }

                txtTotal.Text = total.ToString("N2");
                txtProductCount.Text = productCount.ToString();
                txtComponentCount.Text = componentCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public async void transferCount()
        {
            try
            {
                var bus = CreateInventoryTransferBusiness();

                txtBill_Num.Text = (await bus.GetMaxNo()).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void itemsCount()
        {
            decimal total = 0;
            for (int i = 0; i < dgvDetails.RowCount; i++)
            {
                total += decimal.Parse(dgvDetails.Rows[i].Cells["total"].Value?.ToString());
            }
            txtTotal.Text = total.removeZeros().ToString();
        }

        private void clear()
        {
            d.zeroTextBoxes(panel1);
            txtNotes.Clear();
            dgvDetails.Rows.Clear();
            itemsCount();
            transferCount();
        }

        private void UpdateCounts()
        {
            int productQty = 0;
            int componentQty = 0;

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.IsNewRow) continue;

                var type = row.Cells["type"].Value?.ToString();
                decimal qty = 0;
                decimal.TryParse(row.Cells["quantity"].Value?.ToString(), out qty);

                if (type == "صنف")
                    productQty += (int)qty;
                else
                    componentQty += (int)qty;
            }

            txtProductCount.Text = productQty.ToString();
            txtComponentCount.Text = componentQty.ToString();
        }

        private void AddByBarcode(string barcode)
        {
            var item = allItems.FirstOrDefault(x => x.Barcode == barcode);

            if (item != null)
            {
                AddItemToGrid(item);
            }
        }

        private void AddMouseDownToControls(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                ctrl.MouseDown += HideList;

                // 👇 علشان الكنترولز اللي جوا كنترولز
                if (ctrl.HasChildren)
                    AddMouseDownToControls(ctrl);
            }
        }

        private void HideList(object sender, MouseEventArgs e)
        {
            // 👇 لو الكليك على txtName أو lstItems سيبه
            if (sender == txtName || sender == lstItems)
                return;

            lstItems.Visible = false;
        }

        private void LoadFromBranch()
        {
            try
            {
                cmbFromBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbFromBranch.DisplayMember = "branch_name";
                cmbFromBranch.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbFromBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbFromBranch.Enabled = hasAccess;

                LoadStoresForSelectedFromBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStoresForSelectedFromBranch()
        {
            if (cmbFromBranch.SelectedValue != null && int.TryParse(cmbFromBranch.SelectedValue.ToString(), out int branchId))
            {
                cmbFromStore.DisplayMember = "Name";
                cmbFromStore.ValueMember = "Id";
                cmbFromStore.DataSource = dropDownBusiness.LoadStores(branchId);

                if (cmbFromStore.Items.Count > 0)
                {
                    cmbFromStore.SelectedIndex = 0;
                }
            }
            else
            {
                cmbFromStore.DataSource = null;
            }
        }

        private void LoadToBranch()
        {
            try
            {
                cmbToBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbToBranch.DisplayMember = "branch_name";
                cmbToBranch.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbToBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbToBranch.Enabled = hasAccess;

                LoadStoresForSelectedToBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranchWithColon, ex.Message));
            }
        }

        private void LoadStoresForSelectedToBranch()
        {
            if (cmbToBranch.SelectedValue != null && int.TryParse(cmbToBranch.SelectedValue.ToString(), out int branchId))
            {
                cmbToStore.DisplayMember = "Name";
                cmbToStore.ValueMember = "Id";
                cmbToStore.DataSource = dropDownBusiness.LoadStores(branchId);

                if (cmbToStore.Items.Count > 0)
                {
                    cmbToStore.SelectedIndex = 0;
                }
            }
            else
            {
                cmbToStore.DataSource = null;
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
        
        #region DataGridView

        private void dgvDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                var row = dgvDetails.Rows[e.RowIndex];

                // تغيير الوحدة
                if (e.ColumnIndex == 3)
                {
                    string type = row.Cells["type"].Value?.ToString();
                    string id = row.Cells[7].Value?.ToString();
                    string unitId = row.Cells[3].Value?.ToString();

                    if (!string.IsNullOrEmpty(unitId))
                    {
                        row.Cells[8].Value = unitId;

                        tbl_units currentUnit;
                        decimal basePrice;

                        if (type == "صنف")
                        {
                            var item = uow.db.tbl_product.FirstOrDefault(x => x.Id == id);

                            currentUnit = item.tbl_units;
                            basePrice = item.PriceList;
                        }
                        else
                        {
                            var component = uow.db.tbl_component.FirstOrDefault(x => x.Id == id);

                            currentUnit = component.tbl_units;
                            basePrice = component.Price ?? 0;
                        }

                        if (unitId == currentUnit.Id)
                        {
                            row.Cells["PriceList"].Value = basePrice;
                        }
                        else
                        {
                            var newUnit = uow.db.tbl_units.FirstOrDefault(x => x.Id == unitId);

                            decimal priceForMainUnit = basePrice / currentUnit.QuantityFromParent.Value;
                            decimal newPrice = priceForMainUnit * newUnit.QuantityFromParent.Value;

                            row.Cells["PriceList"].Value = newPrice;
                        }
                    }
                }

                decimal.TryParse(row.Cells["quantity"].Value?.ToString(), out decimal qty);
                decimal.TryParse(row.Cells["PriceList"].Value?.ToString(), out decimal price);

                row.Cells["total"].Value = qty * price;

                itemsCount();
                UpdateCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dgvDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvDetails.Columns[e.ColumnIndex].Name == "type" || e.ColumnIndex == 6)
            {
                if (e.Value != null)
                {
                    string rawValue = e.Value.ToString();

                    if (rawValue == TYPE_PRODUCT)
                    {
                        e.Value = Messages.Item; 
                        e.FormattingApplied = true;
                    }
                    else if (rawValue == TYPE_COMPONENT)
                    {
                        e.Value = Messages.Component; 
                        e.FormattingApplied = true;
                    }
                }
            }
        }
        #endregion

        class ItemLookupVM
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Barcode { get; set; }
            public string Type { get; set; } // "صنف" أو "خامة"
        }
    }
}
