using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Drawing;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmTablesViewerNew : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        tbl_SaleBills ChangedTableBill = null;
        tbl_SaleBills SelectedTableBill = null;
        string locale = Program.currentBranch.Locale;

        bool fromSaleScreen = false;
        public string selectedOrderId = null;
        public string selectedTableId = null;
        public string selectedTableCategoryId = null;

        public frmTablesViewerNew(bool fromSaleScreen = false)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            panel20.BackColor = ImportantFunctions.color;
            PnlPersonCount.BackColor = ImportantFunctions.color;
            pnlChangTable.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
            this.fromSaleScreen = fromSaleScreen;

            if (locale == "سعودي")
            {
                label51.Text = "المحلي";
            }
            else
            {
                label51.Text = Messages.Hall;
            }
        }

        private void frmTablesViewer_Load(object sender, EventArgs e)
        {
            if (Program.currentBranch.Id != 0)
            {
                int branchId = Program.currentBranch.Id;
                
                cmbTableCategories.DisplayMember = "Name";
                cmbTableCategories.ValueMember = "Id";
                cmbTableCategories.DataSource = dropDownBusiness.LoadTableCategoryBranch(branchId);
            }
            else
            {
                cmbTableCategories.DataSource = null;
                cmbTableCategories.SelectedIndex = -1;
            }
            
            if (uow.db.TablesCategories.Any(p => p.BranchId == Program.currentBranch.Id && p.SysK == uow.SysK))
                cmbTableCategories.SelectedIndex = 0;

            var categoryId = cmbTableCategories.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(categoryId)) return;

            // جميع الطاولات ضمن الفئة
            var tables = uow.db.tbl_Tables
                .Where(t => t.TableCategoryId == categoryId && t.SysK == uow.SysK)
                .ToList();

            lblAllTables.Text = tables.Count.ToString();

            // جلب جميع الطاولات المشغولة مرة واحدة
            var busyTableIds = uow.db.tbl_SaleBills
                .Where(sb => sb.IsDeleted != true && sb.is_refund != true && sb.IsDone != true && sb.SysK == uow.SysK)
                .Select(sb => sb.TableId)
                .ToList();

            // حساب الطاولات المتاحة وغير المتاحة في الذاكرة
            int availableTableCount = tables.Count(t => !busyTableIds.Contains(t.Id));
            int unAvailableTableCount = tables.Count(t => busyTableIds.Contains(t.Id));

            lblAvailable.Text = availableTableCount.ToString();
            lblUnAvailable.Text = unAvailableTableCount.ToString();

            // تسجيل العملية
            d.InsertIntoLog("tbl_Tables", "عارض الطاولات", "فتح", "فتح شاشة عارض الطاولات", null, null, null);
        }

        #region Methods

        public void GetCurrent()
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            // 1. استخراج القالب (Template) أولاً قبل مسح البانل لضمان عدم فقدانه
            var pnlTableTemplate = flowLayoutPanel1.Controls.OfType<Panel>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("Table") == true);

            if (pnlTableTemplate == null)
            {
                MessageBox.Show(Messages.TableFormNotFound);
                return;
            }

            #region clear panel from tables (مسح الطاولات الظاهرة فقط بدون المساس بالقالب المخفي)
            var panels = flowLayoutPanel1.Controls.OfType<Panel>().Where(p => p.Visible).ToList();

            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Visible = false;

            foreach (var panel in panels)
            {
                panel.Parent = null;
            }

            flowLayoutPanel1.Visible = true;
            flowLayoutPanel1.ResumeLayout();
            #endregion

            var categoryId = cmbTableCategories.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(categoryId)) return;

            // جلب الطاولات
            var tables = uow.db.tbl_Tables
                .Where(t => t.TableCategoryId == categoryId && t.BranchId == Program.currentBranch.Id && t.IsDeleted != true && t.SysK == uow.SysK)
                .OrderBy(t => t.No)
                .ToList();

            var tableIds = tables.Select(t => t.Id.ToString()).ToList();

            // جلب الفواتير المفتوحة (بيستبعد الـ IsDeleted == true والـ IsDone == true تلقائياً)
            var bills = uow.db.tbl_SaleBills
                .Where(sb => sb.IsDeleted != true
                          && sb.IsDone != true
                          && sb.type == "صالة"
                          && sb.TableId != null
                          && tableIds.Contains(sb.TableId)
                          && sb.SysK == uow.SysK)
                .ToList();

            // حساب الطاولات المتاحة
            int availableTableCount = tables
                .Count(t => !bills.Any(sb =>
                    sb.TableId == t.Id
                    && sb.is_refund != true)); // لأن bills فيها أصلاً IsDeleted != true و IsDone != true

            // حساب الطاولات المشغولة (نفس نتيجة الكونت القديم بالظبط بس أسرع)
            int unavailableTableCount = tables.Count - availableTableCount;

            lblAvailable.Text = availableTableCount.ToString();
            lblUnAvailable.Text = unavailableTableCount.ToString();

            // بناء Dictionary للفواتير
            var billDict = bills
                .GroupBy(sb => sb.TableId.ToString())
                .ToDictionary(g => g.Key, g => g.First());

            #region استخراج باقي النماذج (Templates) مرة واحدة فقط - تسريع هائل
            var pnlHeaderTemplate = pnlTableTemplate.Controls.OfType<Panel>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("pnlheader") == true);

            var lblTableNameTemplate = pnlHeaderTemplate.Controls.OfType<Guna.UI.WinForms.GunaAdvenceButton>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("lblTableNo") == true);

            var lblBillStatusTemplate = pnlTableTemplate.Controls.OfType<Label>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("status") == true);

            var lblClientNameTemplate = pnlTableTemplate.Controls.OfType<Label>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("ClientName") == true);

            var picTableImageTemplate = pnlTableTemplate.Controls.OfType<PictureBox>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("TableImage") == true);

            var btnTakeOrderTemplate = pnlTableTemplate.Controls.OfType<Button>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("TakeOrder") == true);

            var btnOptionTemplate = pnlTableTemplate.Controls.OfType<Button>()
                .FirstOrDefault(p => p.Tag?.ToString().Contains("option") == true);
            #endregion

            // إنشاء الطاولات
            foreach (var tableRow in tables)
            {
                string tableId = tableRow.Id.ToString();
                int no = tableRow.No;
                int chairsCount = tableRow.ChairsCount ?? 0;
                string name = tableRow.Name;

                billDict.TryGetValue(tableId, out var bill);

                bool isPrinted = bill?.Printed == true;
                bool hasBill = bill != null;

                var mainPanel = new Guna.UI.WinForms.GunaShadowPanel()
                {
                    AccessibleName = tableId,
                    Size = pnlTableTemplate.Size,
                    Font = pnlTableTemplate.Font,
                    BaseColor = isPrinted ? Color.Red : (hasBill ? Color.Orange : pnlTableTemplate.BackColor),
                    Visible = true,
                    Radius = 4,
                    ShadowColor = Color.Blue,
                };

                // ====== Header Panel ======
                var pnlHeaderNew = new Guna.UI.WinForms.GunaShadowPanel()
                {
                    AccessibleName = tableId,
                    Dock = pnlHeaderTemplate.Dock,
                    Size = pnlHeaderTemplate.Size,
                    Font = pnlHeaderTemplate.Font,
                    Tag = pnlHeaderTemplate.Tag,
                    BaseColor = hasBill ? Color.Orange : pnlTableTemplate.BackColor,
                    Radius = 2,
                    ShadowColor = Color.Blue,
                    ShadowDepth = 255,
                };

                // Label اسم الطاولة
                var lblTableNameNew = new Guna.UI.WinForms.GunaAdvenceButton()
                {
                    Dock = lblTableNameTemplate.Dock,
                    Font = lblTableNameTemplate.Font,
                    TextAlign = lblTableNameTemplate.TextAlign,
                    Tag = lblTableNameTemplate.Tag,
                    ForeColor = lblTableNameTemplate.ForeColor,
                    BackColor = lblTableNameTemplate.BackColor,
                    Text = !string.IsNullOrWhiteSpace(name) ? name : no.ToString(),
                    Radius = 4,
                    Image = lblTableNameTemplate.Image,
                    BaseColor = hasBill ? Color.Black : lblTableNameTemplate.BaseColor,
                    OnHoverBaseColor = hasBill ? Color.Red : lblTableNameTemplate.BaseColor,
                };

                pnlHeaderNew.Controls.Add(lblTableNameNew);
                lblTableNameNew.DoubleClick += button3_DoubleClick;
                pnlHeaderNew.DoubleClick += button3_DoubleClick;

                // Label حالة الفاتورة
                var lblBillStatusNew = new Label()
                {
                    Location = lblBillStatusTemplate.Location,
                    Font = lblBillStatusTemplate.Font,
                    Size = lblBillStatusTemplate.Size,
                    Text = lblBillStatusTemplate.Text,
                    Tag = lblBillStatusTemplate.Tag,
                    Visible = isPrinted,
                };

                // Label اسم العميل
                var lblClientNameNew = new Label()
                {
                    Location = lblClientNameTemplate.Location,
                    Font = lblClientNameTemplate.Font,
                    Size = lblClientNameTemplate.Size,
                    Text = hasBill ? bill.Client_Name : "",
                    Tag = lblClientNameTemplate.Tag,
                    TextAlign = lblClientNameTemplate.TextAlign,
                    AutoSize = lblClientNameTemplate.AutoSize,
                    Visible = hasBill && bill.Client_Id != null,
                };

                // صورة الطاولة
                var picTableImageNew = new PictureBox()
                {
                    Location = picTableImageTemplate.Location,
                    Image = hasBill ? OneClickPOS.Properties.Resources.busy_table : OneClickPOS.Properties.Resources.empty_talble,
                    SizeMode = picTableImageTemplate.SizeMode,
                    Size = picTableImageTemplate.Size,
                    Tag = picTableImageTemplate.Tag,
                    Visible = true,
                };
                picTableImageNew.DoubleClick += button3_DoubleClick;

                // زر الطلب
                var btnTakeOrderNew = new Button()
                {
                    Size = btnTakeOrderTemplate.Size,
                    Location = btnTakeOrderTemplate.Location,
                    BackColor = hasBill ? (isPrinted ? Color.Red : Color.Orange) : btnTakeOrderTemplate.BackColor,
                    ForeColor = btnTakeOrderTemplate.ForeColor,
                    Font = btnTakeOrderTemplate.Font,
                    Text = btnTakeOrderTemplate.Text,
                    Image = btnTakeOrderTemplate.Image,
                    TextAlign = btnTakeOrderTemplate.TextAlign,
                    ImageAlign = btnTakeOrderTemplate.ImageAlign,
                    FlatStyle = btnTakeOrderTemplate.FlatStyle,
                    Enabled = !hasBill,
                    Tag = btnTakeOrderTemplate.Tag,
                };
                btnTakeOrderNew.FlatAppearance.BorderColor = btnTakeOrderTemplate.FlatAppearance.BorderColor;
                btnTakeOrderNew.FlatAppearance.BorderSize = btnTakeOrderTemplate.FlatAppearance.BorderSize;
                btnTakeOrderNew.Click += btnOrder_Click;

                // زر الخيارات
                var btnOptionNew = new Button()
                {
                    Size = btnOptionTemplate.Size,
                    Location = btnOptionTemplate.Location,
                    BackColor = btnOptionTemplate.BackColor,
                    ForeColor = btnOptionTemplate.ForeColor,
                    Font = btnOptionTemplate.Font,
                    Text = btnOptionTemplate.Text,
                    Image = btnOptionTemplate.Image,
                    TextAlign = btnOptionTemplate.TextAlign,
                    ImageAlign = btnOptionTemplate.ImageAlign,
                    FlatStyle = btnOptionTemplate.FlatStyle,
                    Enabled = hasBill,
                    Tag = btnOptionTemplate.Tag,
                };
                btnOptionNew.FlatAppearance.BorderColor = btnOptionTemplate.FlatAppearance.BorderColor;
                btnOptionNew.FlatAppearance.BorderSize = btnOptionTemplate.FlatAppearance.BorderSize;
                btnOptionNew.Click += btnOptions_Click;

                // تعديل شكل العرض الصغير
                if (Program.Machine.UseSmallTableView == true)
                {
                    lblBillStatusNew.Visible = false;
                    picTableImageNew.Visible = false;
                    lblClientNameNew.Visible = false;
                    pnlHeaderNew.BackColor = Color.Transparent;
                    lblTableNameNew.BackColor = Color.Transparent;
                    mainPanel.Size = new Size(145, 80);
                    btnOptionNew.Location = new Point(8, 34);
                    btnTakeOrderNew.Location = new Point(55, 34);
                }

                mainPanel.Controls.Add(pnlHeaderNew);
                mainPanel.Controls.Add(lblBillStatusNew);
                mainPanel.Controls.Add(lblClientNameNew);
                mainPanel.Controls.Add(picTableImageNew);
                mainPanel.Controls.Add(btnTakeOrderNew);
                mainPanel.Controls.Add(btnOptionNew);

                flowLayoutPanel1.Controls.Add(mainPanel);
            }
        }

        private BillBusiness CreateBillBusiness()
        {
            return new BillBusiness(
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

        private void btnChangeTableNo_Click(object sender, EventArgs e)
        {
            if (ChangedTableBill == null)
                return;

            try
            {
                var salesBusiness = CreateBillBusiness();

                salesBusiness.ChangeBillTable(new ChangeTableDto
                {
                    BillId = ChangedTableBill.Id,
                    TableId = cmbTables.SelectedValue?.ToString()
                });

                panel20.Visible = false;
                pnlChangTable.Visible = false;
                ChangedTableBill = null;
                GetCurrent();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.GeneralError, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClosePanelTableNo_Click(object sender, EventArgs e)
        {
            pnlChangTable.Visible = false;
            ChangedTableBill = null;
        }

        private void btnClosePersonCountPanel_Click(object sender, EventArgs e)
        {
            PnlPersonCount.Visible = false;
            SelectedTableBill = null;
        }

        private void btnSavePersonCount_Click(object sender, EventArgs e)
        {
            if (SelectedTableBill == null)
                return;

            try
            {
                var salesBusiness = CreateBillBusiness();

                salesBusiness.ChangeBillPersonsCount(new ChangePersonsCountDto
                {
                    BillId = SelectedTableBill.Id,
                    PersonsCount = (int)numPersonCount.Value
                });

                PnlPersonCount.Visible = false;
                SelectedTableBill = null;
                GetCurrent();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.GeneralError, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            var btnMakeOrder = (Control)sender;
            string Id = btnMakeOrder.Parent.AccessibleName.ToString();
            if (fromSaleScreen)
            {
                selectedTableCategoryId = cmbTableCategories.SelectedValue.ToString();
                selectedTableId = Id;
                this.Close();
            }
            else
            {
                frmMakeOrder1026 f = new frmMakeOrder1026(false, Id, null, null, cmbTableCategories.SelectedValue.ToString());
                f.ShowDialog();
                GetCurrent();
            }
        }

        private void btnOptions_Click(object sender, EventArgs e)
        {
            panel20.Visible = false;

            // التأكد من أن sender من نوع Control
            Control control = sender as Control;
            if (control == null) return;

            // الحصول على TableId من AccessibleName
            string tableIdStr = control.Parent.AccessibleName;
            if (string.IsNullOrEmpty(tableIdStr)) return;

            // جلب الطاولة من DB
            var table = uow.db.tbl_Tables.FirstOrDefault(p => p.Id == tableIdStr && p.SysK == uow.SysK);
            if (table == null) return;

            try
            {
                // التحقق من وجود فاتورة مفتوحة
                bool hasOpenBill = uow.db.tbl_SaleBills.Any(p => p.TableId == table.Id && (p.IsDone == false || p.IsDone == null) && p.SysK == uow.SysK);

                if (hasOpenBill)
                {
                    // تحديث النصوص والـ Tag
                    label38.Text = !string.IsNullOrWhiteSpace(table.Name) ? table.Name : table.No.ToString();
                    panel20.Tag = table.Id.ToString();
                    panel20.Visible = true;
                }
            }
            catch (Exception ex)
            {
                // تسجيل أي خطأ مؤقتًا بدل تجاهله
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            GetCurrent();
        }

        private void button3_DoubleClick(object sender, EventArgs e)
        {
            panel20.Visible = false;

            // التأكد من أن sender من نوع Control
            Control control = sender as Control;
            if (control == null) return;

            // الحصول على TableId من AccessibleName
            string tableIdStr = control.Parent.AccessibleName;
            if (string.IsNullOrEmpty(tableIdStr)) return;

            // جلب الطاولة من قاعدة البيانات
            var table = uow.db.tbl_Tables.FirstOrDefault(p => p.Id == tableIdStr && p.SysK == uow.SysK);
            if (table == null) return;

            try
            {
                // التحقق من وجود فاتورة مفتوحة
                bool hasOpenBill = uow.db.tbl_SaleBills.Any(p => p.TableId == table.Id && (p.IsDone == false || p.IsDone == null) && p.SysK == uow.SysK);

                panel20.Tag = table.Id.ToString();

                if (hasOpenBill)
                {
                    // تنفيذ الـ Logic كما هو
                    btnAddNewItemToBill_Click(sender, e);
                }
                else
                {
                    btnOrder_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                // عرض أي خطأ مؤقتًا بدل تجاهله
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAddNewItemToBill_Click(object sender, EventArgs e)
        {
            // التحقق من الصلاحيات
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            // جلب TableId من panel20.Tag بطريقة آمنة
            string tableId = panel20.Tag?.ToString();
            if (string.IsNullOrEmpty(tableId)) return;

            var bus = CreateBillBusiness();

            var currentBill = bus.GetOpenBillByTableAndOrderByDate(tableId);

            if (currentBill == null)
                return;

            string currentFromOrderId = currentBill.Id;

            if (fromSaleScreen)
            {
                selectedOrderId = currentFromOrderId;
                Close();
            }
            else
            {
                panel20.Visible = false;

                using (var frm = new frmMakeOrder1026(false, null, currentFromOrderId))
                {
                    frm.ShowDialog();
                }

                GetCurrent();
            }
        }

        private void btnChangeTable_Click(object sender, EventArgs e)
        {
            // التحقق من ظهور لوحة تغيير الطاولة
            if (pnlChangTable.Visible) return;

            // التأكد من أن sender هو Button
            Button btnMoveOrder = sender as Button;
            if (btnMoveOrder == null) return;

            // الحصول على TableId بطريقة آمنة
            string tableId = panel20.Tag?.ToString();
            if (string.IsNullOrEmpty(tableId)) return;

            var bus = CreateBillBusiness();

            ChangedTableBill = bus.GetCurrentTableBill(tableId);

            if (ChangedTableBill == null)
            {
                MessageBox.Show(Messages.NoOpenInvoiceForTable);
                return;
            }
       
            pnlChangTable.Visible = true;
        }

        private void btnPrintChequeWithoutFinshOrder_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            string tableId = panel20.Tag?.ToString();
            if (string.IsNullOrEmpty(tableId))
                return;

            try
            {
                var bus = CreateBillBusiness();

                var bill = bus.PrintBillWithoutFinishOrder(tableId);

                panel20.Visible = false;
                GetCurrent();

                // الطباعة تظل في الـ UI
                ReportFunctions.printSaleBill2(bill);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.GeneralError, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAddChequeToOtherTable_Click(object sender, EventArgs e)
        {
            // نقل حساب الطاولة الي طاولة اخري
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            string Id = panel20.Tag.ToString();
            panel20.Visible = false;

            frmMoveOrderFromTableToOther f = new frmMoveOrderFromTableToOther(Id);
            f.ShowDialog();

            GetCurrent();
        }

        private void btnSplitCheque_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckPermission(sender))
                return;

            string tableId = panel20.Tag?.ToString();
            if (string.IsNullOrEmpty(tableId))
                return;

            var currentBill = CreateBillBusiness().GetOpenBillByTableAndOrderByCount(tableId);

            if (currentBill == null)
                return;

            panel20.Visible = false;

            using (var frm = new frmSplitSaleBill(currentBill.Id))
            {
                frm.ShowDialog();
            }

            GetCurrent();
        }

        private void btnPrintChequeWithFinshOrder_Click(object sender, EventArgs e)
        {
            if (!(sender is Button))
                return;

            string tableId = panel20.Tag?.ToString();
            if (string.IsNullOrEmpty(tableId))
                return;

            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustOpenShiftFirst);
                return;
            }

            try
            {
                var bill = CreateBillBusiness().FinishTableBill(new FinishTableBillDto
                {
                    TableId = tableId,
                    SessionId = Program.Session_Id
                });

                ReportFunctions.printSaleBill2(bill);

                panel20.Visible = false;
                GetCurrent();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.GeneralError, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRecordPersonOnTables_Click(object sender, EventArgs e)
        {
            if (!PnlPersonCount.Visible)
            {
                string selectedTableId = panel20.Tag.ToString();

                var bus = CreateBillBusiness();

                SelectedTableBill = bus.GetOpenBillByTableAndOrderByCount(selectedTableId);

                PnlPersonCount.Visible = true;

                // ضبط عدد الأشخاص
                numPersonCount.Value = SelectedTableBill?.PersonsCount ?? 0;
            }
        }

        private void btnClosePanelTableOptions_Click(object sender, EventArgs e)
        {
            panel20.Visible = false;
            PnlPersonCount.Visible = false;
        }
        
        #endregion

        #region Panels

        private void panel20_VisibleChanged(object sender, EventArgs e)
        {
            if (((Panel)sender).Visible == true)
            {
                var CategoryId = cmbTableCategories.SelectedValue.ToString();

                // جلب قائمة الطاولات المشغولة (string)
                var BusyTableList = uow.db.tbl_SaleBills
                    .Where(p => p.IsDeleted != true && p.IsDone != true && p.TableId != null && p.SysK == uow.SysK)
                    .Select(p => p.TableId)
                    .ToList();

                // جلب الطاولات المتاحة حسب الفئة مباشرة من DB
                var availableTables = uow.db.tbl_Tables
                                                  .Where(p => p.TableCategoryId == CategoryId && !BusyTableList.Contains(p.Id) && p.SysK == uow.SysK)
                                                  .OrderBy(p => p.No)
                                                  .ToList()                           // ← هنا خلاص خرجنا من SQL
                                                  .Select(x => new
                                                  {
                                                      x.Id,
                                                      No = !string.IsNullOrWhiteSpace(x.Name) ? x.Name : x.No.ToString()         // ← هنا string interpolation شغّال عادي
                                                  })
                                                  .ToList();


                cmbTables.DataSource = availableTables;
                cmbTables.ValueMember = "Id";
                cmbTables.DisplayMember = "No";
            }
            else
            {
                ChangedTableBill = null;
            }
        }
        
        private void panel20_VisibleChanged_1(object sender, EventArgs e)
        {
            var panel = sender as Panel;
            if (panel == null || !panel.Visible) return;

            // جلب قائمة الطاولات المشغولة
            List<string> busyTableList = uow.db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && (p.IsDone == false || p.IsDone == null) && p.TableId != null && p.SysK == uow.SysK)
                .Select(p => p.TableId)
                .ToList();

            // التحقق مما إذا كانت الطاولة الحالية مشغولة
            string currentTableId = panel.Tag?.ToString();
            if (string.IsNullOrEmpty(currentTableId))
            {
                btnAddChequeToOtherTable.Enabled = false;
                return;
            }

            btnAddChequeToOtherTable.Enabled = busyTableList.Contains(currentTableId);
        }

        #endregion

        #region DropDowns

        private void cmbTableCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTableCategories.SelectedValue == null)
                return;

            string categoryId = cmbTableCategories.SelectedValue.ToString();
            
                // جلب جميع الطاولات ضمن الفئة مرة واحدة
                var tables = uow.db.tbl_Tables
                    .Where(t => t.TableCategoryId == categoryId && t.SysK == uow.SysK)
                    .ToList();

                lblAllTables.Text = tables.Count.ToString();

                // حساب الطاولات المتاحة
                // إجلب كل الطاولات في الفئة
                var tableIds = tables.Select(t => t.Id).ToList();

                // إجلب كل TableId فيها فواتير مفتوحة دفعة واحدة
                var busyTables = uow.db.tbl_SaleBills
                    .Where(sb => tableIds.Contains(sb.TableId)
                                 && sb.IsDeleted != true
                                 && sb.is_refund != true
                                 && sb.IsDone != true
                                 && sb.SysK == uow.SysK)
                    .Select(sb => sb.TableId)
                    .Distinct()
                    .ToList();

                // حساب الطاولات غير المتاحة
                int unAvailableTableCount = busyTables.Count;

                // حساب الطاولات المتاحة
                int availableTableCount = tableIds.Count - unAvailableTableCount;

                // عرض القيم
                lblAvailable.Text = availableTableCount.ToString();
                lblUnAvailable.Text = unAvailableTableCount.ToString();
            
                // تحديث الشاشة
                GetCurrent();

                // جلب الطاولات الغير مشغولة للـ ComboBox
                var busyTableIds = uow.db.tbl_SaleBills
                    .Where(sb => sb.IsDeleted != true && sb.IsDone != true && sb.TableId != null && sb.SysK == uow.SysK)
                    .Select(sb => sb.TableId)
                    .ToList();

                var availableTables = tables
                    .Where(t => !busyTableIds.Contains(t.Id))
                    .Select(t => new { t.Id, No = !string.IsNullOrWhiteSpace(t.Name) ? t.Name : t.No.ToString() })
                    .OrderBy(t => t.No)
                    .ToList();

                cmbTables.DataSource = availableTables;
                cmbTables.ValueMember = "Id";
                cmbTables.DisplayMember = "No";
            
        }
        
        #endregion
        
    }
}
