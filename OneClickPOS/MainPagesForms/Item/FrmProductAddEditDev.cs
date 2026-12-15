using static OneClickBusiness.Business.DropDownBusiness;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickPOS.Extensions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using Extensions;
using System.IO;
using Extension;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmProductAddEditDev : XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        private static Random random = new Random();
        string CurrentId = null;

        public FrmProductAddEditDev(string _ObjId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            var components = dropDownBusiness.LoadComponents();

            cmbMaterial.DisplayMember = "Name";
            cmbMaterial.ValueMember = "Id";
            cmbMaterial.DataSource = components;

            cmbMaterial_SelectedIndexChanged(null, null);

            txtPrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtMinQ.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPurchasePrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            numOpenBalance.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtFirstPrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtSecondPrice.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtThirdPrice.KeyPress += ImportantFunctions.textBox1_KeyPress;

            gbPointsActive.Visible = Program.currentBranch.PointsActive ?? false;

            LoadTypes();
            LoadCategories();
            LoadUnits();
            LoadAdditions();
            LoadStores();

            CurrentId = _ObjId;
            
            if (_ObjId == null)
            {
                btnAdd_Click(btnAdd, null);
            }
            else
            {
                btnAddItemMultiSize.Text = Messages.EditMultiSizeItem;
                btnEdit_Click(btnEdit, null);
                loadObject(_ObjId);
            }

            panel1.Visible = false;
        }

        #region Buttons

        private void btnPrev_Click(object sender, EventArgs e)
        {
            var btn = sender as SimpleButton;

            var baseQuery = uow.db.tbl_product
                .Where(p => p.Deleted != true && p.IsAddition != true && p.SysK == uow.SysK);

            int? currentNo = null;

            if (CurrentId != null)
            {
                currentNo = baseQuery
                    .Where(p => p.Id == CurrentId)
                    .Select(p => p.No)
                    .FirstOrDefault();
            }

            tbl_product b = null;

            if (btn == btnFirst)
            {
                b = baseQuery
                    .OrderBy(p => p.No)
                    .FirstOrDefault();
            }
            else if (btn == btnLast)
            {
                b = baseQuery
                    .OrderByDescending(p => p.No)
                    .FirstOrDefault();
            }
            else if (btn == btnNext && currentNo != null)
            {
                b = baseQuery
                    .Where(p => p.No > currentNo)
                    .OrderBy(p => p.No)
                    .FirstOrDefault();
            }
            else if (btn == btnPrev)
            {
                if (currentNo != null)
                {
                    b = baseQuery
                        .Where(p => p.No < currentNo)
                        .OrderByDescending(p => p.No)
                        .FirstOrDefault();
                }
                else
                {
                    b = baseQuery
                        .OrderByDescending(p => p.No)
                        .FirstOrDefault();
                }
            }

            if (b != null)
            {
                CurrentId = b.Id;
                loadObject(CurrentId);

                btnEdit.Enabled = true;
                showHideNavigation();
            }
            else
            {
                btnAdd_Click(null, null);
            }
        }

        private void btnAddItemMultiSize_Click(object sender, EventArgs e)
        {
            if (CurrentId != null)
            {
                var isParent = uow.db.tbl_product.FirstOrDefault(p => p.parent_Id != null && p.Id == CurrentId);
                if (isParent != null)
                {
                    new frmAddProductMultiSize(CurrentId).ShowDialog();
                }
            }
            else
            {
                frmAddProductMultiSize f = new frmAddProductMultiSize();
                f.ShowDialog();
            }
        }

        private void btnNewBarcode_Click(object sender, EventArgs e)
        {
            txtBarcode.Text = RandomString(10);
        }

        private void btnAddPicture_Click(object sender, EventArgs e)
        {
            ImportantFunctions.UploadImage(pictureBox3);
        }

        private void btnAddPreBalance_Click(object sender, EventArgs e)
        {
            if (cmbStores.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.SelectStore,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (numOpenBalance.Value <= 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.CheckEnteredQuantity,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                numOpenBalance.Focus();
                return;
            }

            bool exist = false;

            foreach (DataGridViewRow row in dgDetailsOpenBalance.Rows)
            {
                if (cmbStores.EditValue.ToString() == row.Cells[0].Value.ToString())
                {
                    row.Cells[2].Value = numOpenBalance.Value;
                    exist = true;
                    break;
                }
            }

            if (!exist)
            {
                string storeName = cmbStores.Text;
                decimal quantity = numOpenBalance.Value;

                dgDetailsOpenBalance.Rows.Add(cmbStores.EditValue.ToString(), storeName, quantity);
                dgDetailsOpenBalance.Refresh();
                numOpenBalance.Value = 1;
            }
        }

        private void btnDeletePreBalance_Click(object sender, EventArgs e)
        {
            if (dgDetailsOpenBalance.CurrentRow != null)
            {
                dgDetailsOpenBalance.Rows.Remove(dgDetailsOpenBalance.CurrentRow);
                dgDetailsOpenBalance.Refresh();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddItemComponent_Click(object sender, EventArgs e)
        {
            if (cmbMaterial.SelectedValue != null && numericUpDown2.Text.Trim() != "")
            {
                bool exist = false;
                foreach (DataGridViewRow row in dgDetailsComponent.Rows)
                {
                    if (cmbMaterial.Text.ToString() == row.Cells[2].Value.ToString())
                    {
                        row.Cells[3].Value = numericUpDown2.Value;
                        row.Cells[Unit.Name].Value = cmbComponentUints.Text;
                        row.Cells[dgvtUnitId.Name].Value = cmbComponentUints.SelectedValue.ToString();
                        exist = true;
                        break;
                    }
                }
                if (!exist)
                {
                    string Id = Guid.NewGuid().ToString();
                    string MaterialId = cmbMaterial.SelectedValue.ToString();
                    string MaterialName = cmbMaterial.Text.ToString();
                    decimal Qu = (numericUpDown2.Value);

                    dgDetailsComponent.Rows.Add(Id, MaterialId, MaterialName, Qu, cmbComponentUints.Text.ToString(), (string)cmbComponentUints.SelectedValue);
                    dgDetailsComponent.Refresh();
                }
                numericUpDown2.Value = 1;
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectComponent, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRemoveItemComponent_Click(object sender, EventArgs e)
        {
            if (dgDetailsComponent.CurrentRow != null)
            {
                dgDetailsComponent.Rows.Remove(dgDetailsComponent.CurrentRow);
                dgDetailsComponent.Refresh();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            dgDetailsComponent.ToDataTable().ExportToExcel();
        }

        private void btnAddItemAdditions_Click(object sender, EventArgs e)
        {
            if (CmbAdditions.EditValue != null)
            {
                bool exist = false;
                foreach (DataGridViewRow row in dgDetailsAdditions.Rows)
                {
                    if (CmbAdditions.Text.ToString() == row.Cells[2].Value.ToString())
                    {

                        exist = true;
                        break;
                    }
                }
                if (!exist)
                {
                    string Id = Guid.NewGuid().ToString();
                    string AdditionId = CmbAdditions.EditValue.ToString();
                    string AdditionName = CmbAdditions.Text.ToString();


                    dgDetailsAdditions.Rows.Add(Id, AdditionId, AdditionName);
                    dgDetailsAdditions.Refresh();
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectAddition, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDeleteAddition_Click(object sender, EventArgs e)
        {
            if (dgDetailsAdditions.CurrentRow != null)
            {

                dgDetailsAdditions.Rows.Remove(dgDetailsAdditions.CurrentRow);
                dgDetailsAdditions.Refresh();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // ===== تحقق من البيانات =====
                if (string.IsNullOrWhiteSpace(txtBarcode.Text) ||
                    string.IsNullOrWhiteSpace(txtPrice.Text) ||
                    string.IsNullOrWhiteSpace(txtPurchasePrice.Text) ||
                    string.IsNullOrWhiteSpace(txtMinQ.Text) ||
                    string.IsNullOrWhiteSpace(txtNameA.Text) ||
                    CmbType.EditValue == null ||
                    CmbUnit.EditValue == null ||
                    CmbCategories.EditValue == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseEnterData, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ===== تحويل القيم =====
                if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                    !decimal.TryParse(txtPurchasePrice.Text, out decimal purchasePrice) ||
                    !decimal.TryParse(txtMinQ.Text, out decimal minQ) ||
                    !int.TryParse(txtPointsCount.Text, out int pointsCount))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckNumericValues, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ===== بناء DTO =====
                ProductDTO dto = new ProductDTO
                {
                    Id = CurrentId,
                    Barcode = txtBarcode.Text,
                    Name = txtNameA.Text,
                    PriceList = price,
                    PurchasePrice = purchasePrice,
                    MinQuantity = minQ,
                    PointsCount = pointsCount,
                    CategoryId = CmbCategories.EditValue.ToString(),
                    UnitId = CmbUnit.EditValue.ToString(),
                    StockTypeIndex = Convert.ToInt32(CmbType.EditValue),
                    PartsCount = Convert.ToInt32(numPartsCount.Value),
                    SpicyNormalPopUp = cbNotes.Checked,
                    IsNotVisible = cbIsVisible.Checked,
                    Notes = txtNotes.Text,
                    IsMinCharge = cbIsMinmumCharge.Checked,
                    MinChargePrice2 = decimal.TryParse(txtSecondPrice.Text, out decimal min2) ? min2 : 0,
                    MinChargePrice3 = decimal.TryParse(txtThirdPrice.Text, out decimal min3) ? min3 : 0,
                    ProductImage = pictureBox3.Image,
                    ImageLocation = pictureBox3.ImageLocation,

                    Components = dgDetailsComponent.Rows.Cast<DataGridViewRow>()
                                    .Where(r => !r.IsNewRow)
                                    .Select(r => new ProductComponentDTO
                                    {
                                        Id = r.Cells[0].Value?.ToString(),
                                        ComponentId = r.Cells["ComponentId"].Value?.ToString(),
                                        UnitId = r.Cells[dgvtUnitId.Name].Value?.ToString(),
                                        Quantity = decimal.TryParse(r.Cells["Quantity"].Value?.ToString(), out decimal q) ? q : 0
                                    }).ToList(),

                    Additions = dgDetailsAdditions.Rows.Cast<DataGridViewRow>()
                                    .Where(r => !r.IsNewRow)
                                    .Select(r => new ProductAdditionDTO
                                    {
                                        Id = r.Cells[0].Value?.ToString(),
                                        AdditionId = r.Cells[1].Value?.ToString()
                                    }).ToList(),

                    OpenBalances = dgDetailsOpenBalance.Rows.Cast<DataGridViewRow>()
                                    .Where(r => !r.IsNewRow)
                                    .Select(r => new OpenBalanceDTO
                                    {
                                        StoreId = r.Cells[0].Value?.ToString(),
                                        Quantity = decimal.TryParse(r.Cells[2].Value?.ToString(), out decimal oq) ? oq : 0
                                    }).ToList()
                };

                // ===== حفظ الصورة =====
                string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "Images");

                if (pictureBox3.Image != null &&
                    !string.IsNullOrWhiteSpace(pictureBox3.ImageLocation))
                {
                    // لو الصورة من خارج مجلد Images احفظها
                    if (!pictureBox3.ImageLocation.StartsWith(imagesFolder, StringComparison.OrdinalIgnoreCase))
                    {
                        dto.ImageLocation = ImportantFunctions.SaveImage(
                            pictureBox3.Image,
                            pictureBox3.ImageLocation);
                    }
                    else
                    {
                        // الصورة موجودة بالفعل داخل مجلد البرنامج
                        dto.ImageLocation = Path.GetFileName(pictureBox3.ImageLocation);
                    }
                }

                // ===== حفظ المنتج =====


                var productBus = CreateProductBusiness();
                var savedProduct = await productBus.AddEditProductWithTransactionAsync(dto);

                // ===== تحديث واجهة المستخدم =====
                groupControl1.disableContainerControls();
                pnlAction.Visible = false;
                pnlBefore.Visible = true;

                if (string.IsNullOrEmpty(CurrentId))
                {
                    d.InsertIntoLog(
                        "tbl_product",
                        "الاصناف",
                        "حفظ",
                        "حفظ صنف باسم " + savedProduct.Name,
                        null,
                        null,
                        savedProduct.Id.ToString()
                    );
                }
                else
                {
                    d.InsertIntoLog(
                        "tbl_product",
                        "الاصناف",
                        "تعديل",
                        "تعديل صنف باسم " + savedProduct.Name,
                        null,
                        null,
                        savedProduct.Id.ToString()
                    );
                }

                string msg = string.IsNullOrEmpty(CurrentId) ? Messages.SavedSuccessfully : Messages.UpdatedSuccessfully;

                DevExpress.XtraEditors.XtraMessageBox.Show(msg, "Success!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorSavingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            groupControl1.disableContainerControls();
            if (CurrentId == null)
            {
                reset();
                btnPrev_Click(btnLast, null);
                if (CurrentId != null)
                {
                    pnlAction.Visible = false;
                    pnlBefore.Visible = true;
                }
                else
                {
                    pnlAction.Visible = true;
                    pnlBefore.Visible = false;
                }
            }
            else
            {
                loadObject(CurrentId);
                pnlAction.Visible = false;
                pnlBefore.Visible = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            groupControl1.enableContainerControls();

            pnlAction.Visible = true;
            pnlBefore.Visible = false;
            reset();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            groupControl1.enableContainerControls();

            pnlAction.Visible = true;
            pnlBefore.Visible = false;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(CurrentId))
                {
                    XtraMessageBox.Show(Messages.NoDataSelectedToDelete);
                    return;
                }

                if (XtraMessageBox.Show(
                    Messages.ConfirmDeleteItem,
                    Messages.ConfirmDelete,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                var productBusiness = CreateProductBusiness();

                await productBusiness.DeleteProductAsync(CurrentId);

                XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Delete,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                btnPrev_Click(btnLast, null);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Messages.ConfirmExit, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        #endregion

        #region Methods

        private void LoadCategories()
        {
            var productBusiness = CreateProductBusiness();

            var lst = productBusiness.GetCategories();

            ImportantFunctions.setDefaults(CmbCategories);

            CmbCategories.Properties.DisplayMember = "Text";
            CmbCategories.Properties.ValueMember = "Value";
            CmbCategories.Properties.DataSource = lst;
            CmbCategories.EditValue = lst.FirstOrDefault()?.Value;
        }

        private void LoadStores()
        {
            var productBusiness = CreateProductBusiness();

            var lst = productBusiness.GetAllStores();

            ImportantFunctions.setDefaults(cmbStores);

            cmbStores.Properties.DisplayMember = "Text";
            cmbStores.Properties.ValueMember = "Value";
            cmbStores.Properties.DataSource = lst;
            cmbStores.EditValue = lst.FirstOrDefault()?.Value;
        }

        private void LoadUnits()
        {
            var productBusiness = CreateProductBusiness();

            var lst = productBusiness.GetUnits();

            ImportantFunctions.setDefaults(CmbUnit);

            CmbUnit.Properties.DisplayMember = "Text";
            CmbUnit.Properties.ValueMember = "Value";
            CmbUnit.Properties.DataSource = lst;
            CmbUnit.EditValue = lst.FirstOrDefault()?.Value;
        }

        private void LoadAdditions()
        {
            var productBusiness = CreateProductBusiness();

            var lst = productBusiness.GetAdditions();

            ImportantFunctions.setDefaults(CmbAdditions);

            CmbAdditions.Properties.DisplayMember = "Text";
            CmbAdditions.Properties.ValueMember = "Value";
            CmbAdditions.Properties.DataSource = lst;
            CmbAdditions.EditValue = lst.FirstOrDefault()?.Value;
        }

        private void LoadTypes()
        {
            var lst = new List<DropDownItemInt>
            {
                new DropDownItemInt{ Value = 0 ,Text = Messages.ItemRepresentsItself },
                new DropDownItemInt{ Value = 1 ,Text = Messages.ItemMadeOfComponents },
                new DropDownItemInt{ Value = 2 ,Text = Messages.ItemNoStock }

            };

            ImportantFunctions.setDefaults(CmbType);

            CmbType.Properties.DisplayMember = "Text";
            CmbType.Properties.ValueMember = "Value";
            CmbType.Properties.DataSource = lst;
            CmbType.EditValue = lst.FirstOrDefault()?.Value;
        }

        private void showHideNavigation()
        {
            var baseQuery = uow.db.tbl_product
                .Where(p => p.Deleted != true && p.IsAddition != true && p.SysK == uow.SysK);

            // لو مفيش بيانات
            if (!baseQuery.Any())
            {
                SetNavigation(false);
                return;
            }

            // لو مفيش عنصر حالي
            if (CurrentId == null)
            {
                SetNavigation(false);
                return;
            }

            var current = uow.db.tbl_product.FirstOrDefault(p => p.Id == CurrentId);
            if (current == null)
            {
                SetNavigation(false);
                return;
            }

            var firstNo = baseQuery.OrderBy(p => p.No).Select(p => p.No).FirstOrDefault();
            var lastNo = baseQuery.OrderByDescending(p => p.No).Select(p => p.No).FirstOrDefault();

            // في النص
            if (firstNo < current.No && lastNo > current.No)
            {
                SetNavigation(true);
            }
            // عنصر واحد فقط
            else if (firstNo == lastNo && firstNo == current.No)
            {
                SetNavigation(false);
            }
            // أول عنصر
            else if (firstNo == current.No)
            {
                btnNext.Enabled = true;
                btnLast.Enabled = true;
                btnPrev.Enabled = false;
                btnFirst.Enabled = false;
            }
            // آخر عنصر
            else if (lastNo == current.No)
            {
                btnNext.Enabled = false;
                btnLast.Enabled = false;
                btnPrev.Enabled = true;
                btnFirst.Enabled = true;
            }
        }

        private void SetNavigation(bool enabled)
        {
            btnNext.Enabled = enabled;
            btnLast.Enabled = enabled;
            btnPrev.Enabled = enabled;
            btnFirst.Enabled = enabled;
        }

        private async void loadObject(string Id = null)
        {
            try
            {
                if (string.IsNullOrEmpty(Id))
                {
                    reset();
                    return;
                }

                var productBusiness = CreateProductBusiness();

                var dto = await productBusiness.GetProductByIdAsync(Id);

                if (dto == null)
                {
                    reset();
                    return;
                }

                CurrentId = dto.Id;

                // ================== Basic Data ==================
                txtNo.Text = dto.No.ToString();
                txtBarcode.Text = dto.Barcode;
                txtNameA.Text = dto.Name;
                txtPrice.Text = dto.PriceList?.ToString() ?? "0";
                txtPurchasePrice.Text = dto.PurchasePrice?.ToString() ?? "0";
                txtMinQ.Text = dto.MinQuantity?.ToString() ?? "0";
                txtPointsCount.Text = dto.PointsCount?.ToString() ?? "0";

                CmbCategories.EditValue = dto.CategoryId;
                CmbUnit.EditValue = dto.UnitId;
                CmbType.EditValue = dto.StockTypeIndex;

                numPartsCount.Value = Convert.ToDecimal(dto.PartsCount ?? 0);

                txtNotes.Text = dto.Notes;
                cbNotes.Checked = dto.SpicyNormalPopUp ?? false;
                cbIsVisible.Checked = dto.IsNotVisible ?? false;

                // ================== Minimum Charge ==================
                cbIsMinmumCharge.Checked = dto.IsMinCharge;
                txtSecondPrice.Text = dto.MinChargePrice2?.ToString() ?? "0";
                txtThirdPrice.Text = dto.MinChargePrice3?.ToString() ?? "0";

                // ================== Image ==================
                pictureBox3.ImageLocation = null;

                if (!string.IsNullOrEmpty(dto.ImageLocation))
                {
                    string imagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "Images",
                        dto.ImageLocation);

                    pictureBox3.ImageLocation = imagePath;
                }

                // ================== Clear Grids ==================
                dgDetailsComponent.Rows.Clear();
                dgDetailsAdditions.Rows.Clear();
                dgDetailsOpenBalance.Rows.Clear();

                // ================== Open Balance ==================
                if (dto.OpenBalances != null)
                {
                    foreach (var item in dto.OpenBalances)
                    {
                        dgDetailsOpenBalance.Rows.Add(
                            item.StoreId,
                            item.StoreName,
                            item.Quantity);
                    }
                }

                // ================== Components ==================
                if (dto.Components != null && dto.StockTypeIndex == 1)
                {
                    foreach (var item in dto.Components)
                    {
                        dgDetailsComponent.Rows.Add(
                            Guid.NewGuid().ToString(),
                            item.ComponentId,
                            item.ComponentName,
                            item.Quantity,
                            item.UnitName,
                            item.UnitId);
                    }
                }

                // ================== Additions ==================
                if (dto.Additions != null)
                {
                    foreach (var item in dto.Additions)
                    {
                        dgDetailsAdditions.Rows.Add(
                            Guid.NewGuid().ToString(),
                            item.AdditionId,
                            item.AdditionName);
                    }
                }

                // ================== Parent ==================
                bool hasParent = !string.IsNullOrEmpty(dto.ParentId);

                txtmainproduct.Visible = hasParent;
                labelControl12.Visible = hasParent;

                txtmainproduct.Text = hasParent
                    ? dto.ParentName
                    : string.Empty;

                // ================== UI ==================
                btnEdit.Enabled = true;

                showHideNavigation();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void reset()
        {
            // ===== الحالة العامة =====
            CurrentId = null;

            // ===== تفريغ الكنترولز =====
            groupControl1.resetContainerControls();

            // ===== بيانات أساسية =====
            GetMaxCode();
            showHideNavigation();
            btnEdit.Enabled = false;

            // ===== تحميل القوائم =====
            LoadTypes();
            LoadCategories();
            LoadUnits();
            LoadAdditions();
            LoadStores();

            // ===== الصورة =====
            pictureBox3.Image = null;

            // ===== الجداول =====
            dgDetailsComponent.Rows.Clear();
            dgDetailsAdditions.Rows.Clear();
            dgDetailsOpenBalance.Rows.Clear();

            // ===== القيم الافتراضية =====
            txtPrice.Text = "0";
            txtPurchasePrice.Text = "0";
            txtMinQ.Text = "0";
            txtBarcode.Text = txtNo.Text;

            cbNotes.Checked = false;
            cbIsVisible.Checked = false;

            numPartsCount.Value = 0;

            // ===== الفوكس =====
            if (txtNameA.CanFocus)
                this.ActiveControl = txtNameA;
        }

        private void GetMaxCode()
        {
            var productBusiness = CreateProductBusiness();

            txtNo.Text = productBusiness.GetNextNo().ToString();
        }
            
        public static string RandomString(int length)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private ComponentBusiness CreateComponentBusiness()
        {
            return new ComponentBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private ProductBusiness CreateProductBusiness()
        {
            return new ProductBusiness(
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

        #region Events

        private async void cmbMaterial_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaterial.SelectedValue == null)
            {
                cmbComponentUints.DataSource = null;
                numericUpDown2.Value = 1;
                return;
            }

            string MatId = cmbMaterial.SelectedValue.ToString();

            using (var newUow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id))
            {
                var component = newUow.db.tbl_component
                    .FirstOrDefault(p => p.Id == MatId);

                if (component != null)
                {
                    var componentBusiness = new ComponentBusiness(newUow);

                    cmbComponentUints.DisplayMember = "Name";
                    cmbComponentUints.ValueMember = "Id";

                    cmbComponentUints.DataSource =
                        await componentBusiness.GetComponentUnitsAsync(component, null);
                }
            }

            numericUpDown2.Value = 1;
        }

        private void cbIsMinmumCharge_CheckedChanged(object sender, EventArgs e)
        {
            if (cbIsMinmumCharge.Checked)
            {
                CmbUnit.Enabled = false;
                cc:
                var hourUnit = uow.db.tbl_units.FirstOrDefault(p => p.Name == "ساعة");
                if (hourUnit == null)
                {
                    tbl_units unit = new tbl_units()
                    {
                        Id = "123",
                        Name = "ساعة",
                        IsDeleted = false,
                        IsMainUnit = true,
                        ParentUnitId = null,
                        QuantityFromParent = 1,
                        DeletedDate = null
                    };
                    uow.db.tbl_units.Add(unit);
                    uow.db.SaveChanges();

                    LoadUnits();
                    goto cc;
                }

                CmbUnit.EditValue = hourUnit.Id;
            }
            else
            {
                CmbUnit.Enabled = true;
            }
        }

        private void txtPrice_EditValueChanged(object sender, EventArgs e)
        {
            txtFirstPrice.Text = txtPrice.Text;
        }

        private void lookUpEdit3_EditValueChanged(object sender, EventArgs e)
        {
            var Index = Convert.ToInt32(CmbType.EditValue);
            if (Index == 0)
            {
                xtraTabControl1.TabPages.Remove(TabItemComponets);
                xtraTabControl1.TabPages.Add(TabOpenBalance);
            }
            else if (Index == 1)
            {
                xtraTabControl1.TabPages.Remove(TabOpenBalance);
                xtraTabControl1.TabPages.Add(TabItemComponets);
            }
            else
            {
                xtraTabControl1.TabPages.Remove(TabOpenBalance);
                xtraTabControl1.TabPages.Remove(TabItemComponets);
            }
        }

        #endregion
        
    }
}