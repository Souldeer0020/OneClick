using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraBars;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using System.Data.OleDb;
using System.Threading;
using OneClickPOS.Enums;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickPOS.Data;
using OneClickData;
using OneClickBusiness.VM;
using OneClickPOS.MainCodes;
using OneClickBusiness.Sync;
using OneClickBusiness.DTOS;
using static OneClickBusiness.Sync.ServerChanges;
using OneClickData.Models;
using Extensions;
using OneClickPOS.FrmReports;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmDataManager : DevExpress.XtraEditors.XtraForm
    {

        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ComponentBusiness ComponentBusiness;
        ImportantFunctions d;

        int currentPage = 1;

        public TablesName table;

        public FrmDataManager(TablesName name)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            ComponentBusiness = new ComponentBusiness(uow);
            d = new ImportantFunctions(uow);

            table = name;

            if(table == TablesName.Products)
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

        private void LoadData(TablesName name)
        {
            if (table == TablesName.Additions)
            {
                d.InsertIntoLog("الاضافات", "شاشة الاضافات", "عرض", "عرض شاشة الاضافات", null, null, null);
                this.Text = "الاضافات";

              

                var lst = uow.db.tbl_product.Where(p => p.Deleted != true && p.IsAddition == true).OrderBy(p => p.No).ToList();

                if (txtSearch.Text.Trim() != "")
                    lst = lst.Where(p => p.Name.ToLower().Contains(txtSearch.Text.ToLower())).ToList();


                var additionvm = new BindingList<OneClickBusiness.VM.AdditionVM>();


                foreach (var itemXXX in lst)
                {
                    additionvm.Add(new OneClickBusiness.VM.AdditionVM()
                    {
                        Id = itemXXX.Id,
                        No = lst.IndexOf(itemXXX) + 1,
                        Name = itemXXX.Name,
                        Price = itemXXX.PriceList,
                        IsBasic = itemXXX.AdditionParentId == null ? true : false,
                    });
                };

                gridControl.DataSource = additionvm;
                gridView.RefreshData();
                bsiRecordsCount.Caption = "عدد السجلات : " + gridView.RowCount;
                gridView.Columns["No"].SortOrder = DevExpress.Data.ColumnSortOrder.Ascending;
            }
            
            else if (table == TablesName.Products)
            {


                cmbMenu.DisplayMember = "Name";
                cmbMenu.ValueMember = "Id";
                cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

                d.InsertIntoLog("tbl_product", "شاشة الاصناف", "عرض", "عرض شاشة الاصناف", null, null, null);

                this.Text = "الاصناف";

               

                string where = "";
                if (txtSearch.Text.Trim() != "")
                {
                    where = $"and (tbl_product.Name Like N'%{txtSearch.Text}%' or tbl_product.Barcode = N'{txtSearch.Text}' or  tbl_categories.category_name Like N'%{txtSearch.Text}%')";
                }

                string query = $@"
        select 
            tbl_product.Id, 
            tbl_product.Name, 
            PriceList, 
            tbl_units.Name AS UnitName,
            tbl_categories.category_name,  
            ItemsMenus.Name AS Menu,
            tbl_product.No
        from tbl_product 
        INNER JOIN tbl_units ON tbl_product.UnitId = tbl_units.Id 
        INNER JOIN tbl_categories ON tbl_product.Category_Id = tbl_categories.Id 
        INNER JOIN ItemsMenus ON tbl_categories.MenuId = ItemsMenus.Id
        where (ISNULL(Deleted, 0) <> 1) 
          and (IsAddition <> 1 or IsAddition is null) 
          {where} 
        order by Category_Id";

                var data = uow.db.Database.SqlQuery<TempProductResult>(query).ToList();

                int i = 0;
                var lst = data.Select(row =>
                {
                    i++;
                    return new OneClickBusiness.VM.ProductsVM
                    {
                        Id = row.Id?.ToString(),
                        Index = i,
                        No = row.No,
                        Name = row.Name,
                        Price = row.PriceList ?? 0,
                        UnitName = row.UnitName,
                        CategoryName = row.category_name,
                        Menu = row.Menu,
                        //ItemCost = d.formatdecimals(d.CalculateItemCost(row.Id?.ToString()))
                    };
                }).ToList();

                gridControl.DataSource = new BindingList<OneClickBusiness.VM.ProductsVM>(lst);
                gridView.RefreshData();
                bsiRecordsCount.Caption = "عدد السجلات : " + gridView.RowCount;

                gridView.OptionsBehavior.Editable = true;
                gridView.OptionsBehavior.ReadOnly = false;

                gridView.Columns["No"].OptionsColumn.AllowEdit = true;
                gridView.Columns["No"].OptionsColumn.ReadOnly = false;
            }

            else if (table == TablesName.Sizes)
            {
                d.InsertIntoLog("الأحجام والمقاسات", "شاشة الأحجام والمقاسات", "عرض", "عرض شاشة الأحجام والمقاسات", null, null, null);

                this.Text = "الأحجام والمقاسات";

             

                var lst = uow.db.tbl_sizes.Where(p => p.IsDeleted != true).OrderBy(p => p.OrderNo).ToList();

                if (txtSearch.Text.Trim() != "")
                    lst = lst.Where(p => p.SizeName.ToLower().Contains(txtSearch.Text.ToLower())).ToList();


                var sizesVM = new BindingList<OneClickBusiness.VM.SizesVM>();


                foreach (var itemXXX in lst)
                {
                    sizesVM.Add(new OneClickBusiness.VM.SizesVM()
                    {
                        Id = itemXXX.Id,
                        Name = itemXXX.SizeName,
                        OrderNo = itemXXX.OrderNo,
                    });
                };

                gridControl.DataSource = sizesVM;
                gridView.RefreshData();
                bsiRecordsCount.Caption = "عدد السجلات : " + gridView.RowCount;

                gridView.OptionsBehavior.Editable = true;
                gridView.OptionsBehavior.ReadOnly = false;

                gridView.Columns["OrderNo"].OptionsColumn.AllowEdit = true;
                gridView.Columns["OrderNo"].OptionsColumn.ReadOnly = false;
            }
            else if (table == TablesName.Manufactoring)
            {
                d.InsertIntoLog("التصنيع", "شاشة التصنيع", "عرض", "عرض شاشة التصنيع", null, null, null);

                this.Text = "التصنيع";

              

                var lst = uow.db.tbl_manufactoring.Where(d => d.IsDeleted != true).OrderBy(p => p.No).ToList();

                //if (txtSearch.Text.Trim() != "")
                //    lst = lst.Where(p => p.SizeName.ToLower().Contains(txtSearch.Text.ToLower())).ToList();

                var manufactoringVM = new BindingList<OneClickBusiness.VM.ManufactoringVM>();


                foreach (var itemXXX in lst)
                {
                    manufactoringVM.Add(new OneClickBusiness.VM.ManufactoringVM()
                    {
                        Id = itemXXX.Id,
                        No = itemXXX.No,
                        EmployeeName = itemXXX.tbl_employees?.EmpName,
                        DateTime = itemXXX.ManufactoringDate,
                        BranchName = itemXXX.tbl_branches.branch_name,
                        UserName = itemXXX.tbl_users.user_name
                    });
                };

                gridControl.DataSource = manufactoringVM;
                gridView.RefreshData();
                bsiRecordsCount.Caption = "عدد السجلات : " + gridView.RowCount;
            }
            else if (table == TablesName.DeliveryAreaCosts)
            {
                d.InsertIntoLog("مناطق التوصيل", "شاشة مناطق التوصيل", "عرض", "عرض شاشة مناطق التوصيل", null, null, null);

                this.Text = "مناطق التوصيل";

              

                var lst = uow.db.DeliveryAreaCosts.Where(p => p.IsDeleted != true).OrderBy(p => p.Id).ToList();

                if (txtSearch.Text.Trim() != "")
                    lst = lst.Where(p => p.AreaName.ToLower().Contains(txtSearch.Text.ToLower())).ToList();

                var areaCostVM = new BindingList<OneClickBusiness.VM.DeliveryAreaCostVM>();


                foreach (var itemXXX in lst)
                {
                    areaCostVM.Add(new OneClickBusiness.VM.DeliveryAreaCostVM()
                    {
                        Id = itemXXX.Id,
                        No = itemXXX.No ?? 1,
                        Name = itemXXX.AreaName,
                        Cost = itemXXX.DeliveryCost ?? 0
                    });
                };

                gridControl.DataSource = areaCostVM;
                gridView.RefreshData();
                bsiRecordsCount.Caption = "عدد السجلات : " + gridView.RowCount;
            }
        }

        public class TempProductResult
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public decimal? PriceList { get; set; }
            public string UnitName { get; set; }
            public string category_name { get; set; }
            public string Menu { get; set; }
            public int No { get; set; }
        }


        private void bbiNew_ItemClick(object sender, ItemClickEventArgs e)
        {
            switch (table)
            {
                case TablesName.Additions:
                    {
                        var addcategory = uow.db.tbl_categories.FirstOrDefault(p => p.Is_Additions == true && p.IsDeleted != true);
                        if (addcategory != null)
                        {
                            new MainCodes.FrmProductAdditionsAddEdit().ShowDialog();
                        }
                        else
                        {
                            XtraMessageBox.Show("يجب اضافة قسم اضافات وتعيينه", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                       
                        break;
                    }
                case TablesName.Products:
                    {
                      
                        if (ImportantFunctions.CheckPermission(65) == false)
                            return;

                        new MainPagesForms.FrmProductAddEditDev().ShowDialog();
                        break;
                    }
                case TablesName.Sizes:
                    {
                        new MainPagesForms.FrmSizesAddEditDev().ShowDialog();
                        break;
                    }
                case TablesName.Manufactoring:
                    {
                        new MainPagesForms.frmManufactoring().ShowDialog();
                        break;
                    }
                case TablesName.DeliveryAreaCosts:
                    {

                        new MainPagesForms.frmDeliveryAreaCostsAddEdit().ShowDialog();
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
                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (OneClickBusiness.VM.AdditionVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new MainCodes.FrmProductAdditionsAddEdit(row.Id).ShowDialog();

                        }
                        else
                        {
                            XtraMessageBox.Show("يرجي تحديد العنصر", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Products:
                    {
                        if (ImportantFunctions.CheckPermission(65) == false)
                            return;

                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (OneClickBusiness.VM.ProductsVM)gridView.GetRow(gridView.FocusedRowHandle);

                            //var isParent = db.tbl_product.FirstOrDefault(p => p.parent_Id != null && p.Id == row.Id);
                            //if (isParent != null)
                            //{
                            //    new MainCodes.frmAddProductMultiSize(row.Id).ShowDialog();
                            //}
                            //else
                            //{
                                new MainPagesForms.FrmProductAddEditDev(row.Id).ShowDialog();
                        //}
                    }
                        else
                        {
                            XtraMessageBox.Show("يرجي تحديد العنصر", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Sizes:
                    {
                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (OneClickBusiness.VM.SizesVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new MainPagesForms.FrmSizesAddEditDev(row.Id).ShowDialog();

                        }
                        else
                        {
                            XtraMessageBox.Show("يرجي تحديد العنصر", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.Manufactoring:
                    {
                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (OneClickBusiness.VM.ManufactoringVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new frmManufactoring(row.Id).ShowDialog();

                        }
                        else
                        {
                            XtraMessageBox.Show("يرجي تحديد العنصر", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }
                case TablesName.DeliveryAreaCosts:
                    {
                        if (gridView.FocusedRowHandle >= 0)
                        {
                            var row = (OneClickBusiness.VM.DeliveryAreaCostVM)gridView.GetRow(gridView.FocusedRowHandle);

                            new frmDeliveryAreaCostsAddEdit(row.Id).ShowDialog();

                        }
                        else
                        {
                            XtraMessageBox.Show("يرجي تحديد العنصر", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                    }

                    
            }
            bbiRefresh_ItemClick(null, null);

        }

        private async void bbiDelete_ItemClick(object sender, ItemClickEventArgs e)
        {
            GridView gridView = gridControl.FocusedView as GridView;

            if (XtraMessageBox.Show("هل تريد حذف العنصر المحدد؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                switch (table)
                {
                    case TablesName.Sizes:
                        {
                            var row = (SizesVM)gridView.GetRow(gridView.FocusedRowHandle);
                            if (row == null) return;

                            var bus = new SizeBusiness(uow);
                            if (await bus.DeleteSizeAsync(row.Id))
                            {
                                d.InsertIntoLog("tbl_sizes", "الأحجام", "حذف",
                                    "حذف مقاس", null, null, row.Id);
                            }
                            break;
                        }

                    case TablesName.DeliveryAreaCosts:
                        {
                            var row = (DeliveryAreaCostVM)gridView.GetRow(gridView.FocusedRowHandle);
                            if (row == null) return;

                            var bus = new DeliveryAreaCostsBusiness(uow);
                            if (await bus.DeleteDeliveryAreaAsync(row.Id))
                            {
                                d.InsertIntoLog("DeliveryAreaCosts", "مناطق التوصيل", "حذف",
                                    "حذف منطقة توصيل", null, null, row.Id);
                            }
                            break;
                        }

                    case TablesName.Manufactoring:
                        {
                            var row = (ManufactoringVM)gridView.GetRow(gridView.FocusedRowHandle);
                            if (row == null) return;

                            var bus = new ManufactoringBusiness(uow);
                            if (await bus.DeleteManufactoringAsync(row.Id))
                            {
                                d.InsertIntoLog("tbl_manufactoring", "سجل التصنيع", "حذف",
                                    "حذف بيان تصنيع رقم " + row.No, null, null, row.Id);
                            }
                            break;
                        }
                }

                XtraMessageBox.Show("تم الحذف بنجاح", "حذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bbiRefresh_ItemClick(null, null);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bbiRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            bbiRefresh.Enabled = false;

            LoadData(table);

        
          

        }

        void bbiPrintPreview_ItemClick(object sender, ItemClickEventArgs e)
        {
            //gridControl.ShowRibbonPrintPreview();
           
            gridView.ShowPrintPreview();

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

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadData(table);
                //if (table == TablesName.Products)
                //{
                //    tt = loadAllProfit();
                //}
            }
        }

        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            txtSearch_KeyDown(null, new KeyEventArgs(Keys.Enter));
        }


        private void gridView_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (gridView.FocusedRowHandle < 0)
                return;

            // ================= PRODUCTS =================
            if (table == TablesName.Products && e.Column.AbsoluteIndex == 7)
            {
                if (XtraMessageBox.Show(
                    "هل تريد حفظ التعديل علي ترتيب الصنف؟",
                    "تعديل ترتيب",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var row = (ProductsVM)gridView.GetRow(gridView.FocusedRowHandle);
                if (row == null) return;

                var item = uow.db.tbl_product.Find(row.Id);
                if (item == null) return;

                item.No = row.No;
                item.LastModifiedDate = DateTime.Now;
                item.LastActionUserId = Program.Casher_Id;

                uow.db.SaveChanges();

                // ===== Server Changes =====
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_product",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", item.Id)
                    },
                    machineId = uow.MachineId,
                    synchronization = uow.sync,
                    pos = uow.pos
                });
            }

            // ================= SIZES =================
            else if (table == TablesName.Sizes && e.Column.AbsoluteIndex == 1)
            {
                if (XtraMessageBox.Show(
                    "هل تريد حفظ التعديل علي ترتيب الحجم / المقاس؟",
                    "تعديل ترتيب",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                var row = (SizesVM)gridView.GetRow(gridView.FocusedRowHandle);
                if (row == null) return;

                var item = uow.db.tbl_sizes.Find(row.Id);
                if (item == null) return;

                item.OrderNo = row.OrderNo ?? 0;
                item.LastModifiedDate = DateTime.Now;
                item.LastActionUserId = Program.Casher_Id;

                uow.db.SaveChanges();

                // ===== Server Changes =====
                ServerChanges.SaveServerChanges(new ServerChangeDTO
                {
                    connectionStr = uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_sizes",
                    keysValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("Id", item.Id)
                    },
                    machineId = uow.MachineId,
                    synchronization = uow.sync,
                    pos = uow.pos
                });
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

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadData(table);
           
        }

        private void barButtonItem16_ItemClick(object sender, ItemClickEventArgs e)
        {
            var folderBrowserDialog1 = new FolderBrowserDialog();

            // Show the FolderBrowserDialog.
            DialogResult result = folderBrowserDialog1.ShowDialog();
            string Path = "";
            if (result == DialogResult.OK)
            {
                string folderName = folderBrowserDialog1.SelectedPath;
                Path = folderName;
            }
            Path = Path + $"\\items_{DateTime.Now.ToString("hhmmss")}.xlsx";
            DataTable dt = new DataTable();
            dt.Columns.Add("الباركود");
            dt.Columns.Add("اسم الصنف");
            dt.Columns.Add("السعر");
            dt.Columns.Add("سعر الشراء");
            dt.Columns.Add("اسم القسم");
            dt.Columns.Add("الرصيد الافتتاحي");
            dt.Columns.Add("الحجم");
            dt.Columns.Add("اسم الصنف الاساسي");
            dt.ExportToExcel(Path);
            System.Diagnostics.Process.Start(Path);
        }

        private void barButtonItem17_ItemClick(object sender, ItemClickEventArgs e)
        {
            panel6.Visible = true;
        }

      

        CancellationTokenSource cts = new CancellationTokenSource();
        Task tt;
        private async Task loadAllProfitAsync()
        {
            barButtonItem26.Enabled = false;

            try
            {
                for (int i = 0; i < gridView.DataRowCount; i++)
                {
                    cts.Token.ThrowIfCancellationRequested();

                    ProductsVM row = gridView.GetRow(i) as ProductsVM;
                    if (row == null) continue;

                    // احسب الـ ItemCost بشكل async
                    var itemCost = await d.CalculateItemCostAsync(row.Id);
                    row.ItemCost = Math.Round(itemCost, 2);

                    // حدث الـ UI
                    gridControl.Invoke((MethodInvoker)(() =>
                    {
                        gridView.SetRowCellValue(i, gridView.Columns.FirstOrDefault(p => p.FieldName == "ItemCost"), row.ItemCost);
                    }));
                }
            }
            catch (OperationCanceledException)
            {
                // تم الإلغاء
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"حدث خطأ: {ex.Message}");
            }
            finally
            {
                barButtonItem26.Enabled = true;
            }
        }



        private void FrmDataManager_Load(object sender, EventArgs e)
        {
            gridControl.ForceInitialize();

        }


        private class ProfitResult
        {
            public string Id { get; set; }
            public string Cost { get; set; }
        }



        private void button4_Click(object sender, EventArgs e)
        {
            string Path = "";
            OpenFileDialog openFileDialogBrowse = new OpenFileDialog();
            openFileDialogBrowse.Filter = "Excel Files|*.xlsx";
            if (openFileDialogBrowse.ShowDialog() == DialogResult.OK)
            {
                Path = openFileDialogBrowse.FileName;
                string constr = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=\"Excel 12.0 Xml;IMEX=1;HDR=yes;\"", Path);

                using (OleDbConnection conn = new OleDbConnection(constr))
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();
                    DataTable schemaTable = conn.GetOleDbSchemaTable(
                                                                      OleDbSchemaGuid.Tables,
                                                                      new object[] { null, null, null, "TABLE" }
                                                                   );

                    // أول شيت في الملف
                    string sheetName = schemaTable.Rows[0]["TABLE_NAME"].ToString();

                    // قراءة البيانات
                    OleDbDataAdapter command = new OleDbDataAdapter(
                        $"SELECT * FROM [{sheetName}]",
                        conn
                    );


                    DataTable table = new DataTable();
                    command.Fill(table);
                    if (conn.State == ConnectionState.Open) conn.Close();
                    tbl_sizes size = null;
                    tbl_products_parents parent = null;
                    int i = 0;
                    foreach (DataRow row in table.Rows)
                    {


                        int maxNo = uow.db.tbl_product.Max(p => p.No) ?? 0;
                        decimal openBalance = 0;
                        decimal purchaseprice = 0;

                        var barcode = row[0];
                        var name = row[1];
                        string price = row[2]?.ToString();
                        decimal.TryParse(row[3]?.ToString(), out purchaseprice);
                        string category_name = row[4]?.ToString();
                        decimal.TryParse(row[5]?.ToString(), out openBalance);
                        string sizeName = row[6]?.ToString();
                        string parentItemName = row[7]?.ToString();

                        if (string.IsNullOrEmpty(sizeName) == false && string.IsNullOrEmpty(parentItemName) == false)
                        {
                            parent = uow.db.tbl_products_parents.FirstOrDefault(p => p.IsDeleted != true && p.Name == parentItemName);
                            if (parent != null)
                            {
                                size = uow.db.tbl_sizes.FirstOrDefault(p => p.SizeName == sizeName);
                                if (size == null)
                                {
                                    size = new tbl_sizes()
                                    {
                                        Id = Guid.NewGuid().ToString(),
                                        SizeName = sizeName,
                                    };
                                    size.CreatedUserId = Program.Casher_Id;
                                    size.CreatedDate = DateTime.Now;
                                    uow.db.tbl_sizes.Add(size);
                                    uow.db.SaveChanges();
                                }
                            }
                        }

                        string Category_Id = null;
                        if (string.IsNullOrEmpty(category_name) == false)
                        {
                            int menu = Convert.ToInt32(cmbMenu.SelectedValue);
                            string categoryName = category_name.ToString();
                            var category = uow.db.tbl_categories.FirstOrDefault(p => p.category_name == categoryName && p.MenuId == menu);
                            if (category == null)
                            {

                                int maxCategoryNo = uow.db.tbl_categories.Max(p => p.category_no) ?? 0;
                                category = new tbl_categories();
                                category.Id = Guid.NewGuid().ToString();
                                category.category_name = category_name.ToString();
                                category.category_no = maxCategoryNo + 1;
                                category.branch_id = Program.currentBranch.Id;
                                category.isVisable = true;
                                category.IsDeleted = false;
                                category.MenuId = int.Parse(cmbMenu.SelectedValue.ToString());
                                category.CreatedUserId = Program.Casher_Id;
                                category.CreatedDate = DateTime.Now;
                                uow.db.tbl_categories.Add(category);
                                uow.db.SaveChanges();
                                Category_Id = category.Id;
                            }

                            Category_Id = category.Id;
                        }
                        try
                        {
                            if (string.IsNullOrEmpty(price) == false)
                            {

                                var product = new tbl_product();
                                product.Id = Guid.NewGuid().ToString();
                                product.No = Convert.ToInt32(maxNo + 1);
                                product.Name = parent == null ? name.ToString() : $"{parent?.Name} {size?.SizeName}";
                                product.Barcode = barcode?.ToString();
                                product.PriceList = Convert.ToDecimal(price);
                                product.PurchasePrice = purchaseprice;
                                product.MinQuantity = 0;
                                product.Category_Id = parent?.CategoryId ?? Category_Id;
                                product.Deleted = false;
                                product.StockTypeIndex = 0;
                                product.UnitId = "1";
                                product.OpenBalance = 0;
                                product.size_Id = size?.Id;
                                product.parent_Id = parent?.Id;
                                product.CreatedUserId = Program.Casher_Id;
                                product.CreatedDate = DateTime.Now;
                                product.IsDeleted = false;
                                uow.db.tbl_product.Add(product);
                                uow.db.SaveChanges();

                                if (openBalance > 0)
                                {
                                    var OpenBalance = new tbl_stock_open_balance();

                                    OpenBalance.Id = Guid.NewGuid().ToString();
                                    OpenBalance.No = Convert.ToInt32(maxNo + 1);
                                    OpenBalance.ComponentId = null;
                                    OpenBalance.ProductId = product.Id;
                                    OpenBalance.Quantity = Convert.ToDecimal(openBalance);
                                    OpenBalance.StoreId = uow.db.tbl_stores.FirstOrDefault(p => p.branch_id == Program.currentBranch.Id).Id;
                                    OpenBalance.UnitId = "1";
                                    OpenBalance.CreatedUserId = Program.Casher_Id;
                                    OpenBalance.CreatedDate = DateTime.Now;
                                    OpenBalance.IsDeleted = false;
                                    uow.db.tbl_stock_open_balance.Add(OpenBalance);
                                    uow.db.SaveChanges();
                                }
                            }
                            else
                            {
                                tbl_products_parents newparent = new tbl_products_parents();
                                newparent.Id = Guid.NewGuid().ToString();
                                newparent.Name = name.ToString();
                                newparent.CategoryId = Category_Id;
                                newparent.IsDeleted = false;
                                newparent.CreatedUserId = Program.Casher_Id;
                                newparent.CreatedDate = DateTime.Now;
                                uow.db.tbl_products_parents.Add(newparent);
                                uow.db.SaveChanges();
                            }
                        }

                        catch (Exception ex) { }
                        size = null;
                        parent = null;
                    }
                }
                DevExpress.XtraEditors.XtraMessageBox.Show("تم استيراد الملف بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bbiRefresh_ItemClick(null, null);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel6.Visible = false;
        }

        private void FrmDataManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Dispose();

            if (table == TablesName.Products)
            {
                cts.Cancel();
           
            }
        }

        private void bbiUpdatePrices_ItemClick(object sender, ItemClickEventArgs e)
        {
            new frmUpdateItemsPrice().ShowDialog();
            LoadData(TablesName.Products);
        }

        private void barButtonItem25_ItemClick(object sender, ItemClickEventArgs e)
        {
            new FrmOffersManager().Show();
        }

        private async void barButtonItem26_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (table == TablesName.Products)
            {
                try
                {
                    await loadAllProfitAsync();  // استدعاء الـ async بشكل صحيح
                }
                catch (Exception ex)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show($"حدث خطأ: {ex.Message}");
                }
            }
        }


        private void barButtonItem27_ItemClick(object sender, ItemClickEventArgs e)
        {
            //new frmGenerator().Show();
        }

        private void barButtonItem28_ItemClick(object sender, ItemClickEventArgs e)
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
                    MessageBox.Show("لا توجد أصناف معروضة لطباعتها!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string reportName = "ProductComponents.rpt"; // اسم تقرير الكريستال ريبورت
                string reportTitle = "تقرير مكونات الأصناف";

                // 4. استدعاء الميثود الموحدة للسيستم عندك
                PrepareReport.ViewReport(query, reportName, reportTitle, new Dictionary<string, object>(), null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}