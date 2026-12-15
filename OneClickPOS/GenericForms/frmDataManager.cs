using DevExpress.XtraGrid.Views.Grid;
using OneClickPOS.MainPagesForms;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using System.ComponentModel;
using OneClickBusiness.DTOS;
using OneClickPOS.MainCodes;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickBusiness.VM;
using DevExpress.XtraBars;
using OneClickData.Models;
using System.Data.OleDb;
using OneClickPOS.Enums;
using DevExpress.Utils;
using System.Threading;
using OneClickPOS.Data;
using System.Drawing;
using System.Linq;
using System.Data;
using Extensions;
using System;
using System.Collections.Generic;
using OneClickPOS.FrmReports;
using System.Data.Entity;
using DevExpress.XtraSplashScreen;
using OneClickBusiness.Resources;

namespace OneClickPOS.GenericForms
{
    public partial class FrmDataManager : DevExpress.XtraEditors.XtraForm
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        int currentPage = 1;
        public TablesName table;

        CancellationTokenSource cts = new CancellationTokenSource();
        Task tt;

        public FrmDataManager(TablesName name)
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            InitializeComponent();
            table = name;

            if (table == TablesName.Products)
            {
                ribbonPageGroup3.Visible = true;
            }

            LoadData(name);
            gridView.BeginUpdate();
            gridView.OptionsView.BestFitMaxRowCount = 10;
            gridView.BestFitColumns();
            gridView.EndUpdate();
            gridView.RowHeight = 32;

            bbiNew.ImageOptions.ImageUri.ResourceType = typeof(OneClickPOS.Properties.Resources);
            bbiNew.ImageOptions.ImageUri.Uri = "AnyStringPrefix://Smart_Cashier.Properties.Resources.Icon_Add.png";
            bbiEdit.ImageOptions.ImageUri.ResourceType = typeof(OneClickPOS.Properties.Resources);
            bbiEdit.ImageOptions.ImageUri.Uri = "AnyStringPrefix://Smart_Cashier.Properties.Resources.Icon_Edit.png";
            bbiDelete.ImageOptions.ImageUri.ResourceType = typeof(OneClickPOS.Properties.Resources);
            bbiDelete.ImageOptions.ImageUri.Uri = "AnyStringPrefix://Smart_Cashier.Properties.Resources.Icon_Delete.png";
            bbiPrintPreview.ImageOptions.ImageUri.ResourceType = typeof(OneClickPOS.Properties.Resources);
            bbiPrintPreview.ImageOptions.ImageUri.Uri = "AnyStringPrefix://Smart_Cashier.Properties.Resources.Icon_Print.png";
            this.ActiveControl = txtSearch;
        }

        private void FrmDataManager_Load(object sender, EventArgs e)
        {
            gridControl.ForceInitialize();
        }

        private void FrmDataManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Dispose();

            if (table == TablesName.Products)
            {
                cts.Cancel();
                //tt.Dispose();
            }
        }

        private void FrmDataManager_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                this.Close();
            }
        }

        #region Buttons

        private void bbiNew_ItemClick(object sender, ItemClickEventArgs e)
        {
            switch (table)
            {
                case TablesName.Additions:
                    {
                        if (ImportantFunctions.CheckPermission(237) == false)
                            return;

                        var addcategory = uow.db.tbl_categories.FirstOrDefault(p => p.Is_Additions == true && p.IsDeleted != true && p.SysK == uow.SysK);
                        if (addcategory != null)
                        {
                            new FrmProductAdditionsAddEdit().ShowDialog();
                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.AddExtrasCategoryFirst, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        break;
                    }
                case TablesName.Products:
                    {
                        if (ImportantFunctions.CheckPermission(65) == false)
                            return;

                        new FrmProductAddEditDev().ShowDialog();
                        break;
                    }
                case TablesName.Sizes:
                    {
                        if (ImportantFunctions.CheckPermission(251) == false)
                            return;

                        var addSize = uow.db.tbl_categories.FirstOrDefault(p => p.IsDeleted != true && p.SysK == uow.SysK);
                        if (addSize != null)
                        {
                            new FrmSizesAddEditDev().ShowDialog();
                        }

                        break;
                    }
                case TablesName.Manufactoring:
                    {
                        if (ImportantFunctions.CheckPermission(268) == false)
                            return;

                        new frmManufactoring().ShowDialog();
                        break;
                    }
                case TablesName.DeliveryAreaCosts:
                    {
                        if (ImportantFunctions.CheckPermission(253) == false)
                            return;

                        new frmDeliveryAreaCostsAddEdit().ShowDialog();
                        break;
                    }
            }
            bbiRefresh_ItemClick(null, null);
        }

        private void bbiEdit_ItemClick(object sender, ItemClickEventArgs e)
        {
            GridView gridView = gridControl.FocusedView as GridView;
            switch (table)
            {
                case TablesName.Additions:
                    {
                        if (ImportantFunctions.CheckPermission(237) == false)
                            return;

                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (OneClickBusiness.VM.AdditionVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new MainCodes.FrmProductAdditionsAddEdit(row.Id).ShowDialog();
                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.ItemSelectionRequired, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Products:
                    {
                        if (ImportantFunctions.CheckPermission(65) == false)
                            return;

                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (ProductsVM)gridView.GetRow(gridView.FocusedRowHandle);


                            new FrmProductAddEditDev(row.Id).ShowDialog();

                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.ItemSelectionRequired, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Sizes:
                    {
                        if (ImportantFunctions.CheckPermission(251) == false)
                            return;

                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (SizeVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new FrmSizesAddEditDev(row.Id).ShowDialog();
                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.ItemSelectionRequired, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Manufactoring:
                    {
                        if (ImportantFunctions.CheckPermission(268) == false)
                            return;

                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (ManufactoringVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new frmManufactoring(row.Id).ShowDialog();

                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.ItemSelectionRequired, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.DeliveryAreaCosts:
                    {
                        if (ImportantFunctions.CheckPermission(253) == false)
                            return;

                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (DeliveryAreaCostVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new frmDeliveryAreaCostsAddEdit(row.Id).ShowDialog();
                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.ItemSelectionRequired, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
            }
            bbiRefresh_ItemClick(null, null);
        }

        private async void bbiDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            GridView gridView = gridControl.FocusedView as GridView;

            switch (table)
            {
                case TablesName.Additions:
                    {
                        if (ImportantFunctions.CheckPermission(237) == false)
                            return;

                        var row = (OneClickBusiness.VM.AdditionVM)gridView.GetRow(gridView.FocusedRowHandle);
                        if (row != null && XtraMessageBox.Show(Messages.ConfirmDeleteSelectedItem, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            var b = uow.db.tbl_product.Where(p => p.Deleted != true && p.IsAddition == true).FirstOrDefault(p => p.Id == row.Id);
                            try
                            {
                                var bus = CreateAdditionsBusiness();
                                bool deleted = await bus.DeleteAsync(b.Id);
                                if (deleted)
                                {
                                    XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    XtraMessageBox.Show(Messages.CannotDeleteLinkedOrError, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            catch (Exception ex)
                            {
                                GlobalExceptionHandler.Handle(ex);
                            }
                        }
                        break;
                    }
                case TablesName.Products:
                    {
                        if (ImportantFunctions.CheckPermission(66) == false)
                            return;

                        var row = (ProductsVM)gridView.GetRow(gridView.FocusedRowHandle);
                        if (row == null)
                            return;

                        if (XtraMessageBox.Show(Messages.ConfirmDeleteSelectedItem, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                            return;

                        var bus = CreateProductBusiness();
                        bool deleted = await bus.DeleteProductAsync(row.Id);
                        if (deleted)
                        {
                            XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            XtraMessageBox.Show(Messages.CannotDeleteLinkedOrError, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Sizes:
                    {
                        if (ImportantFunctions.CheckPermission(252) == false)
                            return;

                        try
                        {
                            var row = (SizeVM)gridView.GetRow(gridView.FocusedRowHandle);
                            if (row == null)
                                return;

                            if (XtraMessageBox.Show(Messages.ConfirmDeleteSelectedItem, Messages.ConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                                return;

                            var bus = CreateSizeBusiness();
                            bool deleted = await bus.DeleteSizeAsync(row.Id);
                            if (deleted)
                            {
                                XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                XtraMessageBox.Show(Messages.ErrorDeletingOrLinkedRecords, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            XtraMessageBox.Show(string.Format(Messages.ErrorDuringDelete, ex.Message));
                        }
                        break;
                    }
                case TablesName.Manufactoring:
                    {
                        if (ImportantFunctions.CheckPermission(269) == false)
                            return;

                        var row = (ManufactoringVM)gridView.GetRow(gridView.FocusedRowHandle);

                        if (row == null)
                        {
                            XtraMessageBox.Show(Messages.ItemSelectionRequired, Messages.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (XtraMessageBox.Show(Messages.ConfirmDeleteManufacturingStatement, Messages.ConfirmDelete,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                            return;

                        try
                        {
                            var bus = CreateManufactoringBusiness();
                            bool deleted = await bus.DeleteManufactoringAsync(row.Id);

                            if (deleted)
                            {
                                XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                XtraMessageBox.Show(Messages.StatementNotFoundOrError, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.Handle(ex);
                        }
                        break;
                    }
                case TablesName.DeliveryAreaCosts:
                    {
                        if (ImportantFunctions.CheckPermission(255) == false)
                            return;

                        var row = (DeliveryAreaCostVM)gridView.GetRow(gridView.FocusedRowHandle);
                        if (row == null)
                            return;

                        if (XtraMessageBox.Show(Messages.ConfirmDeleteSelectedItem, Messages.ConfirmDelete,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                            return;

                        try
                        {
                            var bus = CreateDeliveryAreaCostsBusiness();
                            bool deleted = await bus.DeleteDeliveryAreaAsync(row.Id);

                            if (deleted)
                            {
                                XtraMessageBox.Show(Messages.DeletedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                XtraMessageBox.Show(Messages.ItemNotFoundOrError, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            GlobalExceptionHandler.Handle(ex);
                        }

                        break;
                    }
            }
            bbiRefresh_ItemClick(null, null);
        }

        private void bbiRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            bbiRefresh.Enabled = false;

            LoadData(table);
        }

        private void bbiRefreshCost_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (table == TablesName.Products)
            {
                tt = loadAllProfit();
            }
        }

        void bbiPrintPreview_ItemClick(object sender, ItemClickEventArgs e)
        {
            gridView.BestFitColumns();
            gridView.ShowPrintPreview();
        }

        private void bbiViewExcelFile_ItemClick(object sender, ItemClickEventArgs e)
        {
            var folderBrowserDialog1 = new FolderBrowserDialog();

            DialogResult result = folderBrowserDialog1.ShowDialog();
            string Path = "";
            if (result == DialogResult.OK)
            {
                string folderName = folderBrowserDialog1.SelectedPath;
                Path = folderName;
            }
            Path = Path + $"\\items_{DateTime.Now.ToString("hhmmss")}.xlsx";
            DataTable dt = new DataTable();
            dt.Columns.Add(Messages.Barcode);
            dt.Columns.Add(Messages.ItemName);
            dt.Columns.Add(Messages.Price);
            dt.Columns.Add(Messages.PurchasePrice);
            dt.Columns.Add(Messages.CategoryName);
            dt.Columns.Add(Messages.OpeningBalance);
            dt.Columns.Add(Messages.Size);
            dt.Columns.Add(Messages.MainItemName);
            dt.ExportToExcel(Path);
            System.Diagnostics.Process.Start(Path);
        }

        private void bbiUpdatePrices_ItemClick(object sender, ItemClickEventArgs e)
        {
            new MainPagesForms.frmUpdateItemsPrice().ShowDialog();
            LoadData(TablesName.Products);
        }

        private void bbiImportExcelFile_ItemClick(object sender, ItemClickEventArgs e)
        {
            panel6.Visible = true;
        }

        private void bbiOffers_ItemClick(object sender, ItemClickEventArgs e)
        {
            new FrmOffersManager().Show();
        }

        private async void btnImportItemFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialogBrowse = new OpenFileDialog { Filter = "Excel Files|*.xlsx;*.xls" })
            {
                if (openFileDialogBrowse.ShowDialog() != DialogResult.OK) return;

                SplashScreenManager.ShowDefaultWaitForm(Messages.LoadingItems, Messages.PleaseWait);

                try
                {
                    string path = openFileDialogBrowse.FileName;
                    string constr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={path};Extended Properties=\"Excel 12.0 Xml;IMEX=1;HDR=yes;\"";

                    DataTable table = new DataTable();
                    using (OleDbConnection conn = new OleDbConnection(constr))
                    {
                        await conn.OpenAsync();
                        DataTable dbSchema = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        string firstSheetName = dbSchema?.Rows[0]["TABLE_NAME"].ToString();

                        using (OleDbDataAdapter command = new OleDbDataAdapter($"SELECT * FROM [{firstSheetName}]", conn))
                        {
                            command.Fill(table);
                        }
                    }

                    if (table.Rows.Count == 0)
                    {
                        XtraMessageBox.Show(Messages.ExcelFileEmpty, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 1. تحضير البيانات المرجعية واستخدام Dictionaries لسرعة فائقة O(1)
                    string sysK = uow.SysK;
                    string cashierId = Program.Casher_Id;
                    int menuId = Convert.ToInt32(cmbMenu.SelectedValue);

                    var sizeList = await uow.db.tbl_sizes.ToListAsync();
                    var parentList = await uow.db.tbl_products_parents.Where(p => p.IsDeleted != true && p.SysK == sysK).ToListAsync();
                    var categoryList = await uow.db.tbl_categories.Where(p => p.MenuId == menuId && p.SysK == sysK).ToListAsync();

                    // تحويل القوائم إلى Dictionaries لمعالجة النصوص بدون الحساسية لحالة الأحرف
                    var existingSizes = sizeList
                        .GroupBy(s => s.SizeName, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                    var existingParents = parentList
                        .GroupBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                    var existingCategories = categoryList
                        .GroupBy(c => c.category_name, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

                    var store = await uow.db.tbl_stores.FirstOrDefaultAsync(p => p.branch_id == Program.currentBranch.Id && p.SysK == sysK);
                    if (store == null)
                    {
                        XtraMessageBox.Show(Messages.NoStoreLinkedToBranch, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int currentMaxProductNo = (await uow.db.tbl_product.MaxAsync(p => (int?)p.No)) ?? 0;
                    int currentMaxCategoryNo = (await uow.db.tbl_categories.MaxAsync(p => (int?)p.category_no)) ?? 0;

                    DateTime now = DateTime.Now;

                    foreach (DataRow row in table.Rows)
                    {
                        string barcode = row[0]?.ToString()?.Trim();
                        string name = row[1]?.ToString()?.Trim();
                        string priceRaw = row[2]?.ToString()?.Trim();

                        // التجاوز فقط إذا كان السطر خالياً تماماً من الاسم والسعر
                        if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(priceRaw)) continue;

                        decimal.TryParse(priceRaw, out decimal priceList);
                        decimal.TryParse(row[3]?.ToString(), out decimal purchasePrice);
                        string categoryName = row[4]?.ToString()?.Trim();
                        decimal.TryParse(row[5]?.ToString(), out decimal openBalance);
                        string sizeName = row[6]?.ToString()?.Trim();
                        string parentItemName = row[7]?.ToString()?.Trim();

                        // أ) معالجة الفئة (Category) أولاً لتكون جاهزة للمنتج أو الأب
                        string categoryId = null;
                        if (!string.IsNullOrEmpty(categoryName))
                        {
                            if (!existingCategories.TryGetValue(categoryName, out var category))
                            {
                                currentMaxCategoryNo++;
                                category = new tbl_categories
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    category_name = categoryName,
                                    category_no = currentMaxCategoryNo,
                                    branch_id = Program.currentBranch.Id,
                                    isVisable = true,
                                    IsDeleted = false,
                                    MenuId = menuId,
                                    CreatedUserId = cashierId,
                                    CreatedDate = now,
                                    SysK = sysK
                                };
                                uow.db.tbl_categories.Add(category);
                                existingCategories[categoryName] = category;
                            }
                            categoryId = category.Id;
                        }

                        // ب) معالجة الأب والحجم (Parent & Size)
                        tbl_sizes size = null;
                        tbl_products_parents parent = null;

                        if (!string.IsNullOrEmpty(parentItemName))
                        {
                            existingParents.TryGetValue(parentItemName, out parent);
                        }

                        if (!string.IsNullOrEmpty(sizeName) && parent != null)
                        {
                            if (!existingSizes.TryGetValue(sizeName, out size))
                            {
                                size = new tbl_sizes
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    SizeName = sizeName,
                                    CreatedUserId = cashierId,
                                    CreatedDate = now,
                                    SysK = sysK // 👈 تم إضافة هذا السطر لحل المشكلة
                                };
                                uow.db.tbl_sizes.Add(size);
                                existingSizes[sizeName] = size;
                            }
                        }

                        // ج) إضافة الصنف الفرعي أو الأب الرئيسي
                        if (!string.IsNullOrEmpty(priceRaw))
                        {
                            currentMaxProductNo++;
                            var product = new tbl_product
                            {
                                Id = Guid.NewGuid().ToString(),
                                No = currentMaxProductNo,
                                Name = parent == null ? name : $"{parent.Name} {size?.SizeName}".Trim(),
                                Barcode = barcode,
                                PriceList = priceList,
                                PurchasePrice = purchasePrice,
                                MinQuantity = 0,
                                Category_Id = parent?.CategoryId ?? categoryId,
                                Deleted = false,
                                StockTypeIndex = 0,
                                UnitId = "1",
                                OpenBalance = 0,
                                size_Id = size?.Id,
                                parent_Id = parent?.Id,
                                CreatedUserId = cashierId,
                                CreatedDate = now,
                                IsDeleted = false,
                                SysK = sysK
                            };

                            uow.db.tbl_product.Add(product);

                            if (openBalance > 0)
                            {
                                var stockOpenBalance = new tbl_stock_open_balance
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    No = currentMaxProductNo,
                                    ProductId = product.Id,
                                    Quantity = openBalance,
                                    StoreId = store.Id,
                                    UnitId = "1",
                                    CreatedUserId = cashierId,
                                    CreatedDate = now,
                                    IsDeleted = false,
                                    SysK = sysK
                                };
                                uow.db.tbl_stock_open_balance.Add(stockOpenBalance);
                            }
                        }
                        else if (!string.IsNullOrEmpty(name))
                        {
                            // صف تعريف أب جديد (Parent) بدون سعر
                            if (!existingParents.ContainsKey(name))
                            {
                                var newParent = new tbl_products_parents
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    Name = name,
                                    CategoryId = categoryId,
                                    IsDeleted = false,
                                    CreatedUserId = cashierId,
                                    CreatedDate = now,
                                    SysK = sysK
                                };
                                uow.db.tbl_products_parents.Add(newParent);
                                existingParents[name] = newParent;
                            }
                        }
                    }

                    // 2. حفظ كل البيانات المضافة دفعة واحدة
                    await uow.db.SaveChangesAsync();

                    XtraMessageBox.Show(Messages.FileImportedSuccessfully, Messages.Success, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    bbiRefresh_ItemClick(null, null);
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                {
                    string errorMessages = "";
                    foreach (var validationErrors in dbEx.EntityValidationErrors)
                    {
                        foreach (var validationError in validationErrors.ValidationErrors)
                        {
                            errorMessages += string.Format(Messages.ValidationErrorDetail, validationError.PropertyName, validationError.ErrorMessage) + "\n";
                        }
                    }
                    XtraMessageBox.Show(string.Format(Messages.ValidationErrorTitle + errorMessages,Environment.NewLine), Messages.DataError, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(string.Format(Messages.ErrorDuringImport, (ex.InnerException?.Message ?? ex.Message)), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SplashScreenManager.CloseForm(false);
                }
            }
        }

        private void btnClosePanel_Click(object sender, EventArgs e)
        {
            panel6.Visible = false;
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            txtSearch_KeyDown(null, new KeyEventArgs(Keys.Enter));
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData(table);
        }

        #endregion

        #region Methods

        private async void LoadData(TablesName name)
        {
            if (table == TablesName.Additions)
            {
                d.InsertIntoLog("tbl_product", "شاشة الاضافات", "عرض", "عرض شاشة الاضافات", null, null, null);
                this.Text = Messages.Additions;
                OneClickBusiness.DTOS.PaginationDTO dto = new OneClickBusiness.DTOS.PaginationDTO()
                {
                    Search = txtSearch.Text.Trim(),
                    PageSize = 2000
                };

                try
                {
                    var additionsBusiness = CreateAdditionsBusiness();
                    var additionvm = await additionsBusiness.GetAllAsync(dto);

                    gridControl.DataSource = additionvm.Data;

                    gridView.Columns["Id"].Visible = false;

                    gridView.RefreshData();
                    bsiRecordsCount.Caption = string.Format(Messages.RecordsCount, gridView.RowCount);
                    gridView.Columns["No"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
            else if (table == TablesName.Products)
            {
                cmbMenu.DisplayMember = "Name";
                cmbMenu.ValueMember = "Id";
                cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

                d.InsertIntoLog("tbl_product", "شاشة الاصناف", "عرض", "عرض شاشة الاصناف", null, null, null);

                this.Text = Messages.Items;

                await LoadProducts();
            }

            else if (table == TablesName.Sizes)
            {
                d.InsertIntoLog("الأحجام والمقاسات", "شاشة الأحجام والمقاسات", "عرض", "عرض شاشة الأحجام والمقاسات", null, null, null);

                this.Text = Messages.SizesAndDimensions;

                PaginationDTO dto = new PaginationDTO()
                {
                    Search = txtSearch.Text.Trim(),
                    PageSize = 2000
                };

                try
                {
                    var bus = CreateSizeBusiness();

                    var result = await bus.GetAllAsync(dto);

                    gridControl.DataSource = result.Data;

                    gridView.Columns["Id"].Visible = false;

                    gridView.Columns["Arrange"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    gridView.Columns["Name"].Caption = Messages.SizeName;
                    gridView.Columns["Arrange"].Caption = Messages.Arrangement;

                    gridView.RefreshData();

                    gridView.OptionsBehavior.Editable = true;
                    gridView.OptionsBehavior.ReadOnly = false;

                    gridView.Columns["Arrange"].OptionsColumn.AllowEdit = true;
                    gridView.Columns["Arrange"].OptionsColumn.ReadOnly = false;

                    bsiRecordsCount.Caption = string.Format(Messages.RecordsCount, gridView.RowCount);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
            else if (table == TablesName.Manufactoring)
            {
                d.InsertIntoLog("التصنيع", "شاشة التصنيع", "عرض", "عرض شاشة التصنيع", null, null, null);

                this.Text = Messages.Manufacturing;

                var bus = CreateManufactoringBusiness();

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 100000,
                    Search = txtSearch.Text
                };

                var result = await bus.GetAllAsync(dto);

                gridControl.DataSource = new BindingList<ManufactoringVM>(result.Data);

                gridView.RefreshData();

                bsiRecordsCount.Caption = string.Format(Messages.RecordsCount, gridView.RowCount);
            }
            else if (table == TablesName.DeliveryAreaCosts)
            {
                d.InsertIntoLog("مناطق التوصيل", "شاشة مناطق التوصيل", "عرض", "عرض شاشة مناطق التوصيل", null, null, null);

                this.Text = Messages.DeliveryAreas;

                try
                {
                    var bus = CreateDeliveryAreaCostsBusiness();

                    var dto = new PaginationDTO
                    {
                        Page = 1,
                        PageSize = 2000,
                        Search = txtSearch.Text.Trim()
                    };

                    var result = await bus.GetAllAsync(dto);

                    gridControl.DataSource = result.Data;

                    gridView.Columns["No"].Caption = Messages.Number;
                    gridView.Columns["Name"].Caption = Messages.AreaName;
                    gridView.Columns["Cost"].Caption = Messages.DeliveryCost;

                    gridView.Columns["No"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;

                    gridView.RefreshData();

                    bsiRecordsCount.Caption = string.Format(Messages.RecordsCount, gridView.RowCount);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.Handle(ex);
                }
            }
        }

        private async Task LoadProducts()
        {
            try
            {
                var productBusiness = CreateProductBusiness();

                var dto = new PaginationDTO
                {
                    Page = 1,
                    PageSize = 1000000,
                    Search = txtSearch.Text.Trim()
                };

                var result = await productBusiness.GetAllAsync(dto);

                // تحويل للـ Grid VM
                var lst = result.Data.Select((row, index) => new ProductsVM
                {
                    Id = row.Id,
                    Barcode = row.Barcode,
                    Index = index + 1,
                    No = row.No,
                    Name = row.Name,
                    Price = row.Price,
                    UnitName = row.UnitName,
                    CategoryName = row.CategoryName,
                    ItemCost = null,
                    Menu = row.Menu
                }).ToList();

                gridControl.DataSource = new BindingList<ProductsVM>(lst);
                gridView.OptionsView.ColumnAutoWidth = false;

                gridView.Columns["Index"].Width = 60;
                gridView.Columns["No"].Width = 70;
                gridView.Columns["Name"].Width = 150;
                gridView.Columns["Price"].Width = 100;
                gridView.Columns["ItemCost"].Width = 100;
                gridView.Columns["UnitName"].Width = 100;
                gridView.Columns["CategoryName"].Width = 120;
                gridView.Columns["Menu"].Width = 100;

                gridView.RefreshData();

                gridView.OptionsBehavior.Editable = true;
                gridView.OptionsBehavior.ReadOnly = false;

                gridView.Columns["No"].OptionsColumn.AllowEdit = true;
                gridView.Columns["No"].OptionsColumn.ReadOnly = false;

                bsiRecordsCount.Caption = string.Format(Messages.RecordsCount, gridView.RowCount);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.Handle(ex);
            }
        }

        private async Task loadAllProfit()
        {
            bbiRefreshCost.Enabled = false;
            await Task.Factory.StartNew(() =>
            {
                for (int i = 0; i < gridView.DataRowCount; i++)
                {
                    try
                    {
                        ProductsVM row = null;

                        gridControl.Invoke((MethodInvoker)delegate
                        {
                            row = gridView.GetRow(i) as ProductsVM;
                        });

                        row.ItemCost = Convert.ToDecimal(d.formatdecimals(d.CalculateItemCost(row.Id)));

                        gridControl.Invoke((MethodInvoker)delegate
                        {
                            gridView.SetRowCellValue(i, gridView.Columns.FirstOrDefault(p => p.FieldName == "ItemCost"), row.ItemCost);
                        });
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            if (ex.Message.Contains("Cannot access a disposed object"))
                                cts.Cancel();
                        }
                        catch (Exception e)
                        {
                        }
                    }
                }
            }, cts.Token);
            bbiRefreshCost.Enabled = true;
        }

        void SetGridFont(GridView view, Font font)
        {
            foreach (AppearanceObject ap in view.Appearance)
            {
                ap.Font = font;
            }

            if (view.FormatConditions.Count > 0)
            {
                for (int i = 0; i < view.FormatConditions.Count; i++)
                {
                    view.FormatConditions[i].Appearance.Font = new Font(font.FontFamily, font.Size, view.FormatConditions[i].Appearance.Font.Style);
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool fHandled = false;

            switch (keyData)
            {
                case Keys.Escape:
                    fHandled = true;
                    Close();
                    break;
                default:
                    break;
            }

            return (fHandled || base.ProcessCmdKey(ref msg, keyData));
        }

        private AdditionsBusiness CreateAdditionsBusiness()
        {
            return new AdditionsBusiness(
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

        private SizeBusiness CreateSizeBusiness()
        {
            return new SizeBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private ManufactoringBusiness CreateManufactoringBusiness()
        {
            return new ManufactoringBusiness(
                new UnitOfWork(
                    Program.CS,
                    Program.SysK,
                    Program.Machine.Id,
                    Program.sync,
                    Program.pos,
                    Program.CurrentUser.Id,
                    Program.currentBranch.Id));
        }

        private DeliveryAreaCostsBusiness CreateDeliveryAreaCostsBusiness()
        {
            return new DeliveryAreaCostsBusiness(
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
                LoadData(table);
            }
        }

        #endregion

        #region GridView

        private async void gridView_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (table == TablesName.Products)
            {
                if (gridView.FocusedRowHandle >= 0)
                {
                    if (e.Column.AbsoluteIndex == 7)
                    {
                        if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmSaveItemOrder, Messages.EditItemName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            try
                            {
                                var row = (ProductsVM)gridView.GetRow(gridView.FocusedRowHandle);

                                var bus = CreateProductBusiness();

                                await bus.UpdateOrderAsync(row.Id, row.No ?? 1);

                                XtraMessageBox.Show(
                                    Messages.OrderSavedSuccessfully,
                                    Messages.Success,
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                GlobalExceptionHandler.Handle(ex);
                            }
                        }
                    }
                }
            }
            else if (table == TablesName.Sizes)
            {
                if (gridView.FocusedRowHandle >= 0)
                {
                    if (e.Column.AbsoluteIndex == 2)
                    {
                        if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ConfirmSaveSizeOrder, Messages.Edit, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            try
                            {
                                var row = (SizeVM)gridView.GetRow(gridView.FocusedRowHandle);

                                var bus = CreateSizeBusiness();

                                await bus.UpdateOrderAsync(
                                    row.Id,
                                    row.Arrange ?? 0);

                                XtraMessageBox.Show(
                                    Messages.OrderSavedSuccessfully,
                                    Messages.Success,
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                            }
                            catch (Exception ex)
                            {
                                GlobalExceptionHandler.Handle(ex);
                            }
                        }
                    }
                }
            }
        }

        private void gridView_KeyDown(object sender, KeyEventArgs e)
        {
            GridView view = sender as GridView;
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (view.GetRowCellValue(view.FocusedRowHandle, view.FocusedColumn) != null && view.GetRowCellValue(view.FocusedRowHandle, view.FocusedColumn).ToString() != String.Empty)
                    Clipboard.SetText(view.GetRowCellValue(view.FocusedRowHandle, view.FocusedColumn).ToString());
                else
                    MessageBox.Show("The value in the selected cell is null or empty!");
                e.Handled = true;
            }
        }

        #endregion

        #region Models

        public class TempProductResult
        {
            public string Id { get; set; }
            public string barcode { get; set; }
            public string Name { get; set; }
            public decimal? PriceList { get; set; }
            public string UnitName { get; set; }
            public string category_name { get; set; }
            public string Menu { get; set; }
            public int No { get; set; }
        }

        private class ProfitResult
        {
            public string Id { get; set; }
            public string Cost { get; set; }
        }

        #endregion

        private void barButtonItem16_ItemClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                // 1. تجميع الـ IDs للأصناف المعروضة والمفلترة في الـ GridView حالياً
                List<string> filteredProductIds = new List<string>();

                // لو شغال بـ DevExpress GridView (تأكد من اسم الجريد عندك وحقل الـ ID)
                for (int i = 0; i < gridView.DataRowCount; i++)
                {
                    object idValue = gridView.GetRowCellValue(i, "Id");
                    if (idValue != null && idValue != DBNull.Value)
                    {
                        filteredProductIds.Add("'" + idValue.ToString() + "'");
                    }
                }

                // تأكيد أن الجريد يحتوي على داتا معروضة بالفعل
                if (filteredProductIds.Count == 0)
                {
                    MessageBox.Show(Messages.NoItemsToPrint, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // تحويل القائمة إلى نص مفصول بفاصلة مثل: 'P1','P2','P3'
                string idsForQuery = string.Join(",", filteredProductIds);

                // 2. صياغة الـ Query وتمرير الـ IDs المفلترة في سطر الـ WHERE
                string query = $@"
SELECT 
    p.Id AS ProductId,
    p.Name AS ProductName,
    p.PriceList AS ProductPrice,
    p.Barcode AS ProductBarcode,
    
    c.Id AS ComponentId,
    c.Name AS ComponentName,
    pc.Quantity AS ComponentQuantity,
    
    u_pc.Name AS UnitName,
    
    -- حساب تكلفة الوحدة المختارة بناءً على معامل التحويل للوحدتين
    CASE 
        -- 1. لو وحدة الخلطة هي نفسها وحدة المكون الأساسية -> السعر زي ما هو
        WHEN pc.UnitId = c.UnitId THEN c.PurchasePrice
        
        -- 2. لو الوحدة المختارة ووحدة المكون الأساسية ليهم معامل تحويل صحيح (> 0)
        WHEN ISNULL(u_c.QuantityFromParent, 0) > 0 AND ISNULL(u_pc.QuantityFromParent, 0) > 0
        THEN c.PurchasePrice * (u_pc.QuantityFromParent / u_c.QuantityFromParent)
        
        -- 3. لو وحدة الخلطة فقط ليها معامل تحويل (مثلاً وحدة المكون الأساسية هي الأب نفسه 1)
        WHEN ISNULL(u_pc.QuantityFromParent, 0) > 0 
        THEN (c.PurchasePrice / u_pc.QuantityFromParent)
        
        -- 4. افتراضي
        ELSE c.PurchasePrice
    END AS ActualUnitCost,

    -- إجمالي تكلفة المكون (الكمية × تكلفة الوحدة المختارة)
    pc.Quantity * (
        CASE 
            WHEN pc.UnitId = c.UnitId THEN c.PurchasePrice
            
            WHEN ISNULL(u_c.QuantityFromParent, 0) > 0 AND ISNULL(u_pc.QuantityFromParent, 0) > 0
            THEN c.PurchasePrice * (u_pc.QuantityFromParent / u_c.QuantityFromParent)
            
            WHEN ISNULL(u_pc.QuantityFromParent, 0) > 0 
            THEN (c.PurchasePrice / u_pc.QuantityFromParent)
            
            ELSE c.PurchasePrice
        END
    ) AS TotalComponentCost

FROM tbl_product p
INNER JOIN tbl_product_components pc ON p.Id = pc.Product_Id
INNER JOIN tbl_component c ON pc.Component_Id = c.Id

-- ربط وحدة الخلطة المختارة
LEFT JOIN tbl_units u_pc ON pc.UnitId = u_pc.Id 

-- ربط الوحدة الأساسية للمكون
LEFT JOIN tbl_units u_c ON c.UnitId = u_c.Id 

WHERE (p.IsDeleted = 0 OR p.IsDeleted IS NULL)
  AND (pc.IsDeleted = 0 OR pc.IsDeleted IS NULL)
  AND (c.IsDeleted = 0 OR c.IsDeleted IS NULL)
  AND (u_pc.IsDeleted = 0 OR u_pc.IsDeleted IS NULL)
  AND p.Id IN ({idsForQuery}) -- الفلترة السحرية بناءً على المعروض في الجريد
ORDER BY p.Name;
 ";

                // 3. إعداد متغيرات الاستدعاء الخاص بمشروعك
                string reportName = POSLanguageHelper.IsEnglish ? "ProductComponents_EN.rpt" : "ProductComponents.rpt"; // اسم تقرير الكريستال ريبورت
                string reportTitle = Messages.ItemsComponentsReport;

                // 4. استدعاء الميثود الموحدة للسيستم عندك
                PrepareReport.ViewReport(query, reportName, reportTitle, new Dictionary<string, object>(), null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingReport, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}