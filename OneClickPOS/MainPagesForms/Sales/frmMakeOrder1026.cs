using static OneClickPOS.Data.ImportantFunctions;
using static OneClickBusiness.Sync.ServerChanges;
using Timer = System.Windows.Forms.Timer;
using OneClickPOS.Data.EMenuData.Models;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using OneClickBusiness.Business;
using Microsoft.PointOfService;
using OneClickData.ModelsMenue;
using OneClickData.Extentions;
using OneClickPOS.ReportMaker;
using System.Threading.Tasks;
using DevExpress.XtraEditors;
using OneClickPOS.Extensions;
using OneClickBusiness.Base;
using OneClickBusiness.Data;
using OneClickBusiness.DTOS;
using OneClickBusiness.Sync;
using System.Data.SqlClient;
using OneClickPOS.Customrs;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Sales;
using Guna.UI.WinForms;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System.IO;
using System;
using System.Reflection;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmMakeOrder1026 : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        OrderServices orderSer = null;

        WBBusiness wb = new WBBusiness();
        tbl_branches branch;

        #region Variables

        public static string ClientAddress = null;
        public static string ClientId = null;
        public static string _TempBillId = null;
        public static string spicy = null;
        public static string normal = null;
        string FailBillId;
        decimal AfterDiscount = 0;
        decimal EntertainmentValue = 0;

        decimal AfterService = 0;
        decimal AfterVat = 0;
        decimal Final = 0;
        string initialTableId = null;
        string initialTableCategoryId = null;
        string currentBillId = null;
        int? currentBillEmenuId = null;
        bool innitialize = true;
        bool isAdding = false;
        bool inAccountLoop = false;
        bool userHavePermission = false;
        string AdminEditBillId = null;
        string oldBillSessionId = null;
        bool? oldBillIsDone = null;
        public static string itemIdChoozen = "";
        public static List<string> AdditionsId = new List<string>();
        public static decimal? cashPAid = null;

        public static decimal? VisaPaid = null;
        public static decimal? PAid = null;
        public static List<trxAdditions> AdditionsList = new List<trxAdditions>();
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
        public string[] Notes;
        public AutoCompleteStringCollection customeSource = new AutoCompleteStringCollection();
        private Timer timo = new Timer();
        private Timer datetimo = new Timer();
        bool changeTotal = false;
        bool DisPerItem = false;
        bool isRefund;
        bool IsSaleBill = false;
        string locale = Program.currentBranch.Locale;
        private TimeSpan totalDuration = TimeSpan.FromMinutes(30);
        OneClickBusiness.MenuhatBusiness.SaleBillBusiness billBusiness;
        List<BillSafesDTO> safes = new List<BillSafesDTO>();
        List<Order> onlineOrders = null;
        private bool isUpdatingGrids = false;
        bool isPrint = false;
        int type = 0;
        private bool _CalcTime = false;
        private bool _isSaving = false;
        bool isFirstChange = true;
        bool isPermissionChecked = false;
        bool isDeliveryPermissionChecked = false;
        private bool _isUpdatingGrid = false;

        #endregion

        public frmMakeOrder1026(bool isRefund, string TableId = null, string billId = null, string AdminEditBillId = null, string tablesCategoryId = null, bool IsSaleBill = false)
        {
            InitializeComponent();

            dataGridView1.DoubleBuffered(true);
            dgvSalaOrders.DoubleBuffered(true);
            dgvDeleveryOrders.DoubleBuffered(true);
            dgvTekaWayOrders.DoubleBuffered(true);

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            billBusiness = new OneClickBusiness.MenuhatBusiness.SaleBillBusiness(uow);
            orderSer = new OrderServices();

            this.AdminEditBillId = AdminEditBillId;
            this.isRefund = isRefund;
            this.IsSaleBill = IsSaleBill;
            currentBillId = billId;
            initialTableId = TableId;
            initialTableCategoryId = tablesCategoryId;

            AttachTextBoxEvents();
            ApplyLocalizationSettings();
            ApplyWhatsappSettings();
            ApplyMoneySafeSettings();
            ApplyPermissionsSettings();
            ApplyTimerSettings();
            ApplyKidsAreaSettings();
            ApplyUIVisibilitySettings();

            dtpKidsAreaEndDate.Value = DateTime.Now;
            txtTotalHour.Text = "0";

        }

        private void frmMakeOrder1024_Load(object sender, EventArgs e)
        {
            try
            {

                AttachContextMenuToGrids();

                CasherName.Visible = ImportantFunctions.IsAdmin();

                if (AdminEditBillId == null)
                {
                    bool hasActiveSession = CheckActiveSession();
                    if (!hasActiveSession)
                    {
                        if (DevExpress.XtraEditors.XtraMessageBox.Show(Messages.PleaseStartDailySession, Messages.Attention, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            this.Close();
                            return;
                        }
                    }
                }

                var session = GetCurrentSession();
                if (session != null || AdminEditBillId != null)
                {
                    InitializeOrderType();
                    LoadComboBoxes();
                    LoadAutoCompleteFields();
                    LoadBillNotes();
                    InitializePaymentType();
                    InitializeOrderData();
                    ApplyRefundModeSettings();
                    InitializeCategoriesDisplay();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingScreenWithNewline, ex.Message, Environment.NewLine), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SetInitialFocus();

            if (Program.currentBranch.UseMoneySafeWhileSaleing != true)
            {
                cmbMoneySafe.Visible = false;
                cbUseMoneySafe.Visible = false;
            }
        }

        private void frmMakeOrder1026_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer1.Dispose();
            timer2.Stop();
            timer2.Dispose();
            timo.Stop();
            timo.Dispose();
            AdditionsList.Clear();
            getBillTotal();
        }

        private void frmMakeOrder1026_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCategories_Click(null, null);
            }
        }

        #region Helper Methods

        private bool HasPermission(int permissionId) =>
            ImportantFunctions.CheckPermission(permissionId, false, false) || ImportantFunctions.IsAdmin();

        private void AttachTextBoxEvents()
        {
            var textBoxes = new Control[]
            {
        txtTotal, txtDiscountPercentages, txtDiscountValues,
        txtsalaServicePercents, txtSalaServiceValues,
        txtVatPercents, txtVatValues, txtRest, txtPaids,
        txtFinals, txtCount, txtDeliveryService,
        txtPhoneForDelivery, txtPhoneTakeAwayClient, txtPersonCount
            };

            foreach (var txt in textBoxes)
            {
                txt.KeyPress += ImportantFunctions.textBox1_KeyPress;
                txt.Leave += ImportantFunctions.textBox2_Leave;
            }
        }

        private void ApplyLocalizationSettings()
        {
            bool isEgyptian = locale == "مصري";

            button2.Text = isEgyptian ? "تيك اواي" : Messages.TakeawayStandard;
            button1.Text = isEgyptian ? "دليفري" : Messages.DeliveryStandard;
            button3.Text = isEgyptian ? "صالة" : Messages.HallStandard;

            tabPage2.Text = isEgyptian ? "تيك اواي" : Messages.TakeawayStandard;
            tabPage3.Text = isEgyptian ? "دليفري" : Messages.DeliveryStandard;
            tabPage4.Text = isEgyptian ? "صالة" : Messages.HallStandard;

            label423.Text = isEgyptian ? "الصالة" : Messages.HallStandard;

            string captainHeaderText = isEgyptian ? "كابتن الصالة" : Messages.HallCaptainStandard;
            dataGridView1.Columns["dgvtCaptine"].HeaderText = captainHeaderText;
            dgvSalaOrders.Columns["dataGridViewTextBoxColumn34"].HeaderText = captainHeaderText;
        }

        private void ApplyWhatsappSettings()
        {
            string WB = ConfigurationManager.AppSettings["WB"];

            bool shouldShow = !string.IsNullOrEmpty(WB)
                && WB == "1"
                && Program.CheckWhatsappSupscriptionOnline == true
                && !isRefund;

            cbSendToWhatsapp.Visible = shouldShow;
            cbSendToWhatsapp.Checked = shouldShow;
        }

        private void ApplyMoneySafeSettings()
        {
            d.MoneySafes(ref cmbMoneySafe);

            if (cmbMoneySafe.Items.Count > 0)
                cmbMoneySafe.SelectedIndex = 0;

            if (Program.currentBranch.MustUseMoneySafeForTrx == true)
            {
                gBVisa.Visible = false;
                GBMoneySAfes.Visible = true;

                cmbMoneySafe.Enabled = false;

                rbVisaCash.Visible = false;
                cbUseMoneySafe.Enabled = false;
                cbUseMoneySafe.Checked = true;
                if (cmbMoneySafe.Items.Count > 0)
                    cmbMoneySafe.SelectedIndex = 0;
                cmbMoneySafe.DropDownStyle = ComboBoxStyle.DropDownList;

                rdbCash.Checked = false;
                rdbMainSafe.Checked = true;
                rdbMainSafe_CheckedChanged(null, null);
            }
            else
            {
                if (Program.currentBranch.UseMoneySafeWhileSaleing == true)
                {
                    gBVisa.Visible = true;
                }
                else
                {
                    gBVisa.Visible = false;
                }
            }
        }

        private void ApplyPermissionsSettings()
        {
            txtDiscountPercentages.ReadOnly = !HasPermission(126);
            txtDiscountValues.ReadOnly = !HasPermission(126);

            txtSalaServiceValues.ReadOnly = !HasPermission(203);
            txtsalaServicePercents.ReadOnly = !HasPermission(203);

            txtVatValues.ReadOnly = !HasPermission(204);
            txtVatPercents.ReadOnly = !HasPermission(204);

            if (HasPermission(126) && (Program.Machine.ShowItemDiscountInSaleScreen ?? false))
            {
                dgvtTotalAfterDiscount.Visible = true;
                dgvtDisPer.Visible = true;
                dgvtDisVal.Visible = true;
            }

            if (HasPermission(210))
            {
                dgvtTotal.ReadOnly = false;
                dgvtPrice.ReadOnly = false;
                dgvtTotalAfterDiscount.Visible = true;
                dgvtTotalAfterDiscount.ReadOnly = false;
                rbChangePrice.Visible = true;
                dgvtPriceAfterVat.ReadOnly = false;
                dgvtTotalAfterVat.ReadOnly = false;
            }
        }

        private void ApplyTimerSettings()
        {
            if (!isRefund)
            {
                timo.Tick += timo_tick;
                timo.Interval = 5000;
                timo.Start();
            }

            datetimo.Tick += datetimo_tick;
            datetimo.Interval = 5000;
            datetimo.Start();

            if (ConfigurationManager.AppSettings["Tablet"]?.ToString() == "1" && !isRefund)
            {
                timer2.Start();
                timer2.Interval = 5000;
            }
        }

        private void ApplyKidsAreaSettings()
        {
            if (Program.currentBranch.IsKidsArea == true && !isRefund)
            {
                txtNotes.Visible = true;
                label13.Visible = true;
                txtPersonCount.Visible = true;
                label14.Visible = true;
                label16.Visible = true;
                txtTotalHour.Visible = true;
                dtpKidsAreaEndDate.Visible = true;
            }
        }

        private void ApplyUIVisibilitySettings()
        {
            if (Program.currentBranch.UsingEMenu ?? false)
            {
                btnOnCarOrder.Visible = true;
            }

            if (Program.currentBranch.ShowPriceAfterVat ?? false)
            {
                dgvtTotalAfterVat.Visible = true;
                dgvtPriceAfterVat.Visible = true;
            }
        }

        private bool CheckActiveSession()
        {
            string sql = @"
        SELECT CASE WHEN EXISTS (
            SELECT 1 FROM tbl_casher_sessions cs
            INNER JOIN tbl_cashier_machines cm ON cs.CacherMachineId = cm.Id
            INNER JOIN tbl_users u ON cs.Casher_Id = u.Id
            WHERE cm.Id = @MachineId AND cs.Status = 1 AND u.Id = @CasherId
        ) THEN 1 ELSE 0 END";

            int result = uow.db.Database.SqlQuery<int>(
                sql,
                new SqlParameter("@MachineId", Program.Machine.Id),
                new SqlParameter("@CasherId", Program.Casher_Id)
            ).FirstOrDefault();

            return result == 1;
        }

        private tbl_casher_sessions GetCurrentSession()
        {
            string sql = @"
        SELECT TOP 1 cs.*
        FROM tbl_casher_sessions cs
        INNER JOIN tbl_cashier_machines cm ON cs.CacherMachineId = cm.Id
        INNER JOIN tbl_users u ON cs.Casher_Id = u.Id
        WHERE cm.Id = @MachineId AND cs.Status = 1 AND u.Id = @CasherId
        ORDER BY cs.DateFrom DESC";

            return uow.db.Database.SqlQuery<tbl_casher_sessions>(
                sql,
                new SqlParameter("@MachineId", Program.Machine.Id),
                new SqlParameter("@CasherId", Program.Casher_Id)
            ).FirstOrDefault();
        }

        private void InitializeOrderType()
        {
            if (HasPermission(207))
                type = 0;
            else if (HasPermission(208))
                type = 1;
            else if (HasPermission(209))
                type = 2;

            ChooseType();
        }

        private void LoadComboBoxes()
        {
            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

            cmbTableCategories.DisplayMember = "Name";
            cmbTableCategories.ValueMember = "Id";
            cmbTableCategories.DataSource = dropDownBusiness.LoadTableCategoryBranch(Program.currentBranch.Id);

            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStoreByBranch(Program.currentBranch.Id);

            cmbCaptin.DisplayMember = "Name";
            cmbCaptin.ValueMember = "Id";
            cmbCaptin.DataSource = dropDownBusiness.LoadAllCaptains();

            cmbDeliveryArea.DisplayMember = "Name";
            cmbDeliveryArea.ValueMember = "Id";
            cmbDeliveryArea.DataSource = dropDownBusiness.LoadDeliveryAreaCosts();

            if (Program.currentBranch.SaleStoreId != null)
                cmbStores.SelectedValue = Program.currentBranch.SaleStoreId;
        }

        private void LoadAutoCompleteFields()
        {
            string filter = " (IsDeleted<>1 or IsDeleted is null)";
            ImportantFunctions.setAutoCompleteTextBox(txtPhoneForDelivery, "PhoneNo", "ClientPhones", filter, "PhoneNo");
            ImportantFunctions.setAutoCompleteTextBox(txtPhoneTakeAwayClient, "PhoneNo", "ClientPhones", filter, "PhoneNo");
        }

        private void LoadBillNotes()
        {
            string sql = @"
        SELECT DISTINCT Notes
        FROM tbl_sale_bill_transactions
        WHERE Notes IS NOT NULL";

            var notes = uow.db.Database.SqlQuery<string>(sql).ToArray();
            customeSource.AddRange(notes);
        }

        private void InitializePaymentType()
        {
            branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);

            if (branch?.IsSaleCash == true)
                rdbNakdy.Checked = true;
            else
                rdpAagel.Checked = true;
        }

        private void InitializeOrderData()
        {
            if (currentBillId != null)
            {
                getUnFinishedOrderData(currentBillId);
                updateOrdersList();
            }
            else
            {
                reset();
            }

            if (initialTableId != null)
            {
                if (initialTableCategoryId != null)
                    cmbTableCategories.SelectedValue = initialTableCategoryId;

                cmbTable.SelectedValue = initialTableId;
                type = 2;
                ChooseType();
            }


            groupBox1.Visible = Program.currentBranch.ShowPaymentType == true && HasPermission(202);

            btnEMenuOrders.Visible = Program.EMenuToken != null;
            gunaAdvenceButton2.Visible = ConfigurationManager.AppSettings["CC"]?.ToString() == "1";
        }

        private void ApplyRefundModeSettings()
        {
            if (!isRefund) return;

            tabControl1.Visible = false;
            tableLayoutPanel1.SetColumnSpan(dgDetails, 2);

            label422.Visible = false;
            label11.Visible = false;
            lblAdditionsTotal.Visible = false;
            lblItemsTotal.Visible = false;
            btnShowNotes.Visible = false;
            btnFinishAndPrint.Visible = false;
            btnFinish.Visible = false;
            btnPrint.Visible = false;
            if (Program.currentBranch.UseMoneySafeWhileSaleing == true)
            {
                gBVisa.Visible = true;
            }
            else
            {
                gBVisa.Visible = false;
            }

            btnCalcTime.Visible = false;
            btnAdd.Visible = false;
            btnTables.Visible = false;
            btnSaveClient.Visible = false;
            button8.Visible = false;
            button34.Visible = false;

            gunaAdvenceButton1.Visible = false;
            gunaAdvenceButton3.Visible = false;

            label307.Visible = false;

            textBox3.Visible = false;
        }

        private void InitializeCategoriesDisplay()
        {
            if (Program.currentBranch.AlwaysShowCategoriesinSaleScreen == true)
            {
                PanelNewCategories.Visible = true;
                showItems();
                panelCategoriesList.Visible = false;
            }
            else
            {
                PanelNewCategories.Visible = false;
                showCategories();
            }
        }

        private void SetInitialFocus()
        {
            if (IsHandleCreated)
            {
                this.ActiveControl = txtBarcode;
                txtBarcode.Focus();
            }
        }

        #endregion

        #region Methods

        private void ChooseType()
        {
            // ===== 1. تحديد شكل الأزرار وعرض المجموعات (بدل الـ If المتكرر) =====
            var buttons = new[] { button2, button1, button3, btnOnCarOrder }; // 0:Takeaway, 1:Delivery, 2:Sala, 3:OnCar
            var groupBoxes = new[] { gbTakeaway, gbDelivery, gbSala, gbOnCar };

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].FlatStyle = (i == type) ? FlatStyle.Flat : FlatStyle.System;
                groupBoxes[i].Visible = (i == type);
            }

            // ===== 2. إعادة تعيين القيم الافتراضية لتجنب التكرار =====
            cmbDeliveryArea.SelectedIndex = -1;
            txtDeliveryService.Text = "0";
            txtDeliveryService.Enabled = false;

            txtsalaServicePercents.Text = "0";
            txtSalaServiceValues.Text = "0";
            txtSalaServiceValues.Enabled = false;
            txtsalaServicePercents.Enabled = false;

            pnlDeliveryService.Visible = false;
            pnlDeliveryService.Enabled = false;

            // ===== 3. إعدادات خاصة بكل نوع =====
            switch (type)
            {
                case 0: // تيك اواي / سفري
                    panel190.Visible = Program.Machine.ShowTikwayClient == true || Program.currentBranch.IsKidsArea == true;
                    pnlDeliveryService.Visible = true;
                    break;

                case 1: // دليفري / توصيل
                    panel190.Visible = true;
                    pnlDeliveryService.Visible = true;
                    pnlDeliveryService.Enabled = true;
                    txtDeliveryService.Enabled = true;

                    txtDeliveryService.Text = Program.currentBranch.ChargingCost?.ToString() ?? "0";

                    // التحقق من آخر فاتورة للعميل (تم تصحيح الـ Logic لأن Trim() بترجع Null ابداً)
                    if (!string.IsNullOrWhiteSpace(txtPhoneForDelivery.Text))
                    {
                        var client = uow.db.tbl_clients.FirstOrDefault(p => p.Is_Deleted != true && p.client_phone == txtPhoneForDelivery.Text.Trim());

                        // حماية من Null Reference Exception لو مفيش فواتير للعميل
                        if (client?.tbl_SaleBills.Any() == true)
                        {
                            txtDeliveryService.Text = client.tbl_SaleBills.LastOrDefault()?.ChargingCost?.ToString() ?? "0";
                        }
                    }
                    break;

                case 2: // صالة / محلي
                    panel190.Visible = true;
                    txtSalaServiceValues.Enabled = true;
                    txtsalaServicePercents.Enabled = true;
                    txtsalaServicePercents.Text = (Program.currentBranch.ServecePercent ?? 0).removeZeros().ToString();
                    break;

                case 3: // أون كار
                    panel190.Visible = true;
                    pnlDeliveryService.Visible = true;
                    break;
            }

            setCounts();
        }


        public void ChooseCategory(string CategoryId)
        {
            var company = uow.db.tbl_Company.FirstOrDefault();
            if (company != null && CategoryId == company.DefaultCategoryId)
            {
                using (var frm = new frmOffers())
                {
                    frm.ShowDialog();
                }
                return;
            }
            showItems();
            LoadItems(CategoryId);
            txtBarcode.Focus();
        }

        private void setCounts()
        {
            var counts = billBusiness.GetCount(
                Program.currentBranch.Id,
                Program.Session_Id,
                type,
                DateTime.Now, // غيّرها إلى التاريخ المطلوب (مثل DateTime.Now أو تاريخ الجلسة)
                Program.currentBranch.CountIsSessionNotTimes ?? false,
                Program.Machine.UseBillTypeInDailyCounts ?? false,
                isRefund);

            txtCount.Text = counts.count.ToString();
            txtCountPerSession.Text = counts.sessionCount.ToString();
        }

        public void LoadCategories(int? menuId = null)
        {
            #region clear panel from tables
            var panels = panelCategoriesList.Controls.OfType<CustomControls.CustomCategorySaleBillPanel>().Where(p => p.Visible != false).ToList();

            panelCategoriesList.Visible = false;

            var Newpanels = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().Where(p => p.Visible != false).ToList();

            flowLayoutPanel1.Visible = false;


            foreach (Control item in panels)
            {
                panelCategoriesList.Controls.Remove(item);
            }

            foreach (Control item in Newpanels)
            {
                flowLayoutPanel1.Controls.Remove(item);
            }
            #endregion

            #region get all tables for selected Sala

            string MainCatID = uow.db.tbl_Company.FirstOrDefault()?.DefaultCategoryId;

            // 2. تحضير الفلتر لاستثناء MainCatID من الاستعلام الأصلي
            string filter = "";
            if (!string.IsNullOrEmpty(MainCatID))
                filter = $" and Id<>'{MainCatID}'";

            // 3. تنفيذ الاستعلام
            string query = menuId != null ? $@"
    SELECT Id, category_no, category_name, ImagePath, IsDeleted, isVisable, branch_id
    FROM tbl_categories
    WHERE (IsDeleted <> 1 {filter}) AND (isVisable IS NULL OR isVisable = 1) 
          AND (Is_Additions IS NULL OR Is_Additions = 0) AND (MenuId = {menuId})
    ORDER BY category_no"
            :
            $@"
    SELECT Id, category_no, category_name, ImagePath, IsDeleted, isVisable, branch_id
    FROM tbl_categories
    WHERE (IsDeleted <> 1 {filter}) AND (isVisable IS NULL OR isVisable = 1) 
          AND (Is_Additions IS NULL OR Is_Additions = 0)
    ORDER BY category_no";

            var dtcategories = ImportantFunctions.GetDataTable(query);

            // 4. إضافة MainCat كأول صف في الجدول
            if (!string.IsNullOrEmpty(MainCatID))
            {
                // جلب بيانات MainCat من قاعدة البيانات
                string mainCatQuery = $"SELECT Id, category_no, category_name, ImagePath, IsDeleted, isVisable, branch_id FROM tbl_categories WHERE Id = '{MainCatID}'";
                var dtMainCat = ImportantFunctions.GetDataTable(mainCatQuery);

                if (dtMainCat.Rows.Count > 0)
                {
                    // إنشاء صف جديد بناءً على نفس هيكل dtcategories
                    DataRow newRow = dtcategories.NewRow();
                    newRow.ItemArray = dtMainCat.Rows[0].ItemArray;

                    // إدراجه في أول الجدول
                    dtcategories.Rows.InsertAt(newRow, 0);
                }
            }

            #endregion

            #region create panels for Items
            var pnlItems = panelCategoriesList.Controls.OfType<CustomControls.CustomCategorySaleBillPanel>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Category")).FirstOrDefault();

            var NewpnlItems = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Category")).FirstOrDefault();

            int index = 0;

            foreach (DataRow item in dtcategories.Rows)
            {
                var lbls = panelCategoriesList.Controls.OfType<CustomControls.CustomCategorySaleBillPanel>().Take(dtcategories.Rows.Count).ToList();

                var Newlbls = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().Take(dtcategories.Rows.Count).ToList();

                CustomControls.CustomCategorySaleBillPanel mainPanel = new CustomControls.CustomCategorySaleBillPanel()
                {
                    Size = pnlItems.Size,
                    Font = pnlItems.Font,
                    ImageSizeMode = PictureBoxSizeMode.Zoom,
                    Cursor = pnlItems.Cursor,
                    BorderStyle = pnlItems.BorderStyle,
                    BackgroundImage = pnlItems.BackgroundImage,
                    //BackColor = bill != null ? Color.Orange : pnlTable.BackColor,
                    Visible = true,

                    Name = "category_" + item["Id"].ToString(),
                    Tag = "Category",
                    Title = item["category_name"].ToString(),
                    ImagePath = item["ImagePath"].ToString() == null ? "" : imagePath + item["ImagePath"].ToString(),
                    HavePicture = Program.Machine.ShowCategoryImage == true,
                    UseBigSize = Program.Machine.ProductBigPicture == true,
                };

                GunaElipsePanel NewmainPanel = new GunaElipsePanel()
                {
                    Size = NewpnlItems.Size,
                    Font = NewpnlItems.Font,
                    Tag = "Category",
                    Cursor = NewpnlItems.Cursor,
                    BorderStyle = NewpnlItems.BorderStyle,
                    BackgroundImage = NewpnlItems.BackgroundImage,
                    //BackColor = bill != null ? Color.Orange : pnlTable.BackColor,
                    Visible = true,
                    Name = "category_" + item["Id"].ToString(),
                    Text = item["category_name"].ToString(),
                };

                var NewlblitemName = NewpnlItems.Controls.OfType<GunaButton>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("CategoryName")).FirstOrDefault();

                var lblindex = lbls[index];
                var Newlblindex = Newlbls[index];

                GunaButton NewlblItemNameNew = new GunaButton()
                {
                    BaseColor = NewlblitemName.BaseColor,
                    Radius = NewlblitemName.Radius,
                    Image = NewlblitemName.Image,
                    BorderSize = NewlblitemName.BorderSize,
                    Dock = NewlblitemName.Dock,
                    Font = NewlblitemName.Font,
                    TextAlign = NewlblitemName.TextAlign,
                    Tag = NewlblitemName.Tag,
                    ForeColor = NewlblitemName.ForeColor,
                    //BackColor =/* index % 2 == 0 ?*/ /*lblitemName.BackColor *//*: SystemColors.Info*/SystemColors.Info,
                    Text = item["category_name"].ToString(),
                    Name = "lbl_" + item["Id"].ToString(),
                    Size = NewlblitemName.Size,
                    ImageSize = NewlblitemName.Size,
                    OnHoverBaseColor = NewlblitemName.OnHoverBaseColor,
                    OnHoverForeColor = NewlblitemName.OnHoverForeColor
                };

                #endregion
                foreach (Control c in mainPanel.Controls)
                {
                    foreach (Control cc in c.Controls)
                    {
                        cc.Click += pictureBox1_Click;
                    }
                }

                NewlblItemNameNew.Click += pictureBox66_Click;

                NewmainPanel.Controls.Add(NewlblItemNameNew);

                panelCategoriesList.Controls.Add(mainPanel);

                flowLayoutPanel1.Controls.Add(NewmainPanel);

                index++;
            }

            panelCategoriesList.Visible = true;
            flowLayoutPanel1.Visible = true;
        }


        //public void getForAdminEditting()
        //{
        //    var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == AdminEditBillId);
        //    if (bill != null)
        //    {
        //        oldBillSessionId = bill.Session_Id;
        //        oldBillIsDone = bill.IsDone;
        //        if (bill.type == "تيك اواي")
        //        {
        //            type = 0;
        //            ChooseType();

        //            txtPhoneTakeAwayClient.Text = bill.Client_Phone ?? "";
        //            txtClientNameTakeAway.Text = bill.Client_Name ?? "";
        //        }
        //        if (bill.type == "دليفري")
        //        {
        //            type = 1;
        //            ChooseType();
        //            txtClientNameForDelivery.Text = bill.Client_Name ?? "";
        //            txtPhoneForDelivery.Text = bill.Client_Phone ?? "";
        //            richTextBox1.Text = bill.Client_Address ?? "";
        //            cmbDeliveryArea.SelectedValue = bill.DeliveryAreaCostId ?? "";
        //        }
        //        if (bill.type == "صالة")
        //        {
        //            type = 2;
        //            ChooseType();
        //            cmbCaptin.SelectedValue = bill.SalaCaptinId;

        //            cmbTableCategories.SelectedValue = bill.tbl_Tables.TableCategoryId;
        //            cmbTable.SelectedValue = bill.TableId;
        //        }
        //        dateTimePicker1.Value = bill.Date;
        //        dgDetails.Rows.Clear();
        //        cmbStores.SelectedValue = uow.db.tbl_stock_permissions.FirstOrDefault(p => p.ConstraintRowId == bill.Id && p.IsDeleted != true)?.store_id;
        //        int No = 1;

        //        foreach (tbl_sale_bill_transactions tx in bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId == null).OrderBy(p => p.No))
        //        {
        //            bool isProduct = tx.Product_Id != null;

        //            decimal unitPrice = tx.UnitPrice ?? 0;
        //            decimal quantity = tx.Quantity ?? 1;
        //            decimal discountPer = tx.DiscountPercent ?? 0;
        //            decimal discountVal = tx.DiscountValue ?? 0;
        //            decimal totalBeforeDiscount = quantity * unitPrice;
        //            decimal totalAfterDiscount = totalBeforeDiscount - discountVal;

        //            // احسب الضريبة
        //            decimal vatPercent = decimal.TryParse(txtVatPercents.Text, out decimal v) ? v : 0;
        //            decimal priceAfterVat = unitPrice * (1 + vatPercent / 100);
        //            decimal totalAfterVat = totalAfterDiscount * (1 + vatPercent / 100);

        //            dgDetails.Rows.Add(
        //                isProduct ? tx.Product_Id : tx.ComponentId,                // 0: Item ID
        //                isProduct ? tx.tbl_product.Name : tx.tbl_component.Name,  // 1: Name
        //                quantity.ToString("G29"),                                 // 2: Quantity
        //                null,                                                     // 3: Unit ComboBox placeholder
        //                unitPrice.ToString("G29"),                                // 4: Unit Price
        //                                                                          // 5: Price after VAT
        //                totalBeforeDiscount.ToString("G29"),                      // 6: Total before discount
        //                discountPer.ToString("G29"),                               // 7: Discount %
        //                discountVal.ToString("G29"),                               // 8: Discount value
        //                totalAfterDiscount.ToString("G29"),
        //                  priceAfterVat.ToString("G29"),      // 9: Total after discount (before VAT)
        //                totalAfterVat.ToString("G29"),                             // 10: Total after VAT
        //                isProduct,                                                 // 11: Is Product
        //                tx.Notes ?? "",                                            // 12: Notes
        //                null,                                                      // 13: Extra column
        //                No,                                                        // 14: No
        //                tx.Id                                                      // 15: Transaction Id
        //            );

        //            No++;

        //            // ربط قائمة الوحدات بالـ ComboBox
        //            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
        //            var unitsIDList = uow.db.tbl_units
        //                .Where(p => p.Id == tx.UnitId
        //                            || p.ParentUnitId == tx.UnitId
        //                            || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null)
        //                            || p.Id == tx.tbl_units.ParentUnitId)
        //                .Distinct()
        //                .ToList();

        //            cmb.DataSource = unitsIDList;
        //            cmb.DisplayMember = "Name";
        //            cmb.ValueMember = "Id";
        //            cmb.Value = tx.UnitId;
        //        }

        //        foreach (tbl_sale_bill_transactions tx in bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId != null).OrderBy(p => p.No))
        //        {
        //            var mainTrx = uow.db.tbl_sale_bill_transactions.FirstOrDefault(p => p.Id == tx.RelatedTransactionId);
        //            int itemRowNo = Convert.ToInt32(dgDetails.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[dgvtTransactionId.Name].Value.ToString() == mainTrx.Id)?.Cells[dgvtRowCount.Name].Value);
        //            AdditionsList.Add(new trxAdditions
        //            {
        //                AdditionProductId = tx.Product_Id,
        //                AdditionProductName = tx.Name,
        //                Id = tx.Id,
        //                unitId = tx.UnitId,
        //                quantity = tx.Quantity,
        //                totalPrice = tx.TotalPrice,
        //                transactionId = tx.RelatedTransactionId,
        //                transactionLineNo = mainTrx.No,
        //                unitPrice = tx.UnitPrice,
        //                transactionProductId = mainTrx.Product_Id,
        //                transactionProductName = mainTrx.Name,
        //                ItemRowNo = itemRowNo
        //            });

        //        }
        //        decimal BillTotal = 0;
        //        decimal ItemsTotal = 0;
        //        foreach (DataGridViewRow row in dgDetails.Rows)
        //        {
        //            decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
        //            ItemsTotal += total.removeZeros();
        //        }

        //        lblItemsTotal.Text = (ItemsTotal).removeZeros().ToString();
        //        decimal AdditionsTotal = 0;

        //        foreach (var item in AdditionsList)
        //        {
        //            AdditionsTotal += item.totalPrice.Value;
        //        }

        //        txtCount.Text = bill.Count.ToString();
        //        txtCountPerSession.Text = bill.CountPerSession.ToString();
        //        dateTimePicker1.Value = bill.Date;
        //        cmbStores.SelectedValue = uow.db.tbl_stock_permissions.FirstOrDefault(p => p.ConstraintRowId == bill.Id && p.ConstraintTypeId == 2).store_id;
        //        lblAdditionsTotal.Text = (AdditionsTotal).removeZeros().ToString();

        //        BillTotal = ItemsTotal + AdditionsTotal;
        //        txtTotal.Text = BillTotal.ToString();
        //        txtDiscountPercentages.Text = bill.DiscountPercent.Value.removeZeros().ToString();
        //        txtDiscountValues.Text = bill.DiscountValue.Value.removeZeros().ToString();
        //        try
        //        {
        //            if (bill.Service != 0)
        //            {
        //                txtsalaServicePercents.Text = ((100 * bill.Service / bill.TotalAfterDiscount).Value).removeZeros().ToString();
        //            }
        //            else
        //            {
        //                txtsalaServicePercents.Text = "0";
        //            }

        //        }
        //        catch { }

        //        if (bill.IsCashVisa ?? false)
        //        {
        //            rbVisaCash.Checked = true;
        //        }
        //        else if (bill.IsVisa ?? false)
        //        {
        //            rdbVisa.Checked = true;
        //        }
        //        else
        //        {
        //            rdbCash.Checked = true;
        //        }

        //        if (bill.paymentTypeId == 2)
        //        {
        //            rdpAagel.Checked = true;
        //        }

        //        txtSalaServiceValues.Text = (bill.Service ?? 0).removeZeros().ToString();
        //        txtVatPercents.Text = (bill.VatPercent ?? 0).removeZeros().ToString();
        //        txtVatValues.Text = (bill.VatValue ?? 0).removeZeros().ToString();
        //        txtDeliveryService.Text = bill.ChargingCost.Value.removeZeros().ToString();
        //        txtFinals.Text = bill.FinalValue.Value.removeZeros().ToString();
        //        txtPaids.Text = bill.Bill_Paid.Value.removeZeros().ToString();
        //        txtRest.Text = bill.Bill_Rest.Value.removeZeros().ToString();

        //    }
        //}


        /// <summary>
        /// دالة موحدة لحساب أسعار الصنف (الإجمالي، الخصم، الضريبة) لتجنب تكرار الكود
        /// </summary>
        private (decimal total, decimal disVal, decimal totalAfterDis, decimal priceAfterVat, decimal totalAfterVat) CalcPricing(decimal unitPrice, decimal quantity, decimal discountPercent, decimal vatPercent)
        {
            decimal total = (quantity * unitPrice).removeZeros();
            decimal disVal = (total * discountPercent / 100).removeZeros();
            decimal totalAfterDis = (total - disVal).removeZeros();
            decimal priceAfterVat = RoundCashier((unitPrice * (1 + vatPercent / 100))).removeZeros();
            decimal totalAfterVat = RoundCashier((totalAfterDis * (1 + vatPercent / 100))).removeZeros();

            return (total, disVal, totalAfterDis, priceAfterVat, totalAfterVat);
        }

        public async void ChooseItem(string itemId, bool? isParent = false, string RelatedId = null, bool? ZeroPrice = false)
        {
            try
            {
                bool isAddition = false;

                #region Handle Parent
                if (isParent == true)
                {
                    itemIdChoozen = null;
                    using (frmChooseSize f = new frmChooseSize(itemId))
                    {
                        f.ShowDialog();
                    }

                    if (itemIdChoozen == null) return;

                    itemId = itemIdChoozen;
                    itemIdChoozen = null;
                }
                #endregion

                #region Check Store Balance
                if (Program.Machine?.SaleByStoreBalance == true)
                {
                    string storeId = cmbStores.SelectedValue.ToString();
                    decimal existingQtyInGrid = 0;

                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        if (row.Cells[0].Value?.ToString() == itemId)
                            existingQtyInGrid += Convert.ToDecimal(row.Cells[2].Value ?? 0);
                    }

                    decimal totalRequestedQty = existingQtyInGrid + 1;
                    int stockTypeIndex = d.GetStockTypeIndex(itemId, uow.SysK);

                    if (stockTypeIndex == 0) // صنف عادي
                    {
                        var stockInfo = await d.GetItemStockInfoAsync(itemId, storeId, null);
                        decimal productBalance = stockInfo?.Balance ?? 0;

                        if (productBalance < totalRequestedQty)
                        {
                            XtraMessageBox.Show(string.Format(Messages.InsufficientStockBalance, productBalance, totalRequestedQty, Environment.NewLine), Messages.StockShortage, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    else if (stockTypeIndex == 1) // صنف مركب
                    {
                        System.Data.DataTable dtComponents = d.GetProductComponents(itemId, uow.SysK);
                        if (dtComponents == null || dtComponents.Rows.Count == 0)
                        {
                            XtraMessageBox.Show(Messages.CompositeItemNoComponents, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        foreach (System.Data.DataRow rowComp in dtComponents.Rows)
                        {
                            string compId = rowComp["Component_Id"].ToString();
                            decimal compQtyPerItem = Convert.ToDecimal(rowComp["Quantity"]);
                            decimal requiredCompQty = compQtyPerItem * totalRequestedQty;

                            var compStockInfo = await d.GetComponentStockInfoAsync(compId, storeId, null);
                            decimal componentBalance = compStockInfo?.Balance ?? 0;

                            if (componentBalance < requiredCompQty)
                            {
                                XtraMessageBox.Show(string.Format(Messages.ComponentShortageDetails, d.GetComponentName(compId, uow.SysK), componentBalance, requiredCompQty, Environment.NewLine), Messages.ComponentsShortage, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }
                }
                #endregion

                var pr = uow.db.tbl_product.FirstOrDefault(p => p.Id == itemId);
                if (pr == null) return;

                // قراءة نسبة الخصم والضريبة مرة واحدة
                decimal disPer = decimal.Parse(txtDiscountPercentages.Text);
                decimal vatPer = decimal.TryParse(txtVatPercents.Text, out decimal v) ? v : 0;

                if (pr.tbl_categories.DiscountPer != null && pr.tbl_categories.DiscountPer != 0 && disPer == 0)
                    disPer = pr.tbl_categories.DiscountPer.Value;

                isAddition = uow.db.ProductAdditions.Any(p => p.IsDeleted != true && p.ProductId == itemId) || pr.tbl_categories.Is_Additions == true;

                #region Handle Non-Addition Items
                if (!isAddition)
                {
                    isAdding = true;
                    bool Exist = false;
                    int index = -1;

                    if (Program.currentBranch.UseSameProductMultiTimsInSaleBill != true)
                    {
                        foreach (DataGridViewRow row in dgDetails.Rows)
                        {
                            if (row.Cells[0].Value?.ToString() == itemId && row.Cells[dgvtRelatedColumn.Name].Value == null)
                            {
                                Exist = true;
                                index = row.Index;
                                break;
                            }
                        }
                    }

                    if (!Exist)
                    {
                        string notes = "";
                        if (pr.SpicyNormalPopUp == true)
                        {
                            using (FrmChooseSpicyNormal f = new FrmChooseSpicyNormal(itemId)) { f.ShowDialog(); }
                            notes = normal != null ? string.Format(Messages.PiecesNotes, normal, spicy) : "";
                        }

                        // استخدام الدالة الموحدة للحساب
                        var calc = ZeroPrice == true ? CalcPricing(0, 1, 0, vatPer) : CalcPricing(pr.PriceList, 1, disPer, vatPer);

                        dgDetails.Rows.Add(
                            itemId, pr.Name, 1, null,
                            ZeroPrice == true ? 0 : pr.PriceList,
                            calc.total, disPer, calc.disVal.ToString("G29"), calc.totalAfterDis.ToString("G29"),
                            calc.priceAfterVat, calc.totalAfterVat.ToString("G29"),
                            true, notes, null, dgDetails.RowCount + 1, null,
                            RelatedId != null ? "📌" : null, RelatedId
                        );

                        BindUnitsToLastRow(pr);
                        if (pr.tbl_units.Name == "ساعة") CalcTime = true;
                    }
                    else if (index != -1)
                    {
                        decimal qu = 1 + Convert.ToDecimal(dgDetails.Rows[index].Cells[2].Value);
                        var calc = CalcPricing(Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value), qu, disPer, vatPer);

                        dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                        dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = calc.total;
                        dgDetails.Rows[index].Cells[dgvtDisVal.Name].Value = calc.disVal.ToString("G29");
                        dgDetails.Rows[index].Cells[dgvtTotalAfterDiscount.Name].Value = calc.totalAfterDis;
                        dgDetails.Rows[index].Cells[dgvtPriceAfterVat.Name].Value = calc.priceAfterVat;
                        dgDetails.Rows[index].Cells[dgvtTotalAfterVat.Name].Value = calc.totalAfterVat;
                        dgDetails.CurrentCell = dgDetails.Rows[index].Cells[dgvtQ.Name];

                        string unitId = dgDetails.Rows[index].Cells[cmbUnitId.Name].Value.ToString();
                        updatePriceBasedOnSegment(dgDetails, pr.Id, pr.UnitId, unitId, qu, index, pr.PriceList);
                        calculateDiscountFromDataGridView();
                        getBillTotal();
                    }
                    isAdding = false;
                }
                #endregion

                #region Handle Addition Items
                else
                {
                    decimal disVal = (disPer * pr.PriceList / 100).removeZeros();

                    if (pr.tbl_categories.Is_Additions == true)
                    {
                        if (dgDetails.CurrentRow == null)
                        {
                            XtraMessageBox.Show(Messages.SelectItemToAddTo);
                            return;
                        }

                        var currentAdd = AdditionsList.FirstOrDefault(p => p.AdditionProductId == itemId && p.transactionProductId == dgDetails.CurrentRow.Cells[0].Value.ToString() && p.ItemRowNo == Convert.ToInt32(dgDetails.CurrentRow.Cells["dgvtRowCount"].Value));

                        if (currentAdd == null)
                        {
                            AdditionsList.Add(new trxAdditions()
                            {
                                AdditionProductId = itemId,
                                AdditionProductName = pr.Name,
                                Id = Guid.NewGuid().ToString(),
                                quantity = 1,
                                totalPrice = pr.PriceList,
                                unitPrice = pr.PriceList,
                                unitId = pr.UnitId,
                                transactionLineNo = dgDetails.CurrentRow.Index,
                                transactionProductId = dgDetails.CurrentRow.Cells[0].Value.ToString(),
                                transactionProductName = dgDetails.CurrentRow.Cells[1].Value.ToString(),
                                ItemRowNo = Convert.ToInt32(dgDetails.CurrentRow.Cells[dgvtRowCount.Name].Value),
                                transactionId = dgDetails.CurrentRow.Cells[dgvtTransactionId.Name].Value?.ToString(),
                                discountPer = disPer,
                                discountVal = disVal,
                            });
                        }
                        else
                        {
                            currentAdd.quantity += 1;
                            currentAdd.totalPrice = currentAdd.quantity * currentAdd.unitPrice;
                        }
                        getBillTotal();
                    }
                    else
                    {
                        itemIdChoozen = null;
                        using (FrmChooseAdditions f = new FrmChooseAdditions(itemId)) { f.ShowDialog(); }

                        if (AdditionsId == null) return;

                        bool? ExitsAdd = null;
                        int index = -1;

                        foreach (DataGridViewRow item in dgDetails.Rows)
                        {
                            if (item.Cells[0].Value != null && Program.currentBranch.UseSameProductMultiTimsInSaleBill != true)
                            {
                                if (item.Cells[0].Value.ToString() == itemId)
                                {
                                    int itemno = Convert.ToInt32(item.Cells[dgvtRowCount.Name].Value);
                                    var adds = AdditionsList.Where(x => x.ItemRowNo == itemno).Select(x => x.AdditionProductId).ToList();
                                    if (new HashSet<string>(adds).SetEquals(AdditionsId))
                                    {
                                        ExitsAdd = true;
                                        index = item.Index;
                                        break;
                                    }
                                }
                            }
                        }

                        if (ExitsAdd != true)
                        {
                            var calc = CalcPricing(pr.PriceList, 1, disPer, vatPer);
                            int no = dgDetails.RowCount + 1;

                            dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, calc.total, disPer, calc.disVal.ToString("G29"), calc.totalAfterDis.ToString("G29"), calc.priceAfterVat, calc.totalAfterVat.ToString("G29"), true, "", null, no);

                            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                            cmb.DataSource = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                            cmb.DisplayMember = "Name"; cmb.ValueMember = "Id"; cmb.Value = pr.UnitId;

                            dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
                            if (pr.tbl_units.Name == "ساعة") CalcTime = true;

                            foreach (var item in AdditionsId)
                            {
                                var add_ = uow.db.tbl_product.FirstOrDefault(p => p.Id == item);
                                AdditionsList.Add(new trxAdditions()
                                {
                                    AdditionProductId = add_.Id,
                                    AdditionProductName = add_.Name,
                                    Id = Guid.NewGuid().ToString(),
                                    quantity = 1,
                                    totalPrice = add_.PriceList,
                                    unitPrice = add_.PriceList,
                                    unitId = add_.UnitId,
                                    transactionLineNo = dgDetails.CurrentRow.Index,
                                    transactionProductId = dgDetails.CurrentRow.Cells[0].Value.ToString(),
                                    transactionProductName = dgDetails.CurrentRow.Cells[1].Value.ToString(),
                                    ItemRowNo = no,
                                    discountPer = disPer,
                                    discountVal = disVal,
                                });
                            }
                            AdditionsId = null;
                            getBillTotal();
                        }
                        else if (index != -1)
                        {
                            decimal qu = 1 + Convert.ToDecimal(dgDetails.Rows[index].Cells[2].Value);
                            var calc = CalcPricing(Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value), qu, disPer, vatPer);

                            dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                            dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = calc.total.ToString("G29");
                            dgDetails.Rows[index].Cells[dgvtDisVal.Name].Value = calc.disVal.ToString("G29");
                            dgDetails.Rows[index].Cells[dgvtTotalAfterDiscount.Name].Value = calc.totalAfterDis.ToString("G29");
                            dgDetails.Rows[index].Cells[dgvtPriceAfterVat.Name].Value = calc.priceAfterVat.ToString("G29");
                            dgDetails.Rows[index].Cells[dgvtTotalAfterVat.Name].Value = calc.totalAfterVat.ToString("G29");
                        }
                    }
                }

                getBillTotal();
                #endregion
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.UnexpectedError, ex.Message), Messages.OperationalError, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async void ChooseComponent(string Id)
        {
            try
            {
                #region Check Component Store Balance
                if (Program.Machine?.SaleByStoreBalance == true)
                {
                    string storeId = cmbStores.SelectedValue.ToString();
                    decimal existingQtyInGrid = 0;
                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        if (row.Cells[0].Value?.ToString() == Id)
                            existingQtyInGrid += Convert.ToDecimal(row.Cells[2].Value ?? 0);
                    }

                    decimal totalRequestedQty = existingQtyInGrid + 1;
                    var stockInfo = await d.GetComponentStockInfoAsync(Id, storeId, null);
                    decimal balance = stockInfo?.Balance ?? 0;

                    if (balance < totalRequestedQty)
                    {
                        XtraMessageBox.Show(string.Format(Messages.InsufficientComponentStockGeneric, balance, totalRequestedQty, Environment.NewLine), Messages.StockShortage, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                #endregion

                var pr = uow.db.tbl_component.FirstOrDefault(p => p.Id == Id);
                if (pr == null) return;

                isAdding = true;
                bool Exist = false;
                int index = -1;

                foreach (DataGridViewRow item in dgDetails.Rows)
                {
                    if (item.Cells[0].Value?.ToString() == Id)
                    {
                        Exist = true;
                        index = item.Index;
                        break;
                    }
                }

                decimal disPer = decimal.Parse(txtDiscountPercentages.Text);
                decimal vatPer = decimal.TryParse(txtVatPercents.Text, out decimal v) ? v : 0;

                if (!Exist)
                {
                    var calc = CalcPricing(pr.Price.Value, 1, disPer, vatPer);

                    dgDetails.SuspendLayout();
                    dgDetails.Rows.Add(Id, pr.Name, 1, null, pr.Price, calc.total, disPer, calc.disVal.ToString("G29"), calc.totalAfterDis.ToString("G29"), calc.priceAfterVat, calc.totalAfterVat, false, "", null, dgDetails.Rows.Count + 1);
                    dgDetails.ResumeLayout();

                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    cmb.DataSource = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                    cmb.DisplayMember = "Name"; cmb.ValueMember = "Id"; cmb.Value = pr.UnitId;

                    getBillTotal();
                }
                else if (index != -1)
                {
                    decimal qu = 1 + Convert.ToDecimal(dgDetails.Rows[index].Cells[2].Value);
                    var calc = CalcPricing(Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value), qu, disPer, vatPer);

                    dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = calc.total.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtDisVal.Name].Value = calc.disVal.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtTotalAfterDiscount.Name].Value = calc.totalAfterDis.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtPriceAfterVat.Name].Value = calc.priceAfterVat.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtTotalAfterVat.Name].Value = calc.totalAfterVat.ToString("G29");

                    getBillTotal();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isAdding = false;
                txtBarcode.Focus();
            }
        }

        public void LoadComponents()
        {
            PanelItemsMaster.SuspendLayout();
            PanelItemsMaster.Controls.Clear();
            PanelItemsMaster.Visible = false;

            IQueryable<tbl_component> components = uow.db.tbl_component.Where(p => p.IsDeleted != true);

            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                var names = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in names)
                {
                    string keyword = item;
                    components = components.Where(p => p.Name.Contains(keyword));
                }
            }

            var ItemsX = components.OrderBy(p => p.No).Take(2000)
                .Select(x => new { x.Id, x.No, x.Name, x.Price, x.ImagePath })
                .ToList();

            if (ItemsX.Count == 0)
            {
                PanelItemsMaster.ResumeLayout();
                showItems();
                return;
            }

            bool showPicture = Program.Machine.ShowProductPicture == true;
            bool bigPicture = Program.Machine.ProductBigPicture == true;
            string baseImagePath = imagePath;

            var itemPnls = new CustomControls.CustomSaleBillPanel[ItemsX.Count];
            for (int i = 0; i < ItemsX.Count; i++)
            {
                var item = ItemsX[i];
                var pnlItem = new CustomControls.CustomSaleBillPanel
                {
                    Name = item.Id,
                    AccessibleName = item.Id,
                    Tag = "Component",
                    Title = item.Name,
                    Price = item.Price.ToString(),
                    ImagePath = baseImagePath + item.ImagePath,
                    HavePicture = showPicture,
                    UseBigSize = bigPicture
                };

                BindClickEventRecursive(pnlItem, pictureBox83_Click); // استخدام الدالة الموحدة
                itemPnls[i] = pnlItem;
            }

            PanelItemsMaster.Controls.AddRange(itemPnls);
            PanelItemsMaster.ResumeLayout();
            showItems();
        }

        public void LoadItems(string categoryId = null)
        {
            PanelItemsMaster.SuspendLayout();
            PanelItemsMaster.Controls.Clear();
            PanelItemsMaster.Visible = false;

            IQueryable<tbl_product> products = uow.db.tbl_product
                .Where(p => p.Deleted != true && p.IsNotVisible != true && p.tbl_categories.isVisable != false);

            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(categoryId))
            {
                if (!string.IsNullOrEmpty(searchText))
                {
                    var names = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string keyword in names)
                        products = products.Where(p => p.Name.Contains(keyword) || p.Barcode == keyword);
                }
            }
            else
            {
                products = products.Where(p => p.Category_Id == categoryId);
            }

            var haveParentItemsIds = uow.db.tbl_product
                .Where(p => p.parent_Id != null && p.Deleted != true && (categoryId == null || p.Category_Id == categoryId))
                .Select(p => p.Id).ToHashSet();

            decimal vatPercent = decimal.TryParse(txtVatPercents.Text, out decimal v) ? v : 0;

            var ItemsX = products.OrderBy(p => p.No).Take(2000)
                .Select(x => new { x.Id, x.No, x.Name, x.ImagePath, x.PriceList, x.parent_Id, ParentName = x.tbl_products_parents.Name })
                .AsNoTracking().ToList();

            if (ItemsX.Count == 0)
            {
                PanelItemsMaster.ResumeLayout();
                showItems();
                return;
            }

            bool showPicture = Program.Machine.ShowProductPicture == true;
            bool bigPicture = Program.Machine.ProductBigPicture == true;
            string baseImagePath = imagePath;
            var parentChoosenlst = new HashSet<string>();
            var itemPnls = new CustomControls.CustomSaleBillPanel[ItemsX.Count];
            int index = 0;

            foreach (var item in ItemsX)
            {
                bool isParentItem = haveParentItemsIds.Contains(item.Id);

                if (isParentItem)
                {
                    if (parentChoosenlst.Contains(item.parent_Id)) continue;
                    parentChoosenlst.Add(item.parent_Id);
                }

                var pnlItem = new CustomControls.CustomSaleBillPanel
                {
                    Name = item.parent_Id ?? item.Id,
                    AccessibleName = item.Id,
                    AccessibleDescription = item.parent_Id == null ? "" : "P",
                    Tag = "Item",
                    Title = item.parent_Id == null ? item.Name : item.ParentName,
                    Price = item.parent_Id == null ? (locale == "مصري" ? item.PriceList.removeZerosToStr() : RoundCashier(item.PriceList * (1 + vatPercent / 100m)).removeZerosToStr()) : "",
                    ShowPrice = item.parent_Id == null,
                    ImagePath = string.IsNullOrEmpty(item.ImagePath) ? "" : baseImagePath + item.ImagePath,
                    HavePicture = showPicture,
                    UseBigSize = bigPicture
                };

                BindClickEventRecursive(pnlItem, pictureBox83_Click); // استخدام الدالة الموحدة
                itemPnls[index++] = pnlItem;
            }

            if (index > 0)
                PanelItemsMaster.Controls.AddRange(itemPnls.Take(index).ToArray());

            PanelItemsMaster.ResumeLayout();
            showItems();
        }

        private void BindClickEventRecursive(Control control, EventHandler handler)
        {
            control.Click += handler;
            foreach (Control child in control.Controls)
                BindClickEventRecursive(child, handler);
        }

        public void reset()
        {
            // وقف تحديث الواجهة أثناء مسح الفاتورة لمنع الوميض
            this.SuspendLayout();
            if (dgDetails != null) dgDetails.SuspendLayout();

            safes = new List<BillSafesDTO>();
            dateTimePicker1.Value = DateTime.Now;
            cmbDeliveryArea.Enabled = true;
            txtPersonCount.Text = "1";
            txtBillNote.Text = txtNotes.Text = "";
            FailBillId = null;
            currentBillEmenuId = null;
            _TempBillId = null;
            CalcTime = false;
            isFirstChange = true;

            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id && p.IsDeleted != true);

            if (branch?.IsSaleCash == true) rdbNakdy.Checked = true;
            else rdpAagel.Checked = true;

            if (branch?.IsCountPerSession == true && isRefund != true)
            {
                txtCountPerSession.Visible = true;
                txtCount.Visible = false;
            }
            else
            {
                txtCountPerSession.Visible = false;
                txtCount.Visible = true;
            }

            gBVisa.Visible = Program.currentBranch.ShowVisaPayment == true;

            try
            {
                if (type == 2)
                {
                    var availableTable = uow.db.Database.SqlQuery<TableDto>(@"
                SELECT TOP 1 t.*
                FROM tbl_Tables AS t
                WHERE NOT EXISTS (
                    SELECT 1 FROM tbl_SaleBills AS p
                    WHERE (p.IsDeleted <> 1 OR p.IsDeleted IS NULL)
                      AND (p.IsDone <> 1 OR p.IsDone IS NULL)
                      AND (p.is_refund <> 1 OR p.is_refund IS NULL)
                      AND p.TableId = t.Id
                ) AND (IsDeleted <> 1 OR IsDeleted IS NULL)
                ORDER BY t.No").FirstOrDefault();

                    if (availableTable != null) cmbTable.SelectedValue = availableTable.Id;
                }
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ بصمت بدلاً من ترك الـ Catch فارغاً
                System.IO.File.AppendAllText("log.txt", DateTime.Now.ToString() + " | Reset Table Error: " + ex.Message + "\n");
            }

            setCounts();
            rdbCash.Checked = true;

            if (dgDetails != null) dgDetails.Rows.Clear();

            cmbDeliveryArea.SelectedIndex = -1;
            txtClientNameForDelivery.Text = "";
            txtPhoneForDelivery.Text = "";
            txtPhoneTakeAwayClient.Text = "";
            txtClientNameTakeAway.Text = "";
            txtDeliveryService.Text = "0";
            txtDiscountValues.Text = "0";
            txtDiscountPercentages.Text = "0";
            txtVatValues.Text = "0";
            txtVatPercents.Text = "0";

            EntertainmentValue = 0; AfterDiscount = 0; AfterService = 0; AfterVat = 0; Final = 0;

            txtDiscountPercentages.Text = branch?.DiscountPercent?.ToString() ?? "0";
            if (type == 2) txtsalaServicePercents.Text = (branch?.ServecePercent ?? 0).removeZeros().ToString();

            txtVatPercents.Text = (branch?.VatPercent ?? 0).removeZeros().ToString();
            if (type == 1) txtDeliveryService.Text = branch?.ChargingCost?.ToString() ?? "0";

            richTextBox1.Text = "";
            foreach (TextBox item in panelTotals.Controls.OfType<TextBox>()) item.Text = "0";

            updateOrdersList();

            txtPaids.Text = "0";
            txtRest.Text = "0";

            isAdding = false;
            userHavePermission = false;
            currentBillId = null;
            AdminEditBillId = null;
            VisaPaid = null;
            cashPAid = null;
            btnOrder.Enabled = true;

            checkEdit();
            AdditionsList.Clear();

            dtpKidsAreaEndDate.Value = DateTime.Now;
            txtTotalHour.Text = "0";
            cbUseMoneySafe.Checked = false;

            if (Program.currentBranch.MustUseMoneySafeForTrx == true)
            {
                gBVisa.Visible = false;
                GBMoneySAfes.Visible = true;
                cmbMoneySafe.Enabled = false;
                rbVisaCash.Visible = false;
                cbUseMoneySafe.Enabled = false;
                cbUseMoneySafe.Checked = true;

                if (cmbMoneySafe.Items.Count > 0) cmbMoneySafe.SelectedIndex = 0;
                cmbMoneySafe.DropDownStyle = ComboBoxStyle.DropDownList;

                rdbCash.Checked = false;
                rdbMainSafe.Checked = true;
                rdbMainSafe_CheckedChanged(null, null);
            }
            else
            {
                if (Program.currentBranch.UseMoneySafeWhileSaleing == true)
                {
                    gBVisa.Visible = true;
                }
                else
                {
                    gBVisa.Visible = false;
                }
            }

            PAid = null;

            // استعادة تحديث الواجهة
            if (dgDetails != null) dgDetails.ResumeLayout();
            this.ResumeLayout();

            txtBarcode.Focus();
        }





        private void AttachClickHandlers(Control parent, EventHandler handler)
        {
            foreach (Control c in parent.Controls)
            {
                c.Click += handler;
                if (c.HasChildren)
                    AttachClickHandlers(c, handler);
            }
        }

        private string GetOrderTypeByLocale(string orderType, string locale)
        {
            if (locale == "سعودي")
            {
                if (orderType == "تيك اواي") return "سفري";
                if (orderType == "دليفري") return "توصيل";
                if (orderType == "صالة") return "محلي";
            }

            if (locale == "English")
            {
                if (orderType == "تيك اواي") return "Takeaway";
                if (orderType == "دليفري") return "Delivery";
                if (orderType == "صالة") return "Hall";
            }
            // مصري (افتراضي)
            return orderType;
        }

        private DialogResult ShowFinishConfirmationDialog(tbl_SaleBills bill, bool isPrint)
        {
            Form msgForm = new Form()
            {
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(420, 240),
                MaximizeBox = false,
                MinimizeBox = false,
                TopMost = true,
                Text = Messages.ConfirmFinishOrder,
                ShowInTaskbar = false,
                BackColor = Color.White
            };

            // السؤال العادي
            Label lblQuestion = new Label()
            {
                Text = isPrint ? Messages.ConfirmFinishOrderAndPrint : Messages.ConfirmFinishOrderSimple,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Cairo", 11, FontStyle.Regular)
            };

            // بيانات الأوردر بالخط العريض
            int? orderNum = Program.currentBranch.IsCountPerSession == true ? bill.CountPerSession : bill.Count;
            Label lblData = new Label()
            {
                Text = string.Format(Messages.OrderConfirmationDetails, orderNum, bill.type, bill.FinalValue, Environment.NewLine),
                Location = new Point(20, 55),
                AutoSize = true,
                Font = new Font("Cairo", 12, FontStyle.Bold), // الخط العريض هنا
                ForeColor = Color.DarkBlue
            };

            // أزرار نعم ولا
            Button btnYes = new Button() { Text = Messages.Yes, DialogResult = DialogResult.Yes, Width = 85, Height = 35, Location = new Point(210, 155), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.LightGreen };
            Button btnNo = new Button() { Text = Messages.No, DialogResult = DialogResult.No, Width = 85, Height = 35, Location = new Point(305, 155), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.LightCoral };

            msgForm.Controls.AddRange(new Control[] { lblQuestion, lblData, btnYes, btnNo });
            msgForm.AcceptButton = btnYes;
            msgForm.CancelButton = btnNo;

            return msgForm.ShowDialog();
        }


        // دالة لتحديث خزائن المعاملات المالية إذا لزم الأمر
        //void UpdateBillSafeTransactionsIfNeeded(tbl_SaleBills targetBill, List<ServerChangeDTO> serverChangesList)
        //{
        //    // جلب معاملات الخزينة للفاتورة (غير المحذوفة)
        //    var billSafeTrxs = uow.db.tbl_MoneySafeTrxs
        //        .Where(x => x.BillId == targetBill.Id && (x.IsDeleted == null || x.IsDeleted == false))
        //        .ToList();

        //    if (!billSafeTrxs.Any()) return;

        //    // جلب الخزينة الرئيسية للماكينة الحالية (اليوزر اللي بيعمل إنهاء)
        //    var currentMachine = uow.db.tbl_cashier_machines.FirstOrDefault(m => m.Id == Program.Machine.Id);
        //    if (currentMachine == null || string.IsNullOrEmpty(currentMachine.DefaultMainSafeId)) return;

        //    string currentMachineMainSafeId = currentMachine.DefaultMainSafeId;

        //    // جلب كل الماكينات اللي لهم معاملات في هذه الفاتورة (للتأكد فقط)
        //    var machineIds = billSafeTrxs.Select(x => x.CasherMachineId).Distinct().ToList();
        //    var machines = uow.db.tbl_cashier_machines.Where(m => machineIds.Contains(m.Id)).ToList();

        //    foreach (var trx in billSafeTrxs)
        //    {
        //        // 1. تجاهل إذا لم يكن هناك SafeId محدد
        //        if (string.IsNullOrEmpty(trx.SafeId)) continue;

        //        // 2. تجاهل إذا كانت المعاملة من نفس الماكينة الحالية - لا حاجة للتغيير
        //        if (trx.CasherMachineId == Program.Machine.Id) continue;

        //        // 3. جلب بيانات الماكينة الأصلية التي أنشأت المعاملة
        //        var originalMachine = machines.FirstOrDefault(m => m.Id == trx.CasherMachineId);
        //        if (originalMachine == null || string.IsNullOrEmpty(originalMachine.DefaultMainSafeId)) continue;

        //        // 4. التحقق الأساسي: هل الخزينة المسجلة في المعاملة هي الخزينة الرئيسية للماكينة الأصلية؟
        //        if (trx.SafeId == originalMachine.DefaultMainSafeId)
        //        {
        //            // نعم = الفاتورة كانت معمولة على خزينة الماكينة الأصلية
        //            // إذاً نغيرها لتكون خزينة الماكينة الحالية
        //            trx.SafeId = currentMachineMainSafeId;
        //            trx.CasherMachineId = Program.Machine.Id;
        //            trx.LastModifiedDate = DateTime.Now;
        //            trx.LastActionUserId = Program.CurrentUser.Id;

        //            // تسجيل التغيير للمزامنة مع السيرفر
        //            serverChangesList.Add(new ServerChangeDTO
        //            {
        //                connectionStr = uow.CS,
        //                action = ServerAction.Update,
        //                tableName = "tbl_MoneySafeTrxs",
        //                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
        //                machineId = uow.MachineId,
        //                synchronization = uow.sync,
        //                pos = uow.pos,
        //                SysK = uow.SysK
        //            });
        //        }
        //        // لو الخزينة مش MainSafeId تبع الماكينة الأصلية (يعني خزينة ثانية محددة يدوياً) -> لا نغيرها
        //    }
        //}


        // === دالة مساعدة جديدة لاستدعاء شاشة الدفع وتحديث الفاتورة ===
        private void SyncBillMoneySafeTransactionsSession(string billId, string targetSessionId, List<ServerChangeDTO> serverChanges)
        {
            if (string.IsNullOrEmpty(billId) || string.IsNullOrEmpty(targetSessionId))
                return;

            var safeTrxs = uow.db.tbl_MoneySafeTrxs
                .Where(x => x.BillId == billId && x.IsDeleted != true)
                .ToList();

            foreach (var trx in safeTrxs)
            {
                if (trx.SessionId != targetSessionId)
                {
                    trx.SessionId = targetSessionId;
                    trx.LastModifiedDate = DateTime.Now;
                    trx.LastActionUserId = Program.CurrentUser.Id;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_MoneySafeTrxs",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }
        }

        private bool UpdateBillPaymentMethod(tbl_SaleBills bill)
        {
            // 1. تعريف الفورم بدون using لتظل بياناتها متاحة طوال الدالة
            var frm = new FrmChoosePaymentMethod(bill.Id);

            try
            {
                if (frm.ShowDialog() != DialogResult.OK)
                    return false; // لو الكاشير دوس إلغاء أو X

                // 2. إعادة قراءة الفاتورة من قاعدة البيانات لأن شاشة الدفع قامت بتعديل الخزائن
                uow.db.Entry(bill).Reload();

                // 3. تحديث نوع السداد والمدفوع والمتبقي
                bill.paymentTypeId = frm.ResultPaymentTypeId; // 1 نقدي، 2 آجل
                bill.Bill_Paid = frm.ResultBillPaid;
                bill.Bill_Rest = frm.ResultBillRest;

                // 4. تحديث حقول الفاتورة بناءً على ما تم في شاشة الدفع
                if (frm.ResultUseMoneySafe)
                {
                    bill.IsManyMoneySafes = false;
                    bill.CashPaid = 0;
                    bill.VisaPaid = 0;
                    bill.Paid = bill.Bill_Paid;
                }
                else if (frm.ResultIsMethodsOfPayment)
                {
                    bill.IsManyMoneySafes = true;
                    bill.CashPaid = frm.ResultCashPaid;
                    bill.VisaPaid = 0;
                    bill.Paid = bill.Bill_Paid;
                }
                else
                {
                    bill.IsManyMoneySafes = false;
                    bill.CashPaid = frm.ResultCashPaid;
                    bill.VisaPaid = frm.ResultVisaPaid;
                    bill.Is_Cash = frm.ResultIsCash;
                    bill.IsVisa = frm.ResultIsVisa;
                    bill.Paid = bill.Bill_Paid;
                }

                uow.db.SaveChanges();

                // 5. تسجيل التغييرات في السيرفر للفاتورة
                var sc = new ServerChangeDTO
                {
                    connectionStr = uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_SaleBills",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                    machineId = uow.MachineId,
                    synchronization = uow.sync,
                    pos = uow.pos,
                    SysK = uow.SysK
                };
                ServerChanges.SaveServerChanges(sc);

                return true;
            }
            finally
            {
                // 6. التأكد من تفريغ الفورم من الذاكرة في نهاية الدالة
                frm.Dispose();
            }
        }

        private async void FinishOrder()
        {
            DataGridView activeGrid = null;

            if (tabControl1.SelectedTab == tabPage3)
                activeGrid = dgvDeleveryOrders;
            else if (tabControl1.SelectedTab == tabPage4)
                activeGrid = dgvSalaOrders;
            else if (tabControl1.SelectedTab == tabPage2)
                activeGrid = dgvTekaWayOrders;
            else if (tabControl1.SelectedTab == tabPage1)
                activeGrid = dataGridView1;

            if (activeGrid == null || activeGrid.Rows.Count == 0)
                return;

            if (activeGrid.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectOrderFirst);
                return;
            }

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);

            string billId = activeGrid.CurrentRow.Cells[0].Value.ToString();

            // 1. جلب الفاتورة
            tbl_SaleBills bill = uow.db.tbl_SaleBills.Include("tbl_sale_bill_transactions").Include("tbl_deliverymen").FirstOrDefault(p => p.Id == billId);
            if (bill == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvoiceNotFound);
                return;
            }

            // 2. استدعاء رسالة التأكيد
            if (ShowFinishConfirmationDialog(bill, isPrint) != DialogResult.Yes)
                return;

            // 3. التحقق من الوردية
            if (bill.Session_Id != Program.Session_Id && !Convert.ToBoolean(Program.CurrentUser.Is_Admin) && Program.currentBranch.SalesBySession == true)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CannotFinishOrderWrongSession);
                return;
            }

            if (Program.currentBranch.MustUseMoneySafeForTrx ?? false)
            {
                // === [مهم] استدعاء شاشة طريقة الدفع وتحديث الفاتورة قبل الانهاء ===
                if (!UpdateBillPaymentMethod(bill))
                {
                    return; // لو الكاشير قفل الشاشة (إلغاء أو X)، نوقف عملية الانهاء
                }
            }

            var serverChanges = new List<ServerChangeDTO>();
            bool isDone = false;
            bool ValidateBillPayments(tbl_SaleBills targetBill)
            {
                decimal restPaid = Convert.ToDecimal(targetBill.Bill_Rest ?? 0);
                decimal cashPaid = Convert.ToDecimal(targetBill.CashPaid ?? 0);
                decimal visaPaid = Convert.ToDecimal(targetBill.VisaPaid ?? 0);
                decimal finalVal = Convert.ToDecimal(targetBill.FinalValue ?? 0);

                // بناء الاستعلام مع استبعاد حركات الخزنة الخاصة بالفيزا حسب حالة الفاتورة
                var query = uow.db.tbl_MoneySafeTrxs
                    .Where(x => x.BillId == targetBill.Id && (x.IsDeleted == null || x.IsDeleted == false));

                // إذا كانت الفاتورة تعتمد على الفيزا أو (فيزا وكاش)، لا نريد حساب حركات الخزنة التي تكون IsVisa = true
                if (targetBill.IsVisa == true || targetBill.IsCashVisa == true)
                {
                    // نفترض أن حقل تحديد حركة الفيزا في جدول الخزنة اسمه IsVisa أو ما يعادله عندك
                    query = query.Where(x => x.tbl_MoneySafes.IsVisa != true);
                }

                var billTrxs = query;

                decimal moneyInSum = billTrxs.Sum(x => (decimal?)x.MoneyIn) ?? 0;
                decimal moneyOutSum = billTrxs.Sum(x => (decimal?)x.MoneyOut) ?? 0;
                decimal safesSum = moneyInSum - moneyOutSum;

                if (targetBill.IsVisa == true) visaPaid = Convert.ToDecimal(targetBill.VisaPaid ?? 0);
                if (targetBill.IsCashVisa == true)
                {
                    visaPaid = Convert.ToDecimal(targetBill.VisaPaid ?? 0);
                    cashPaid = Convert.ToDecimal(targetBill.CashPaid ?? 0);
                }
                if (targetBill.IsManyMoneySafes == true) cashPaid = Convert.ToDecimal(targetBill.CashPaid ?? 0);

                decimal calculatedFinal = restPaid + cashPaid + visaPaid + safesSum;

                if (finalVal != calculatedFinal)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        string.Format(Messages.FinalValueMismatch, finalVal, calculatedFinal),
                        Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return true;
            }

            void SetLastModified(tbl_SaleBills targetBill)
            {
                targetBill.LastModifiedDate = DateTime.Now;
                targetBill.LastActionUserId = Program.CurrentUser.Id;
            }

            if (bill.type == "تيك اواي")
            {
                if (!ValidateBillPayments(bill)) return;

                bill.Session_Id = Program.Session_Id;
                bill.IsDone = true;
                SyncBillMoneySafeTransactionsSession(bill.Id, bill.Session_Id, serverChanges);

                var timespan = DateTime.Now.Subtract(bill.Date);
                bill.TableTime = timespan.Days > 0
                    ? $" {timespan.Hours + (timespan.Days * 24)} : {timespan.Minutes}"
                    : $" {timespan.Hours} : {timespan.Minutes}";

                SetLastModified(bill);

                if (uow.db.SaveChanges() > 0)
                {
                    updateOrdersList();
                    isDone = true;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });

                    if (isPrint) ReportFunctions.printSaleBill2(bill);
                }
            }
            else if (bill.type == "دليفري")
            {
                FrmChooseDelivery frm = new FrmChooseDelivery(bill.Id, isPrint);
                if (frm.ShowDialog() != DialogResult.OK) return;

                uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);

                bill = uow.db.tbl_SaleBills.Include("tbl_sale_bill_transactions").Include("tbl_deliverymen").FirstOrDefault(p => p.Id == bill.Id);
                if (bill == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.InvoiceNotFound);
                    return;
                }

                if (string.IsNullOrEmpty(bill.DeliveryManId))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoDeliveryDriverSelected, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bill.Session_Id = Program.Session_Id;
                bill.IsDone = true;
                SyncBillMoneySafeTransactionsSession(bill.Id, bill.Session_Id, serverChanges);

                if (!ValidateBillPayments(bill)) return;

                SetLastModified(bill);

                if (Program.currentBranch.WhatsappActive == true)
                {
                    string items = "";
                    int? countbill = Program.currentBranch.IsCountPerSession == true ? bill.CountPerSession : bill.Count;

                    foreach (var item in bill.tbl_sale_bill_transactions)
                    {
                        string qty = Math.Round((double)item.Quantity, 3).ToString("0.##").PadRight(6);
                        string name = item.Name.Length > 12 ? item.Name.Substring(0, 12) : item.Name.PadRight(12);
                        string price = Math.Round((double)item.UnitPrice, 2).ToString("0.##").PadLeft(6);
                        string total = Math.Round((double)(item.UnitPrice * item.Quantity), 2).ToString("0.##").PadLeft(7);
                        items += $"{qty} {name} * {price} = {total}\n";
                    }

                    string deliveryPhone = bill.tbl_deliverymen?.de_Phone1 ?? "غير متوفر";
                    string msg = $"📦 *{Program.currentBranch.branch_name}*\n" +
                                 $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                 $"📋 *حالة الأوردر:* جاري التوصيل\n" +
                                 $"🧍 *اسم الطيار:* {bill.tbl_deliverymen?.de_name} - 📞 {deliveryPhone}\n" +
                                 $"🔢 *رقم الطلب:* {countbill}\n" +
                                 $"🕒 *وقت خروج الطلب:* {DateTime.Now:yyyy/MM/dd - hh:mm tt}\n" +
                                 $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                 $"*الكمية  الصنف        السعر  القيمة*\n" +
                                 $"{items}" +
                                 $"━━━━━━━━━━━━━━━━━━━━━━\n" +
                                 $"🚚 *خدمة التوصيل:* {Math.Round(Convert.ToDouble(bill.ChargingCost), 2)} \n" +
                                 $"💰 *الإجمالي:* {Math.Round(Convert.ToDouble(bill.FinalValue), 2)} ";

                    if (cbSendToWhatsapp.Checked && bill.Client_Id != null)
                    {
                        var phone = uow.db.tbl_clients.Where(x => x.Id == bill.Client_Id).Select(x => x.client_phone).FirstOrDefault();
                        phone = NormalizePhone(phone);

                        if (!string.IsNullOrWhiteSpace(phone) && phone.Length >= 9)
                        {
                            Whatsapp_business.SendMessage(new MessageModel() { date = DateTime.Now, message = msg, number = phone, attachmentUrl = "" });
                        }
                    }
                }

                if (uow.db.SaveChanges() > 0)
                {
                    isDone = true;
                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });

                    if (isPrint) ReportFunctions.printSaleBill2(bill);
                    updateOrdersList();
                }
            }
            else // أي نوع آخر (صالة)
            {
                if (!ValidateBillPayments(bill)) return;

                bill.Session_Id = Program.Session_Id;
                bill.IsDone = true;
                SyncBillMoneySafeTransactionsSession(bill.Id, bill.Session_Id, serverChanges);

                var timespan = DateTime.Now.Subtract(bill.Date);
                bill.TableTime = timespan.Days > 0
                    ? $" {timespan.Hours + (timespan.Days * 24)} : {timespan.Minutes}"
                    : $" {timespan.Hours} : {timespan.Minutes}";

                SetLastModified(bill);

                if (uow.db.SaveChanges() > 0)
                {
                    cashPAid = null;
                    isDone = true;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_SaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });

                    updateOrdersList();
                    if (isPrint) ReportFunctions.printSaleBill2(bill);
                }
            }

            foreach (var sc in serverChanges)
                ServerChanges.SaveServerChanges(sc);

            if (isDone == true && bill.EMenuBillId != null && Program.EMenuToken != null)
            {
                await orderSer.CompleteOrder(bill.EMenuBillId.Value);
            }

            if (currentBillId == bill.Id)
            {
                updateOrdersList();
            }

            reset();
        }

        private void changeQuantityOrUnitPriceFromTotal(DataGridViewRow row, bool changeQuantity)
        {
            decimal totalMoney = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);

            if (changeQuantity == true)
            {
                #region change Quantity from total price
                decimal unitPrice = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value);
                if (unitPrice != 0)
                {
                    decimal newQuantity = (totalMoney / unitPrice).removeZeros();

                    row.Cells[dgvtQ.Name].Value = newQuantity;

                }
                else
                {
                    row.Cells[dgvtQ.Name].Value = 1;
                }
                #endregion
            }

            else
            {
                #region change unit price from total price
                decimal quantity = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value);
                if (quantity != 0)
                {
                    decimal newUnitPrice = (totalMoney / quantity).removeZeros();
                    row.Cells[dgvtPrice.Name].Value = newUnitPrice.removeZeros();
                }
                #endregion
            }
        }

        public void updatePriceBasedOnSegment(DataGridView dgv, string itemId, string itemUnitId, string UnitId, decimal newQua, int rowIndex, decimal defaultPrice)
        {
            List<tbl_productsPriceSegment> segments = null;

            segments = uow.db.tbl_productsPriceSegment
                             .Where(p => p.IsDeleted != true && p.ProductId == itemId && p.UnitId == UnitId && p.SysK == uow.SysK)
                             .ToList();

            if (segments.Count > 0)
            {
                var segment = segments.FirstOrDefault(p => p.MinQ <= newQua && p.MaxQ >= newQua);

                if (segment != null)
                {
                    dgv.Rows[rowIndex].Cells[dgvtPrice.Name].Value = segment.Price;
                }
                else
                {
                    if (!string.IsNullOrEmpty(itemUnitId) && !string.IsNullOrEmpty(UnitId))
                    {
                        tbl_units itemUnit = uow.db.tbl_units.FirstOrDefault(u => u.Id == itemUnitId);
                        tbl_units unit = uow.db.tbl_units.FirstOrDefault(u => u.Id == UnitId);

                        if (itemUnit != null && unit != null)
                        {
                            dgv.Rows[rowIndex].Cells[dgvtPrice.Name].Value = defaultPrice * (unit.QuantityFromParent ?? 1) / (itemUnit.QuantityFromParent ?? 1);
                        }
                    }
                }
            }
        }

        private void BindUnitsToLastRow(tbl_product pr)
        {
            var unitsIDList = uow.db.tbl_units
                .Where(p => p.Id == pr.UnitId ||
                            p.ParentUnitId == pr.UnitId ||
                            (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) ||
                            p.Id == pr.tbl_units.ParentUnitId)
                .Distinct()
                .ToList();

            DataGridViewComboBoxCell cmb =
                (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

            cmb.DataSource = unitsIDList;
            cmb.DisplayMember = "Name";
            cmb.ValueMember = "Id";
            cmb.Value = pr.UnitId;

            dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
        }


        private decimal ParseDecimal(string text, decimal defaultValue = 0)
        {
            return decimal.TryParse(text ?? "", out var result) ? result : defaultValue;
        }

        private string SafeTrim(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        private decimal ParseDecimaltx(object value, decimal defaultValue = 0)
        {
            if (value == null) return defaultValue;
            return decimal.TryParse(value.ToString(), out var result) ? result : defaultValue;
        }

        private bool ParseBooltx(object value, bool defaultValue = false)
        {
            if (value == null) return defaultValue;
            return bool.TryParse(value.ToString(), out var result) ? result : defaultValue;
        }

        // ==========================================
        // دوال مساعدة (أضفها إذا لم تكن موجودة)
        // ==========================================
        private decimal SafeParseDecimal(string text, decimal defaultValue = 0)
        {
            return decimal.TryParse(text, out decimal result) ? result : defaultValue;
        }

        private void UpdateGridRowsDiscount(decimal disPercent)
        {
            decimal vatPercent = SafeParseDecimal(txtVatPercents.Text);
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;
                decimal itemTotal = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
                decimal itemDisVal = Math.Round((disPercent * itemTotal / 100), 3, MidpointRounding.AwayFromZero);

                row.Cells[dgvtDisPer.Name].Value = disPercent.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = itemDisVal.ToString("G29");

                decimal totalAfterDiscount = Math.Round(itemTotal - itemDisVal, 2, MidpointRounding.AwayFromZero);
                row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDiscount.ToString("G29");

                decimal totalAfterVat = RoundCashier(totalAfterDiscount * (1 + vatPercent / 100));
                row.Cells[dgvtTotalAfterVat.Name].Value = totalAfterVat.removeZeros().ToString("G29");
            }

            foreach (var ad in AdditionsList)
            {
                ad.discountPer = disPercent;
                ad.discountVal = ((ad.quantity * ad.unitPrice) * disPercent / 100);
            }
        }

        // ==========================================
        // دوال الخدمة
        // ==========================================
        private void GetServicePercentFromValue()
        {
            try
            {
                decimal ServicetValue = SafeParseDecimal(txtSalaServiceValues.Text);
                decimal ServicePercent = AfterDiscount != 0 ? (ServicetValue / AfterDiscount) * 100 : 0;
                AfterService = AfterDiscount + ServicetValue;
                txtsalaServicePercents.Text = ServicePercent.removeZeros().ToString();
            }
            catch { }
        }

        private void RefreshServiceValue()
        {
            try
            {
                if (txtSalaServiceValues.Focused == false)
                {
                    decimal ServicePercentage = SafeParseDecimal(txtsalaServicePercents.Text);
                    decimal ServicetValue = (ServicePercentage * AfterDiscount) / 100;
                    AfterService = AfterDiscount + ServicetValue;
                    txtSalaServiceValues.Text = ServicetValue.removeZeros().ToString("G29");
                }
            }
            catch { }
        }

        // ==========================================
        // دوال الخصم
        // ==========================================
        private void calculateDiscountFromDataGridView()
        {
            decimal total = 0;
            decimal disVal = 0;
            bool hasTable = false, hasCustomer = false, hasAddress = false;

            if (dgDetails.RowCount > 0)
            {
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    total += Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
                    disVal += Convert.ToDecimal(row.Cells[dgvtDisVal.Name].Value ?? 0);

                    if (!hasTable && !string.IsNullOrEmpty(row.Cells[3].Value?.ToString())) hasTable = true;
                    if (!hasCustomer && !string.IsNullOrEmpty(row.Cells[7].Value?.ToString())) hasCustomer = true;
                    if (!hasAddress && !string.IsNullOrEmpty(row.Cells[8].Value?.ToString())) hasAddress = true;
                }

                if (total == 0) return;

                txtDiscountPercentages.Text = branch?.DiscountPercent > 0
                    ? branch.DiscountPercent.GetValueOrDefault().removeZeros().ToString("G29")
                    : ((disVal / total) * 100).removeZeros().ToString("G29");

                txtDiscountValues.Text = disVal.removeZeros().ToString("G29");

                //tableNo.Visible = hasTable;
                //dgvtCaptine.Visible = hasTable;
                //Customer.Visible = hasCustomer;
                //_Address.Visible = hasAddress;
            }
            else
            {
                txtDiscountPercentages.Text = branch?.DiscountPercent?.ToString() ?? "0";
                txtDiscountValues.Text = "0";
            }
        }

        private void getDiscountPerAndValue()
        {
            if (txtDiscountPercentages.Focused) RefreshDiscountValue();
            else if (txtDiscountValues.Focused) GetDisPercentFromValue();
            getBillTotal(true);
        }

        private void getSevicePerAndValue()
        {
            if (txtsalaServicePercents.Focused) RefreshServiceValue();
            else if (txtSalaServiceValues.Focused) GetServicePercentFromValue();
            getBillTotal(true);
        }

        private void GetDisPercentFromValue()
        {
            try
            {
                inAccountLoop = true;
                decimal total = SafeParseDecimal(txtTotal.Text);
                decimal DiscountValue = SafeParseDecimal(txtDiscountValues.Text);
                decimal disPercent = total != 0 ? (DiscountValue / total * 100) : 0;

                AfterDiscount = total - DiscountValue;

                if (txtDiscountValues.Focused)
                {
                    UpdateGridRowsDiscount(disPercent);
                }

                txtDiscountPercentages.Text = disPercent.ToString("G29");
                inAccountLoop = false;
            }
            catch { inAccountLoop = false; }
        }

        private void RefreshDiscountValue()
        {
            try
            {
                inAccountLoop = true;
                decimal DiscountPercentage = SafeParseDecimal(txtDiscountPercentages.Text);
                decimal total = SafeParseDecimal(txtTotal.Text);
                decimal disValue = Math.Round((DiscountPercentage * total / 100), 3, MidpointRounding.AwayFromZero);

                AfterDiscount = total - disValue;

                if (txtDiscountPercentages.Focused)
                {
                    UpdateGridRowsDiscount(DiscountPercentage);
                }

                txtDiscountValues.Text = disValue.removeZeros().ToString("G29");
                inAccountLoop = false;
            }
            catch { inAccountLoop = false; }
        }

        // ==========================================
        // حساب الإجمالي النهائي
        // ==========================================
        public bool CalcTime
        {
            get { return _CalcTime; }
            set { _CalcTime = value; btnCalcTime.Visible = button34.Visible = _CalcTime; }
        }

        private void getBillTotal(bool? WithoutCalcDis = false)
        {
            if (inAccountLoop) return;

            bool CalcTime2 = false;
            decimal ItemsTotal = 0;

            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                var cellValue = row.Cells[dgvtTotal.Name].Value;
                if (cellValue == null || cellValue == DBNull.Value) continue;

                if (!CalcTime2 && row.Cells[cmbUnitId.Name] is DataGridViewComboBoxCell cmb && cmb.EditedFormattedValue?.ToString() == "ساعة")
                    CalcTime2 = true;

                ItemsTotal += Convert.ToDecimal(cellValue);
            }

            lblItemsTotal.Text = ItemsTotal.removeZeros().ToString();

            decimal AdditionsTotal = AdditionsList.Sum(item =>
            {
                item.totalPrice = item.quantity * item.unitPrice;
                return item.totalPrice ?? 0;
            });
            lblAdditionsTotal.Text = AdditionsTotal.removeZeros().ToString();

            decimal BillTotal = ItemsTotal + AdditionsTotal;
            txtTotal.Text = BillTotal.removeZeros().ToString();

            // ==========================================
            // تعديل جوهري هنا: ضمان حساب AfterDiscount دائماً
            // ==========================================
            decimal currentDisVal = SafeParseDecimal(txtDiscountValues.Text);
            decimal currentDisPer = SafeParseDecimal(txtDiscountPercentages.Text);

            // حسبة ذكية لتحديث قيمة الخصم بناءً على النسبة أو العكس إذا كان أحدهم فارغ
            if (currentDisVal == 0 && currentDisPer > 0)
                currentDisVal = (currentDisPer * BillTotal) / 100;
            else if (currentDisPer == 0 && currentDisVal > 0 && BillTotal != 0)
                currentDisPer = (currentDisVal / BillTotal) * 100;

            // تحديث المتغير الأساسي الذي تعتمد عليه باقي الحسابات
            AfterDiscount = BillTotal - currentDisVal;
            // ==========================================

            // لو المستخدم بيضغط على خانة الخصم، نفذ الكود القديم الخاص بتحديث الداتا جرد
            if (WithoutCalcDis != true) getDiscountPerAndValue();

            if ((Program.currentBranch.EntertainmentTaxPercent ?? 0) > 0) GetEntertainmentTaxValue();

            // الآن هذه الدوال لن ترجع 0 لأن AfterDiscount تم تعبئته بالقيمة الصحيحة
            RefreshServiceValue();
            GetVatValue();
            GetFinal();
            CalcTime = CalcTime2;

            try
            {
                if (Program.lineDisplay?.State == ControlState.Busy)
                {
                    Program.lineDisplay.ClearText();
                    Program.lineDisplay.DisplayText($"Total : {txtFinals.Text} L.E");
                }
            }
            catch { }
        }

        private void GetVatValue()
        {
            try
            {
                inAccountLoop = true;
                decimal vatPercentage = SafeParseDecimal(txtVatPercents.Text);
                decimal vatValue = vatPercentage * AfterService / 100;
                AfterVat = AfterService + vatValue;
                txtVatValues.Text = vatValue.removeZeros().ToString();
            }
            finally
            {
                inAccountLoop = false;
            }
        }

        private void GetEntertainmentTaxValue()
        {
            decimal EntertainmentPercentage = Program.currentBranch.EntertainmentTaxPercent ?? 0;
            EntertainmentValue = EntertainmentPercentage * AfterDiscount / 100;
            AfterDiscount += EntertainmentValue;
        }

        private void GetVatPer()
        {
            decimal vatValue = SafeParseDecimal(txtVatValues.Text);
            decimal vatPerventage = AfterService != 0 ? (vatValue / AfterService * 100) : 0;
            AfterVat = AfterService + vatValue;
            txtVatPercents.Text = vatPerventage.removeZeros().ToString();
        }

        private void GetFinal()
        {
            try
            {
                decimal deliveryService = SafeParseDecimal(txtDeliveryService.Text);
                Final = AfterVat + deliveryService;
                decimal finalRounded = RoundCashier(Final);

                txtFinals.Text = finalRounded.removeZerosToStr();

                if (Program.lineDisplay != null)
                {
                    Program.lineDisplay.ClearText();
                    Program.lineDisplay.DisplayText("Total : " + txtFinals.Text + " L.E");
                }

                if (rdbNakdy.Checked)
                {
                    txtPaids.Text = txtFinals.Text;
                    txtRest.Text = "0";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private decimal RoundCashier(decimal value)
        {
            decimal rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);
            decimal integerPart = Math.Floor(rounded);
            decimal fraction = rounded - integerPart;
            return fraction >= 0.9m ? integerPart + 1 : rounded;
        }

        //private void GetPaidAndRest()
        //{
        //    decimal paid = SafeParseDecimal(txtPaids.Text);
        //    if (paid >= 0) txtRest.Text = (Final - paid).removeZeros().ToString();
        //}

        // ==========================================
        // حفظ الأوردر
        // ==========================================
        public async Task CreateNewOrderNew(tbl_clients client)
        {
            try
            {
                var serverChanges = new List<ServerChangeDTO>();
                int No = 1;
                int rowCount = dgDetails.Rows.Count;
                var saleBillTransactions = new List<SaleBillTransactionDto>(rowCount);

                foreach (DataGridViewRow row in dgDetails.Rows.Cast<DataGridViewRow>())
                {
                    if (row.IsNewRow) continue;

                    string trxId = row.Cells[dgvtTransactionId.Name].Value?.ToString();
                    string itemId = row.Cells[0].Value?.ToString();
                    string itemName = row.Cells[1].Value?.ToString();
                    decimal quantity = ParseDecimaltx(row.Cells[2].Value);
                    string unitId = row.Cells[3].Value?.ToString();
                    decimal unitPrice = ParseDecimaltx(row.Cells[4].Value);
                    decimal disPer = ParseDecimaltx(row.Cells[dgvtDisPer.Name].Value);
                    decimal disVal = ParseDecimaltx(row.Cells[dgvtDisVal.Name].Value);
                    bool isItem = ParseBooltx(row.Cells[dgvchIsItem.Name].Value, true);
                    string notes = row.Cells[dgvtNotes.Name].Value?.ToString() ?? string.Empty;

                    if (IsSaleBill) trxId = null;

                    saleBillTransactions.Add(new SaleBillTransactionDto
                    {
                        Id = trxId,
                        ComponentID = isItem ? null : itemId,
                        ItemId = isItem ? itemId : null,
                        name = itemName,
                        notes = notes,
                        Quantity = quantity,
                        UnitId = unitId,
                        UnitPrice = unitPrice,
                        DiscountPercent = disPer,
                        DiscountValue = disVal,
                        relatedTrxID = null,
                        RowNo = No++,
                        KitchenPrinded = Program.Machine?.PrintKitchen == true || Program.Machine?.Print_Usage == true
                    });
                }

                var saleBillAdditions = new List<SaleBillTransactionDto>(AdditionsList.Count);
                var allRows = dgDetails.Rows.Cast<DataGridViewRow>().ToList();

                foreach (var ad in AdditionsList)
                {
                    var parent = allRows.FirstOrDefault(r => r.Cells[dgvtRowCount.Name].Value?.ToString() == (ad.ItemRowNo.ToString() ?? ""));
                    if (parent == null) continue;
                    if (IsSaleBill) ad.Id = null;

                    saleBillAdditions.Add(new SaleBillTransactionDto
                    {
                        Id = ad.Id,
                        ItemId = ad.AdditionProductId,
                        name = ad.AdditionProductName,
                        Quantity = ad.quantity ?? 0,
                        UnitId = ad.unitId,
                        UnitPrice = ad.unitPrice ?? 0,
                        DiscountPercent = 0,
                        DiscountValue = 0,
                        notes = "",
                        relatedTrxID = null,
                        RowNo = No++,
                        RelatedItemId = parent.Cells[0].Value?.ToString(),
                        RelatedRowNo = dgDetails.Rows.IndexOf(parent) + 1,
                        KitchenPrinded = Program.Machine?.PrintKitchen == true || Program.Machine?.Print_Usage == true
                    });
                }

                var billDate = dateTimePicker1.Value;
                var storeId = cmbStores.SelectedValue?.ToString();
                var clientPhone = type == 1 ? txtPhoneForDelivery?.Text : (type == 0 ? txtPhoneTakeAwayClient?.Text : null);
                var clientAddress = richTextBox1?.Text;

                var total = SafeParseDecimal(txtTotal?.Text).removeZeros();
                var discountPercent = SafeParseDecimal(txtDiscountPercentages?.Text).removeZeros();
                var discountValue = SafeParseDecimal(txtDiscountValues?.Text).removeZeros();
                var service = SafeParseDecimal(txtSalaServiceValues?.Text).removeZeros();
                var vatPercent = SafeParseDecimal(txtVatPercents?.Text).removeZeros();
                var vatValue = SafeParseDecimal(txtVatValues?.Text).removeZeros();
                var chargingCost = SafeParseDecimal(txtDeliveryService?.Text).removeZeros();
                var finalValue = SafeParseDecimal(txtFinals?.Text).removeZeros();

                var isAagel = rdpAagel.Checked;
                var isCash = rdbCash.Checked;
                var IsVisa = rdbVisa.Checked;
                var IsCashVisa = rbVisaCash.Checked;
                var salaCaptinId = type == 2 ? cmbCaptin.SelectedValue?.ToString() : null;
                var tableId = type == 2 ? cmbTable.SelectedValue?.ToString() : null;
                var deliveryAreaCostId = type == 1 ? cmbDeliveryArea.SelectedValue?.ToString() : null;
                var billnotes = Program.currentBranch?.IsKidsArea == true ? txtNotes?.Text : txtBillNote?.Text;
                var carType = SafeTrim(txtCarType?.Text);
                var carColor = SafeTrim(txtCarColor?.Text);
                var carPlate = SafeTrim(txtCarPlateNo?.Text);
                var isPaymentMethods = cbPaymentMethods.Checked || cbPaymentMethods2.Checked;
                var treasuryId = cbUseMoneySafe.Checked ? cmbMoneySafe.SelectedValue?.ToString() : null;

                bool useMoneySafe = cbUseMoneySafe.Checked && treasuryId != null;

                // ✅✅✅ الاتفاق هنا: طالما مش آجل (نقدي = 1)، المدفوع = الإجمالي والباقي = 0
                decimal paidText;
                if (!isAagel) // يعني paymentTypeId = 1
                {
                    paidText = finalValue;
                    txtPaids.Text = finalValue.removeZeros().ToString(); // عشان نضمن إن التكست بوكس متظبط
                }
                else
                {
                    paidText = SafeParseDecimal(txtPaids?.Text);
                }

                // ✅✅✅ ضمان إن الخزنة متتمسحش: لو الدفع خزنة، ابعت قائمة الخزن مليانة بالقيمة
                if (useMoneySafe)
                {
                    safes = new List<BillSafesDTO>
            {
                new BillSafesDTO
                {
                    SafeId = treasuryId,
                    Value = finalValue // الفلوس كلها على الخزنة دي
                }
            };
                }

                var billDto = new SaleBillDto
                {
                    BillDate = billDate,
                    StoreId = storeId,
                    type = type,
                    Printed = false,
                    User_Id = Program.Casher_Id,
                    BranchId = Program.currentBranch.Id,
                    Session_Id = (AdminEditBillId != null && oldBillSessionId != null) ? oldBillSessionId : (currentBillId != null && oldBillIsDone == true && oldBillSessionId != null) ? oldBillSessionId : Program.Session_Id,
                    Client_Id = client?.Id,
                    Client_Name = client?.client_name,
                    Client_Phone = clientPhone,
                    Client_Address = clientAddress,
                    Total = total,
                    DiscountPercent = discountPercent,
                    DiscountValue = discountValue,
                    EntertainmentValue = EntertainmentValue,
                    Service = service,
                    VatPercent = vatPercent,
                    VatValue = vatValue,
                    ChargingCost = chargingCost,
                    FinalValue = finalValue,
                    CashPaid = useMoneySafe ? 0 : (cashPAid ?? 0),
                    VisaPaid = useMoneySafe ? 0 : (VisaPaid ?? 0),

                    // ✅ طالما paymentTypeId = 1، paidText هيساوي finalValue والـ Rest هيبقى 0 تلقائياً
                    Bill_Paid = paidText,
                    Bill_Rest = isAagel ? (finalValue - paidText) : 0,

                    Paid = useMoneySafe ? finalValue : (PAid ?? paidText),
                    Rest = useMoneySafe ? 0 : (PAid.HasValue ? (PAid.Value - paidText) : 0),
                    paymentTypeId = isAagel ? 2 : 1,
                    Is_Cash = isCash,
                    IsVisa = IsVisa,
                    IsCashVisa = IsCashVisa,
                    SalaCaptinId = salaCaptinId,
                    TableId = tableId,
                    IsDone = isRefund == true ? true : ((type == 0 && Program.Machine?.AutoFinishTakeaway == true) || (type == 2 && Program.Machine?.AutoFinshSalaOreder == true)),
                    IsRefund = isRefund,
                    CountIsSessionNotTimes = Program.currentBranch?.CountIsSessionNotTimes ?? false,
                    UseBillTypeInDailyCounts = Program.Machine?.UseBillTypeInDailyCounts ?? false,
                    Transactions = saleBillTransactions,
                    Additions = saleBillAdditions,
                    DeliveryAreaCostId = deliveryAreaCostId,
                    Notes = billnotes,
                    InKitchen = true,
                    EMenuBillId = currentBillEmenuId,
                    CarType = carType,
                    CarColor = carColor,
                    CarPlateNo = carPlate,
                    IsMethodsOfPayment = isPaymentMethods,

                    // ✅ ابعت الـ safes زي ما هي، متخليهاش null عشان الـ Business Layer مايمسحهاش
                    safes = safes,
                    TreasuryId = treasuryId,
                };

                if (type == 2)
                {
                    bool tableBusy = uow.db.tbl_SaleBills.Any(p => (p.IsDeleted != true) && (p.IsDone != true) && p.TableId == billDto.TableId && p.Id != currentBillId);
                    if (tableBusy)
                    {
                        XtraMessageBox.Show(Messages.TableBusyCannotSave, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                }

                if (IsSaleBill) currentBillId = null;

                var saleBill = await billBusiness.AddEditSaleBillAsync(AdminEditBillId ?? currentBillId, uow.SysK, billDto);

                if (saleBill == null)
                {
                    string errorMsg = Messages.ErrorSavingInvoice;
                    XtraMessageBox.Show(errorMsg, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw new Exception(errorMsg);
                }

                if (saleBill is tbl_SaleBills newBill)
                {
                    FailBillId = newBill.Id;

                    if (_TempBillId != null)
                    {
                        var temp = uow.db.TempSaleBills.FirstOrDefault(p => p.Id == _TempBillId);
                        if (temp != null)
                        {
                            temp.IsAccepted = true; temp.BillId = newBill.Id; uow.db.SaveChanges();
                            serverChanges.Add(new ServerChangeDTO { connectionStr = uow.CS, action = ServerAction.Update, tableName = "TempSaleBills", keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", temp.Id) }, machineId = uow.MachineId, synchronization = uow.sync, pos = uow.pos, SysK = uow.SysK });
                        }
                    }

                    if (newBill.is_refund == true)
                    {
                        ReportFunctions.printSaleBill2(newBill);
                        if (currentBillId == null && AdminEditBillId == null)
                            XtraMessageBox.Show(Messages.Saved, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    d.InsertIntoLog("tbl_SaleBills", newBill.is_refund == true ? "شاشة مرتجع بيع" : "شاشة البيع", currentBillId == null ? (newBill.is_refund == true ? "إضافة مرتجع بيع" : "إضافة أوردر") : (newBill.is_refund == true ? "تعديل مرتجع بيع" : "تعديل أوردر"), currentBillId == null ? (newBill.is_refund == true ? "عمل مرتجع بيع ورقم الفاتورة هو " : "عمل أوردر ورقم الفاتورة هو ") + newBill.Count : (newBill.is_refund == true ? "تعديل بيانات مرتجع بيع ورقم الفاتورة هو " : "تعديل بيانات أوردر ورقم الفاتورة هو ") + newBill.Count, null, null, newBill.Id);

                    if (Program.currentBranch?.WhatsappActive == true && type == 1 && isRefund != true)
                    {
                        try
                        {
                            string items = string.Join("\n", saleBillTransactions.Select(item => $"{Math.Round((double)item.Quantity, 3)} {item.name} * {Math.Round((double)item.UnitPrice, 2)} = {Math.Round((double)(item.UnitPrice * item.Quantity), 2)}"));
                            string countLabel = branch?.IsCountPerSession == true ? newBill.CountPerSession.ToString() : newBill.Count.ToString();
                            string msg = $"*{branch?.branch_name}*\n=====================\n🟡 حالة الأوردر : تحت التجهيز\n📄 رقم الطلب : {countLabel}\n🕓 وقت الطلب : {newBill.Date:yyyy/MM/dd - HH:mm:ss tt}\n=====================\n📦 الكمية    الصنف    السعر    القيمة\n{items}\n=====================\n🚚 خدمة التوصيل : {Math.Round((double)newBill.ChargingCost, 2)}\n💵 الاجمالي : {Math.Round((double)newBill.FinalValue, 2)}";

                            if (cbSendToWhatsapp != null && cbSendToWhatsapp.Checked && newBill.Client_Id != null)
                            {
                                var Customerphone = uow.db.tbl_clients.AsNoTracking().Where(x => x.Id == newBill.Client_Id).Select(x => x.client_phone).FirstOrDefault();
                                string phone = NormalizePhone(Customerphone);
                                if (!string.IsNullOrWhiteSpace(phone))
                                {
                                    Whatsapp_business.SendMessage(new MessageModel() { date = DateTime.Now, message = msg, number = phone, attachmentUrl = "" });
                                }
                            }
                        }
                        catch (Exception ex) { d.InsertIntoLog("WhatsappError", "إرسال واتساب للمستخدم", ex.Message, ex.StackTrace, null, null, newBill.Id); }
                    }

                    if (Program.currentBranch.IsKidsArea == true && isRefund != true)
                    {
                        var currbill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == newBill.Id);
                        if (currbill != null)
                        {
                            currbill.PersonsCount = int.TryParse(txtPersonCount.Text, out int persons) && persons > 0 ? persons : 1;
                            currbill.KidsAreaEndDate = dtpKidsAreaEndDate.Value;
                            uow.db.SaveChanges();
                            serverChanges.Add(new ServerChangeDTO { connectionStr = uow.CS, action = ServerAction.Update, tableName = "tbl_SaleBills", keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", currbill.Id) }, machineId = uow.MachineId, synchronization = uow.sync, pos = uow.pos, SysK = uow.SysK });
                        }
                    }

                    if (Program.Machine?.PrintKitchen == true && isRefund != true)
                    {
                        try { ReportFunctions.printBoon(newBill); } catch (Exception ex) { d.InsertIntoLog("PrintKitchenError", "طباعة بون المطبخ", ex.Message, ex.StackTrace, null, null, newBill.Id); }
                    }

                    if (Program.Machine?.Print_Usage == true && isRefund != true && type != 2)
                        ReportFunctions.printReciveBoon(newBill);

                    if (type == 0 && Program.Machine?.AutoFinishTakeaway == true && Program.Machine?.AutoPrintTakeaway == true && isRefund != true)
                    {
                        int copies = (Program.Machine.BillCopies ?? 1) > 1 ? (Program.Machine.BillCopies ?? 1) : 1;
                        for (int i = 0; i < copies; i++) ReportFunctions.printSaleBill2(newBill);
                    }

                    if (type == 2 && Program.Machine?.AutoFinshSalaOreder == true && isRefund != true)
                    {
                        int copies = (Program.Machine.BillCopies ?? 1) > 1 ? (Program.Machine.BillCopies ?? 1) : 1;
                        for (int i = 0; i < copies; i++) ReportFunctions.printSaleBill2(newBill);
                    }

                    if (type == 1 && Program.Machine?.AutoFinishDelivery == true && isRefund != true)
                    {
                        new FrmChooseDelivery(newBill.Id, false).ShowDialog();
                        var currentbill = uow.db.tbl_SaleBills.Find(newBill.Id, uow.SysK);
                        updateOrdersList();

                        if (currentbill?.DeliveryManId != null)
                        {
                            int copies = (Program.Machine.BillCopies ?? 1) > 1 ? (Program.Machine.BillCopies ?? 1) : 1;
                            for (int i = 0; i < copies; i++) ReportFunctions.printSaleBill2(newBill);
                        }
                    }
                }

                if (AdminEditBillId != null || (isRefund == true && currentBillId != null))
                {
                    XtraMessageBox.Show(Messages.Updated, "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    reset();
                    this.Close();
                }

                foreach (var sc in serverChanges) ServerChanges.SaveServerChanges(sc);
                reset();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(Messages.ErrorTryAgainInvoiceReset);
            }
            finally
            {
                cashPAid = 0;
                VisaPaid = 0;
            }
        }

        private async void btnOrder_Click(object sender, EventArgs e)
        {
            if (cmbStores.SelectedValue == null)
            {
                XtraMessageBox.Show(Messages.SelectStoreName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStores.Focus();
                return;
            }

            if (_isSaving) return;
            _isSaving = true;
            btnOrder.Enabled = false;
            btnOrder.Visible = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                // ==========================================
                // 1. التحقق من صحة البيانات داخل الجدول (باستخدام Local Function لمنع التكرار)
                // ==========================================
                bool ValidateCell(DataGridViewRow row, string colName, out decimal val)
                {
                    val = 0;
                    if (!dgDetails.Columns.Contains(colName)) return true; // تجاهل إذا العمود غير موجود

                    var cellValue = Convert.ToString(row.Cells[colName]?.Value ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(cellValue))
                    {
                        XtraMessageBox.Show(string.Format(Messages.CellEmpty, colName, row.Index + 1));
                        row.Cells[colName].Selected = true;
                        return false;
                    }

                    if (!decimal.TryParse(cellValue, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                    {
                        XtraMessageBox.Show(string.Format(Messages.CellInvalid, colName, row.Index + 1));
                        row.Cells[colName].Selected = true;
                        return false;
                    }
                    return true;
                }

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (!ValidateCell(row, "dgvtQ", out decimal quantity)) goto EndOperation;
                    if (!ValidateCell(row, "dgvtPrice", out decimal price)) goto EndOperation;
                }

                if (dgDetails.RowCount == 0)
                {
                    XtraMessageBox.Show(Messages.AddItemsFirst);
                    goto EndOperation;
                }

                // ==========================================
                // 2. التحقق من الحقول الفارغة داخل panelTotals
                // ==========================================
                TextBox emptyTextBox = FindEmptyTextBox(panelTotals);
                if (emptyTextBox != null)
                {
                    string fieldName = !string.IsNullOrEmpty(emptyTextBox.Tag?.ToString()) ? emptyTextBox.Tag.ToString() : emptyTextBox.Name;
                    XtraMessageBox.Show(string.Format(Messages.PleaseEnterValueInField, fieldName), Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    emptyTextBox.Focus();
                    goto EndOperation;
                }

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue == null)
                {
                    XtraMessageBox.Show(Messages.SelectSafeName, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    goto EndOperation;
                }

                // ==========================================
                // 3. التحقق من نوع الطلب وإعداد العميل
                // ==========================================
                tbl_clients client = null;

                // تصفير خدمة التوصيل في حالة التيك اواي أو الدليفري
                if (type == 0 || type == 2)
                {
                    txtDeliveryService.Text = "0";
                }

                if (type == 0 || type == 1)
                {
                    txtsalaServicePercents.Text = txtSalaServiceValues.Text = "0";
                }

                if (type == 0) // Takeaway
                {
                    if (gbTakeaway.Visible && !string.IsNullOrWhiteSpace(txtClientNameTakeAway.Text))
                    {
                        client = await Task.Run(() => SaveClientWithServerChanges(txtClientNameTakeAway.Text.Trim(), txtPhoneTakeAwayClient.Text.Trim(), ""));
                        if (client == null) { XtraMessageBox.Show(Messages.NotAllowedToAddClient); goto EndOperation; }
                    }
                    if (rdpAagel.Checked && client == null) { XtraMessageBox.Show(Messages.ClientDataRequiredForDeferred); goto EndOperation; }
                }
                else if (type == 1) // Delivery
                {
                    // ✅ استدعاء الداتا بيز في خلفية الشاشة عشان مفيش تجميد
                    bool hasPermission = await Task.Run(() => uow.db.UsersPermissions.Where(p => p.IsDeleted != true).Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 223));

                    if (hasPermission && !Convert.ToBoolean(Program.CurrentUser.Is_Admin) && cmbDeliveryArea.SelectedValue == null)
                    {
                        XtraMessageBox.Show(Messages.SelectDeliveryArea);
                        goto EndOperation;
                    }

                    if (txtPhoneForDelivery.Text.Length < 5) { XtraMessageBox.Show(Messages.ClientDataRequiredForDelivery); goto EndOperation; }

                    // 🔴 1. قراءة القيم من عناصر التحكم على الـ UI Thread وتخزينها في متغيرات أولاً
                    string clientName = txtClientNameForDelivery.Text.Trim();
                    string clientPhone = txtPhoneForDelivery.Text.Trim();
                    string clientAddress = richTextBox1.Text.Trim();

                    // 🟢 2. تمرير المتغيرات الجاهزة إلى Task.Run لحفظها في القاعدة
                    client = await Task.Run(() => SaveClientWithServerChanges(clientName, clientPhone, clientAddress));
                    if (client == null) { XtraMessageBox.Show(Messages.NotAllowedToAddClient); goto EndOperation; }

                    // تحديث AutoComplete
                    UpdateAutoComplete(txtClientNameForDelivery);
                    UpdateAutoComplete(txtPhoneForDelivery);
                }
                else if (type == 2) // Hall
                {
                    if (cmbTable.SelectedValue == null || cmbCaptin.SelectedValue == null || cheackTable() == null)
                    { XtraMessageBox.Show(Messages.HallOrderRequiresTableAndCaptain); goto EndOperation; }

                    if (rdpAagel.Checked && client == null)
                    {
                        string billId = currentBillId ?? AdminEditBillId;
                        using (var frm = string.IsNullOrEmpty(billId) ? new frmChooseClient() : new frmChooseClient(billId)) frm.ShowDialog();

                        if (ClientId == null) goto EndOperation;
                        client = uow.db.tbl_clients.FirstOrDefault(p => p.Id == ClientId);
                    }
                }
                else if (type == 3) // Drive Thru
                {
                    if (string.IsNullOrEmpty(txtCarType.Text)) { XtraMessageBox.Show(Messages.EnterCarTypeFirst); goto EndOperation; }
                    if (string.IsNullOrEmpty(txtCarColor.Text)) { XtraMessageBox.Show(Messages.EnterCarColorFirst); goto EndOperation; }
                }

                // فحص نهائي للأجل
                if (rdpAagel.Checked && client == null) { XtraMessageBox.Show(Messages.ClientDataRequiredForDeferred); goto EndOperation; }

                // ==========================================
                // 4. التحقق من القيم الرقمية النهائية
                // ==========================================
                if (!decimal.TryParse(txtFinals.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal finalValue))
                { XtraMessageBox.Show(Messages.InvalidFinalValue); goto EndOperation; }

                if (!decimal.TryParse(txtPaids.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal paidValue))
                { XtraMessageBox.Show(Messages.InvalidPaidValue); goto EndOperation; }

                // ==========================================
                // 5. منطق الدفع
                // ==========================================
                if (cbUseMoneySafe.Checked)
                {
                    cashPAid = 0; VisaPaid = 0;
                }
                else
                {
                    if (rdbNakdy.Checked)
                    {
                        paidValue = finalValue;
                        txtPaids.Text = txtFinals.Text;
                    }

                    if (rdbCash.Checked) cashPAid = paidValue;
                    else if (rdbVisa.Checked) VisaPaid = paidValue;
                    else if (rbVisaCash.Checked && paidValue != 0)
                    {
                        using (var frm = new frmVisaCashPayment(paidValue)) frm.ShowDialog();
                        if (cashPAid == null || VisaPaid == null)
                        {
                            XtraMessageBox.Show(Messages.CheckPaidAmount);
                            cashPAid = VisaPaid = null;
                            goto EndOperation;
                        }
                    }
                    else if ((cbPaymentMethods.Checked || cbPaymentMethods2.Checked) && paidValue != 0)
                    {
                        bool isFromMethods2 = cbPaymentMethods2.Checked && !cbPaymentMethods.Checked;

                        using (var frm = new frmPaymentMethodsNew(paidValue, currentBillId, false, isFromMethods2))
                        {
                            frm.ShowDialog();

                            if (frm.CashPaid == null && frm.safes == null)
                            {
                                XtraMessageBox.Show(Messages.InvalidEnteredData);
                                goto EndOperation;
                            }

                            // ✅ تصحيح منطق أخذ القيم من شاشة الدفع المتعدد
                            cashPAid = frm.CashPaid ?? 0;

                            safes = frm.safes ?? new List<BillSafesDTO>();
                        }
                    }
                    else
                    {
                        cashPAid = paidValue;
                    }

                    // Takeaway auto-finish & Cash Pay screen
                    if (currentBillId == null && AdminEditBillId == null && type == 0 && rdbCash.Checked && Program.Machine.AutoFinishTakeaway == true)
                    {
                        bool showPayScreen = await Task.Run(() => uow.db.tbl_branches.Any(p => p.Id == Program.currentBranch.Id && p.ShowPaymentScreen == true));

                        if (showPayScreen && paidValue != 0)
                        {
                            using (var frm = new frmCashPay(paidValue)) frm.ShowDialog();
                            if (PAid == null)
                            {
                                XtraMessageBox.Show(Messages.CheckPaidAmount);
                                cashPAid = VisaPaid = null;
                                goto EndOperation;
                            }
                        }
                    }
                }

                // ==========================================
                // 6. تنفيذ الحفظ
                // ==========================================
                await CreateNewOrderNew(client);
                txtBarcode.Focus();
                AdditionsList.Clear();
                getBillTotal();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(string.Format(Messages.GeneralError, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        EndOperation:
            btnOrder.Enabled = true;
            btnOrder.Visible = true;
            _isSaving = false;
            Cursor = Cursors.Default;
        }

        // ==========================================
        // دوال مساعدة محلية (Local Helpers) - ضعها خارج btnOrder_Click
        // ==========================================

        private TextBox FindEmptyTextBox(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox txt && string.IsNullOrWhiteSpace(txt.Text))
                    return txt;

                if (c is Panel panel)
                {
                    var result = FindEmptyTextBox(panel);
                    if (result != null) return result;
                }
            }
            return null;
        }

        private void UpdateAutoComplete(TextBox control)
        {
            if (!string.IsNullOrWhiteSpace(control.Text))
            {
                var source = control.AutoCompleteCustomSource;
                if (source != null && !source.Contains(control.Text))
                    source.Add(control.Text);
            }
        }

        public static string NormalizePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return "";

            phone = phone.Trim()
                         .Replace(" ", "")
                         .Replace("-", "");

            if (phone.StartsWith("+"))
                phone = phone.Substring(1);

            if (phone.StartsWith("00"))
                phone = phone.Substring(2);

            // لو الرقم بالفعل دولي
            if (phone.StartsWith("20") ||
                phone.StartsWith("966") ||
                phone.StartsWith("971") ||
                phone.StartsWith("218"))
            {
                return phone;
            }

            // مصر
            if (phone.StartsWith("01") && phone.Length == 11)
                return "20" + phone.Substring(1);

            // السعودية
            if (phone.StartsWith("05") && phone.Length == 10)
                return "966" + phone.Substring(1);

            // الإمارات
            if (phone.StartsWith("5") && phone.Length == 9)
                return "971" + phone;

            // ليبيا
            if (phone.StartsWith("09") && phone.Length == 10)
                return "218" + phone.Substring(1);

            return phone;
        }


        private string cheackTable()
        {
            string tableId = (string)cmbTable.SelectedValue;
            if (tableId == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectTable);
                return null;
            }
            else
            {
                if (uow.db.tbl_SaleBills.Any(p => p.TableId == tableId && p.IsDone != true && p.IsDeleted != true && p.Id != currentBillId))
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TableBusy);
                    return null;
                }
                else
                    return tableId;
            }
        }

        public tbl_clients SaveClientWithServerChanges(string name, string phone, string address)
        {
            var serverChanges = new List<ServerChangeDTO>();
            string currentUserId = Program.CurrentUser.Id;

            tbl_clients client = uow.db.tbl_clients.FirstOrDefault(p => p.client_phone == phone);

            if (client != null)
            {
                bool updated = false;

                if (client.client_address != address)
                {
                    client.client_address = address;

                    var clientAddress = new ClientAddress
                    {
                        Id = Guid.NewGuid().ToString(),
                        ClientId = client.Id,
                        Address = address,
                        IsDeleted = false,
                        InsertDate = DateTime.Now,
                        CreatedUserId = currentUserId,
                        SysK = uow.SysK
                        // لا حاجة لـ LastModified عند الإنشاء
                    };
                    uow.db.ClientAddresses.Add(clientAddress);

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Insert,
                        tableName = "ClientAddresses",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", clientAddress.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });

                    updated = true;
                }

                if (client.client_name != name)
                {
                    client.client_name = name;
                    updated = true;
                }

                if (client.Is_customer != true)
                {
                    client.Is_customer = true;
                    updated = true;
                }

                if (updated)
                {
                    // LastModified فقط عند التحديث
                    client.LastModifiedDate = DateTime.Now;
                    client.LastActionUserId = currentUserId;

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_clients",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", client.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }
            else
            {
                if (!ImportantFunctions.CheckPermission(new Button { AccessibleName = "34" }, false, false))
                    return null;

                int? lastClientNo = uow.db.tbl_clients.Any() ? uow.db.tbl_clients.Max(p => p.client_no) : 0;

                client = new tbl_clients
                {
                    Id = Guid.NewGuid().ToString(),
                    AddDate = DateTime.Now,
                    CreatedUserId = currentUserId,
                    client_name = name,
                    branch_id = Program.currentBranch.Id,
                    client_address = address,
                    client_no = lastClientNo + 1,
                    client_email = "",
                    client_phone = phone,
                    Is_customer = true,
                    description = "",
                    Is_vendor = false,
                    trade_no = null,
                    Is_Deleted = false,
                    SysK = uow.SysK
                };

                uow.db.tbl_clients.Add(client);

                serverChanges.Add(new ServerChangeDTO
                {
                    connectionStr = uow.CS,
                    action = ServerAction.Insert,
                    tableName = "tbl_clients",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", client.Id) },
                    machineId = uow.MachineId,
                    synchronization = uow.sync,
                    pos = uow.pos,
                    SysK = uow.SysK
                });

                if (!string.IsNullOrWhiteSpace(phone))
                {
                    var clientPhone = new ClientPhone
                    {
                        Id = Guid.NewGuid().ToString(),
                        ClientId = client.Id,
                        PhoneNo = phone,
                        IsDeleted = false,
                        InsertDate = DateTime.Now,
                        CreatedUserId = currentUserId,
                        SysK = uow.SysK
                    };
                    uow.db.ClientPhones.Add(clientPhone);

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Insert,
                        tableName = "ClientPhones",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", clientPhone.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }

                if (!string.IsNullOrWhiteSpace(address))
                {
                    var clientAddress = new ClientAddress
                    {
                        Id = Guid.NewGuid().ToString(),
                        ClientId = client.Id,
                        Address = address,
                        IsDeleted = false,
                        InsertDate = DateTime.Now,
                        CreatedUserId = currentUserId,
                        SysK = uow.SysK
                    };
                    uow.db.ClientAddresses.Add(clientAddress);

                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Insert,
                        tableName = "ClientAddresses",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", clientAddress.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });
                }
            }

            uow.db.SaveChanges();

            foreach (var sc in serverChanges)
                ServerChanges.SaveServerChanges(sc);

            return client;
        }

        private tbl_SaleBills HandlePaymentScreenIfNeeded(tbl_SaleBills bill)
        {
            if (Program.currentBranch.ShowPaymentScreen != true)
                return bill;

            decimal billValue = bill.Is_Cash == true ? (bill.CashPaid ?? 0) :
                                VisaPaid > 0 ? (bill.FinalValue ?? 0) - (bill.CashPaid ?? 0) : 0;

            if (billValue == 0)
                return bill;

            frmCashPay f = new frmCashPay(bill.FinalValue ?? 0);
            f.ShowDialog();

            var serverChanges = new List<ServerChangeDTO>();

            var refreshedBill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == bill.Id);

            if (PAid != null)
            {
                refreshedBill.Paid = PAid.Value;
                refreshedBill.Rest = PAid.Value - (refreshedBill.FinalValue ?? 0);
                PAid = null;
                btnOrder.Enabled = true;

                uow.db.SaveChanges();

                serverChanges.Add(new ServerChangeDTO
                {
                    connectionStr = uow.CS,
                    action = ServerAction.Update,
                    tableName = "tbl_SaleBills",
                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", refreshedBill.Id) },
                    machineId = uow.MachineId,
                    synchronization = uow.sync,
                    pos = uow.pos,
                    SysK = uow.SysK
                });

                foreach (var sc in serverChanges)
                    ServerChanges.SaveServerChanges(sc);
                return refreshedBill;
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckPaidAmount);
                cashPAid = VisaPaid = null;
                btnOrder.Enabled = true;
                return null;
            }
        }

        private void getUnFinishedOrderData(string id)
        {
            try
            {
                uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
                getBillTotal();
                AdditionsList.Clear();

                isAdding = true;

                // Permissions
                userHavePermission = uow.db.UsersPermissions.Where(p => p.IsDeleted != true)
                    .Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 127)
                    || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                // جلب بيانات الفاتورة
                var bill = uow.db.Database.SqlQuery<BillDataDto>(@"
                              SELECT sb.Id AS BillId, sb.Session_Id, sb.IsDone, sb.Count, sb.CountPerSession, sb.KidsAreaEndDate,sb.EntertainmentTaxValue,
                                     sb.CashPaid, sb.VisaPaid, sb.PaymentTypeId, sb.Type,
                                     sb.Client_Name, sb.Client_Phone, sb.Client_Address, sb.DeliveryAreaCostId,
                                     sb.SalaCaptinId, t.TableCategoryId, sb.TableId,
                                     sb.Date, sb.DiscountPercent,sb.EMenuBillId, sb.DiscountValue, sb.Service, sb.VatPercent, sb.VatValue,
                                     sb.ChargingCost, sb.RestPaid, sb.Notes, sb.TotalAfterDiscount, sb.CarColor, sb.CarType, sb.CarPlateNo, sb.IsManyMoneySafes , sb.Bill_Paid , sb.Bill_Rest
                              FROM tbl_SaleBills sb
                              LEFT JOIN tbl_Tables t ON sb.TableId = t.Id
                              WHERE sb.Id = @p0 and sb.SysK = @p1", id, uow.SysK).FirstOrDefault();

                if (bill == null) return;

                oldBillSessionId = bill.Session_Id;
                currentBillEmenuId = bill.EMenuBillId;
                oldBillIsDone = bill.IsDone;
                txtCount.Text = bill.Count.ToString();
                txtCountPerSession.Text = bill.CountPerSession.ToString();
                dtpKidsAreaEndDate.Value = bill.KidsAreaEndDate ?? DateTime.Now;

                if (bill.PaymentTypeId == 1) rdbNakdy.Checked = true;
                else rdpAagel.Checked = true;

                // ✅✅✅ لو MustUseMoneySafeForTrx = true ✅✅✅ 
                if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                {
                    cmbMoneySafe.Enabled = false;

                    gBVisa.Visible = false;
                    GBMoneySAfes.Visible = true;
                    rbVisaCash.Visible = false;
                    cbUseMoneySafe.Checked = true;

                    var safeTrxs = uow.db.tbl_MoneySafeTrxs
                        .Where(p => p.BillId == bill.BillId && p.IsDeleted != true)
                        .ToList();

                    // ✅✅✅ لو أكتر من خزنة ✅✅✅
                    if (safeTrxs.Count > 1)
                    {
                        cbPaymentMethods2.Checked = true;
                    }
                    // ✅✅✅ لو خزنة واحدة ✅✅✅
                    else if (safeTrxs.Count == 1)
                    {
                        var safeTrx = safeTrxs.First();
                        cmbMoneySafe.SelectedValue = safeTrx.SafeId;

                        if (safeTrx.SafeId == Program.Machine?.DefaultMainSafeId)
                            rdbMainSafe.Checked = true;
                        else if (safeTrx.SafeId == Program.Machine?.DefaultInstaSafeId)
                            rdbInsta.Checked = true;
                        else if (safeTrx.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
                            rdbVodaCash.Checked = true;
                        else
                            rdbMainSafe_CheckedChanged(null, null);

                    }
                }
                else
                {
                    if (bill.IsCashVisa ?? false)
                        rbVisaCash.Checked = true;
                    else if (bill.IsVisa ?? false)
                        rdbVisa.Checked = true;
                    else if (bill.IsManyMoneySafes ?? false)
                        cbPaymentMethods.Checked = true;
                    else if (uow.db.tbl_MoneySafeTrxs.Any(p => p.BillId == bill.BillId && p.IsDeleted != true)
                             && bill.IsManyMoneySafes != true
                             && (bill.IsVisa ?? false) == false
                             && (bill.IsCashVisa ?? false) == false)
                    {
                        cbUseMoneySafe.Visible = cmbMoneySafe.Visible = true;
                        cbUseMoneySafe.Checked = true;
                        cmbMoneySafe.SelectedValue = uow.db.tbl_MoneySafeTrxs
                            .FirstOrDefault(p => p.IsDeleted != true && p.BillId == bill.BillId)?.SafeId;

                    }
                    else
                    {
                        cbUseMoneySafe.Checked = false;
                        cmbMoneySafe.SelectedIndex = -1;
                        rdbCash.Checked = true;
                    }
                }



                // نفس منطق type
                if (bill.Type == "تيك اواي") { type = 0; ChooseType(); txtClientNameTakeAway.Text = bill.Client_Name ?? ""; txtPhoneTakeAwayClient.Text = bill.Client_Phone ?? ""; }
                if (bill.Type == "دليفري") { type = 1; ChooseType(); txtClientNameForDelivery.Text = bill.Client_Name ?? ""; txtPhoneForDelivery.Text = bill.Client_Phone ?? ""; richTextBox1.Text = bill.Client_Address ?? ""; cmbDeliveryArea.SelectedValue = bill.DeliveryAreaCostId ?? ""; }
                if (bill.Type == "صالة")
                {
                    type = 2;
                    ChooseType();
                    try
                    {
                        cmbTableCategories.SelectedValue = bill.TableCategoryId;
                        cmbCaptin.SelectedValue = bill.SalaCaptinId;
                        cmbTable.SelectedValue = bill.TableId;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(Messages.TableDataNeedsReselection);
                    }
                }
                if (bill.Type == "بالسيارة") { type = 3; ChooseType(); txtCarType.Text = bill.CarType ?? ""; txtCarColor.Text = bill.CarColor ?? ""; txtCarPlateNo.Text = bill.CarPlateNo ?? ""; }

                dateTimePicker1.Value = bill.Date;
                dgDetails.Rows.Clear();

                // جلب الـ Transactions
                var transactions = uow.db.Database.SqlQuery<TransactionDto>(@"
            SELECT tx.Id, tx.sale_bill_Id, tx.Product_Id, p.Name AS ProductName,
                   tx.ComponentId, c.Name AS ComponentName, tx.Quantity, tx.UnitId, u.ParentUnitId,
                   tx.UnitPrice, tx.TotalBeforeDiscont, tx.DiscountPercent, tx.DiscountValue, tx.TotalPrice,
                   tx.IsDeleted, tx.No, tx.RelatedTransactionId, tx.Notes
            FROM tbl_sale_bill_transactions tx
            LEFT JOIN tbl_product p ON tx.Product_Id = p.Id
            LEFT JOIN tbl_component c ON tx.ComponentId = c.Id
            LEFT JOIN tbl_units u ON tx.UnitId = u.Id
            WHERE tx.sale_bill_Id = @p0 and tx.Sysk = @p1
            ORDER BY tx.No
        ", id, uow.SysK).ToList();
                cmbStores.SelectedValue = uow.db.tbl_stock_permissions.FirstOrDefault(p => p.ConstraintRowId == bill.BillId && p.IsDeleted != true)?.store_id;
                // نفس منطق إضافة الصفوف
                int no = 1;
                foreach (var tx in transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId == null))
                {
                    bool isProduct = tx.Product_Id != null;

                    decimal quantity = tx.Quantity ?? 1;
                    decimal unitPrice = tx.UnitPrice ?? 0;
                    decimal discountPercent = tx.DiscountPercent ?? 0;
                    decimal discountVal = (tx.DiscountValue ?? 0).removeZeros();
                    decimal totalAfterDiscountt = ((quantity * unitPrice) - discountVal).removeZeros();

                    decimal vatPercent = decimal.TryParse(txtVatPercents.Text, out decimal v) ? v : 0;
                    decimal priceAfterVat = RoundCashier(unitPrice * (1 + vatPercent / 100)).removeZeros();
                    decimal totalAfterVat = RoundCashier(totalAfterDiscountt * (1 + vatPercent / 100)).removeZeros();

                    dgDetails.Rows.Add(
                        isProduct ? tx.Product_Id : tx.ComponentId,
                        isProduct ? tx.ProductName : tx.ComponentName,
                        quantity.ToString("G29"),
                        null,                        // ComboBox
                        unitPrice.ToString("G29"),   // سعر الوحدة

                        tx.TotalBeforeDiscont,// السعر بعد الضريبة
                        discountPercent.ToString("G29"),
                        discountVal.ToString("G29"),
                        totalAfterDiscountt.ToString("G29"),
                         priceAfterVat.ToString("G29"),// الإجمالي بعد الخصم
                        totalAfterVat.ToString("G29"),      // الإجمالي بعد الضريبة
                        isProduct,
                        tx.Notes ?? "",
                        null,
                        no,
                        tx.Id
                    );

                    var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

                    string sql = @"
        SELECT DISTINCT *
        FROM tbl_units u
        WHERE u.Id = @UnitId 
           OR u.ParentUnitId = @UnitId
           OR (u.ParentUnitId = @ParentUnitId AND u.ParentUnitId IS NOT NULL)
           OR u.Id = @ParentUnitId
    ";

                    var unitsIDList = uow.db.Database.SqlQuery<tbl_units>(
                        sql,
                        new SqlParameter("@UnitId", tx.UnitId ?? (object)DBNull.Value),
                        new SqlParameter("@ParentUnitId", tx.ParentUnitId ?? (object)DBNull.Value)
                    ).ToList();

                    cmb.DataSource = unitsIDList;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = tx.UnitId;

                    no++;
                }

                // نفس منطق الإضافات
                foreach (var tx in transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId != null))
                {
                    var mainTrx = transactions.FirstOrDefault(p => p.Id == tx.RelatedTransactionId);
                    int ItemRowNo = Convert.ToInt32(dgDetails.Rows.Cast<DataGridViewRow>()
                        .FirstOrDefault(row => row.Cells[dgvtTransactionId.Name].Value.ToString() == mainTrx.Id.ToString())?.Cells[dgvtRowCount.Name].Value);

                    AdditionsList.Add(new trxAdditions
                    {
                        AdditionProductId = tx.Product_Id,
                        AdditionProductName = tx.ProductName,
                        Id = tx.Id,
                        quantity = tx.Quantity,
                        totalPrice = tx.TotalPrice,
                        transactionId = tx.RelatedTransactionId,
                        transactionLineNo = mainTrx.No,
                        unitPrice = tx.UnitPrice,
                        unitId = tx.UnitId,
                        transactionProductId = mainTrx.Product_Id,
                        transactionProductName = mainTrx.ProductName,
                        ItemRowNo = ItemRowNo,
                        discountPer = tx.DiscountPercent,
                        discountVal = tx.DiscountValue,
                    });
                }

                // ---------------- حساب الإجماليات ----------------
                decimal ItemsTotal = dgDetails.Rows.Cast<DataGridViewRow>()
                    .Where(r => r.Cells[dgvtTotal.Name].Value != null && decimal.TryParse(r.Cells[dgvtTotal.Name].Value.ToString(), out _))
                    .Sum(r => Convert.ToDecimal(r.Cells[dgvtTotal.Name].Value ?? 0).removeZeros());

                lblItemsTotal.Text = (ItemsTotal).removeZeros().ToString();

                decimal AdditionsTotal = AdditionsList?.Sum(a => a?.totalPrice ?? 0) ?? 0;
                lblAdditionsTotal.Text = (AdditionsTotal).removeZeros().ToString();

                // ---------------- بيانات الفاتورة ----------------
                txtNotes.Text = txtBillNote.Text = bill?.Notes ?? "";

                decimal BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = BillTotal.removeZeros().ToString();

                txtDiscountPercentages.Text = (bill?.DiscountPercent ?? 0).removeZeros().ToString();
                txtDiscountValues.Text = (bill?.DiscountValue ?? 0).removeZeros().ToString();

                // ---------------- نسبة الخدمة ----------------
                decimal totalAfterDiscount = (bill?.TotalAfterDiscount ?? 0m) + (bill?.EntertainmentTaxValue ?? 0m);
                if (totalAfterDiscount == 0)
                {
                    txtsalaServicePercents.Text = "0";
                }
                else
                {
                    decimal servicePercent = (100 * (bill?.Service ?? 0) / totalAfterDiscount).removeZeros();
                    txtsalaServicePercents.Text = servicePercent.ToString("0.####"); // يزيل الأصفار الزائدة
                }

                // ---------------- باقي الحسابات ----------------
                txtSalaServiceValues.Text = (bill?.Service ?? 0).removeZeros().ToString();
                txtVatPercents.Text = (bill?.VatPercent ?? 0).removeZeros().ToString();
                txtVatValues.Text = (bill?.VatValue ?? 0).removeZeros().ToString();
                txtDeliveryService.Text = (bill?.ChargingCost ?? 0).removeZeros().ToString();

                decimal finalValue = (BillTotal + (bill?.EntertainmentTaxValue ?? 0) + (bill?.Service ?? 0) + (bill?.VatValue ?? 0) + (bill?.ChargingCost ?? 0)) - (bill?.DiscountValue ?? 0);
                txtFinals.Text = finalValue.removeZerosToStr();


                txtPaids.Text = (bill?.Bill_Paid ?? 0).removeZeros().ToString();

                txtRest.Text = (bill?.Bill_Rest ?? 0).removeZeros().ToString();

                checkEdit();
                isAdding = false;
            }
            catch (Exception ex)
            {
                isAdding = false;
            }
        }

        private void checkEdit()
        {
            if (currentBillId != null)
            {
                dgDetails.AllowUserToDeleteRows = false;
                if (!userHavePermission)
                {
                    panel2.Enabled = false;
                    gbDelivery.Enabled = false;
                    gbSala.Enabled = false;
                    gbTakeaway.Enabled = false;
                }
            }
            else
            {
                dgDetails.AllowUserToDeleteRows = true;
                panel2.Enabled = true;
                gbDelivery.Enabled = true;
                gbSala.Enabled = true;
                gbTakeaway.Enabled = true;
            }
        }

        private void RemoveAdditions(int rowNo)
        {
            var adds = AdditionsList
                .Where(x => x.ItemRowNo == rowNo)
                .ToList();

            foreach (var item in adds)
            {
                AdditionsList.Remove(item);
            }
        }

        private IQueryable<tbl_sale_bill_transactions> itemTransaction(int rowIndex)
        {
            if (rowIndex >= 0 && dgDetails.Rows[rowIndex] != null)
            {
                var id = dgDetails.Rows[rowIndex].Cells[0].Value.ToString();
                bool isProduct = (bool)dgDetails.Rows[rowIndex].Cells[dgvchIsItem.Name].Value;
                var billTx = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == currentBillId);
                if (isProduct)
                {
                    billTx = billTx.Where(p => p.Product_Id == id && p.ComponentId == null);
                }
                else
                {
                    billTx = billTx.Where(p => p.Product_Id == null && p.ComponentId == id);
                }
                return billTx;
            }
            return null;
        }

        private void updateBillWithMinCahrge(string id, string duration)
        {
            var serverChanges = new List<ServerChangeDTO>();

            int hours = Convert.ToInt32(duration.Split(':')[1].Replace(" ", ""));
            int mintes = Convert.ToInt32(duration.Split(':')[0].Replace(" ", ""));
            int newQ = mintes > 0 ? hours + 1 : hours;
            var trx = uow.db.tbl_sale_bill_transactions.FirstOrDefault(p => p.sale_bill_Id == id && p.Product_Id == Program.currentBranch.MinimumChargeItemId);
            if (trx != null)
            {
                if (trx.Quantity != newQ)
                {
                    trx.Quantity = newQ;
                    trx.DiscountPercent = 0;
                    trx.DiscountValue = 0;
                    if (newQ == 1)
                    {
                        trx.TotalBeforeDiscont = Program.currentBranch.MinimumChargePrice1;
                        trx.TotalPrice = trx.TotalBeforeDiscont;
                        trx.UnitPrice = trx.TotalBeforeDiscont / newQ;
                    }
                    else if (newQ == 2)
                    {
                        trx.TotalBeforeDiscont = Program.currentBranch.MinimumChargePrice1 + (Program.currentBranch.MinimumChargePrice2 ?? 0);
                        trx.TotalPrice = trx.TotalBeforeDiscont;
                        trx.UnitPrice = trx.TotalBeforeDiscont / newQ;
                    }
                    else
                    {
                        trx.TotalBeforeDiscont = Program.currentBranch.MinimumChargePrice1 + (Program.currentBranch.MinimumChargePrice2 ?? 0) + (Program.currentBranch.MinimumChargePrice3 ?? 0);
                        trx.TotalPrice = trx.TotalBeforeDiscont;
                        trx.UnitPrice = trx.TotalBeforeDiscont / newQ;
                    }

                    uow.db.SaveChanges();
                    serverChanges.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = ServerAction.Update,
                        tableName = "tbl_sale_bill_transactions",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos,
                        SysK = uow.SysK
                    });

                    var bill = uow.db.tbl_SaleBills.Find(id);
                    if (bill != null)
                    {
                        bill.Total = bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true).Sum(p => p.TotalBeforeDiscont);
                        bill.DiscountValue = bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true).Sum(p => p.DiscountValue);
                        bill.DiscountPercent = (bill.DiscountValue == null || bill.DiscountValue == 0) ? 0 : ((bill.Total ?? 0) / (bill.DiscountValue ?? 1)) * 100;
                        bill.TotalAfterDiscount = bill.Total + (bill.DiscountValue ?? 0);
                        bill.TotalAfterService = bill.TotalAfterDiscount + bill.Service;
                        bill.VatValue = (bill.VatPercent == null || bill.VatPercent == 0) ? 0 : (bill.TotalAfterService * bill.VatPercent) / 100;
                        bill.TotalAfterVat = bill.TotalAfterService + bill.VatValue;
                        bill.FinalValue = bill.TotalAfterVat + (bill.ChargingCost ?? 0);

                        uow.db.SaveChanges();
                        serverChanges.Add(new ServerChangeDTO
                        {
                            connectionStr = uow.CS,
                            action = ServerAction.Update,
                            tableName = "tbl_SaleBills",
                            keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                            machineId = uow.MachineId,
                            synchronization = uow.sync,
                            pos = uow.pos,
                            SysK = uow.SysK
                        });
                    }
                }
            }
        }

        private void setQuantity(string value)
        {
            bool changeQua = rbChangeQua.Checked;
            if (dgDetails.CurrentRow != null)
            {
                if (value == "C")
                {
                    if (changeQua)
                        dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = "1";
                    else
                        dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value = "0";
                }
                else
                {
                    if (cbAllowMultiNum.Checked)
                    {
                        string oldQua = "";
                        int currentCount = Convert.ToInt32(dgDetails.CurrentRow.Cells[dgvtRowCount.Name].Value);
                        if (isFirstChange == true)
                        {
                            isFirstChange = false;
                        }
                        else
                        {
                            if (changeQua)
                                oldQua = dgDetails.CurrentRow.Cells[dgvtQ.Name].Value?.ToString() ?? "1";
                            else
                                oldQua = dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value?.ToString() ?? "0";
                        }

                        if (oldQua == "0")
                        {
                            oldQua = "";
                        }
                        else if (value == "." && oldQua.Contains("."))
                        {
                            return;
                        }
                        else if (value != "." && value != "0" && Convert.ToDecimal(value) < 1)
                        {
                            if (changeQua)
                                dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = value;
                            else
                                dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value = value;
                            return;
                        }
                        string newQua = oldQua + value;

                        if (changeQua)
                            dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = newQua;
                        else
                            dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value = newQua;
                    }
                    else
                    {
                        if (changeQua)
                        {
                            if (value == "0")
                            {
                                dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = 1;
                                changeTotal = false;
                            }
                            else
                            {
                                dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = value;
                                changeTotal = false;
                            }
                        }
                        else
                        {
                            dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value = value;
                        }
                    }
                }
            }
        }

        private void showCategories()
        {
            if (panelCategoriesList.Visible == false)
            {
                panelCategoriesList.Visible = true;
                PanelItemsMaster.Visible = false;
            }
        }

        private void showItems()
        {
            if (PanelItemsMaster.Visible == false)
            {
                PanelItemsMaster.Visible = true;
                panelCategoriesList.Visible = false;
            }
        }

        public void updatePriceBasedOnSegment(string productId, string productUnitId, string UnitId, decimal newQua, int rowIndex, decimal defaultPrice)
        {
            List<tbl_productsPriceSegment> segments = null;
            segments = uow.db.tbl_productsPriceSegment.Where(p => p.IsDeleted != true && p.ProductId == productId && p.UnitId == UnitId).ToList();

            if (segments.Count > 0)
            {
                var segment = segments.FirstOrDefault(p => p.MinQ <= newQua && p.MaxQ >= newQua);
                if (segment != null)
                {
                    dgDetails.Rows[rowIndex].Cells[dgvtPrice.Name].Value = segment.Price;
                }
                else if (newQua > segments.Max(p => p.MaxQ))
                {
                    segment = segments.OrderByDescending(p => p.MaxQ).FirstOrDefault();
                    if (segment != null)
                        dgDetails.Rows[rowIndex].Cells[dgvtPrice.Name].Value = segment.Price;
                }
                else
                {
                    tbl_units itemUnit = uow.db.tbl_units.Find(productUnitId);
                    tbl_units unit = uow.db.tbl_units.Find(UnitId);

                    dgDetails.Rows[rowIndex].Cells[dgvtPrice.Name].Value = defaultPrice * (unit.QuantityFromParent ?? 1) / (itemUnit.QuantityFromParent ?? 1);
                }
            }
        }

        private void getTempBillData(string id)
        {
            try
            {
                reset();
                getBillTotal();
                AdditionsList.Clear();

                isAdding = true;
                userHavePermission = uow.db.UsersPermissions.Where(p => p.IsDeleted != true).Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 127) || Convert.ToBoolean(Program.CurrentUser.Is_Admin);
                TempSaleBill bill = uow.db.TempSaleBills.FirstOrDefault(p => p.Id == id);
                txtCount.Text = bill.Count.ToString();
                //currentBillId

                if (bill.type == "دليفري")
                {
                    type = 1;
                    ChooseType();
                    txtClientNameForDelivery.Text = bill.Client_Name ?? "";
                    txtPhoneForDelivery.Text = bill.Client_Phone ?? "";
                    richTextBox1.Text = bill.Client_Address ?? "";
                }

                dateTimePicker1.Value = bill.Date;
                dgDetails.Rows.Clear();
                int no = 1;
                foreach (TempTransaction tx in bill.TempTransactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId == null).OrderBy(p => p.No))
                {
                    bool isProduct = tx.Product_Id != null;

                    decimal quantity = tx.Quantity ?? 1;
                    decimal unitPrice = tx.UnitPrice ?? 0;
                    decimal discountPercent = tx.DiscountPercent ?? 0;
                    decimal discountVal = (tx.DiscountValue ?? 0).removeZeros();
                    decimal totalAfterDiscount = ((quantity * unitPrice) - discountVal).removeZeros();

                    decimal vatPercent = decimal.TryParse(txtVatPercents.Text, out decimal v) ? v : 0;
                    decimal priceAfterVat = (unitPrice * (1 + vatPercent / 100)).removeZeros();
                    decimal totalAfterVat = (totalAfterDiscount * (1 + vatPercent / 100)).removeZeros();

                    dgDetails.Rows.Add(
                        isProduct ? tx.Product_Id : tx.ComponentId,
                        isProduct ? tx.tbl_product.Name : tx.tbl_component.Name,
                        quantity.ToString("G29"),
                        null,                        // ComboBox
                        unitPrice.ToString("G29"),   // Unit Price
                                                     // Price After VAT
                        discountPercent.ToString("G29"),
                        discountVal.ToString("G29"),
                        totalAfterDiscount.ToString("G29"),
                         priceAfterVat.ToString("G29"),// Total After Discount
                        totalAfterVat.ToString("G29"),      // Total After VAT
                        isProduct,
                        tx.Notes ?? "",
                        null,
                        no,
                        tx.Id
                    );

                    no++;

                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units
                                        .Where(p => p.Id == tx.UnitId
                                                 || p.ParentUnitId == tx.UnitId
                                                 || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null)
                                                 || p.Id == tx.tbl_units.ParentUnitId)
                                        .Distinct()
                                        .ToList();

                    cmb.DataSource = unitsIDList;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = tx.UnitId;
                }


                foreach (TempTransaction tx in bill.TempTransactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId != null).OrderBy(p => p.No))
                {
                    var mainTrx = uow.db.TempTransactions.FirstOrDefault(p => p.Id == tx.RelatedTransactionId);
                    int ItemRowNo = Convert.ToInt32(dgDetails.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[dgvtTransactionId.Name].Value.ToString() == mainTrx.Id)?.Cells[dgvtRowCount.Name].Value);
                    AdditionsList.Add(new trxAdditions
                    {
                        AdditionProductId = tx.Product_Id,
                        AdditionProductName = tx.Name,
                        Id = tx.Id,
                        quantity = tx.Quantity,
                        totalPrice = tx.TotalPrice,
                        transactionId = tx.RelatedTransactionId,
                        transactionLineNo = mainTrx.No,
                        unitPrice = tx.UnitPrice,
                        unitId = tx.UnitId,
                        transactionProductId = mainTrx.Product_Id,
                        transactionProductName = mainTrx.Name,
                        ItemRowNo = ItemRowNo,
                        discountPer = tx.DiscountPercent,
                        discountVal = tx.DiscountValue,
                    });
                }
                decimal BillTotal = 0;
                decimal ItemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                    ItemsTotal += total.removeZeros();
                }
                lblItemsTotal.Text = (ItemsTotal).removeZeros().ToString();
                decimal AdditionsTotal = 0;

                foreach (var item in AdditionsList)
                {
                    AdditionsTotal += item.totalPrice.Value;
                }
                lblAdditionsTotal.Text = (AdditionsTotal).removeZeros().ToString();

                BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = BillTotal.ToString();
                txtDiscountPercentages.Text = bill.DiscountPercent.Value.removeZeros().ToString();
                txtDiscountValues.Text = bill.DiscountValue.Value.removeZeros().ToString();
                txtsalaServicePercents.Text = (100 * (bill.Service ?? 0) / (bill.TotalAfterDiscount ?? 1)).removeZeros().ToString();
                txtSalaServiceValues.Text = (bill.Service ?? 0).removeZeros().ToString();
                txtVatPercents.Text = (bill.VatPercent ?? 0).removeZeros().ToString();
                txtVatValues.Text = (bill.VatValue ?? 0).removeZeros().ToString();
                txtDeliveryService.Text = bill.ChargingCost.Value.removeZeros().ToString();

                txtFinals.Text = ((BillTotal + bill.Service.Value + bill.VatValue.Value + bill.ChargingCost ?? 0) - bill.DiscountValue.Value).removeZerosToStr();

                txtPaids.Text = ((BillTotal + bill.Service.Value + bill.VatValue.Value + bill.ChargingCost ?? 0) - bill.DiscountValue.Value).removeZerosToStr();


                checkEdit();
                isAdding = false;
            }
            catch
            {
                isAdding = false;
            }
        }

        #endregion

        #region Buttons

        private void button1_Click(object sender, EventArgs e)
        {
            new frmMenuItem().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            txtDeliveryService.Text = "0";
            txtsalaServicePercents.Text = "0";
            txtSalaServiceValues.Text = "0";

            type = 0;

            ChooseType();
            txtBarcode.Focus();
            getBillTotal();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            txtsalaServicePercents.Text = "0";
            txtSalaServiceValues.Text = "0";

            type = 1;

            ChooseType();
            txtBarcode.Focus();
            getBillTotal();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            txtDeliveryService.Text = "0";

            type = 2;

            ChooseType();
            getBillTotal();

        }

        private void btnOnCarOrder_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 3;
            txtDeliveryService.Text = "0";
            txtSalaServiceValues.Text = "0";
            txtsalaServicePercents.Text = "0";

            ChooseType();
            getBillTotal();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (ImportantFunctions.CheckPermission(sender) == false)
                    return;

                var f = new frmCustomersAddEdit().ShowDialog();

                ImportantFunctions.setAutoCompleteTextBox(txtClientNameForDelivery, "client_name", "tbl_clients", " (Is_Deleted<>1 or Is_Deleted is null)", "client_name");
                ImportantFunctions.setAutoCompleteTextBox(txtPhoneForDelivery, "PhoneNo", "ClientPhones", " (IsDeleted<>1 or IsDeleted is null)", "PhoneNo");
            }
            catch (Exception)
            {

                throw;
            }



        }



        private void button4_Click_2(object sender, EventArgs e)
        {
            showItems();
            LoadComponents();
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            isPrint = false;
            FinishOrder();
            reset();
        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            isPrint = true;
            FinishOrder();
            isPrint = false;
        }

        private void AttachContextMenuToGrids()
        {
            // ربط الحدث لجدول الدليفري والجدول الرئيسي
            dgvDeleveryOrders.MouseDown += Grid_MouseDown;
            dataGridView1.MouseDown += Grid_MouseDown;
        }

        private void Grid_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                DataGridView grid = sender as DataGridView;
                if (grid == null) return;

                var hit = grid.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    grid.ClearSelection();

                    // 1. تحديد الصف كاملاً
                    grid.Rows[hit.RowIndex].Selected = true;

                    // 2. تعيين CurrentCell لأول خلية ظاهرة فقط لمنع خطأ Invisible Cell Exception
                    DataGridViewCell firstVisibleCell = grid.Rows[hit.RowIndex].Cells
                        .Cast<DataGridViewCell>()
                        .FirstOrDefault(c => c.Visible);

                    if (firstVisibleCell != null)
                    {
                        grid.CurrentCell = firstVisibleCell;
                    }

                    // 3. جلب الـ ID باستخدام نفس أسماء الأعمدة المعرفة لديك
                    string selectedId = GetBillIdFromSpecificRow(grid, hit.RowIndex);

                    // 4. جلب نوع الطلب بآمان
                    string billType = GetCellValueByName(grid.Rows[hit.RowIndex], Messages.Type);

                    if (string.IsNullOrEmpty(selectedId)) return;

                    ContextMenuStrip contextMenu = new ContextMenuStrip();

                    // إظهار خيار الطيار فقط إذا كانت الفاتورة دليفري أو النقر داخل جدول الدليفري
                    // يظهر الخيار إما إذا كنا داخل جدول الدليفري المخصص
                    // أو إذا كنا في dataGridView1 ونوع الطلب مسجل فيه كـ "دليفري"
                    bool isDeliveryOrder = (grid == dgvDeleveryOrders) ||
                                           (grid == dataGridView1 && billType == "دليفري");

                    if (isDeliveryOrder)
                    {
                        var itemDelivery = new ToolStripMenuItem(Messages.SelectChangeDeliveryDriver);
                        itemDelivery.Click += (s, ev) => AssignDeliveryMan(selectedId);
                        contextMenu.Items.Add(itemDelivery);

                        contextMenu.Items.Add(new ToolStripSeparator());
                    }

                    // خيار الطباعة المباشرة
                    var itemPrint = new ToolStripMenuItem(Messages.PrintInvoiceWithIcon);
                    itemPrint.Click += (s, ev) => PrintBillDirectly(selectedId);
                    contextMenu.Items.Add(itemPrint);

                    // إظهار القائمة مكان الماوس
                    contextMenu.Show(grid, e.Location);
                }
            }
        }

        /// <summary>
        /// دالة مساعدة تجلب الـ ID من الصف المحدد معتمدة على أعمدتك المحددة في GetSelectedBillId
        /// </summary>
        private string GetBillIdFromSpecificRow(DataGridView grid, int rowIndex)
        {
            var row = grid.Rows[rowIndex];

            if (grid == dgvDeleveryOrders && dataGridViewTextBoxColumn13 != null && grid.Columns.Contains(dataGridViewTextBoxColumn13.Name))
                return row.Cells[dataGridViewTextBoxColumn13.Name].Value?.ToString();

            if (grid == dgvSalaOrders && dataGridViewTextBoxColumn25 != null && grid.Columns.Contains(dataGridViewTextBoxColumn25.Name))
                return row.Cells[dataGridViewTextBoxColumn25.Name].Value?.ToString();

            if (grid == dgvTekaWayOrders && dataGridViewTextBoxColumn1 != null && grid.Columns.Contains(dataGridViewTextBoxColumn1.Name))
                return row.Cells[dataGridViewTextBoxColumn1.Name].Value?.ToString();

            if (grid == dataGridView1 && Id != null && grid.Columns.Contains(Id.Name))
                return row.Cells[Id.Name].Value?.ToString();

            // Fallback: قراءة أول خلية في الصف مباشرة إذا لم يطابق اسم الجدول
            return row.Cells[0].Value?.ToString();
        }

        /// <summary>
        /// دالة مساعدة لقراءة قيمة خلية بآمان
        /// </summary>
        private string GetCellValueByName(DataGridViewRow row, string columnNameOrHeader)
        {
            if (row?.DataGridView == null) return string.Empty;

            // 1. البحث أولاً عن طريق اسم العمود البرمجي (Name)
            if (row.DataGridView.Columns.Contains(columnNameOrHeader))
            {
                return row.Cells[columnNameOrHeader].Value?.ToString();
            }

            // 2. البحث عن طريق عنوان العمود الظاهر (HeaderText)
            foreach (DataGridViewColumn col in row.DataGridView.Columns)
            {
                if (col.HeaderText != null && col.HeaderText.Trim().Equals(columnNameOrHeader.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return row.Cells[col.Index].Value?.ToString();
                }
            }

            return string.Empty;
        }

        // دالة تحديد الطيار
        private void AssignDeliveryMan(string billId)
        {
            if (string.IsNullOrEmpty(billId)) return;

            FrmChooseDelivery frm = new FrmChooseDelivery(billId, isPrint);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // تحديث الشبكة فوراً بعد اختيار الطيار
                updateOrdersList();
            }
        }

        // دالة الطباعة المباشرة بدون إجبار على اختيار طيار
        private void PrintBillDirectly(string billId)
        {
            if (!ImportantFunctions.CheckPermission(212))
                return;

            if (string.IsNullOrEmpty(billId)) return;

            using (var localUow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id))
            {
                tbl_SaleBills bill = localUow.db.tbl_SaleBills
                    .AsNoTracking()
                    .FirstOrDefault(p => p.Id == billId);

                if (bill != null)
                {
                    ReportFunctions.printSaleBill2(bill, null, null, null, null);
                    updateOrdersList();
                }
            }
        }

        private void btnPrint_Click_2(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            // 1. جلب الـ ID الخاص بالطلب المحدد من الجدول النشط حالياً
            string selectedId = GetSelectedBillId();

            if (string.IsNullOrEmpty(selectedId))
            {
                MessageBox.Show(Messages.SelectInvoiceFirst, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. قراءة الفاتورة بـ AsNoTracking لضمان جلب أحدث بيانات بدون Caching
            using (var localUow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id))
            {
                tbl_SaleBills bill = localUow.db.tbl_SaleBills
                    .AsNoTracking()
                    .FirstOrDefault(p => p.Id == selectedId);

                if (bill == null)
                {
                    MessageBox.Show(Messages.InvoiceNotFoundDb, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (bill.type == "دليفري")
                {
                    FrmChooseDelivery frm = new FrmChooseDelivery(bill.Id, isPrint);
                    frm.ShowDialog();

                    // إمكانية إعادة تحميل الفاتورة بعد اختيار الطيار إذا تم تعديلها داخل FrmChooseDelivery
                    bill = localUow.db.tbl_SaleBills.AsNoTracking().FirstOrDefault(p => p.Id == selectedId);
                }

                ReportFunctions.printSaleBill2(bill, null, null, null, null);
            }

            // 3. تحديث قائمة الطلبات فوراً
            updateOrdersList();
        }

        private DialogResult ShowEditConfirmationDialog(int? count, int? countPerSession, string type, decimal? finalValue)
        {
            Form msgForm = new Form()
            {
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(420, 240),
                MaximizeBox = false,
                MinimizeBox = false,
                TopMost = true,
                Text = Messages.ConfirmEditOrder,
                ShowInTaskbar = false,
                BackColor = Color.White
            };

            // السؤال العادي
            Label lblQuestion = new Label()
            {
                Text = Messages.ConfirmEditSelectedOrder,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Regular)
            };

            // بيانات الأوردر بالخط العريض
            int? orderNum = Program.currentBranch.IsCountPerSession == true ? countPerSession : count;
            Label lblData = new Label()
            {
                Text = $"{Messages.OrderNumberLabelWithColon} {orderNum}{Environment.NewLine}" +
                       $"{Messages.OrderTypeLabelWithColon} {type}{Environment.NewLine}" +
                       $"{Messages.TotalLabelWithColon} {finalValue}",
                Location = new Point(20, 55),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold), // الخط العريض
                ForeColor = Color.DarkBlue
            };

            // أزرار نعم ولا
            Button btnYes = new Button() { Text = Messages.Yes, DialogResult = DialogResult.Yes, Width = 85, Height = 35, Location = new Point(210, 155), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.LightGreen };
            Button btnNo = new Button() { Text = Messages.No, DialogResult = DialogResult.No, Width = 85, Height = 35, Location = new Point(305, 155), Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.LightCoral };

            msgForm.Controls.AddRange(new Control[] { lblQuestion, lblData, btnYes, btnNo });
            msgForm.AcceptButton = btnYes;
            msgForm.CancelButton = btnNo;

            return msgForm.ShowDialog();
        }

        private void OrdersGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد من أن النقر ليس على رأس الأعمدة
            if (e.RowIndex < 0) return;

            var grid = sender as DataGridView;
            if (grid == null || grid.CurrentRow == null) return;

            if (!ImportantFunctions.CheckPermission(127))
                return;

            string billId = grid.CurrentRow.Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(billId)) return;

            // 1. جلب بيانات سريعة جداً للعرض فقط (بدون تحميل العناصر عشان ميأثرش على الأداء)
            var billPreview = uow.db.tbl_SaleBills
                .Where(p => p.Id == billId)
                .Select(p => new { p.Count, p.CountPerSession, p.type, p.FinalValue })
                .FirstOrDefault();

            if (billPreview == null) return;
            var orderTypeLocalized = GetOrderTypeByLocale(billPreview.type, locale);
            // 2. عرض رسالة التأكيد بالبيانات بالخط العريض
            if (ShowEditConfirmationDialog(billPreview.Count, billPreview.CountPerSession, orderTypeLocalized, billPreview.FinalValue) != DialogResult.Yes)
                return;

            // 3. إذا وافق، نكمل باقي كود التعديل الطبيعي
            currentBillId = billId;
            getUnFinishedOrderData(billId);
            btnCalcTime_Click(null, null);

            // التحقق من الصلاحية
            bool hasPermission = uow.db.UsersPermissions.Any(p => p.IsDeleted != true && p.UserId == Program.Casher_Id && p.PermissionID == 224);

            // تفعيل أو تعطيل منطقة التوصيل بناءً على الصلاحية
            cmbDeliveryArea.Enabled = hasPermission && !Convert.ToBoolean(Program.CurrentUser.Is_Admin);
        }


        private void RestoreGridSelection(DataGridView grid, string targetId)
        {
            if (grid == null || string.IsNullOrEmpty(targetId) || grid.Rows.Count == 0) return;

            try
            {
                grid.ClearSelection();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    // الـ ID دائماً في العمود 0
                    if (row.Cells[0].Value?.ToString() == targetId)
                    {
                        row.Selected = true;

                        // البحث عن أول خلية مرئية لتغطيتها (تفادي الأخطاء إذا كان العمود الأول مخفي)
                        var targetCell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible && c.ColumnIndex > 0);

                        // إذا لم يجد عمود مرئي بعد العمود 0، يأخذ العمود 0 نفسه
                        if (targetCell == null)
                            targetCell = row.Cells[0];

                        grid.CurrentCell = targetCell;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ بصمت في حال حدوثه
                System.IO.File.AppendAllText("log.txt", $"Selection Error: {ex.Message}\n");
            }
        }

        private void dgvDeleveryOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvDeleveryOrders.Rows.Count) return;

            var row = dgvDeleveryOrders.Rows[e.RowIndex];

            // افترضنا أن اسم الطيار موجود في العمود الأخير أو يمكنك الوصول له باسم العمود
            string driverName = row.Cells["dgvtDeliveryMan"].Value?.ToString(); // استبدل DriverNameColumn باسم العمود لديك

            if (string.IsNullOrWhiteSpace(driverName))
            {
                row.DefaultCellStyle.BackColor = Color.LightYellow;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
        }


        private string GetSelectedBillId()
        {
            // ترتيب الجداول حسب الأولوية (الذي عليه الفوكس أولاً، ثم الظاهر)
            var grids = new[] { dgvDeleveryOrders, dgvSalaOrders, dgvTekaWayOrders, dataGridView1 };

            // 1. البحث في الجدول الذي يحتوي على التركيز (Focus) حالياً
            var focusedGrid = grids.FirstOrDefault(g => g.Focused);
            if (focusedGrid?.CurrentRow != null)
                return focusedGrid.CurrentRow.Cells[0].Value?.ToString();

            // 2. إذا لم يكن هناك فوكس، نأخذ أول جدول ظاهر ومحدد فيه صف
            var visibleGrid = grids.FirstOrDefault(g => g.Visible && g.CurrentRow != null);
            if (visibleGrid != null)
                return visibleGrid.CurrentRow.Cells[0].Value?.ToString();

            return null;
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgDetails.CurrentRow == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        Messages.SelectRow,
                        Messages.Attention,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (currentBillId != null)
                {
                    if (!ImportantFunctions.CheckPermission(205))
                        return;
                }

                var row = dgDetails.CurrentRow;

                // 📝 1. جلب بيانات الصنف والكمية قبل عملية الحذف
                string itemName = row.Cells["Namee"].Value?.ToString() ?? "صنف غير معرف";
                string itemQty = row.Cells["dgvtQ"].Value?.ToString() ?? "0";

                // ===== رقم الصف =====
                int rowNo = Convert.ToInt32(row.Cells[dgvtRowCount.Name].Value);

                // ===== حذف الإضافات =====
                RemoveAdditions(rowNo);

                // ===== تنفيذ الحذف =====
                dgDetails.Rows.Remove(row);
                calculateDiscountFromDataGridView();
                getBillTotal();

                // ========================================================
                // 🛰️ 2. تسجيل حركة حذف الصنف عبر الزر في الـ Log
                // ========================================================
                bool isEdit = currentBillId != null;

                string screenName = isRefund ? "شاشة مرتجع بيع" : "شاشة البيع";
                string actionName = isRefund ? "حذف صنف من مرتجع" : "حذف صنف من أوردر";

                // جلب رقم الفاتورة من الأداة txtBillNo (تأكد من اسمها لديك، قد تكون txtId أو txtBillId)
                string billNo = "0";

                if (branch?.IsCountPerSession == true && isRefund != true)
                {
                    billNo = txtCountPerSession.Text; // إذا كان فرعي/لكل وردية
                }
                else
                {
                    billNo = txtCount.Text; // إذا كان تسلسلي عام للفاتورة
                }

                string billNoText = isEdit ? $" في الفاتورة رقم {billNo}" : " أثناء إنشاء الفاتورة";
                string actionDetails = $"[من زر حذف] تم حذف الصنف [{itemName}] بكمية ({itemQty}){billNoText}";

                d.InsertIntoLog(
                    "tbl_SaleBills",
                    screenName,
                    actionName,
                    actionDetails,
                    null,
                    null,
                    currentBillId
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            reset();
            AdditionsList.Clear();
            getBillTotal();
            txtBarcode.Focus();
        }

        private void button28_Click(object sender, EventArgs e)
        {
            // حماية من الخطأ: الخروج من الدالة إذا لم يكن هناك صف محدد
            if (dgDetails.CurrentRow == null)
                return;

            changeTotal = false;
            setQuantity(((Button)sender).Tag.ToString());

            decimal Q = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtQ.Name].Value?.ToString(), out decimal qVal) ? qVal : 1;
            decimal discountPer = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value?.ToString(), out decimal dVal) ? dVal : 0;
            decimal vatPercent = decimal.TryParse(txtVatPercents.Text, out decimal vVal) ? vVal : 0;

            string productId = dgDetails.CurrentRow.Cells[barcode.Name].Value?.ToString();

            decimal Price = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value?.ToString(), out decimal pVal) ? pVal : 0;
            decimal PriceAfterVat = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtPriceAfterVat.Name].Value?.ToString(), out decimal pavVal) ? pavVal : 0;
            decimal Total = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value?.ToString(), out decimal tVal) ? tVal : 0;
            decimal TotalAfterDiscount = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value?.ToString(), out decimal tadVal) ? tadVal : 0;
            decimal TotalAfterVat = decimal.TryParse(dgDetails.CurrentRow.Cells[dgvtTotalAfterVat.Name].Value?.ToString(), out decimal tavVal) ? tavVal : 0;

            if (rbChangeQua.Checked)
            {
                if (Program.currentBranch.MinimumChargeItemId == productId)
                {
                    changeTotal = true;
                    dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value = 0;
                    dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = 0;

                    if (Q == 1)
                        dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Program.currentBranch.MinimumChargePrice1;
                    else if (Q == 2)
                        dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Program.currentBranch.MinimumChargePrice1 + (Program.currentBranch.MinimumChargePrice2 ?? 0);
                    else
                        dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Program.currentBranch.MinimumChargePrice1 + (Program.currentBranch.MinimumChargePrice2 ?? 0) + (Program.currentBranch.MinimumChargePrice3 ?? 0);

                    dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value;
                }
                else
                {
                    Total = Math.Round(Q * Price, 2);
                    decimal disValue = Math.Round(Total * discountPer / 100, 2);
                    TotalAfterDiscount = Total - disValue;
                    decimal vatValue = Math.Round(TotalAfterDiscount * vatPercent / 100, 2);
                    TotalAfterVat = TotalAfterDiscount + vatValue;

                    dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Total;
                    dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                    dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount;
                    dgDetails.CurrentRow.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat;

                    PriceAfterVat = Math.Round(Price * (1 + vatPercent / 100), 2);
                    dgDetails.CurrentRow.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat;
                }
            }
            // ================= Price Changed =================
            else if (rbChangePrice.Checked)
            {
                Total = Math.Round(Q * Price, 2);
                decimal disValue = Math.Round(Total * discountPer / 100, 2);
                TotalAfterDiscount = Total - disValue;
                decimal vatValue = Math.Round(TotalAfterDiscount * vatPercent / 100, 2);
                TotalAfterVat = TotalAfterDiscount + vatValue;

                dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Total;
                dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount;
                dgDetails.CurrentRow.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat;

                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));
                dgDetails.CurrentRow.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat;
            }

            calculateDiscountFromDataGridView();
            getBillTotal();
        }

        private void btnTables_Click(object sender, EventArgs e)
        {
            frmTablesViewerNew frm = new frmTablesViewerNew(true);
            frm.ShowDialog();
            if (frm.selectedOrderId != null)
            {
                currentBillId = frm.selectedOrderId;
                getUnFinishedOrderData(currentBillId);
            }
            else if (frm.selectedTableId != null)
            {
                type = 2;
                cmbTableCategories.SelectedValue = frm.selectedTableCategoryId;
                cmbTable.SelectedValue = frm.selectedTableId;
                ChooseType();
            }

            frm.selectedOrderId = null;
            frm.selectedTableCategoryId = null;
            frm.selectedTableId = null;
            frm.Dispose();
            updateOrdersList();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            showCategories();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            string phone = txtPhoneForDelivery.Text;
            var clientphone = uow.db.ClientPhones.FirstOrDefault(p => p.IsDeleted != true && p.PhoneNo == phone);

            if (clientphone != null)
            {
                var client = uow.db.tbl_clients.FirstOrDefault(p => p.Is_Deleted != true && p.Id == clientphone.ClientId);
                if (client != null)
                {
                    frmCustomerOrders frm = new frmCustomerOrders(client);
                    frm.ShowDialog();
                }
            }
        }

        private void button32_Click(object sender, EventArgs e)
        {
            string categoryID = ImportantFunctions.ExecuteScaler("select top 1 Id from tbl_categories where is_additions=1 and (IsDeleted <> 1)")?.ToString();
            if (categoryID != null)
            {
                LoadItems(categoryID);
                showItems();
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoAdditions);
            }
        }

        private void button33_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow != null)
            {
                string ProductId = dgDetails.CurrentRow.Cells[0].Value.ToString();
                int no = Convert.ToInt32(dgDetails.CurrentRow.Cells[dgvtRowCount.Name].Value.ToString());
                var adds = AdditionsList.Where(x => x.ItemRowNo == no).ToList();
                frmAdditions frm = new frmAdditions(adds);
                frm.ShowDialog();
                getBillTotal();
            }
        }

        private void btnCalcTime_Click(object sender, EventArgs e)
        {
            if (Program.currentBranch.IsKidsArea == true)
            {
                if (currentBillId == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartInvoiceToCalculateTime);

                    return;
                }

                var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == currentBillId);
                if (bill == null) return;

                DateTime billDate = bill.Date;
                DateTime billEndDate = DateTime.Now;

                // هل يوجد أي صف وحدته "ساعة"؟
                bool hasHourUnit = dgDetails.Rows.Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow)
                    .Any(r =>
                    {
                        var val = r.Cells[3].EditedFormattedValue?.ToString();
                        return val == "ساعة";
                    });

                if (!hasHourUnit)
                {
                    return; // مفيش ولا صف ساعة → اخرج
                }
                // فرق الوقت بالدقائق
                double minutes = (billEndDate - billDate).TotalMinutes;

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)row.Cells[3];
                    if (cmb.EditedFormattedValue == null) continue;

                    string name = cmb.EditedFormattedValue.ToString();
                    if (name != "ساعة") continue;

                    string itemId = row.Cells[barcode.Name].Value?.ToString();
                    if (string.IsNullOrEmpty(itemId)) continue;

                    // تحويل الوقت لساعات
                    double hours = minutes / 60;

                    // أقل قيمة نص ساعة
                    if (hours < 0.5) hours = 0.5;

                    // تقريب أي جزء من الساعة للأعلى (ceil)
                    hours = Math.Ceiling(hours);

                    row.Cells[dgvtQ.Name].Value = hours;

                    string unitId = row.Cells[cmbUnitId.Name].Value?.ToString();
                    var item = uow.db.tbl_product.Find(itemId);
                    if (item != null)
                    {
                        updatePriceBasedOnSegment(
                            item.Id,
                            item.UnitId,
                            unitId,
                            Convert.ToDecimal(hours),
                            dgDetails.Rows.IndexOf(row),
                            item.PriceList
                        );
                    }
                }

                getBillTotal();
            }
            else
            {
                if (currentBillId == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartInvoiceToCalculateTime);
                    return;
                }
                else
                {
                    var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == currentBillId);
                    DateTime billDate = bill.Date;
                    DateTime billEndDate = DateTime.Now;
                    var Minutes = (billEndDate - billDate).TotalMinutes;
                    var Qu = Minutes / 60;


                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)row.Cells[3];
                        if (cmb.EditedFormattedValue != null)
                        {
                            string name = cmb.EditedFormattedValue.ToString();
                            if (name == "ساعة")
                            {
                                string itemId = row.Cells[barcode.Name].Value.ToString();
                                if (Program.currentBranch.MinimumChargeItemId == itemId)
                                {
                                    int hours = Convert.ToInt32(Math.Ceiling(Minutes / 60));
                                    row.Cells[dgvtQ.Name].Value = hours;
                                }
                                else
                                {
                                    row.Cells[dgvtQ.Name].Value = Qu;
                                }
                                string unitId = row.Cells[cmbUnitId.Name].Value.ToString();
                                var item = uow.db.tbl_product.Find(itemId);
                                if (item != null)
                                    updatePriceBasedOnSegment(item.Id, item.UnitId, unitId, Convert.ToDecimal(Qu.ToString()), dgDetails.Rows.IndexOf(row), item.PriceList);
                            }
                        }
                    }
                    getBillTotal();
                }
            }
        }

        private void btnOrder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Add)
            {
                txtBarcode.Focus();
            }
        }

        private void button35_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            DataGridView activeGrid = null;

            if (tabControl1.SelectedTab == tabPage3)
                activeGrid = dgvDeleveryOrders;
            else if (tabControl1.SelectedTab == tabPage4)
                activeGrid = dgvSalaOrders;
            else if (tabControl1.SelectedTab == tabPage2)
                activeGrid = dgvTekaWayOrders;
            else if (tabControl1.SelectedTab == tabPage1)
                activeGrid = dataGridView1;

            if (activeGrid == null || activeGrid.Rows.Count == 0)
                return;


            if (activeGrid.SelectedRows.Count != 2)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustSelectTwoOrders);
                return;
            }

            string firstId = activeGrid.SelectedRows[0].Cells[0].Value?.ToString();
            string secondId = activeGrid.SelectedRows[1].Cells[0].Value?.ToString();

            if (string.IsNullOrEmpty(firstId) || string.IsNullOrEmpty(secondId))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustSelectTwoValidOrders);
                return;
            }

            new FrmMoveItemsBetweenSaleBills(firstId, secondId).ShowDialog();
            updateOrdersList();
        }

        private void btnChooseClientAddress_Click_1(object sender, EventArgs e)
        {
            try
            {
                string phone = txtPhoneForDelivery.Text.Trim();

                var clientId = uow.db.ClientPhones
                    .FirstOrDefault(p => p.IsDeleted != true && p.PhoneNo == phone)?
                    .ClientId;

                if (clientId != null)
                {
                    FrmChooseClientAddress frm = new FrmChooseClientAddress(clientId);
                    frm.ShowDialog();

                    if (!string.IsNullOrWhiteSpace(ClientAddress))
                    {
                        // تحديث العنوان في الشاشة
                        richTextBox1.Text = ClientAddress;

                        string address = ClientAddress.Trim();

                        if (address.Length >= 0)
                        {
                            // البحث عن آخر فاتورة بنفس العنوان
                            var lastBill = uow.db.tbl_SaleBills
                                .Where(p => p.Client_Address == address && p.ChargingCost != 0)
                                .OrderByDescending(p => p.Date)
                                .Select(p => new { p.ChargingCost, p.DeliveryAreaCostId })
                                .FirstOrDefault();

                            if (lastBill != null)
                            {
                                // تعيين تكلفة التوصيل
                                txtDeliveryService.Text = lastBill.ChargingCost.ToString();

                                // تحديد المنطقة لو موجودة
                                if (lastBill.DeliveryAreaCostId == null)
                                {
                                    cmbDeliveryArea.SelectedIndex = -1;
                                }
                                else
                                {
                                    cmbDeliveryArea.SelectedValue = lastBill.DeliveryAreaCostId;
                                }
                            }
                            else
                            {
                                // في حال مفيش فاتورة سابقة بنفس العنوان، نرجع لتكلفة الفرع الافتراضية
                                var branchCost = uow.db.tbl_branches
                                    .Where(p => p.Id == Program.currentBranch.Id)
                                    .Select(p => p.ChargingCost)
                                    .FirstOrDefault() ?? 0;

                                txtDeliveryService.Text = branchCost.ToString();
                                cmbDeliveryArea.SelectedIndex = -1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in btnChooseClientAddress_Click_1: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            var f = new frmAddCustomersPayment().ShowDialog();
        }

        private void gunaAdvenceButton2_Click(object sender, EventArgs e)
        {
            new FrmNotAcceptedTempBills().ShowDialog();
            getTempBillData(_TempBillId);
        }

        private void btnEMenuOrders_Click(object sender, EventArgs e)
        {
            new EMenuForms.FrmEMenuOrders(cmbStores.SelectedValue?.ToString()).ShowDialog();
            updateOrdersList();
        }

        private void btnOpenCashDrawer_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            const string ESC = "\u001B";
            const string p = "\u0070";
            const string m = "\u0000";
            const string t1 = "\u0025";
            const string t2 = "\u0250";
            const string openTillCommand = ESC + p + m + t1 + t2;

            RawPrinterHelper.SendStringToPrinter(Program.Machine.Reciept_Printer_Name ?? "", openTillCommand);
        }

        private void btnCloseNotes_Click(object sender, EventArgs e)
        {
            pnlNotes.Visible = false;
        }

        private void btnShowNotes_Click(object sender, EventArgs e)
        {
            pnlNotes.Visible = true;
        }

        private void btnClientSearch_Click(object sender, EventArgs e)
        {
            Customrs.frmAllClients frm = new Customrs.frmAllClients(true);
            frm.ShowDialog();
            if (frm.selectedId != null)
            {
                var clients = uow.db.tbl_clients.FirstOrDefault(p => p.Id == frm.selectedId);
                txtPhoneTakeAwayClient.Text = clients.client_phone;
                txtClientNameTakeAway.Text = clients.client_name;
                frm.selectedId = null;
                frm.Dispose();
            }
        }

        private void dgDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (branch.UseNumbersForNotes ?? false)
            {
                // التأكد من أن الضغطة داخل أسطر الجريد وليس الرأس
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

                // التأكد من أن العمود المفتوح هو عمود الملاحظات
                if (dgDetails.Columns[e.ColumnIndex].Name == "dgvtNotes")
                {
                    // 1. فتح شاشة الأرقام والانتظار لحين إغلاقها
                    using (var frm = new FrmNotesNumbers())
                    {
                        // 2. إذا ضغط الكاشير على زرار الحفظ في شاشة الأرقام (تمت العملية بنجاح)
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            // 3. سحب الرقم من الخاصية المسجلة في الشاشة الثانية
                            int number = frm.SelectedNumber;

                            // 4. كتابة النص المطلوب داخل الخلية الحالية بصيغة (عدد X)
                            dgDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = $"عدد {number}";

                            // إنهاء التعديل لتثبيت القيمة في الجريد
                            dgDetails.EndEdit();
                        }
                    }
                }
            }

        }

        #endregion

        #region TextBoxes

        private void txtsalaServicePercent_TextChanged(object sender, EventArgs e)
        {
            // ✔️ التعديل هنا: تحويل الـ sender إلى GunaTextBox بدلاً من TextBox العادي
            Guna.UI.WinForms.GunaTextBox textBox = (Guna.UI.WinForms.GunaTextBox)sender;

            // لو النص يحتوي على إشارة السالب
            if (textBox.Text.Contains("-"))
            {
                // بنستبدل السالب بنص فاضي (بنحذفه)
                textBox.Text = textBox.Text.Replace("-", "");

                // السطر ده مهم عشان يرجع المؤشر لآخر النص بعد الحذف وما يقلبش الكتابة
                textBox.SelectionStart = textBox.Text.Length;
            }

            //if (Functions.CheckPermission(sender, false, true) == false)
            //    return;

            if (txtsalaServicePercents.Focused)
                getSevicePerAndValue();
        }

        private void txtVatPercent_TextChanged(object sender, EventArgs e)
        {
            if (txtVatPercents.Focused)
            {
                GetVatValue();
            }

            getBillTotal();
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            Guna.UI.WinForms.GunaTextBox textBox = (Guna.UI.WinForms.GunaTextBox)sender;

            // لو النص يحتوي على إشارة السالب
            if (textBox.Text.Contains("-"))
            {
                // بنستبدل السالب بنص فاضي (بنحذفه)
                textBox.Text = textBox.Text.Replace("-", "");

                // السطر ده مهم عشان يرجع المؤشر لآخر النص بعد الحذف وما يقلبش الكتابة
                textBox.SelectionStart = textBox.Text.Length;
            }

            //GetPaidAndRest();
        }

        private void txtSalaServiceValue_TextChanged(object sender, EventArgs e)
        {
            Guna.UI.WinForms.GunaTextBox textBox = (Guna.UI.WinForms.GunaTextBox)sender;

            // لو النص يحتوي على إشارة السالب
            if (textBox.Text.Contains("-"))
            {
                // بنستبدل السالب بنص فاضي (بنحذفه)
                textBox.Text = textBox.Text.Replace("-", "");

                // السطر ده مهم عشان يرجع المؤشر لآخر النص بعد الحذف وما يقلبش الكتابة
                textBox.SelectionStart = textBox.Text.Length;
            }
            //if (Functions.CheckPermission(sender, false, false) == false)
            //    return;
            if (txtSalaServiceValues.Focused)
                getSevicePerAndValue();
        }

        private void txtVatValue_TextChanged(object sender, EventArgs e)
        {
            Guna.UI.WinForms.GunaTextBox textBox = (Guna.UI.WinForms.GunaTextBox)sender;

            if (textBox.Text.Contains("-"))
            {
                textBox.Text = textBox.Text.Replace("-", "");
                textBox.SelectionStart = textBox.Text.Length;
            }

            // لا يتم إعادة الحساب إلا إذا كان المستخدم هو الواقف بداخل الحقل ويكتب بيده
            if (txtVatValues.Focused)
            {
                GetVatPer();
                getBillTotal();
            }
        }

        private void txtDeliveryService_TextChanged(object sender, EventArgs e)
        {
            Guna.UI.WinForms.GunaTextBox textBox = (Guna.UI.WinForms.GunaTextBox)sender;

            // لو النص يحتوي على إشارة السالب
            if (textBox.Text.Contains("-"))
            {
                // بنستبدل السالب بنص فاضي (بنحذفه)
                textBox.Text = textBox.Text.Replace("-", "");

                // السطر ده مهم عشان يرجع المؤشر لآخر النص بعد الحذف وما يقلبش الكتابة
                textBox.SelectionStart = textBox.Text.Length;
            }

            getBillTotal();
        }

        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            try
            {
                if (string.IsNullOrWhiteSpace(txtBarcode.Text))
                {
                    if (dgDetails.RowCount > 0)
                    {
                        dgDetails.Focus();
                        dgDetails.Rows[dgDetails.RowCount - 1].Selected = true;
                        dgDetails.CurrentCell = dgDetails.Rows[dgDetails.RowCount - 1].Cells[dgvtQ.Name];
                    }
                    return;
                }

                isAdding = true;

                string barcode = txtBarcode.Text.Trim();
                weightBarcode wB = d.CheckIfBarcodeWeightBarcode(barcode);

                if (wB != null)
                    barcode = wB.ItemBarcode;

                // متغيرات لتخزين بيانات الصنف المقروء أياً كان نوعه
                string currentItemId = "";
                string currentItemName = "";
                decimal currentPrice = 0;
                bool isComponent = false;

                // 1. البحث أولاً في جدول المنتجات
                var product = uow.db.tbl_product.FirstOrDefault(p => p.IsDeleted != true && p.Deleted != true && p.Barcode == barcode);

                if (product != null)
                {
                    currentItemId = product.Id;
                    currentItemName = product.Name;
                    currentPrice = product.PriceList;
                    isComponent = false;
                }
                else
                {
                    // 2. إذا لم يجد منتج، يبحث في جدول الخامات (tbl_components)
                    var component = uow.db.tbl_component.FirstOrDefault(c => c.IsDeleted != true && c.Barcode == barcode);

                    if (component != null)
                    {
                        currentItemId = component.Id;
                        currentItemName = component.Name;
                        currentPrice = 0; // يمكنك تغييرها إذا كان للخامة سعر بيع محدد في جدولها
                        isComponent = true;
                    }
                    else
                    {
                        // لم يتم العثور على الباركود كمنتج أو كخامة
                        txtBarcode.Clear();
                        return;
                    }
                }

                // ===================== حساب الكمية المراد إضافتها حالياً =====================
                decimal newQtyToBeAdded = 1;
                if (wB != null && wB.TotalValue == null)
                {
                    newQtyToBeAdded = wB.Quantity ?? 1;
                }

                // ===================== فحص رصيد المخزن والـ Stock Balance =====================
                if (Program.Machine?.SaleByStoreBalance == true)
                {
                    string storeId = cmbStores.SelectedValue.ToString();

                    // حساب الكمية الحالية من هذا الصنف/الخامة داخل الـ Grid
                    decimal existingQtyInGrid = 0;
                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        if (row.Cells[0].Value?.ToString() == currentItemId)
                        {
                            existingQtyInGrid += Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 0);
                        }
                    }

                    // إجمالي الكمية المطلوبة = الكمية السابقة بالفاتورة + الكمية الجديدة
                    decimal totalRequestedQty = existingQtyInGrid + newQtyToBeAdded;

                    // ----------------------------------------------------
                    // الـحـالـة الأولـى: الباركود المقروء هو خامة (Component)
                    // ----------------------------------------------------
                    if (isComponent)
                    {
                        var stockInfo = await d.GetComponentStockInfoAsync(currentItemId, storeId, null);
                        decimal balance = stockInfo != null ? stockInfo.Balance : 0;

                        if (balance < totalRequestedQty)
                        {
                            XtraMessageBox.Show(string.Format(Messages.InsufficientComponentStock, balance, totalRequestedQty, Environment.NewLine), Messages.ComponentsShortageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // إيقاف العملية
                        }
                    }
                    // ----------------------------------------------------
                    // الـحـالـة الـثـانـيـة: الباركود المقروء هو منتج (Product)
                    // ----------------------------------------------------
                    else
                    {
                        int stockTypeIndex = d.GetStockTypeIndex(currentItemId, uow.SysK);

                        // صنف عادي (0)
                        if (stockTypeIndex == 0)
                        {
                            var stockInfo = await d.GetItemStockInfoAsync(currentItemId, storeId, null);
                            decimal productBalance = stockInfo != null ? stockInfo.Balance : 0;

                            if (productBalance < totalRequestedQty)
                            {
                                XtraMessageBox.Show(
                                    string.Format(
                                        Messages.InsufficientItemStock,
                                        productBalance,
                                        totalRequestedQty,
                                        Environment.NewLine
                                    ),
                                    Messages.StockShortageTitle,
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                                return;
                            }
                        }
                        // صنف مركب مكون من خامات (1)
                        else if (stockTypeIndex == 1)
                        {
                            System.Data.DataTable dtComponents = d.GetProductComponents(currentItemId, uow.SysK);

                            if (dtComponents == null || dtComponents.Rows.Count == 0)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(
                                    Messages.CompositeItemNoComponents,
                                    Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            foreach (System.Data.DataRow rowComp in dtComponents.Rows)
                            {
                                string compId = rowComp["Component_Id"].ToString();
                                decimal compQtyPerItem = Convert.ToDecimal(rowComp["Quantity"]);
                                decimal requiredCompQty = compQtyPerItem * totalRequestedQty;

                                var compStockInfo = await d.GetComponentStockInfoAsync(compId, storeId, null);
                                decimal componentBalance = compStockInfo != null ? compStockInfo.Balance : 0;

                                if (componentBalance < requiredCompQty)
                                {
                                    string componentName = d.GetComponentName(compId, uow.SysK);

                                    XtraMessageBox.Show(string.Format(Messages.InsufficientComponentStockDetailed, componentName, componentBalance, requiredCompQty, Environment.NewLine), Messages.ComponentsShortageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return;
                                }
                            }
                        }
                        // صنف خدمة (2) -> يتم تخطي الفحص
                    }
                }

                // ===================== البحث عن الصف الحالي في الـ Grid لإكمال الإضافة =====================
                int rowIndex = -1;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.Cells[0].Value?.ToString() == currentItemId)
                    {
                        rowIndex = row.Index;
                        break;
                    }
                }

                decimal disPer = decimal.TryParse(txtDiscountPercentages.Text, out decimal dPer) ? dPer : 0;
                decimal vatPer = decimal.TryParse(txtVatPercents.Text, out decimal vPer) ? vPer : 0;

                // ===================== لو الصنف/الخامة غير موجودة بالفاتورة (سطر جديد) =====================
                if (rowIndex == -1)
                {
                    decimal qty = newQtyToBeAdded;
                    decimal price = currentPrice;
                    decimal total = (qty * price).removeZeros();

                    if (wB != null && wB.TotalValue != null)
                        total = (wB.TotalValue ?? 0).removeZeros();

                    decimal disVal = (total * disPer / 100).removeZeros();
                    decimal totalAfterDis = (total - disVal).removeZeros();

                    decimal priceAfterVat = RoundCashier(price * (1 + vatPer / 100)).removeZeros();
                    decimal totalAfterVat = RoundCashier(totalAfterDis * (1 + vatPer / 100)).removeZeros();

                    dgDetails.Rows.Add(
                        currentItemId,                      // 0
                        currentItemName,                    // 1
                        qty,                                // 2
                        null,                               // 3 unit
                        price,                              // 4
                        total,                              // 5 total
                        disPer,                             // 6
                        disVal.ToString("G29"),             // 7
                        totalAfterDis.ToString("G29"),      // 8
                        priceAfterVat.ToString("G29"),      // 9
                        totalAfterVat.ToString("G29"),      // 10
                        true,                               // 11
                        "",                                 // 12
                        null,                               // 13
                        dgDetails.RowCount + 1              // 14
                    );

                    int lastRow = dgDetails.Rows.Count - 1;

                    // ربط الوحدات (يتم فقط لو كان المقروء منتج وليس خامة)
                    if (!isComponent && product != null)
                    {
                        DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[lastRow].Cells[3];

                        var units = uow.db.tbl_units
                            .Where(p =>
                                p.Id == product.UnitId ||
                                p.ParentUnitId == product.UnitId ||
                                (p.ParentUnitId == product.tbl_units.ParentUnitId && p.ParentUnitId != null) ||
                                p.Id == product.tbl_units.ParentUnitId)
                            .Distinct()
                            .ToList();

                        cmb.DataSource = units;
                        cmb.DisplayMember = "Name";
                        cmb.ValueMember = "Id";
                        cmb.Value = product.UnitId;
                    }
                }
                else
                {
                    // ===================== لو الصنف/الخامة موجودة بالفعل (زيادة الكمية) =====================
                    var row = dgDetails.Rows[rowIndex];

                    decimal qty = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 0);
                    decimal price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);

                    if (wB != null)
                    {
                        if (wB.TotalValue != null)
                        {
                            decimal currentTotal = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
                            row.Cells[dgvtTotal.Name].Value = (currentTotal + (wB.TotalValue ?? 0)).ToString("G29");

                            changeQuantityOrUnitPriceFromTotal(row, true);

                            qty = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 0);
                            price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);
                        }
                        else
                        {
                            qty += (wB.Quantity ?? 0);
                            row.Cells[dgvtQ.Name].Value = qty.ToString("G29");
                        }
                    }
                    else
                    {
                        qty += 1;
                        row.Cells[dgvtQ.Name].Value = qty.ToString("G29");
                    }

                    decimal total = (qty * price).removeZeros();
                    decimal disVal = (total * disPer / 100).removeZeros();
                    decimal totalAfterDis = (total - disVal).removeZeros();

                    decimal priceAfterVat = RoundCashier(price * (1 + vatPer / 100)).removeZeros();
                    decimal totalAfterVat = RoundCashier(totalAfterDis * (1 + vatPer / 100)).removeZeros();

                    row.Cells[dgvtTotal.Name].Value = total.ToString("G29");
                    row.Cells[dgvtDisPer.Name].Value = disPer.ToString("G29");
                    row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                    row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDis.ToString("G29");
                    row.Cells[dgvtPriceAfterVat.Name].Value = priceAfterVat.ToString("G29");
                    row.Cells[dgvtTotalAfterVat.Name].Value = totalAfterVat.ToString("G29");
                }

                getBillTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                txtBarcode.Clear();
                txtBarcode.Focus();
                isAdding = false;
            }
        }

        private void txtPhoneForDelivery_TextChanged(object sender, EventArgs e)
        {
            // التحقق من الفوكس مبكرًا لتجنب أي تنفيذ غير ضروري
            if (!txtClientNo.Focused && txtPhoneForDelivery.Focused)
            {
                string phone = txtPhoneForDelivery.Text.Trim();

                // تجاهل لو النص قصير
                if (phone.Length <= 0)
                    return;

                // استعلام واحد يجيب العميل مباشرة بناءً على رقم الهاتف
                var client = uow.db.ClientPhones
                .Where(ph => ph.IsDeleted != true && ph.PhoneNo == phone)
                .Join(uow.db.tbl_clients.Where(cl => cl.IsDeleted != true),
                      ph => ph.ClientId,
                      cl => cl.Id,
                      (ph, cl) => cl)
                .FirstOrDefault();

                if (client != null)
                {
                    txtClientNameForDelivery.Text = client.client_name ?? "";
                    richTextBox1.Text = client.client_address ?? "";
                    txtClientNo.Text = client.client_no?.ToString() ?? "";

                    // جلب آخر فاتورة فيها تكلفة توصيل
                    var lastSale = uow.db.tbl_SaleBills
                        .Where(p => p.Client_Id == client.Id && p.ChargingCost != 0)
                        .OrderByDescending(p => p.Date)
                        .Select(p => new { p.ChargingCost, p.DeliveryAreaCostId })
                        .FirstOrDefault();

                    if (lastSale != null)
                    {
                        txtDeliveryService.Text = lastSale.ChargingCost.ToString();
                        if (lastSale.DeliveryAreaCostId == null)
                        {
                            cmbDeliveryArea.SelectedIndex = -1;
                        }
                        else
                        {
                            cmbDeliveryArea.SelectedValue = lastSale.DeliveryAreaCostId;
                        }
                    }
                    else
                    {
                        // تحميل تكلفة الفرع مرة واحدة فقط
                        var branchCost = uow.db.tbl_branches
                            .Where(p => p.Id == Program.currentBranch.Id)
                            .Select(p => p.ChargingCost)
                            .FirstOrDefault() ?? 0;

                        txtDeliveryService.Text = branchCost.ToString();
                    }
                }
                else
                {
                    // تنظيف الحقول في حالة عدم وجود عميل
                    txtClientNameForDelivery.Text = "";
                    richTextBox1.Text = "";
                    txtClientNo.Text = "";
                }
            }
        }

        private void txtIntegerQuantit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadItems();
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                updateOrdersList();
                return;
            }

            updateOrdersList(searchText);
        }


        private void SyncGridRows(DataGridView dgv, Dictionary<string, object[]> newData, bool isDeliveryGrid = false)
        {
            var existingRows = new Dictionary<string, DataGridViewRow>();
            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.Cells[0].Value != null)
                    existingRows[r.Cells[0].Value.ToString()] = r;
            }

            // 1. حذف الفواتير التي لم تعد موجودة في البيانات الجديدة
            for (int i = dgv.Rows.Count - 1; i >= 0; i--)
            {
                var rowId = dgv.Rows[i].Cells[0].Value?.ToString();
                if (rowId != null && !newData.ContainsKey(rowId))
                    dgv.Rows.RemoveAt(i);
            }

            // 2. إضافة أو تحديث البيانات
            foreach (var kvp in newData)
            {
                string idStr = kvp.Key;
                object[] values = kvp.Value;

                if (existingRows.TryGetValue(idStr, out DataGridViewRow existingRow))
                {
                    // تحديث الخلايا فقط إذا تغيرت قيمتها (لتقليل عمليات الرسم)
                    for (int i = 0; i < values.Length; i++)
                    {
                        if (existingRow.Cells[i].Value?.ToString() != values[i]?.ToString())
                            existingRow.Cells[i].Value = values[i];
                    }
                }
                else
                {
                    // إضافة صف جديد فقط للطلبات الجديدة
                    int rowIndex = dgv.Rows.Add(values);
                    existingRow = dgv.Rows[rowIndex];
                }

                // تلوين خاص لجداول الدليفري
                if (isDeliveryGrid && existingRow != null)
                {
                    string pilotName = values.Length > 12 ? values[12]?.ToString() : "";
                    if (string.IsNullOrWhiteSpace(pilotName))
                    {
                        existingRow.DefaultCellStyle.BackColor = Color.LightYellow;
                        existingRow.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                    else
                    {
                        existingRow.DefaultCellStyle.BackColor = Color.White;
                        existingRow.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }



        public void updateOrdersList(string searchText = null)
        {
            try
            {
                if (isUpdatingGrids) return; // منع التكرار إذا كان هناك تحديث جاري بالفعل
                isUpdatingGrids = true;

                using (var localUow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id))
                {
                    // نستخدم SuspendLayout فقط لمنع إعادة الحسابات أثناء الإضافة/Clear للصفوف المحذوفة
                    dgvSalaOrders.SuspendLayout();
                    dgvTekaWayOrders.SuspendLayout();
                    dgvDeleveryOrders.SuspendLayout();
                    dataGridView1.SuspendLayout();




                    // حفظ الـ ID المحدد حالياً
                    string selectedMainId = dataGridView1.CurrentRow?.Cells[0].Value?.ToString(); // استخدام Index 0 بدلاً من Id.Name لسرعة أكبر
                    string selectedSalaId = dgvSalaOrders.CurrentRow?.Cells[0].Value?.ToString();
                    string selectedTekaWayId = dgvTekaWayOrders.CurrentRow?.Cells[0].Value?.ToString();
                    string selectedDeliveryId = dgvDeleveryOrders.CurrentRow?.Cells[0].Value?.ToString();

                    var branch = localUow.db.tbl_branches.AsNoTracking().FirstOrDefault(p => p.Id == Program.currentBranch.Id);
                    var sessionId = Program.Session_Id;
                    bool isAdmin = ImportantFunctions.IsAdmin();

                    string sql = @"SELECT 
    sb.Id, sb.Count, sb.CountPerSession, sb.Session_Id,
    CONVERT(VARCHAR(10), sb.Date, 120) AS تاريخ,
    CONVERT(VARCHAR(5), sb.Date, 108) AS وقت,
    sb.[type] AS نوع, sb.FinalValue AS قيمة, sb.FinalValue AS مدفوع,
    ISNULL(sb.CashPaid, 0) AS cashpaid, ISNULL(sb.VisaPaid, 0) AS VisaPaid, ISNULL(sb.RestPaid, 0) AS rest,
    sc.sc_Name AS كابتن,
    ISNULL(CAST(t.No AS NVARCHAR), '') AS طاولة,
    CASE WHEN t.Id IS NOT NULL THEN '(' + tc.Name + ')' ELSE '' END AS اسم_الصافة,
    sb.Client_Name AS زبون, sb.Client_Phone AS محمول, sb.Client_Address AS عنوان,
    CASE 
        WHEN t.Id IS NOT NULL THEN 
            CASE 
                WHEN t.Name IS NOT NULL AND LTRIM(RTRIM(t.Name)) <> '' THEN t.Name
                ELSE CAST(t.No AS NVARCHAR)
            END
        ELSE '' 
    END AS رقم_الطاولة,
    ISNULL(u.user_name, '') AS اسم_المستخدم,
    
    -- تعديل حساب الوقت (الدقائق ثم الساعات) --
    (DATEDIFF(MINUTE, sb.Date, GETDATE()) % 60) AS MinutesElapsed,
    (DATEDIFF(MINUTE, sb.Date, GETDATE()) / 60) AS HoursElapsed,
    
    sb.Date AS _starttime, sb.Printed,
    ISNULL(d.de_name, '') AS اسم_الطيار
FROM tbl_SaleBills sb WITH (NOLOCK)
LEFT JOIN tbl_Tables t WITH (NOLOCK) ON sb.TableId = t.Id
LEFT JOIN TablesCategories tc WITH (NOLOCK) ON t.TableCategoryId = tc.Id
LEFT JOIN tbl_SalaCaptain sc WITH (NOLOCK) ON sb.SalaCaptinId = sc.Id
LEFT JOIN tbl_users u WITH (NOLOCK) ON sb.User_Id = u.Id
LEFT JOIN tbl_deliverymen d WITH (NOLOCK) ON sb.DeliveryManId = d.Id
WHERE ISNULL(sb.IsDeleted, 0) <> 1 
  AND ISNULL(sb.is_refund, 0) <> 1
  AND ISNULL(sb.IsDone, 0) <> 1 
  AND (
        @SearchText IS NULL 
        OR (sb.Client_Phone IS NOT NULL AND sb.Client_Phone LIKE '%' + @SearchText + '%')
        OR (sb.Client_Name IS NOT NULL AND sb.Client_Name LIKE '%' + @SearchText + '%')
        OR (sb.Client_Address IS NOT NULL AND sb.Client_Address LIKE '%' + @SearchText + '%')
        OR (sb.TableId IS NOT NULL AND CAST(t.No AS NVARCHAR) = @SearchText)
        OR (CAST(sb.Count AS NVARCHAR) = @SearchText)
        OR (CAST(sb.CountPerSession AS NVARCHAR) = @SearchText)
      )
  AND (@SalesBySession = 0 OR @IsAdmin = 1 OR sb.Session_Id = @SessionId) 
  AND sb.Sysk = @Sysk
ORDER BY sb.Count;";

                    var orders = localUow.db.Database.SqlQuery<OrderDto>(
                        sql,
                        new SqlParameter("@SearchText", string.IsNullOrWhiteSpace(searchText) ? (object)DBNull.Value : searchText),
                        new SqlParameter("@SessionId", (object)sessionId ?? DBNull.Value),
                        new SqlParameter("@SalesBySession", branch?.SalesBySession ?? false),
                        new SqlParameter("@IsAdmin", isAdmin),
                        new SqlParameter("@Sysk", localUow.SysK)
                    ).ToList();

                    var orderDict = orders.ToDictionary(o => o.Id.ToString());
                    string locale = Program.currentBranch.Locale;
                    bool isCountPerSession = branch?.IsCountPerSession == true;

                    // تجهيز مصفوفات البيانات لكل جدول
                    var mainData = new Dictionary<string, object[]>();
                    var salaData = new Dictionary<string, object[]>();
                    var tekawayData = new Dictionary<string, object[]>();
                    var deliveryData = new Dictionary<string, object[]>();

                    foreach (var order in orders)
                    {
                        var idStr = order.Id.ToString();
                        string orderTypeLocalized = GetOrderTypeByLocale(order.نوع, locale);
                        string orderTypeDisplay = order.نوع == "صالة" ? orderTypeLocalized + order.اسم_الصافة : orderTypeLocalized;

                        var count = isCountPerSession ? order.CountPerSession : order.Count;

                        // تعديل صيغة الوقت لتكون "1 ساعة : 50 دقيقة"
                        string duration = (order.HoursElapsed > 0 ? string.Format(Messages.HoursFormat, order.HoursElapsed) : "") + string.Format(Messages.MinutesFormat, order.MinutesElapsed);

                        object[] baseRow = new object[] { idStr, count, orderTypeDisplay, order.رقم_الطاولة, order.قيمة, order.تاريخ, order.وقت, order.زبون, order.عنوان, order.كابتن, order.اسم_المستخدم, duration };

                        mainData[idStr] = baseRow;

                        if (order.نوع == "تيك اواي")
                            tekawayData[idStr] = baseRow;
                        else if (order.نوع == "دليفري")
                            deliveryData[idStr] = new object[] { idStr, count, orderTypeDisplay, order.رقم_الطاولة, order.قيمة, order.تاريخ, order.وقت, order.زبون, order.عنوان, order.كابتن, order.اسم_المستخدم, duration, order.اسم_الطيار };
                        else if (order.نوع == "صالة")
                            salaData[idStr] = baseRow;
                    }

                    // تحديث الجداول بشكل ذكي بدون مسح (In-Place Update)
                    SyncGridRows(dataGridView1, mainData);
                    SyncGridRows(dgvSalaOrders, salaData);
                    SyncGridRows(dgvTekaWayOrders, tekawayData);
                    SyncGridRows(dgvDeleveryOrders, deliveryData, isDeliveryGrid: true);

                    //// إظهار/إخفاء الأعمدة
                    //bool hasTableData = dataGridView1.Rows.Cast<DataGridViewRow>().Any(r => !string.IsNullOrEmpty(r.Cells[3].Value?.ToString())); // Index 3 هو رقم_الطاولة
                    //tableNo.Visible = hasTableData;
                    //dgvtCaptine.Visible = hasTableData;

                    //Customer.Visible = dataGridView1.Rows.Cast<DataGridViewRow>().Any(r => !string.IsNullOrEmpty(r.Cells[7].Value?.ToString())); // Index 7 هو زبون
                    //_Address.Visible = dataGridView1.Rows.Cast<DataGridViewRow>().Any(r => !string.IsNullOrEmpty(r.Cells[8].Value?.ToString())); // Index 8 هو عنوان

                    // ==========================================
                    // 1. تلوين أساسي لكل الأنواع في الجدول الرئيسي
                    // ==========================================
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        try
                        {
                            var rowId = row.Cells[0].Value?.ToString();
                            if (rowId == null || !orderDict.TryGetValue(rowId, out var order)) continue;

                            if (order.نوع == "صالة")
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 233); // أخضر فاتح
                                row.DefaultCellStyle.ForeColor = Color.Black;
                            }
                            else if (order.نوع == "تيك اواي")
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224); // برتقالي فاتح
                                row.DefaultCellStyle.ForeColor = Color.Black;
                            }
                            else if (order.نوع == "دليفري")
                            {
                                row.DefaultCellStyle.BackColor = Color.FromArgb(237, 231, 246); // بنفسجي فاتح
                                row.DefaultCellStyle.ForeColor = Color.Black;
                            }
                            else
                            {
                                row.DefaultCellStyle.BackColor = Color.White; // افتراضي لأي نوع آخر
                                row.DefaultCellStyle.ForeColor = Color.Black;
                            }
                        }
                        catch { }
                    }

                    // ==========================================
                    // 2. منطق ألوان التابلت (يتجاوز لون الدليفري الأساسي إذا كان التطبيق على تابلت)
                    // ==========================================
                    if (ConfigurationManager.AppSettings["Tablet"] == "1")
                    {
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            try
                            {
                                var rowId = row.Cells[0].Value?.ToString();
                                if (rowId == null || !orderDict.TryGetValue(rowId, out var order)) continue;

                                if (order.نوع == "دليفري")
                                {
                                    TimeSpan elapsed = DateTime.Now - order._starttime;

                                    if (elapsed >= totalDuration)
                                    {
                                        row.DefaultCellStyle.BackColor = Color.Red;
                                        row.DefaultCellStyle.ForeColor = Color.White;
                                    }
                                    else if (elapsed > TimeSpan.Zero)
                                    {
                                        double ratio = elapsed.TotalMinutes / totalDuration.TotalMinutes;
                                        int greenBlue = (int)(255 * (1 - ratio));
                                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, greenBlue, greenBlue);
                                        row.DefaultCellStyle.ForeColor = greenBlue < 128 ? Color.White : Color.Black;
                                    }
                                }
                            }
                            catch { }
                        }
                    }



                    // استعادة التحديد
                    RestoreGridSelection(dataGridView1, currentBillId ?? selectedMainId);
                    RestoreGridSelection(dgvSalaOrders, selectedSalaId);
                    RestoreGridSelection(dgvTekaWayOrders, selectedTekaWayId);
                    RestoreGridSelection(dgvDeleveryOrders, selectedDeliveryId);


                }
            }
            catch (Exception ex)
            {
                // يفضل تسجيل الخطأ
                // File.AppendAllText("log.txt", ex.Message + "\n");
            }
            finally
            {
                dgvSalaOrders.ResumeLayout();
                dgvTekaWayOrders.ResumeLayout();
                dgvDeleveryOrders.ResumeLayout();
                dataGridView1.ResumeLayout();

                isUpdatingGrids = false;
            }
        }

        private void txtDiscountValue_TextChanged_1(object sender, EventArgs e)
        {
            if (txtDiscountValues.Focused)
            {

                getDiscountPerAndValue();
            }
        }

        private void txtClientNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtClientNo.Text.Trim().Length > 0)
                {
                    int ClientNo = 0;
                    int.TryParse(txtClientNo.Text, out ClientNo);
                    var client = uow.db.tbl_clients.FirstOrDefault(p => p.Is_Deleted != true && p.client_no == ClientNo);
                    if (client != null)
                    {

                        txtClientNameForDelivery.Text = client.client_name;
                        richTextBox1.Text = client.client_address;
                        txtPhoneForDelivery.Text = client.client_phone?.ToString();
                        //var lSale = client.tbl_SaleBills.LastOrDefault();
                        var lSale = uow.db.tbl_SaleBills.Where(p => p.Client_Id == client.Id && p.ChargingCost != 0).OrderByDescending(p => p.Date).FirstOrDefault();
                        if (lSale != null)
                        {
                            txtDeliveryService.Text = lSale.ChargingCost.ToString();
                        }
                        else
                        {
                            txtDeliveryService.Text = (uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).ChargingCost ?? 0).ToString();
                        }
                    }
                    else
                    {
                        txtClientNameForDelivery.Text = "";
                        txtPhoneForDelivery.Text = "";
                        richTextBox1.Text = "";
                    }
                }
            }
        }

        private void txtDiscountValue_Enter(object sender, EventArgs e)
        {
            // لو تم التحقق قبل كده (مثلاً من حدث آخر)، كمل عادي
            if (isPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
            {
                this.ActiveControl = null; // يمنع الفوكس لو الصلاحية غلط
                return;
            }

            // الصلاحية تمام
            isPermissionChecked = true;
            txtDiscountPercentages.ReadOnly = false;
            txtDiscountValues.ReadOnly = false;
        }

        private void txtDiscountValue_MouseDown(object sender, MouseEventArgs e)
        {
            // بنشيك على المتغير.. لو true مش هيطلب الباسورد تاني ويشتغل بسلاسة
            if (isPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
            {
                this.ActiveControl = null;
                return;
            }

            isPermissionChecked = true;
            txtDiscountPercentages.ReadOnly = false;
            txtDiscountValues.ReadOnly = false;
        }

        private void txtDiscountValue_Click(object sender, EventArgs e)
        {
            // بنشيك على المتغير عشان الـ Click ما تطلبش تاني بعد الـ MouseDown والـ Enter
            if (isPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            isPermissionChecked = true;
            txtDiscountPercentages.ReadOnly = false;
            txtDiscountValues.ReadOnly = false;
            ((TextBox)sender).Focus();
        }

        private void txtDiscountValue_KeyDown(object sender, KeyEventArgs e)
        {
            // لو دخل وكتب كيبورد علطول وكان المتغير true هيكتب بدون إزعاج
            if (isPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
            {
                e.SuppressKeyPress = true; // يمنع الكتابة
                return;
            }

            isPermissionChecked = true;
            txtDiscountPercentages.ReadOnly = false;
            txtDiscountValues.ReadOnly = false;
        }

        private void txtDiscountValue_Leave(object sender, EventArgs e)
        {
            // أول ما اليوزر يخرج من خانة الخصم، بنصفر المتغير وبنقفل الخانات للأمان
            isPermissionChecked = false;
            txtDiscountValues.ReadOnly = true;
            txtDiscountPercentages.ReadOnly = true;
        }

        private void txtDeliveryService_MouseDown(object sender, MouseEventArgs e)
        {
            // لو معاه الصلاحية من شوية، عدي علطول
            if (isDeliveryPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
            {
                this.ActiveControl = null; // يمنع الفوكس
                return;
            }

            // الباسورد صح؟ ارفع العلم وافتح الخانة
            isDeliveryPermissionChecked = true;
            txtDeliveryService.ReadOnly = false;
        }

        private void txtDeliveryService_KeyDown(object sender, KeyEventArgs e)
        {
            // لو تم التحقق في الـ MouseDown أو الـ Enter، اكتب علطول
            if (isDeliveryPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
            {
                e.SuppressKeyPress = true; // يمنع الكتابة
                return;
            }

            isDeliveryPermissionChecked = true;
            txtDeliveryService.ReadOnly = false;
        }

        private void txtDeliveryService_Enter(object sender, EventArgs e)
        {
            // لو دخل بالـ Tab وكان لسه ماتحققش
            if (isDeliveryPermissionChecked) return;

            if (ImportantFunctions.CheckPermission(sender) == false)
            {
                this.ActiveControl = null; // يمنع الفوكس
                return;
            }

            isDeliveryPermissionChecked = true;
            txtDeliveryService.ReadOnly = false;
        }

        private void txtDeliveryService_Leave(object sender, EventArgs e)
        {
            // أول ما يخرج من الخانة، بنصفر المتغير وبنقفل الخانة تاني للأمان
            isDeliveryPermissionChecked = false;
            txtDeliveryService.ReadOnly = true;
        }

        private void txtTotalHour_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTotalHour.Text))
                return;

            if (double.TryParse(txtTotalHour.Text, out double hours))
            {
                dtpKidsAreaEndDate.Value = DateTime.Now.AddHours(hours);
            }
        }

        private void txtDiscountPercentage_DoubleClick(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            txtDiscountPercentages.ReadOnly = false;
            txtDiscountValues.ReadOnly = false;
            ((GunaTextBox)sender).Focus();
        }

        private void txtDiscountPercentage_TextChanged(object sender, EventArgs e)
        {

            if (txtDiscountPercentages.Focused)
                getDiscountPerAndValue();
        }

        private void txtPhoneTakeAwayClient_TextChanged(object sender, EventArgs e)
        {
            if (txtPhoneTakeAwayClient.Focused == true)
            {
                if (txtPhoneTakeAwayClient.Text.Length >= 1)
                {
                    var client = uow.db.ClientPhones.FirstOrDefault(p => p.IsDeleted != true && p.PhoneNo == txtPhoneTakeAwayClient.Text && p.tbl_clients.IsDeleted != true);
                    if (client != null)
                    {
                        txtClientNameTakeAway.Text = client.tbl_clients.client_name;
                    }
                    else
                    {
                        txtClientNameForDelivery.Text = "";
                    }
                }
            }
        }

        private void txtBillNote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnCloseNotes_Click(null, null);
            }
        }

        #endregion

        #region Timer

        private void datetimo_tick(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;
        }

        private async void timo_tick(object sender, EventArgs e)
        {
            if (Program.EMenuToken != null)
            {
                int? oldCount = onlineOrders?.Where(p => p.orderStatusId == 1).Count();
                onlineOrders = (await orderSer.GetMyOrders(Program.EMenuSerial) as List<Order>) ?? new List<Order>();
                int newCount = onlineOrders?.Where(p => p.orderStatusId == 1).Count() ?? 0;
                if (onlineOrders?.Where(p => p.orderStatusId == 1).Count() > 0)
                {
                    btnEMenuOrders.Image = Properties.Resources.menuhat_dot;
                }
                else
                {
                    btnEMenuOrders.Image = Properties.Resources.menuhat;
                }

                if (oldCount == null && newCount > 0)
                {
                    new Notifications.frmNotificationItemLimit(Messages.WelcomeToMenuhat, Messages.UnreceivedMenuOrders, Enums.NotificationType.Info).ShowAlert();
                }
                else if (newCount > oldCount)
                {
                    new Notifications.frmNotificationItemLimit(Messages.NewOrderMenuhat, Messages.NewMenuOrder, Enums.NotificationType.Info).ShowAlert();
                }
            }

            string sql = @"
                           SELECT CASE WHEN EXISTS (
                               SELECT 1 FROM TempSaleBills 
                               WHERE IsAccepted <> 1 AND User_Id = @UserId
                           ) THEN 1 ELSE 0 END
                       ";

            int hasUnaccepted = uow.db.Database.SqlQuery<int>(
                sql,
                new SqlParameter("@UserId", Program.CurrentUser.Id)
            ).FirstOrDefault();

            if (hasUnaccepted == 1)
            {
                gunaAdvenceButton2.Image = Properties.Resources.Notify31;
            }
            else
            {
                gunaAdvenceButton2.Image = Properties.Resources.Ellipse_365;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (Program.SentItem)
            {
                ChooseItem(Program.ItemId);
                Program.SentItem = false;
                Program.ItemId = "";
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox3.Text))
            {
                updateOrdersList();
            }
        }

        #endregion

        #region Models

        public class OrderDto
        {
            public string Id { get; set; }
            public int Count { get; set; }
            public int CountPerSession { get; set; }
            public string Session_Id { get; set; }
            public string تاريخ { get; set; }
            public string وقت { get; set; }
            public string نوع { get; set; }
            public decimal قيمة { get; set; }
            public decimal مدفوع { get; set; }
            public decimal cashpaid { get; set; }
            public decimal VisaPaid { get; set; }
            public decimal rest { get; set; }
            public string كابتن { get; set; }
            public string طاولة { get; set; }
            public string اسم_الصافة { get; set; }
            public string زبون { get; set; }
            public string محمول { get; set; }
            public string عنوان { get; set; }
            public string رقم_الطاولة { get; set; }
            public string اسم_المستخدم { get; set; }
            public int MinutesElapsed { get; set; }
            public int HoursElapsed { get; set; }
            public DateTime _starttime { get; set; }
            public bool? Printed { get; set; }
            public string اسم_الطيار { get; set; }
        }

        public class BillDataDto
        {
            public string BillId { get; set; }
            public string Session_Id { get; set; }
            public bool? IsDone { get; set; }
            public int Count { get; set; }
            public int? CountPerSession { get; set; }
            public decimal? CashPaid { get; set; }
            public decimal? VisaPaid { get; set; }
            public int? PaymentTypeId { get; set; }
            public string Type { get; set; }
            public string Client_Name { get; set; }
            public string Client_Phone { get; set; }
            public string Client_Address { get; set; }
            public string DeliveryAreaCostId { get; set; }
            public string SalaCaptinId { get; set; }
            public string TableCategoryId { get; set; }
            public string TableId { get; set; }
            public DateTime Date { get; set; }
            public decimal? DiscountPercent { get; set; }
            public decimal? DiscountValue { get; set; }
            public decimal? Service { get; set; }
            public decimal? VatPercent { get; set; }
            public decimal? VatValue { get; set; }
            public decimal? ChargingCost { get; set; }
            public decimal? RestPaid { get; set; }
            public string Notes { get; set; }
            public decimal? TotalAfterDiscount { get; set; }
            public string CarType { get; set; }
            public string CarColor { get; set; }
            public string CarPlateNo { get; set; }
            public int? EMenuBillId { get; set; }
            public DateTime? KidsAreaEndDate { get; set; }
            public decimal? EntertainmentTaxValue { get; set; }
            public bool? IsManyMoneySafes { get; set; }
            public bool? IsVisa { get; set; }
            public bool? IsCashVisa { get; set; }
            public decimal? Bill_Paid { get; set; }
            public decimal? Bill_Rest { get; set; }

        }

        public class TransactionDto
        {
            public string Id { get; set; }
            public string BillId { get; set; }
            public string Product_Id { get; set; }
            public string ProductName { get; set; }
            public string ComponentId { get; set; }
            public string ComponentName { get; set; }
            public decimal? Quantity { get; set; }
            public string UnitId { get; set; }
            public decimal? UnitPrice { get; set; }
            public decimal? TotalBeforeDiscont { get; set; }
            public decimal? DiscountPercent { get; set; }
            public decimal? DiscountValue { get; set; }
            public decimal? TotalPrice { get; set; }
            public bool? IsDeleted { get; set; }
            public int? No { get; set; }
            public string RelatedTransactionId { get; set; }
            public string Notes { get; set; }
            public string ParentUnitId { get; set; }
        }

        public class TablecaDto
        {
            public string Id { get; set; }
            public int No { get; set; }
            public string Name { get; set; }
        }

        public class TableDto
        {
            public string Id { get; set; }
            public int No { get; set; }
        }

        #endregion

        #region PictureBox

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //((Control)sender).Parent.BackColor = Color.Transparent;
            ChooseCategory(((Control)sender).Parent?.Parent?.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void pictureBox66_Click(object sender, EventArgs e)
        {

            ChooseCategory(((Control)sender).Parent?.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void pictureBox83_Click(object sender, EventArgs e)
        {
            Control control = ((Control)sender).Parent.Parent;
            control.BackColor = Color.SteelBlue;
            bool IsParent = control.AccessibleDescription == "P";
            if (control.Tag == (object)"Item")
                ChooseItem(control.Name, IsParent);
            else
                ChooseComponent(control.Name);
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Transparent;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Transparent;
        }

        #endregion

        #region Panels

        private void panelCategorySample_Click(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.SteelBlue;
            ChooseCategory(((Panel)sender).Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void panelCategorySample_MouseHover(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.AntiqueWhite;
        }

        private void panelCategorySample_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Transparent;
        }

        #endregion

        #region DataGridView

        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                calculateDiscountFromDataGridView();
                getBillTotal();
            }
            catch { }
        }



        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= Column1_KeyPress;
            e.Control.KeyDown -= Tb_KeyDown; // مهم عشان متتكررش

            if (dgDetails.CurrentCell.ColumnIndex == dgvtQ.Index ||
                dgDetails.CurrentCell.ColumnIndex == dgvtPrice.Index ||
                dgDetails.CurrentCell.ColumnIndex == dgvtPriceAfterVat.Index ||
                dgDetails.CurrentCell.ColumnIndex == dgvtTotal.Index ||
                dgDetails.CurrentCell.ColumnIndex == dgvtTotalAfterDiscount.Index ||
                dgDetails.CurrentCell.ColumnIndex == dgvtDisPer.Index ||
                dgDetails.CurrentCell.ColumnIndex == dgvtDisVal.Index)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += Column1_KeyPress;
                    tb.KeyDown += Tb_KeyDown; // 👈 هنا الجديد

                    if (tb.Text == ".")
                    {
                        tb.Text = "1";
                    }
                }
            }

            if (dgDetails.Columns[dgDetails.CurrentCell.ColumnIndex].Name == dgvtNotes.Name)
            {
                TextBox txtnote = e.Control as TextBox;
                if (txtnote != null)
                {
                    txtnote.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtnote.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtnote.AutoCompleteCustomSource = customeSource;

                    txtnote.KeyDown += Tb_KeyDown; // 👈 برضو هنا
                }
            }
        }

        private async void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var currentCell = dgDetails.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (currentCell == null) return;

            string cellValue = currentCell.Value?.ToString();
            string colName = dgDetails.Columns[e.ColumnIndex].Name;

            bool isExcludedColumn =
                colName == "dgvtNotes"
                || colName == "cmbUnitId"
                || colName == "IsAddition"
                || colName == "dgvtTransactionId"
                || colName == "Namee"
                || colName == "barcode"
                || colName == "dgvtOldUnitId"
                || colName == "dgvtRelatedId"
                || colName == "dgvtRelatedColumn"
                || colName == "dgvchIsItem"
                 || colName == "dgvtRowCount";

            bool allowZero =
                colName == "dgvtTotalAfterVat"
                || colName == "dgvtPriceAfterVat"
                || colName == "dgvtTotalAfterDiscount"
                || colName == "dgvtDisVal"
                || colName == "dgvtDisPer"
                || colName == "dgvtTotal"

                || colName == "dgvtPrice"

                || colName == "dgvtVatPercent";

            if (string.IsNullOrWhiteSpace(cellValue))
            {
                currentCell.Value = isExcludedColumn || allowZero ? (object)DBNull.Value : 1;
                return;
            }

            if (!isExcludedColumn)
            {
                if (!decimal.TryParse(cellValue, out decimal testValue))
                {
                    currentCell.Value = allowZero ? 0 : 1;
                    return;
                }

                if (allowZero)
                {
                    if (testValue < 0)
                        currentCell.Value = 0;
                }
                else
                {
                    if (testValue <= 0)
                        currentCell.Value = 1;
                }
            }

            // ================= Common Values =================
            var row = dgDetails.CurrentRow;

            decimal Q = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 1);
            decimal discountPer = Convert.ToDecimal(row.Cells[dgvtDisPer.Name].Value ?? 0);
            decimal vatPercent = Convert.ToDecimal(txtVatPercents.Text ?? "0");

            decimal Price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);
            decimal PriceAfterVat = Convert.ToDecimal(row.Cells[dgvtPriceAfterVat.Name].Value ?? 0);
            decimal Total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
            decimal TotalAfterDiscount = Convert.ToDecimal(row.Cells[dgvtTotalAfterDiscount.Name].Value ?? 0);
            decimal TotalAfterVat = Convert.ToDecimal(row.Cells[dgvtTotalAfterVat.Name].Value ?? 0);

            // ================= Q Changed =================
            if (colName == dgvtQ.Name)
            {
                // ---- 1. الجزء الخاص بفحص الرصيد ومكونات الصنف أو الخامة ----
                if (Program.Machine?.SaleByStoreBalance == true)
                {
                    string storeId = cmbStores.SelectedValue.ToString();
                    string itemId = row.Cells[0].Value?.ToString(); // جلب المعرف من العمود الأول لضمان الصحة (سواء صنف أو خامة)
                    decimal requestedQty = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value);

                    // التأكد من طبيعة السطر الحالي: هل هو صنف (Item) أم خامة (Component)؟
                    bool isItem = Convert.ToBoolean(row.Cells[dgvchIsItem.Name].Value ?? true);

                    if (!isItem)
                    {
                        // ================= السطر يمثل خامة مستقلة (Component) =================
                        // أضفنا await قبل استدعاء الدالة لجلب النتيجة الفعلية
                        var compStockInfo = await d.GetComponentStockInfoAsync(itemId, storeId, null);

                        decimal componentBalance = compStockInfo != null ? compStockInfo.Balance : 0;

                        if (componentBalance < requestedQty)
                        {
                            string componentName = row.Cells[1].Value?.ToString() ?? d.GetComponentName(itemId, uow.SysK);

                            DevExpress.XtraEditors.XtraMessageBox.Show(
                                string.Format(Messages.CannotModifyQtyInsufficientComponent, componentName, componentBalance, requestedQty, Environment.NewLine),
                                Messages.ComponentsShortageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                            row.Cells[dgvtQ.Name].Value = 1;
                            return;
                        }
                    }
                    else
                    {
                        // ================= السطر يمثل صنف منتج عادي (Item) =================
                        int stockTypeIndex = d.GetStockTypeIndex(itemId, uow.SysK);

                        // إذا كان صنف عادي
                        if (stockTypeIndex == 0)
                        {
                            var stockInfo = await d.GetItemStockInfoAsync(itemId, storeId, null);
                            decimal productBalance = stockInfo != null ? stockInfo.Balance : 0;

                            if (productBalance < requestedQty)
                            {
                                XtraMessageBox.Show(string.Format(Messages.InsufficientItemStockSimplified, productBalance, Environment.NewLine), Messages.StockShortageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                                row.Cells[dgvtQ.Name].Value = 1;
                                return;
                            }
                        }
                        // إذا كان صنف مركب (مكون من خامات)
                        else if (stockTypeIndex == 1)
                        {
                            System.Data.DataTable dtComponents = d.GetProductComponents(itemId, uow.SysK);

                            if (dtComponents != null && dtComponents.Rows.Count > 0)
                            {
                                foreach (System.Data.DataRow rowComp in dtComponents.Rows)
                                {
                                    string compId = rowComp["Component_Id"].ToString();
                                    decimal compQtyPerItem = Convert.ToDecimal(rowComp["Quantity"]);

                                    // حساب الكمية المطلوبة من الخامة بناءً على الكمية الجديدة المطلوبة في السطر
                                    decimal requiredCompQty = compQtyPerItem * requestedQty;

                                    var compStockInfo = await d.GetComponentStockInfoAsync(compId, storeId, null);
                                    decimal componentBalance = compStockInfo != null ? compStockInfo.Balance : 0;

                                    if (componentBalance < requiredCompQty)
                                    {
                                        string componentName = d.GetComponentName(compId, uow.SysK);

                                        DevExpress.XtraEditors.XtraMessageBox.Show(
                                            string.Format(Messages.CannotModifyQtyInsufficientComponent, componentName, componentBalance, requiredCompQty, Environment.NewLine),
                                            Messages.ComponentsShortageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);

                                        row.Cells[dgvtQ.Name].Value = 1;
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }

                // لتحديث المتغير Q بالكمية الصحيحة بعد تخطي الفحص بنجاح
                Q = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value);

                // ===== تطبيق شرائح الأسعار =====
                bool currentIsItem = Convert.ToBoolean(row.Cells[dgvchIsItem.Name].Value ?? true);

                if (currentIsItem)
                {
                    string itemId = row.Cells[0].Value?.ToString();
                    string unitId = row.Cells["cmbUnitId"].Value?.ToString();

                    var product = uow.db.tbl_product.FirstOrDefault(p => p.Id == itemId);

                    if (product != null)
                    {
                        updatePriceBasedOnSegment(
                            dgDetails,
                            product.Id,
                            product.UnitId,
                            unitId,
                            Q,
                            e.RowIndex,
                            product.PriceList
                        );

                        Price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);
                    }
                }

                // ---- 2. الحسابات الأصلية الخاصة بك (تشتغل فقط لو الرصيد تمام) ----
                Total = Math.Round(Q * Price, 4);
                decimal disValue = Math.Round(Total * discountPer / 100, 4);
                TotalAfterDiscount = Total - disValue;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            // ================= Price Changed =================
            else if (colName == dgvtPrice.Name)
            {
                Total = Math.Round(Q * Price, 4);
                decimal disValue = Math.Round(Total * discountPer / 100, 4);
                TotalAfterDiscount = Total - disValue;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            // ================= Total Changed =================
            else if (colName == dgvtTotal.Name)
            {
                row.Cells[dgvtQ.Name].Value =
                    Math.Round(Total / (Price == 0 ? 1 : Price), 4).ToString("G29");

                Q = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value);

                decimal disValue = Math.Round(Total * discountPer / 100, 4);
                TotalAfterDiscount = Total - disValue;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            // ================= Discount Percent =================
            else if (colName == dgvtDisPer.Name)
            {
                Total = Math.Round(Q * Price, 4);
                decimal disValue = Math.Round(Total * discountPer / 100, 4);
                TotalAfterDiscount = Total - disValue;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            // ================= Discount Value =================
            else if (colName == dgvtDisVal.Name)
            {
                Total = Q * Price;
                decimal disValue = Convert.ToDecimal(currentCell.Value ?? 0);

                if (disValue > Total)
                    disValue = Total;

                discountPer = Total != 0 ? (disValue / Total) * 100 : 0;

                row.Cells[dgvtDisPer.Name].Value = discountPer.ToString("G29");

                TotalAfterDiscount = Total - disValue;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            // ================= PriceAfterVat =================
            else if (colName == dgvtPriceAfterVat.Name)
            {
                Price = Math.Round(PriceAfterVat / (1 + vatPercent / 100), 4);
                row.Cells[dgvtPrice.Name].Value = Price.ToString("G29");

                Total = Math.Round(Q * Price, 4);
                decimal disValue = Math.Round(Total * discountPer / 100, 4);
                TotalAfterDiscount = Total - disValue;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));

                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
            }

            // ================= TotalAfterVat =================
            else if (colName == dgvtTotalAfterVat.Name)
            {
                TotalAfterDiscount = Math.Round(TotalAfterVat / (1 + vatPercent / 100), 4);
                Total = Math.Round(TotalAfterDiscount / (1 - discountPer / 100), 4);
                Price = Math.Round(Total / (Q == 0 ? 1 : Q), 4);

                decimal disValue = Math.Round(Total * discountPer / 100, 4);
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtPrice.Name].Value = Price.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            // ================= Unit Changed =================
            else if (colName == "cmbUnitId")
            {
                string UnitId = row.Cells[e.ColumnIndex].Value?.ToString();
                string oldUnitId = row.Cells["dgvtOldUnitId"].Value?.ToString();

                decimal ItemUnitPrice = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);

                bool isItem = Convert.ToBoolean(row.Cells[dgvchIsItem.Name].Value);
                string ItemId = row.Cells[0].Value?.ToString();

                tbl_units ItemUnit = null;

                if (isItem)
                {
                    var x = uow.db.tbl_product.FirstOrDefault(p => p.Id == ItemId);
                    ItemUnit = x?.tbl_units;
                }
                else
                {
                    var x = uow.db.tbl_component.FirstOrDefault(p => p.Id == ItemId);
                    ItemUnit = x?.tbl_units;
                }

                if (!string.IsNullOrEmpty(oldUnitId))
                {
                    var oldUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == oldUnitId);
                    if (oldUnit != null)
                        ItemUnit = oldUnit;
                }

                var newUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == UnitId);

                if (ItemUnit != null && newUnit != null && UnitId != ItemUnit.Id)
                {
                    decimal newPrice = ItemUnitPrice *
                        (newUnit.QuantityFromParent.Value / ItemUnit.QuantityFromParent.Value);

                    row.Cells[dgvtPrice.Name].Value = newPrice.ToString("G29");
                }

                Price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);
                Q = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 1);

                Total = Math.Round(Q * Price, 4);
                decimal disVal = Math.Round(Total * discountPer / 100, 4);
                TotalAfterDiscount = Total - disVal;
                TotalAfterVat = RoundCashier(TotalAfterDiscount * (1 + vatPercent / 100));
                PriceAfterVat = RoundCashier(Price * (1 + vatPercent / 100));

                row.Cells[dgvtTotal.Name].Value = Total.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = TotalAfterDiscount.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = TotalAfterVat.ToString("G29");
                row.Cells[dgvtPriceAfterVat.Name].Value = PriceAfterVat.ToString("G29");
            }

            calculateDiscountFromDataGridView();
            getBillTotal();
        }

        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد من أن التعديل ليس في سطر العناوين أو صف فارغ غير صالح
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            try
            {
                // فك ارتباط الحدث فوراً لمنع الدخول في حلقة تكرار لانهائية عند تعديل الخلايا برمجياً
                dgDetails.CellValueChanged -= dgDetails_CellValueChanged;

                string columnName = dgDetails.Columns[e.ColumnIndex].Name;

                // 1. إذا كان التعديل في عمود الإجمالي، نخرج فوراً ولا نفعل شيئاً
                if (columnName == dgvtTotal.Name) return;

                // 2. إذا تغيرت الوحدة
                if (columnName == cmbUnitId.Name)
                {
                    getBillTotal();
                    return;
                }

                DataGridViewRow currentRow = dgDetails.Rows[e.RowIndex];

                // 3. معالجة الـ Minimum Charge بشكل مباشر وسريع للصف الحالي فقط إذا تغيرت الكمية
                if (columnName == dgvtQ.Name)
                {
                    string itemId = currentRow.Cells[barcode.Name].Value?.ToString() ?? "";
                    decimal qValue = Convert.ToDecimal(currentRow.Cells[dgvtQ.Name].Value ?? 0);

                    if (Program.currentBranch.MinimumChargeItemId == itemId)
                    {
                        changeTotal = true;
                        currentRow.Cells[dgvtDisPer.Name].Value = 0;
                        currentRow.Cells[dgvtDisVal.Name].Value = 0;

                        decimal minPrice = Program.currentBranch.MinimumChargePrice1 ?? 0;
                        if (qValue == 2)
                        {
                            minPrice += (Program.currentBranch.MinimumChargePrice2 ?? 0);
                        }
                        else if (qValue > 2)
                        {
                            minPrice += (Program.currentBranch.MinimumChargePrice2 ?? 0) + (Program.currentBranch.MinimumChargePrice3 ?? 0);
                        }

                        currentRow.Cells[dgvtTotal.Name].Value = minPrice.ToString("G29");
                        currentRow.Cells[dgvtTotalAfterDiscount.Name].Value = minPrice.ToString("G29");
                        currentRow.Cells[dgvtPrice.Name].Value = Math.Round(minPrice / qValue, 4).ToString("G29");

                        getBillTotal();
                        return; // انتهينا من معالجة هذا الصف الخاص
                    }
                }

                // 4. الحسابات العامة لباقي الأصناف وفحص الصلاحيات (في حالة تعديل الفاتورة القديمة وليس إضافة جديدة)
                if (!isAdding)
                {
                    var itemTx = itemTransaction(e.RowIndex);
                    userHavePermission = uow.db.UsersPermissions.Where(p => p.IsDeleted != true)
                                           .Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 211)
                                           || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                    // التحقق من صلاحية تعديل السطر القديم
                    if (itemTx != null && itemTx.Any() && !userHavePermission && !txtDiscountPercentages.Focused && !txtDiscountValues.Focused)
                    {
                        // إذا لم يكن لديه صلاحية وجاء لتعديل الوحدة أو تقليل الكمية، نعيد القيمة القديمة ونمنعه
                        var firstTx = itemTx.FirstOrDefault();

                        if (columnName == cmbUnitId.Name && currentRow.Cells[cmbUnitId.Name].Value?.ToString() != firstTx.UnitId)
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CannotModifyPreviousItemsUnits);
                            ((DataGridViewComboBoxCell)currentRow.Cells[cmbUnitId.Name]).Value = firstTx.UnitId;
                        }

                        if (columnName == dgvtQ.Name && Convert.ToDecimal(currentRow.Cells[dgvtQ.Name].Value ?? 0) < firstTx.Quantity)
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CannotReducePreviousItemsQty);
                            bool havePerm = ImportantFunctions.CheckPermission(211, false, true);
                            if (!havePerm)
                            {
                                currentRow.Cells[dgvtQ.Name].Value = firstTx.Quantity.Value.ToString("G29");
                            }
                        }
                    }

                    // إعادة حساب جميع السطور لتحديث الإجماليات بدقة وأمان
                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        if (row.IsNewRow) continue;

                        string rowItemId = row.Cells[barcode.Name].Value?.ToString() ?? "";
                        decimal rowQ = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 0);

                        // فحص الـ Minimum Charge داخل الحلقة
                        if (Program.currentBranch.MinimumChargeItemId == rowItemId)
                        {
                            changeTotal = true;
                            row.Cells[dgvtDisPer.Name].Value = 0;
                            row.Cells[dgvtDisVal.Name].Value = 0;

                            decimal minPrice = Program.currentBranch.MinimumChargePrice1 ?? 0;
                            if (rowQ == 2) minPrice += (Program.currentBranch.MinimumChargePrice2 ?? 0);
                            else if (rowQ > 2) minPrice += (Program.currentBranch.MinimumChargePrice2 ?? 0) + (Program.currentBranch.MinimumChargePrice3 ?? 0);

                            row.Cells[dgvtTotal.Name].Value = minPrice.ToString("G29");
                            row.Cells[dgvtTotalAfterDiscount.Name].Value = minPrice.ToString("G29");
                            row.Cells[dgvtPrice.Name].Value = Math.Round(minPrice / rowQ, 4).ToString("G29");
                        }
                        else
                        {
                            // الحسابات الاعتيادية بناءً على أسماء الأعمدة وليس الأرقام السحرية
                            decimal quantity = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 0);
                            decimal price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);
                            decimal total = Math.Round(quantity * price, 4);

                            row.Cells[dgvtTotal.Name].Value = total.ToString("G29");

                            // تم إصلاح الخطأ القديم: هنا نستخدم row للعمليات وليس CurrentRow لضمان الحساب السليم لكل صف
                            if (columnName == dgvtDisPer.Name)
                            {
                                decimal disPer = decimal.Parse(row.Cells[dgvtDisPer.Name].Value?.ToString() ?? "0");
                                decimal disVal = (disPer * total) / 100;
                                row.Cells[dgvtDisVal.Name].Value = Math.Round(disVal, 4, MidpointRounding.AwayFromZero).ToString("G29");
                            }

                            if (columnName == dgvtDisVal.Name)
                            {
                                decimal disVal = decimal.Parse(row.Cells[dgvtDisVal.Name].Value?.ToString() ?? "0");
                                decimal disPer = total > 0 ? (disVal / total) * 100 : 0;
                                row.Cells[dgvtDisPer.Name].Value = Math.Round(disPer, 4, MidpointRounding.AwayFromZero).ToString("G29");
                            }

                            decimal finalDiscountVal = decimal.Parse(row.Cells[dgvtDisVal.Name].Value?.ToString() ?? "0");
                            row.Cells[dgvtTotalAfterDiscount.Name].Value = (total - finalDiscountVal).ToString("G29");
                        }
                    }

                    //calculateDiscountFromDataGridView(); 
                    getBillTotal();
                }
            }
            catch (Exception ex)
            {
                // تم ترك الكومنت مغلقاً بناءً على رغبتك أو يمكنك تفعيله للـ Debugging
                // DevExpress.XtraEditors.XtraMessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                // إعادة ربط الحدث مَرة أخرى بأمان تام بعد نهاية العمليات الحسابية
                dgDetails.CellValueChanged += dgDetails_CellValueChanged;
            }
        }

        private void dgvSalaOrders_CurrentCellChanged(object sender, EventArgs e)
        {
            try
            {
                if (isUpdatingGrids) return;

                string selectedId = null;
                if (tabControl1.SelectedIndex == 1)
                {
                    selectedId = dgvTekaWayOrders.CurrentRow.Cells[0].Value.ToString();
                }
                else if (tabControl1.SelectedIndex == 2)
                {
                    selectedId = dgvDeleveryOrders.CurrentRow.Cells[0].Value.ToString();
                }
                else if (tabControl1.SelectedIndex == 3)
                {
                    selectedId = dgvSalaOrders.CurrentRow.Cells[0].Value.ToString();
                }

                dataGridView1.ClearSelection();
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells[0].Value.ToString() == selectedId)
                    {
                        row.Selected = true;
                        dataGridView1.CurrentCell = row.Cells[_No.Name];
                    }
                }
            }
            catch (Exception ex) { }
        }

        private void dgDetails_CurrentCellChanged(object sender, EventArgs e)
        {
            isFirstChange = true;
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex == cmbUnitId.Index)
            {
                // خزن الوحدة القديمة قبل ما المستخدم يغيرها
                var oldUnit = dgDetails.Rows[e.RowIndex].Cells[cmbUnitId.Index].Value;
                dgDetails.Rows[e.RowIndex].Cells["dgvtOldUnitId"].Value = oldUnit;
            }
        }

        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Delete)
                return;

            if (currentBillId != null)
            {
                if (!ImportantFunctions.CheckPermission(205))
                    return;
            }

            if (dgDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.SelectRow,
                    Messages.Attention,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show(Messages.ConfirmDeleteRow, Messages.Confirm, MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;

            try
            {
                var row = dgDetails.CurrentRow;

                // 📝 1. جلب بيانات الصنف والكمية قبل عملية الحذف
                string itemName = row.Cells["Namee"].Value?.ToString() ?? "صنف غير معرف";
                string itemQty = row.Cells["dgvtQ"].Value?.ToString() ?? "0";

                // ===== رقم الصف =====
                int rowNo = Convert.ToInt32(row.Cells[dgvtRowCount.Name].Value);

                // ===== حذف الإضافات =====
                RemoveAdditions(rowNo);

                // ===== حذف الصف =====
                dgDetails.Rows.Remove(row);

                // ===== إعادة الحساب =====
                calculateDiscountFromDataGridView();
                getBillTotal();

                // ========================================================
                // 🛰️ 2. تسجيل حركة حذف الصنف في الـ Log بناءً على نوع الفاتورة
                // ========================================================
                bool isEdit = currentBillId != null;

                string screenName = isRefund ? "شاشة مرتجع بيع" : "شاشة البيع";
                string actionName = isRefund ? "حذف صنف من مرتجع" : "حذف صنف من أوردر";


                string billNo = "0";

                if (branch?.IsCountPerSession == true && isRefund != true)
                {
                    billNo = txtCountPerSession.Text; // إذا كان فرعي/لكل وردية
                }
                else
                {
                    billNo = txtCount.Text; // إذا كان تسلسلي عام للفاتورة
                }
                string billNoText = isEdit ? $" في الفاتورة رقم {billNo}" : " أثناء إنشاء الفاتورة";
                string actionDetails = $"تم حذف الصنف [{itemName}] بكمية ({itemQty}){billNoText}";

                d.InsertIntoLog(
                    "tbl_SaleBills",
                    screenName,
                    actionName,
                    actionDetails,
                    null,
                    null,
                    currentBillId
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region RadioButtons

        private void rbChangePrice_CheckedChanged(object sender, EventArgs e)
        {
            if (rbChangePrice.Checked)
                cbAllowMultiNum.Checked = true;
            else
                cbAllowMultiNum.Checked = false;
        }

        private void rdpAagel_CheckedChanged(object sender, EventArgs e)
        {
            if (rdpAagel.Checked)
            {
                txtPaids.Text = "0";
            }
            else
            {
                txtPaids.Text = txtFinals.Text;
            }
        }

        private void rdbNakdy_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbNakdy.Checked)
            {
                txtPaids.ReadOnly = true; // مقفل
            }
            else
            {
                txtPaids.ReadOnly = false; // مفتوح للتعديل
            }
        }

        private void rdbVisa_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbVisa.Checked)
            {
                cbUseMoneySafe.Checked = false;
            }
            else
            {
                if ((Program.currentBranch.MustUseMoneySafeForTrx ?? false) == true)
                {
                    gBVisa.Visible = false;
                    GBMoneySAfes.Visible = true;

                    cmbMoneySafe.Enabled = false;

                    cbUseMoneySafe.Checked = true;
                }
            }
        }

        private void rbVisaCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rbVisaCash.Checked)
            {
                cbUseMoneySafe.Checked = false;
            }
            else
            {
                if ((Program.currentBranch.MustUseMoneySafeForTrx ?? false) == true)
                {
                    gBVisa.Visible = false;
                    GBMoneySAfes.Visible = true;

                    cbUseMoneySafe.Checked = true;

                    cmbMoneySafe.Enabled = false;
                }
            }
        }

        #endregion

        #region DropDowns

        private void cmbTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentBillId == null)
            {
                if (!innitialize)
                {
                    var tableId = cmbTable.SelectedValue?.ToString();

                    // تحقق من وجود فاتورة غير منتهية للطاولة المحددة
                    string sqlCheck = @"
            SELECT CASE WHEN EXISTS(
                SELECT 1 FROM tbl_SaleBills 
                WHERE (IsDeleted <> 1 or IsDeleted is null) AND (IsDone <> 1 or IsDone is null) AND (is_refund <> 1 or is_refund is null)  AND TableId = @TableId
            ) THEN 1 ELSE 0 END
        ";

                    int hasActiveBillForTable = uow.db.Database.SqlQuery<int>(
                        sqlCheck,
                        new SqlParameter("@TableId", (object)tableId ?? DBNull.Value)
                    ).FirstOrDefault();

                    if (hasActiveBillForTable == 1)
                    {
                        try
                        {
                            // جلب أول طاولة غير مشغولة (لا توجد فاتورة غير منتهية لها)
                            string sqlFreeTable = @"
                    SELECT TOP 1 Id 
                    FROM tbl_Tables t
                    WHERE NOT EXISTS (
                        SELECT 1 FROM tbl_SaleBills sb 
                        WHERE (sb.IsDeleted <> 1 or sb.IsDeleted is null) AND (sb.IsDone <> 1 or sb.IsDone is null) AND (sb.is_refund <> 1 or sb.is_refund is null) AND sb.TableId = t.Id
                    )
                    ORDER BY No
                ";

                            var freeTableId = uow.db.Database.SqlQuery<string>(sqlFreeTable).FirstOrDefault();

                            if (!string.IsNullOrEmpty(freeTableId))
                                cmbTable.SelectedValue = freeTableId;

                            if (cmbTable.Focused)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.TableBusySelectAnother);
                            }
                        }
                        catch { }
                    }
                }
            }
        }

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedValue != null)
            {
                showCategories();
                LoadCategories((int?)cmbMenu.SelectedValue);
            }
        }

        private void cmbDeliveryArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);

            string AreaId = cmbDeliveryArea.SelectedValue?.ToString();

            if (AreaId != null)
            {
                decimal deliveryareacost = uow.db.DeliveryAreaCosts.FirstOrDefault(p => p.Id == AreaId).DeliveryCost ?? 0;
                txtDeliveryService.Text = deliveryareacost.removeZerosToStr();
            }
        }

        private void cbUseDecimal_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseDecimal.Checked)
            {
                button31.Visible = true;
                button19.Visible = true;
                button9.Visible = true;
                button20.Visible = true;
                button21.Visible = true;
            }
            else
            {
                button31.Visible = false;
                button19.Visible = false;
                button9.Visible = false;
                button20.Visible = false;
                button21.Visible = false;
            }
        }

        private void cmbTableCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTableCategories.SelectedValue != null)
            {
                string categoryId = cmbTableCategories.SelectedValue.ToString();

                // استعلام جلب الطاولات
                string sqlTables = @"
            SELECT Id, No, Name
            FROM tbl_Tables
            WHERE TableCategoryId = @CategoryId And ( IsDeleted <> 1 or IsDeleted is null)
            ORDER BY No
        ";

                var tables = uow.db.Database.SqlQuery<TablecaDto>(
                    sqlTables,
                    new SqlParameter("@CategoryId", categoryId)
                ).ToList();

                // تعديل اسم الطاولة بنفس الدالة القديمة
                var tableList = tables
    .Select(t => new { t.Id, t.No, Name = d.getTableName(t.No, t.Name) })
    .ToList();

                var bindingSource = new BindingSource();
                bindingSource.DataSource = tableList;

                cmbTable.DisplayMember = "Name";
                cmbTable.ValueMember = "Id";
                cmbTable.DataSource = bindingSource;

                // استعلام جلب الكابتن
                string sqlCaptain = @"
            SELECT TOP 1 Id
            FROM tbl_SalaCaptain
            WHERE RelatedSalaId = @CategoryId
        ";

                string captineId = uow.db.Database.SqlQuery<string>(
                    sqlCaptain,
                    new SqlParameter("@CategoryId", categoryId)
                ).FirstOrDefault();

                if (!string.IsNullOrEmpty(captineId))
                    cmbCaptin.SelectedValue = captineId;
            }
            else
            {
                cmbTable.DataSource = null;
                cmbTable.SelectedIndex = -1;
            }
        }

        #endregion

        #region CheckBoxes

        private void cbUseMoneySafe_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseMoneySafe.Checked == false)
            {
                cmbMoneySafe.SelectedIndex = -1;
            }
            else
            {

                rdbVisa.Checked = rbVisaCash.Checked = cbPaymentMethods.Checked = false;
            }
            cmbMoneySafe.Enabled = cbUseMoneySafe.Checked;
        }

        private void cbPaymentMethods_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPaymentMethods.Checked || cbPaymentMethods2.Checked)
            {
                cbUseMoneySafe.Checked = false;
            }
            else
            {
                if ((Program.currentBranch.MustUseMoneySafeForTrx ?? false) == true)
                {
                    gBVisa.Visible = false;
                    GBMoneySAfes.Visible = true;

                    cbUseMoneySafe.Checked = true;
                }
            }
        }

        #endregion

        #region Other Events

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAdditions frm = new frmAdditions(AdditionsList);
            frm.ShowDialog();
            getBillTotal();
        }

        private void Column1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                string s = ((DataGridViewTextBoxEditingControl)sender).Text;
                int count = s.Split('.').Length - 1;
                if (e.KeyChar == '.' && count == 0)
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        private void Tb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (currentBillId != null)
                {
                    if (!ImportantFunctions.CheckPermission(205))
                        return;
                }

                if (dgDetails.CurrentRow != null)
                {
                    var row = dgDetails.CurrentRow;

                    // 📝 1. جلب بيانات الصنف والكمية قبل عملية الحذف
                    string itemName = row.Cells["Namee"].Value?.ToString() ?? "صنف غير معرف";
                    string itemQty = row.Cells["dgvtQ"].Value?.ToString() ?? "0";

                    var result = MessageBox.Show(Messages.ConfirmDeleteRow, Messages.Confirm, MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        // ===== تنفيذ الحذف من الـ Grid =====
                        dgDetails.Rows.Remove(row);

                        // 💡 ملاحظة: يفضل استدعاء دوال إعادة الحساب هنا أيضاً لضمان تحديث إجمالي الفاتورة عند الحذف من هذا الحدث
                        calculateDiscountFromDataGridView();
                        getBillTotal();

                        // ========================================================
                        // 🛰️ 2. تسجيل حركة حذف الصنف في الـ Log بناءً على نوع الفاتورة والإعدادات
                        // ========================================================
                        bool isEdit = currentBillId != null;


                        string screenName = isRefund ? "شاشة مرتجع بيع" : "شاشة البيع";
                        string actionName = isRefund ? "حذف صنف من مرتجع" : "حذف صنف من أوردر";

                        // 📝 جلب رقم الفاتورة (Count) ذكياً بناءً على أداة الإعدادات النشطة
                        string billNo = "0";
                        if (branch?.IsCountPerSession == true && isRefund != true)
                        {
                            billNo = txtCountPerSession.Text;
                        }
                        else
                        {
                            billNo = txtCount.Text;
                        }

                        string billNoText = isEdit ? $" في الفاتورة رقم {billNo}" : " أثناء إنشاء الفاتورة";
                        string actionDetails = $"[من حقل إدخال] تم حذف الصنف [{itemName}] بكمية ({itemQty}){billNoText}";

                        d.InsertIntoLog(
                            "tbl_SaleBills",
                            screenName,
                            actionName,
                            actionDetails,
                            null,
                            null,
                            currentBillId
                        );
                    }
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, EventArgs e)
        {
            frmAdditions frm = new frmAdditions(AdditionsList);
            frm.ShowDialog();
            getBillTotal();
        }

        #endregion


        private void SetSafeFromRadio(RadioButton rdb, string safeId)
        {
            if (Program.currentBranch.MustUseMoneySafeForTrx == true && rdb.Checked == true)
            {
                cmbMoneySafe.SelectedValue = safeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbMainSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbMainSafe, Program.Machine?.DefaultMainSafeId);

        private void rdbInstaSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbInsta, Program.Machine?.DefaultInstaSafeId);

        private void rdbVodafoneCashSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbVodaCash, Program.Machine?.DefaultVodafoneCashSafeId);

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

        private async void gunaAdvenceButton3_Click(object sender, EventArgs e)
        {

            if (!ImportantFunctions.CheckPermission(sender))
                return;


            DataGridView activeGrid = null;

            if (tabControl1.SelectedTab == tabPage3)
                activeGrid = dgvDeleveryOrders;
            else if (tabControl1.SelectedTab == tabPage4)
                activeGrid = dgvSalaOrders;
            else if (tabControl1.SelectedTab == tabPage2)
                activeGrid = dgvTekaWayOrders;
            else if (tabControl1.SelectedTab == tabPage1)
                activeGrid = dataGridView1;

            if (activeGrid == null || activeGrid.Rows.Count == 0)
                return;

            if (activeGrid.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectOrderFirst);
                return;
            }

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);



            if (DevExpress.XtraEditors.XtraMessageBox.Show(
                Messages.ConfirmDeleteInvoice,
                Messages.Confirm,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {

                var billBusiness = CreateBillBusiness();


                string billId = activeGrid.CurrentRow.Cells[0].Value.ToString();

                tbl_SaleBills bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == billId);

                await billBusiness.DeleteSaleBillAsync(billId);

                ReportFunctions.printDeleteBoon(bill);
                updateOrdersList();

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.DeletedSuccessfully,
                    Messages.Delete,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    ex.Message,
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }

        private void PanelItemsMaster_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    public class trxAdditions
    {
        public string Id { get; set; }
        public string transactionProductId { get; set; }
        public string transactionProductName { get; set; }
        public string transactionId { get; set; }
        public string unitId { get; set; }
        public int? transactionLineNo { get; set; }
        public string AdditionProductId { get; set; }
        public string AdditionProductName { get; set; }
        public Nullable<decimal> quantity { get; set; }
        public Nullable<decimal> unitPrice { get; set; }
        public Nullable<decimal> totalPrice { get; set; }
        public Nullable<decimal> discountPer { get; set; }
        public Nullable<decimal> discountVal { get; set; }
        public int ItemRowNo { get; set; }
    }

    public class salebillparams
    {
        public string clientName { get; set; }
        public string tableId { get; set; }
        public string SalaCaptinId { get; set; }
        public decimal total { get; set; }
        public decimal discountPercent { get; set; }
        public decimal discountValue { get; set; }
        public decimal totalAfterDiscount { get; set; }
        public decimal service { get; set; }
        public decimal totalAfterService { get; set; }
        public decimal vatPercent { get; set; }
        public decimal vatValue { get; set; }
        public decimal totalAfterVat { get; set; }
        public decimal chargingCost { get; set; }
        public decimal finalValue { get; set; }
        public decimal paid { get; set; }
        public decimal rest { get; set; }
        public bool isCash { get; set; }
        public decimal? cashPaid { get; set; }
        public decimal? visaPaid { get; set; }
        public decimal? restPaid { get; set; }
        public int paymentTpyeId { get; set; }
    }

    public class RawPrinterHelper
    {
        // Structure and API declarions:
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)] public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)] public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)] public string pDataType;
        }

        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi,
            ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter,
            IntPtr pd);

        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true,
            CallingConvention = CallingConvention.StdCall)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi,
            ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level, [In, MarshalAs(UnmanagedType.LPStruct)]
        DOCINFOA di);

        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true,
            CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true,
            CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true,
            CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true,
            CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        // SendBytesToPrinter()
        // When the function is given a printer name and an unmanaged array
        // of bytes, the function sends those bytes to the print queue.
        // Returns true on success, false on failure.
        public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount)
        {
            Int32 dwError = 0, dwWritten = 0;
            IntPtr hPrinter = new IntPtr(0);
            DOCINFOA di = new DOCINFOA();
            bool bSuccess = false; // Assume failure unless you specifically succeed.
            di.pDocName = "My C#.NET RAW Document";
            di.pDataType = "RAW";

            // Open the printer.
            if (OpenPrinter(szPrinterName.Normalize(), out hPrinter, IntPtr.Zero))
            {
                // Start a document.
                if (StartDocPrinter(hPrinter, 1, di))
                {
                    // Start a page.
                    if (StartPagePrinter(hPrinter))
                    {
                        // Write your bytes.
                        bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out dwWritten);
                        EndPagePrinter(hPrinter);
                    }

                    EndDocPrinter(hPrinter);
                }

                ClosePrinter(hPrinter);
            }

            // If you did not succeed, GetLastError may give more information
            // about why not.
            if (bSuccess == false)
            {
                dwError = Marshal.GetLastWin32Error();
            }

            return bSuccess;
        }

        public static bool SendFileToPrinter(string szPrinterName, string szFileName)
        {
            // Open the file.
            FileStream fs = new FileStream(szFileName, FileMode.Open);
            // Create a BinaryReader on the file.
            BinaryReader br = new BinaryReader(fs);
            // Dim an array of bytes big enough to hold the file's contents.
            Byte[] bytes = new Byte[fs.Length];
            bool bSuccess = false;
            // Your unmanaged pointer.
            IntPtr pUnmanagedBytes = new IntPtr(0);
            int nLength;

            nLength = Convert.ToInt32(fs.Length);
            // Read the contents of the file into the array.
            bytes = br.ReadBytes(nLength);
            // Allocate some unmanaged memory for those bytes.
            pUnmanagedBytes = Marshal.AllocCoTaskMem(nLength);
            // Copy the managed byte array into the unmanaged array.
            Marshal.Copy(bytes, 0, pUnmanagedBytes, nLength);
            // Send the unmanaged bytes to the printer.
            bSuccess = SendBytesToPrinter(szPrinterName, pUnmanagedBytes, nLength);
            // Free the unmanaged memory that you allocated earlier.
            Marshal.FreeCoTaskMem(pUnmanagedBytes);
            return bSuccess;
        }

        public static bool SendStringToPrinter(string szPrinterName, string szString)
        {
            IntPtr pBytes;
            Int32 dwCount;

            // How many characters are in the string?
            // Fix from Nicholas Piasecki:
            // dwCount = szString.Length;
            dwCount = (szString.Length + 1) * Marshal.SystemMaxDBCSCharSize;

            // Assume that the printer is expecting ANSI text, and then convert
            // the string to ANSI text.
            pBytes = Marshal.StringToCoTaskMemAnsi(szString);
            // Send the converted ANSI string to the printer.
            SendBytesToPrinter(szPrinterName, pBytes, dwCount);
            Marshal.FreeCoTaskMem(pBytes);
            return true;
        }


    }

    public static class DataGridViewExtensions
    {
        public static void DoubleBuffered(this DataGridView dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            pi?.SetValue(dgv, setting, null);
        }
    }

}
