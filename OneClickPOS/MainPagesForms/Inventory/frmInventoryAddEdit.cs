using System.Collections.Generic;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Inventory
{
    public partial class frmInventoryAddEdit : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;

        int timer = 0;
        string CurrentBillId = null;
        int? CurrentBillNo = null;
        private string inventoryid = null;
        public frmInventoryAddEdit(string inventotyId = null)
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
                HeaderText = Messages.Serial,
                Width = 100,
                Name = "i",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Barcode,
                Width = 100,
                Name = "Barcode",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ItemName,
                Width = 100,
                Name = "Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.CurrentBalance,
                Width = 100,
                Name = "Balance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ActualQuantity,
                Width = 100,
                Name = "ActalBalance",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Increase,
                Width = 100,
                Name = "Increase",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Decrease,
                Width = 100,
                Name = "Decrease",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Type,
                Width = 100,
                Name = "Type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.UnitName,
                Width = 100,
                Name = "Expr1",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { },
                Visible = false,
            });
            dgvDetails.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = "UnitId",
                Name = "UnitId",
                Visible = false,
                CellTemplate = new DataGridViewTextBoxCell()
            });

            inventoryid = inventotyId;
            Reset();

            if (inventotyId != null)
            {
                tbl_Inventory_adjustment inventory = uow.db.tbl_Inventory_adjustment.FirstOrDefault(p => p.Id == inventotyId && p.SysK == uow.SysK);
                if (inventory != null)
                {
                    getByInventory(inventory);
                    DisableControls();
                }
            }

            txtInventoryNumber.Text = numNo.Value.ToString();
        }

        private void frmInventoryAddEdit_Load(object sender, EventArgs e)
        {
            SetupAutoCompletes();
        }

        #region Methods

        public void Reset()
        {
            // 1. تنظيف الواجهة والبيانات الأساسية
            ImportantFunctions.emptyTextBoxes(pnlDetails);
            dgvDetails.Rows.Clear();
            CurrentBillId = null;
            CurrentBillNo = null;
            btnPrint.Visible = false;

            // 2. حساب رقم الفاتورة التالي (مرة واحدة فقط بدلاً من التكرار)
            var bus = CreateInventoryBusiness();

            int nextNo = bus.GetNextInventoryNumber();

            numNo.Value = nextNo;
            CurrentBillNo = nextNo;
            txtCurrentBillNum.Text = nextNo.ToString();
            txtInventoryNumber.Text = nextNo.ToString();
            // 3. تحديث بيانات المخزن والمديرين بأمان
            UpdateStoreInfo();

            // 4. إعداد الإكمال التلقائي (يفضل فصلها في دالة مستقلة إذا كانت البيانات لا تتغير كثيراً)
            SetupAutoCompletes();

            // 5. ضبط المؤقت والتركيز
            timer1.Interval = 1000;
            timer1.Start();
            txtInventoryNumber.Focus();
        }

        private void UpdateStoreInfo()
        {
            if (cmbStore.SelectedValue != null)
            {
                string storeId = cmbStore.SelectedValue.ToString();
                var store = uow.db.tbl_stores.FirstOrDefault(p => p.Id == storeId && p.SysK == uow.SysK && p.IsDeleted != true);

                if (store != null)
                {
                    txtStoreManager.Text = store.store_resident;
                    txtBranchManager.Text = store.tbl_branches?.branch_manager ?? Messages.NotSpecified;
                }
            }
        }

        private void SetupAutoCompletes()
        {
            ImportantFunctions.setAutoCompleteTextBox(txtFindProductName, "Name", "tbl_product", "ISNULL(IsDeleted, 0) <> 1");
            ImportantFunctions.setAutoCompleteTextBox(txtProduct, "Name", "tbl_product", "ISNULL(IsDeleted, 0) <> 1");
            ImportantFunctions.setAutoCompleteTextBox(txtFindComponent, "Name", "tbl_component", "ISNULL(IsDeleted, 0) <> 1");
            ImportantFunctions.setAutoCompleteTextBox(txtComponent, "Name", "tbl_component", "ISNULL(IsDeleted, 0) <> 1");
        }

        private void viewControls()
        {
            // 1. حساب أكبر رقم مباشرة من قاعدة البيانات دون جلب كل السجلات
            int maxNumber = uow.db.tbl_Inventory_adjustment
                            .Where(p => p.SysK == uow.SysK)
                            .Max(p => (int?)p.number) ?? 0;

            // 2. محاولة قراءة الرقم الحالي بأمان لتجنب انهيار البرنامج (Crash)
            if (!int.TryParse(txtCurrentBillNum.Text, out int currentNum))
            {
                currentNum = 0; // قيمة افتراضية في حال كان النص غير صالح
            }

            // 3. التحقق من حالة الفاتورة (جديدة أم مسجلة مسبقاً)
            if (currentNum > maxNumber)
            {
                // حالة فاتورة جديدة تماماً
                btnSave.Visible = true;
                ClearEntryFields(); // تنظيف الحقول في دالة منفصلة لترتيب الكود
                numNo.Value = maxNumber + 1;
            }
            else
            {
                // حالة استعراض فاتورة قديمة
                btnSave.Visible = false;
                // هنا يمكنك إضافة كود لجلب بيانات الفاتورة القديمة وعرضها إذا أردت
            }

            btnNext.Enabled = true;
        }

        private void ClearEntryFields()
        {
            dgvDetails.Rows.Clear();
            txtInventoryNumber.Clear();
            txtWittness1.Clear();
            txtWittness2.Clear();
            txtStoreManager.Clear();
            txtBranchManager.Clear();
        }

        public void getByInventory(tbl_Inventory_adjustment inventory)
        {
            try
            {
                if (inventory == null) return;

                // 1. تعبئة البيانات الأساسية
                CurrentBillId = inventory.Id;
                CurrentBillNo = inventory.number;
                numNo.Value = inventory.number;
                txtCurrentBillNum.Text = inventory.number.ToString();

                // استخدام التحقق الآمن من Null
                txtInventoryNumber.Text = inventory.ExternalNumber?.ToString() ?? "";
                dtpDate.Value = inventory.realDate ?? DateTime.Now;

                cmbBranch.SelectedValue = uow.db.tbl_stores.FirstOrDefault(p => p.Id == inventory.storeId && p.SysK == uow.SysK && p.IsDeleted != true)?.branch_id;
                txtBranchManager.Text = inventory.branchManager;
                txtStoreManager.Text = inventory.storeManager;
                cmbStore.SelectedValue = inventory.storeId;
                txtWittness1.Text = inventory.firstWittness;
                txtWittness2.Text = inventory.secondWitness;

                // 2. تعبئة الجدول (تحسين الأداء)
                dgvDetails.Rows.Clear();

                // استخدام var لتبسيط الكود وتحسين القراءة
                var details = inventory.tbl_inventory_details.OrderBy(p => p.row_number).ToList();

                foreach (var item in details)
                {
                    // تحديد المصدر (منتج أم خامة) مرة واحدة لتجنب تكرار الـ If
                    bool isProduct = item.tbl_product != null;
                    var source = isProduct ? (dynamic)item.tbl_product : (dynamic)item.tbl_component;

                    if (source == null) continue; // تخطي السجل إذا كان هناك خطأ في البيانات

                    dgvDetails.Rows.Add(
                        isProduct ? item.ProductId : item.ComponentId,
                        item.row_number,
                        source.Barcode,
                        source.Name,
                        (item.current_balance ?? 0).ToString("G29"),
                        (item.real_balance ?? 0).ToString("G29"),
                        (item.increase ?? 0).ToString("G29"),
                        (item.decrease ?? 0).ToString("G29"),
                        isProduct ? Messages.Item : Messages.Component,
                        source.tbl_units?.Name ?? "",
                        source.UnitId
                    );
                }
                btnPrint.Visible = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingDataWithSpace, ex.Message));
            }
        }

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

        private async Task addItemToDataGridView(tbl_product item)
        {
            // 1. التحقق من المدخلات
            if (item == null || cmbStore.SelectedValue == null) return;

            string storeId = cmbStore.SelectedValue.ToString();

            // 2. التحقق من وجود العنصر مسبقاً (لتجنب التكرار)
            if (checkItemExist(item.Id))
            {
                // اختياري: تنبيه المستخدم أو التركيز على السطر الموجود
                return;
            }

            try
            {
                // 3. جلب الرصيد بشكل غير متزامن حقيقي (Async/Await)
                // هذا يمنع البرنامج من "التهنيج" أثناء جلب البيانات من القاعدة
                var stockInfo = await d.GetItemStockInfoAsync(item.Id, storeId);
                decimal balance = stockInfo?.Balance ?? 0;

                // 4. حساب رقم السطر الجديد
                int rowNum = dgvDetails.RowCount + 1;

                // 5. إضافة السطر مع معالجة القيم الفارغة (Null Safety)
                dgvDetails.Rows.Add(
                    item.Id,
                    rowNum,
                    item.Barcode,
                    item.Name,
                    Math.Round(balance, 3),
                    0, // الكمية الفعلية
                    0, // الزيادة
                    0, // العجز
                    Messages.Item,
                    item.tbl_units?.Name ?? Messages.NoUnit,
                    item.UnitId
                );

                // 6. التمرير تلقائياً لآخر سطر مضاف
                dgvDetails.FirstDisplayedScrollingRowIndex = dgvDetails.RowCount - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorFetchingStockData, ex.Message));
            }
        }

        private async Task addComponentToDataGridView(tbl_component component)
        {
            // 1. التحقق من صحة البيانات والمدخلات
            if (component == null || cmbStore.SelectedValue == null) return;

            string storeId = cmbStore.SelectedValue.ToString();

            // 2. التحقق من عدم تكرار المكون في الجدول
            if (checkItemExist(component.Id))
            {
                // يمكنك هنا اختيار السطر الموجود وتحديده للمستخدم
                return;
            }

            try
            {
                // 3. جلب الرصيد بشكل غير متزامن لضمان استجابة واجهة البرنامج
                var stockInfo = await d.GetComponentStockInfoAsync(component.Id, storeId);
                decimal balance = stockInfo?.Balance ?? 0;

                // 4. تحديد رقم السلسل (Index)
                int rowIndex = dgvDetails.RowCount + 1;

                // 5. إضافة السطر مع معالجة احتمالية وجود قيم Null في العلاقات (مثل الوحدة)
                dgvDetails.Rows.Add(
                    component.Id,
                    rowIndex,
                    component.Barcode,
                    component.Name,
                    Math.Round(balance, 3),
                    0,            // الكمية الفعلية
                    0,            // الزيادة
                    0,            // العجز
                    Messages.Component,
                    component.tbl_units?.Name ?? Messages.NoUnit,
                    component.UnitId
                );

                // التمرير تلقائياً للسطر الجديد
                dgvDetails.FirstDisplayedScrollingRowIndex = dgvDetails.RowCount - 1;
            }
            catch (Exception ex)
            {
                // معالجة الأخطاء لضمان عدم توقف البرنامج فجأة
                MessageBox.Show(string.Format(Messages.ErrorFetchingComponentData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool checkItemExist(string item_id)
        {
            return dgvDetails.Rows.Cast<DataGridViewRow>()
                .Any(row => row.Cells[0].Value?.ToString() == item_id);
        }

        private void DisableControls()
        {
            pnlDetails.Enabled = false;
            btnNew.Visible = false;
            btnSave.Visible = false;
            btnClose.Visible = false;
            btnAddItem.Visible = false;
            txtFindProductName.Enabled = false;
            txtFindComponent.Enabled = false;
            dgvDetails.Enabled = false;
        }

        private void EnableControls()
        {
            pnlDetails.Enabled = true;

            btnNew.Visible = true;
            btnSave.Visible = true;
            btnClose.Visible = true;
            btnAddItem.Visible = true;

            txtFindProductName.Enabled = true;
            txtFindComponent.Enabled = true;

            dgvDetails.Enabled = true;
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranch.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranch.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranch.Enabled = hasAccess;

                LoadStoresForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            if (cmbBranch.SelectedValue != null && int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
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
                List<InventoryDetailsRowDTO> rows = dgvDetails.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Select(r => new InventoryDetailsRowDTO
                    {
                        RowNo = Convert.ToInt32(r.Cells["i"].Value),
                        Barcode = r.Cells["Barcode"].Value?.ToString(),
                        Name = r.Cells["Name"].Value?.ToString(),
                        Balance = Convert.ToDecimal(r.Cells["Balance"].Value ?? 0),
                        ActualBalance = Convert.ToDecimal(r.Cells["ActalBalance"].Value ?? 0),
                        Increase = Convert.ToDecimal(r.Cells["Increase"].Value ?? 0),
                        Decrease = Convert.ToDecimal(r.Cells["Decrease"].Value ?? 0),
                        Type = r.Cells["Type"].Value?.ToString(),
                        UnitName = r.Cells["Expr1"].Value?.ToString()
                    })
                    .ToList();

                string storeId = cmbStore.SelectedValue?.ToString();

                InventoryBusiness business = new InventoryBusiness(uow);

                var langIndex = POSLanguageHelper.IsEnglish ? 1 : 0;

                var report = business.GetInventoryDetailsReport(
                    rows,
                    storeId,
                    langIndex);

                ReportMaker.PrepareReport.ViewReport(
                    null,
                    report.ReportName,
                    report.ReportTitle,
                    report.Pairs,
                    report.DataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            inventoryid = null;
            Reset();
            EnableControls();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            var current = uow.db.tbl_Inventory_adjustment.Where(p => p.SysK == uow.SysK && p.number < CurrentBillNo).OrderByDescending(p => p.number).FirstOrDefault();
            if (current != null)
            {
                getByInventory(current);
                DisableControls();
                btnNew.Visible = true;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            var current = uow.db.tbl_Inventory_adjustment.Where(p => p.SysK == uow.SysK && p.number > CurrentBillNo).OrderBy(p => p.number).FirstOrDefault();
            if (current != null)
            {
                getByInventory(current);
                DisableControls();
                btnNew.Visible = true;
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            var inventory = uow.db.tbl_Inventory_adjustment.Where(p => p.SysK == uow.SysK).OrderByDescending(p => p.number).FirstOrDefault();
            getByInventory(inventory);
        }

        private void btnClosePanel_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            panel1.Visible = true;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false) return;

            // تعطيل تحديث الجدول مؤقتاً لزيادة السرعة
            dgvDetails.SuspendLayout();
            int i = dgvDetails.Rows.Count + 1;
            string storeId = cmbStore.SelectedValue?.ToString();

            try
            {
                // 1. تحديد قائمة العناصر بناءً على الاختيار
                if (rbAllProduct.Checked)
                    await AddProductsToGrid(uow.db.tbl_product.Where(p => p.Deleted != true).OrderBy(p => p.No));

                else if (rbAllComponent.Checked)
                    await AddComponentsToGrid(uow.db.tbl_component.Where(p => p.IsDeleted != true));

                else if (rbCategory.Checked)
                {
                    string catId = cmbCategory.SelectedValue?.ToString();
                    await AddProductsToGrid(uow.db.tbl_product.Where(p => p.Deleted != true && p.Category_Id == catId).OrderBy(p => p.No));
                }

                else if (rbComponentCategory.Checked)
                {
                    string compCatId = cmbComponentCategory.SelectedValue?.ToString();
                    await AddComponentsToGrid(uow.db.tbl_component.Where(p => p.IsDeleted != true && p.CategoryId == compCatId).OrderBy(p => p.No));
                }

                panel1.Hide();
            }
            finally
            {
                dgvDetails.ResumeLayout();
            }

            // --- دالة داخلية لإضافة الأصناف ---
            async Task AddProductsToGrid(IQueryable<tbl_product> query)
            {
                foreach (var item in query.ToList())
                {
                    if (!checkItemExist(item.Id))
                    {
                        // حل مشكلة الـ Error باستخدام await
                        var info = await d.GetItemStockInfoAsync(item.Id, storeId);
                        dgvDetails.Rows.Add(item.Id, i++, item.Barcode, item.Name, info.Balance, 0, 0, 0, Messages.Item, item.tbl_units?.Name);
                    }
                }
            }

            // --- دالة داخلية لإضافة الخامات ---
            async Task AddComponentsToGrid(IQueryable<tbl_component> query)
            {
                foreach (var item in query.ToList())
                {
                    if (!checkItemExist(item.Id))
                    {
                        var info = await d.GetComponentStockInfoAsync(item.Id, storeId);
                        dgvDetails.Rows.Add(item.Id, i++, item.Barcode, item.Name, info.Balance, 0, 0, 0, Messages.Component, item.tbl_units?.Name);
                    }
                }
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetails.Rows.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.FillInventoryContent);
                    return;
                }

                // ➡ تحويل بيانات DataGridView إلى DTO
                var dto = new InventoryAdjustmentDto
                {
                    ExternalNumber = int.Parse(txtInventoryNumber.Text),
                    StoreId = cmbStore.SelectedValue.ToString(),
                    StoreManager = txtStoreManager.Text,
                    BranchManager = txtBranchManager.Text,
                    Witness1 = txtWittness1.Text,
                    Witness2 = txtWittness2.Text,
                    RealDate = dtpDate.Value,
                    Items = new List<InventoryItemDto>()
                };

                foreach (DataGridViewRow row in dgvDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    var currentBalance = Convert.ToDecimal(row.Cells[4].Value);
                    var realBalance = Convert.ToDecimal(row.Cells[5].Value);
                    var increase = Convert.ToDecimal(row.Cells[6].Value);
                    var decrease = Convert.ToDecimal(row.Cells[7].Value);

                    if (currentBalance == 0 && realBalance == 0 && increase == 0 && decrease == 0)
                        continue; // تجاهل الصفوف الفارغة

                    var item = new InventoryItemDto
                    {
                        ProductId = row.Cells[8].Value.ToString() == Messages.Item ? row.Cells[0].Value.ToString() : null,
                        ComponentId = row.Cells[8].Value.ToString() == Messages.Component ? row.Cells[0].Value.ToString() : null,
                        CurrentBalance = currentBalance,
                        RealBalance = realBalance,
                        Increase = increase,
                        Decrease = decrease,
                        UnitId = row.Cells["UnitId"].Value?.ToString()
                    };

                    dto.Items.Add(item);
                }

                if (!dto.Items.Any())
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.FillInventoryContent);
                    return;
                }

                // ➡ استدعاء الـ Async Method الجديد
                var bus = CreateInventoryBusiness();
                bool saved = await bus.AddInventoryAdjustmentAsync(dto);

                if (saved)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.Saved, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ➡ إعادة ضبط الفورم
                    dgvDetails.Rows.Clear();
                    txtWittness1.Text = "";
                    txtWittness2.Text = "";
                    dtpDate.Value = DateTime.Now;

                    numNo.Value = bus.GetNextInventoryNumber();
                    txtCurrentBillNum.Text = numNo.Value.ToString();
                    txtInventoryNumber.Text = numNo.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorDuringSaving, ex.Message));
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region TextBoxes

        private async void txtProduct_KeyDown(object sender, KeyEventArgs e)
        {
            // التأكد من ضغط Enter وأن التكست بوكس ليس فارغاً
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtProduct.Text))
            {
                string searchText = txtProduct.Text.Trim();

                // 1. البحث عن المنتج في قاعدة البيانات (بدون تحميل الكل ToList)
                var pr = uow.db.tbl_product
                            .Where(p => p.SysK == uow.SysK && p.Deleted != true && p.IsDeleted != true && (p.Name == searchText || p.Barcode == searchText))
                            .OrderBy(p => p.No)
                            .FirstOrDefault();

                if (pr != null)
                {
                    // 2. البحث هل المنتج موجود مسبقاً في الـ Grid؟
                    // سنبحث عن طريق "الباركود" لأنه فريد وموجود في أعمدتك
                    var existingRow = dgvDetails.Rows.Cast<DataGridViewRow>()
                                        .FirstOrDefault(r => r.Cells["Barcode"].Value?.ToString() == pr.Barcode);

                    if (existingRow != null)
                    {
                        // إذا كان موجوداً: اجعل التركيز عليه وقم بزيادة الكمية الفعلية (اختياري)
                        existingRow.Selected = true;
                        dgvDetails.FirstDisplayedScrollingRowIndex = existingRow.Index;

                        // مثال لزيادة الكمية الفعلية بمقدار 1
                        decimal currentActual = Convert.ToDecimal(existingRow.Cells["ActalBalance"].Value ?? 0);
                        existingRow.Cells["ActalBalance"].Value = currentActual + 1;
                    }
                    else
                    {
                        // 3. إذا لم يكن موجوداً: اجلب الرصيد وأضفه
                        var stockInfo = await d.GetItemStockInfoAsync(pr.Id, cmbStore.SelectedValue.ToString());
                        decimal balance = stockInfo?.Balance ?? 0;

                        int rowNum = dgvDetails.Rows.Count + 1;

                        // إضافة الصف بنفس ترتيب الأعمدة التي عرفتها
                        // ترتيبك: م، باركود، اسم، رصيد حالي، كمية فعلية، زيادة، عجز، نوع، وحدة
                        dgvDetails.Rows.Add(
                            rowNum,             // عمود "i"
                            pr.Barcode,         // عمود "Barcode"
                            pr.Name,            // عمود "Name"
                            balance,            // عمود "Balance"
                            1,                  // عمود "ActalBalance" (تبدأ بـ 1 عند الإضافة)
                            0,                  // عمود "Increase"
                            0,                  // عمود "Decrease"
                            Messages.Item,              // عمود "Type"
                            pr.tbl_units?.Name  // عمود "Expr1" (الوحدة)
                        );
                    }

                    txtProduct.Clear();
                    txtProduct.Focus();
                }
                else
                {
                    // تنبيه بسيط إذا لم يجد الصنف
                    System.Media.SystemSounds.Exclamation.Play();
                    txtProduct.SelectAll();
                }
            }
        }

        private async void txtComponent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // 1. منع صوت التنبيه الافتراضي وتجهيز النص
                e.SuppressKeyPress = true;
                string searchText = txtComponent.Text.Trim();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    // 2. البحث الذكي (بالاسم أو الباركود) مباشرة في قاعدة البيانات
                    // ملاحظة: أزلنا ToList() لزيادة السرعة
                    var component = uow.db.tbl_component
                                       .Where(p => p.SysK == uow.SysK && p.IsDeleted != true && (p.Name == searchText || p.Barcode == searchText))
                                       .OrderBy(p => p.No)
                                       .FirstOrDefault();

                    if (component != null)
                    {
                        // 3. استدعاء الدالة المحسنة (التي تفحص التكرار وتجلب الرصيد)
                        await addComponentToDataGridView(component);

                        // 4. تصفير الحقل وإعادة التركيز
                        txtComponent.Clear();
                        txtComponent.Focus();
                    }
                    else
                    {
                        // تنبيه في حال عدم الوجود
                        System.Media.SystemSounds.Exclamation.Play();
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ComponentNotFound);
                        txtComponent.SelectAll();
                    }
                }
            }
        }

        private void txtCurrentBillNum_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    int num = int.Parse(txtCurrentBillNum.Text);
                    //LoadPrevbill(num, true);
                    viewControls();
                }
                catch { }
            }
        }

        private async void txtFindProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // 1. تجنب صوت الـ "Beep" الافتراضي للويندوز عند ضغط Enter
                e.SuppressKeyPress = true;

                string searchText = txtFindProductName.Text.Trim();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    // 2. بحث مباشر في قاعدة البيانات (بالاسم أو الباركود)
                    var pr = uow.db.tbl_product
                                .FirstOrDefault(p => p.SysK == uow.SysK && (p.Name == searchText || p.Barcode == searchText)
                                                  && p.IsDeleted != true);

                    if (pr != null)
                    {
                        // 3. استدعاء الدالة التي قمنا بتطويرها سابقاً (بشكل غير متزامن)
                        await addItemToDataGridView(pr);

                        // 4. تفريغ الحقل فوراً للاستعداد للصنف التالي
                        txtFindProductName.Clear();
                    }
                    else
                    {
                        // 5. تنبيه المستخدم مع تمييز النص المخطئ لتسهيل التصحيح
                        System.Media.SystemSounds.Exclamation.Play();
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ItemNotFoundOrDeleted);

                        txtFindProductName.Focus();
                        txtFindProductName.SelectAll();
                    }
                }
            }
        }

        private async void txtFindComponent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // 1. تنظيف النص المدخل (إزالة المسافات الزائدة)
                string searchText = txtFindComponent.Text.Trim();

                if (!string.IsNullOrEmpty(searchText))
                {
                    // 2. البحث في قاعدة البيانات (البحث بالاسم أو الباركود مع التأكد أنها ليست محذوفة)
                    var comp = uow.db.tbl_component
                                  .FirstOrDefault(p => p.SysK == uow.SysK && (p.Name == searchText || p.Barcode == searchText)
                                                    && p.IsDeleted != true);

                    if (comp != null)
                    {
                        // 3. استدعاء الدالة بشكل غير متزامن (Async) كما طورناها سابقاً
                        await addComponentToDataGridView(comp);

                        // 4. تصفير الحقل فوراً بعد النجاح ليكون جاهزاً للخامة التالية
                        txtFindComponent.Clear();
                    }
                    else
                    {
                        // 5. تنبيه المستخدم في حال عدم الوجود
                        System.Media.SystemSounds.Beep.Play(); // صوت تنبيه خفيف
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ComponentNotRegisteredOrDeleted);

                        txtFindComponent.SelectAll(); // تحديد النص ليسهل مسحه أو كتابة غيره
                    }
                }

                // منع إصدار صوت "الطن" الافتراضي لزر Enter في الويندوز
                e.SuppressKeyPress = true;
            }
        }

        #endregion

        #region DataGridView

        private void dgvDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5)
            {
                try
                {
                    decimal NewQ = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells[5].Value);
                    decimal MainQ = Convert.ToDecimal(dgvDetails.Rows[e.RowIndex].Cells[4].Value);

                    dgvDetails.Rows[e.RowIndex].Cells[5].Value = NewQ.ToString();
                    dgvDetails.Rows[e.RowIndex].Cells[6].Value = NewQ - MainQ > 0 ? NewQ - MainQ : 0;
                    dgvDetails.Rows[e.RowIndex].Cells[7].Value = MainQ - NewQ > 0 ? MainQ - NewQ : 0;
                }
                catch { }
            }
        }

        #endregion

        #region DropDowns

        private void cmbStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStore.SelectedValue != null)
            {
                string storeId = cmbStore.SelectedValue.ToString();

                var store = uow.db.tbl_stores.FirstOrDefault(p =>
                            p.Id == storeId &&
                            p.SysK == uow.SysK &&
                            p.IsDeleted != true);

                if (store != null)
                {
                    txtStoreManager.Text = store.store_resident;
                    txtBranchManager.Text = store.tbl_branches?.branch_manager;
                }

                if (inventoryid == null)
                {
                    dgvDetails.Rows.Clear();
                }
            }
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStoresForSelectedBranch();

            // لو تعديل افتح نفس المخزن المحفوظ
            if (inventoryid != null)
            {
                var inventory = uow.db.tbl_Inventory_adjustment
                    .FirstOrDefault(p => p.SysK == uow.SysK && p.Id == inventoryid);

                if (inventory != null)
                {
                    cmbStore.SelectedValue = inventory.storeId;
                }
            }
        }

        #endregion

        List<Item> incresedItems = new List<Item>();
        List<Item> decresedItems = new List<Item>();
        List<Item> otherItems = new List<Item>();

        public class Item
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string type { get; set; }
            public decimal currentBalance { get; set; }
            public decimal realBalance { get; set; }
            public decimal increse { get; set; }
            public decimal decrese { get; set; }
        }

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
