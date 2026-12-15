
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.DTOS;
using OneClickBusiness.Resources;
using OneClickData.Models;
using OneClickPOS.Data;
using OneClickPOS.Data.EMenuData;
using OneClickPOS.Data.EMenuData.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmAddProductMultiSize : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ComponentBusiness ComponentBusiness;
        ImportantFunctions d;
        public string CurrentParentId = null;
        public frmAddProductMultiSize(string currenParentId=null)
        {
            InitializeComponent();


            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            ComponentBusiness = new ComponentBusiness(uow);
            d = new ImportantFunctions(uow);

            FillCmbs();
            CurrentParentId = currenParentId;
            if (!string.IsNullOrEmpty(CurrentParentId))
            {
                LoadData(CurrentParentId);
            }
        }

        private void FillCmbs()
        {
            cmbCategory.DisplayMember = "category_name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = dropDownBusiness.LoadCategories();

            cmbUnit.DisplayMember = "Name";
            cmbUnit.ValueMember = "Id";
            cmbUnit.DataSource = dropDownBusiness.LoadAllUnitsAsync();

            cmbSizes.DisplayMember = "SizeName";
            cmbSizes.ValueMember = "Id";
            cmbSizes.DataSource = dropDownBusiness.LoadAllSizes();

            cmbType.SelectedIndex = 0;
        }

        private void btnAddPreBalance_Click(object sender, EventArgs e)
        {
            if (IsInsertSizeValid())
            {
                dgvSizes.Rows.Add(cmbSizes.SelectedValue.ToString(), cmbSizes.Text, txtPrice.Text.Trim(),txtBarcode.Text);
            }
            dgvSizes.Refresh();
            txtBarcode.Text = RandomString(10);
        }

        public bool IsInsertSizeValid()
        {
            decimal Price = 0;
            if (cmbSizes.SelectedValue==null || txtPrice.Text.Trim() == "" || decimal.TryParse(txtPrice.Text.Trim(),out Price) ==false)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckEnteredDataValidity);
                return false;
            }
            Price = decimal.Parse(txtPrice.Text.Trim());
            string SizeId = cmbSizes.SelectedValue.ToString();
            foreach (DataGridViewRow row in dgvSizes.Rows)
            {
                if (row.Cells[0].Value.ToString()==SizeId)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SizeAlreadyEntered);
                    return false;
                }
                if (row.Cells[3].Value.ToString() == txtBarcode.Text)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BarcodeAlreadyEntered);
                    return false;
                }
            }
            return true;
        }

        private void btnDeletePreBalance_Click(object sender, EventArgs e)
        {
            if (dgvSizes.CurrentRow != null)
            {
                dgvSizes.Rows.Remove(dgvSizes.CurrentRow);
            }
            dgvSizes.Refresh();
        }
        private static Random random = new Random();

        public static string RandomString(int length)
        {
            const string chars = "0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        private void btnNewBarcode_Click(object sender, EventArgs e)
        {
            txtBarcode.Text = RandomString(10);

        }

        private async void butnSave_Click(object sender, EventArgs e)
        {
            if (!IsValid())
                return;

            // 👇 إنشاء DTO من UI
            var dto = new ProductParentDTO
            {
                Id = CurrentParentId,
                CategoryId = cmbCategory.SelectedValue.ToString(),
                Name = txtName.Text,
                StockTypeIndex = cmbType.SelectedIndex,
                UnitId = cmbUnit.SelectedValue.ToString(),

                Sizes = dgvSizes.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Select(r => new ProductSizeDTO
                    {
                        SizeId = r.Cells[0].Value.ToString(),
                        Price = Convert.ToDecimal(r.Cells[2].Value),
                        Barcode = r.Cells[3].Value.ToString()
                    }).ToList()
            };

            try
            {
                var bus = new ProductMultiSizeBusiness(uow);

                // 👇 استخدام الدالة الجديدة اللي بتشتغل بنظام DTO
                var parent = await bus.AddEditParentWithTransactionAsync(dto);

                if (string.IsNullOrEmpty(CurrentParentId))
                {
                    d.InsertIntoLog(
                        "tbl_products_parents",
                        "احجام للصنف",
                        "حفظ",
                        "حفظ صنف باسم " + parent.Name,
                        null,
                        null,
                        parent.Id.ToString()
                    );
                }
                else
                {
                    d.InsertIntoLog(
                        "tbl_products_parents",
                        "احجام للصنف",
                        "تعديل",
                        "تعديل صنف باسم " + parent.Name,
                        null,
                        null,
                        parent.Id.ToString()
                    );
                }


                DevExpress.XtraEditors.XtraMessageBox.Show(
                    CurrentParentId == null ? Messages.OperationSuccess : Messages.UpdatedSuccessfully,
                    Messages.Success,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (CurrentParentId == null)
                {
                    txtName.Text = "";
                    txtPrice.Text = "0";
                    dgvSizes.Rows.Clear();
                }
                else
                {
                    this.Close();
                }

                // 👇 تحديث المنيو الإلكتروني
                await UpdateEMenuAsync(parent);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorSavingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================
        // دالة منفصلة لتحديث EMenu
        // =========================
        private async Task UpdateEMenuAsync(tbl_products_parents parent)
        {
            try
            {
                if (parent == null)
                    return;

                if (Data.EMenuData.Business.MainBusiness.checkEmenuExistingData())
                {
                    var sysCategory = uow.db.tbl_categories.Find(parent.CategoryId);

                    int mainCatId = uow.db.ItemsMenus.Find(sysCategory.MenuId).EMenuMainCategoryId ?? 0;
                    int subCatId = sysCategory.EMenuSubCategoryId ?? 0;

                    ProductServices productSer = new ProductServices();

                    var details = uow.db.tbl_product
                        .Where(p => p.Deleted != true && p.parent_Id == parent.Id)
                        .Select(x => new ProductPrice
                        {
                            id = 0,
                            title = x.size_Id == null ? x.Name : x.tbl_sizes.SizeName,
                            title_En = x.size_Id == null ? x.Name : x.tbl_sizes.SizeName,
                            price = x.PriceList,
                            oneClickParentId = x.parent_Id,
                            oneClickProductId = x.Id,
                        }).ToList();

                    if (parent.EMenuProductId == null)
                    {
                        MenuProduct temp = await productSer.AddProduct(
                            null,
                            parent.Name,
                            "",
                            mainCatId,
                            subCatId,
                            0,
                            Program.EMenuSerial,
                            details);

                        parent.EMenuProductId = temp.id;
                        uow.db.SaveChanges();
                    }
                    else
                    {
                        await productSer.EditProduct(
                            parent.EMenuProductId ?? 0,
                            parent.Name,
                            "",
                            mainCatId,
                            subCatId,
                            0,
                            Program.EMenuSerial,
                            details);
                    }
                }
            }
            catch
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorEditingElectronicMenuTryAgain,Environment.NewLine),
                    Messages.Save,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }




        private bool IsValid()
        {
            if (dgvSizes.RowCount == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnterAtLeastOneSize);
                return false;
            }
            if (txtName.Text.Trim() == "" || cmbCategory.SelectedValue == null || cmbUnit.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckEnteredData);
                return false;

            }
            return true;
        }

        private void LoadData(string productId)
        {
          
            var product = uow.db.tbl_product.FirstOrDefault(p => p.Id == productId);
            if (product == null) return;

            var parent = uow.db.tbl_products_parents.FirstOrDefault(p => p.Id == product.parent_Id);
            if (parent == null) return;

            CurrentParentId = parent.Id;
            txtName.Text = parent.Name;
            cmbCategory.SelectedValue = parent.CategoryId;
            cmbUnit.SelectedValue = product.UnitId;
            cmbType.SelectedIndex = product.StockTypeIndex.Value;

            dgvSizes.Rows.Clear();
            var products = uow.db.tbl_product.Where(p => p.parent_Id == parent.Id && p.Deleted != true).ToList();
            foreach (var p in products)
            {
                string sizeName = uow.db.tbl_sizes.FirstOrDefault(s => s.Id == p.size_Id)?.SizeName ?? "";
                dgvSizes.Rows.Add(p.size_Id, sizeName, p.PriceList.ToString(), p.Barcode);
            }
        }

        private tbl_products_parents Update(string parentId)
        {
            
            var parent = uow.db.tbl_products_parents.FirstOrDefault(p => p.Id == parentId);
            if (parent == null) return null;

            parent.CategoryId = cmbCategory.SelectedValue.ToString();
            parent.Name = txtName.Text;

            var existingProducts = uow.db.tbl_product.Where(p => p.parent_Id == parentId && p.Deleted != true).ToList();
            List<string> updatedSizeIds = new List<string>();

            foreach (DataGridViewRow item in dgvSizes.Rows)
            {
                string SizeId = item.Cells[0].Value.ToString();
                string SizeName = item.Cells[1].Value.ToString();
                string barcode = item.Cells[3].Value?.ToString() ?? "";
                decimal Price = decimal.Parse(item.Cells[2].Value.ToString());

                var existing = existingProducts.FirstOrDefault(p => p.size_Id == SizeId);
                if (existing != null)
                {
                    existing.Barcode = barcode;
                    existing.Name = parent.Name + " " + SizeName;
                    existing.PriceList = Price;
                    existing.Category_Id = parent.CategoryId;
                    existing.UnitId = cmbUnit.SelectedValue.ToString();
                    existing.StockTypeIndex = cmbType.SelectedIndex;
                }
                else
                {
                    int No = uow.db.tbl_product.Any() ? uow.db.tbl_product.Max(p => p.No).Value + 1 : 1;

                    uow.db.tbl_product.Add(new tbl_product
                    {
                        Id = Guid.NewGuid().ToString(),
                        Barcode = barcode,
                        Name = parent.Name + " " + SizeName,
                        PriceList = Price,
                        Deleted = false,
                        OpenBalance = 0,
                        No = No,
                        size_Id = SizeId,
                        parent_Id = parent.Id,
                        Category_Id = parent.CategoryId,
                        UnitId = cmbUnit.SelectedValue.ToString(),
                        StockTypeIndex = cmbType.SelectedIndex
                    });
                }

                updatedSizeIds.Add(SizeId);
            }

            var toMarkAsDeleted = existingProducts
            .Where(p => !updatedSizeIds.Contains(p.size_Id))
            .ToList();

            foreach (var item in toMarkAsDeleted)
            {
                item.Deleted = true;
            }

            uow.db.SaveChanges();
            return parent;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
