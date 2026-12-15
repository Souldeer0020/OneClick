using OneClickFullSystem.GenericForms;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.Extentions;
using DevExpress.XtraEditors;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickPOS.MainCodes;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Vendors;
using Guna.UI.WinForms;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmNewPurchaseBill : Form
    {
        #region Variables

        public AutoCompleteStringCollection customeSource = new AutoCompleteStringCollection();
        public static string itemIdChoozen = "";
        public static decimal? cashPAid = null;
        public static string ClientId = null;
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
        string AdminEditBillId = null;
        string currentBillId = null;
        public string[] Notes;
        decimal AfterDiscount = 0;
        decimal AfterService = 0;
        decimal AfterVat = 0;
        decimal Final = 0;
        bool userHavePermission = false;
        bool inAccountLoop = false;
        bool innitialize = true;
        bool isUpdating = false;
        bool isAdding = false;
        bool IsRefund = false;
        private Timer timo = new Timer();
        List<itemComplete> lstComplete = new List<itemComplete>();
        bool lstItemSend = false;

        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        #endregion

        public FrmNewPurchaseBill(string billId = null, string AdminEditBillId = null, bool Refund = false)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            if (Refund == true)
            {
                IsRefund = Refund;

                label9.Text = Messages.PurchaseReturn;
                label9.ForeColor = SystemColors.ActiveCaptionText;

                tableLayoutPanel7.BackColor = SystemColors.GradientInactiveCaption;
                panel2.BackColor = SystemColors.GradientInactiveCaption;
                gbTakeaway.BackColor = SystemColors.GradientInactiveCaption;
                panel4.BackColor = SystemColors.GradientInactiveCaption;
                panel5.BackColor = SystemColors.GradientInactiveCaption;
                panel6.BackColor = SystemColors.GradientInactiveCaption;
                panelTotals.BackColor = SystemColors.GradientInactiveCaption;
                label8.ForeColor = SystemColors.ActiveCaptionText;
                label5.ForeColor = SystemColors.ActiveCaptionText;
                label2.ForeColor = SystemColors.ActiveCaptionText;
                label6.ForeColor = SystemColors.ActiveCaptionText;
                label1.ForeColor = SystemColors.ActiveCaptionText;
                label299.ForeColor = SystemColors.ActiveCaptionText;
                label306.ForeColor = SystemColors.ActiveCaptionText;
                label305.ForeColor = SystemColors.ActiveCaptionText;
                label304.ForeColor = SystemColors.ActiveCaptionText;
                label302.ForeColor = SystemColors.ActiveCaptionText;
                label301.ForeColor = SystemColors.ActiveCaptionText;
                label298.ForeColor = SystemColors.ActiveCaptionText;
                cbAllowMultiNum.ForeColor = SystemColors.ActiveCaptionText;
                label1.ForeColor = SystemColors.ActiveCaptionText;
                rbChangePrice.ForeColor = SystemColors.ActiveCaptionText;
                rbChangeQua.ForeColor = SystemColors.ActiveCaptionText;
                label310.ForeColor = SystemColors.ActiveCaptionText;
                label3.ForeColor = SystemColors.ActiveCaptionText;
                label4.ForeColor = SystemColors.ActiveCaptionText;
                label11.ForeColor = SystemColors.ActiveCaptionText;
                label12.ForeColor = SystemColors.ActiveCaptionText;
                btnAddItem.ForeColor = SystemColors.ActiveCaptionText;
                btnAddComponent.ForeColor = SystemColors.ActiveCaptionText;

                cbUseMoneySafe.ForeColor = SystemColors.ActiveCaptionText;
                GBMoneySAfes.ForeColor = SystemColors.ActiveCaptionText;
                groupBox1.ForeColor = SystemColors.ActiveCaptionText;
                rdbVodaCash.ForeColor = SystemColors.ActiveCaptionText;
                rdbInsta.ForeColor = SystemColors.ActiveCaptionText;
                rdbMainSafe.ForeColor = SystemColors.ActiveCaptionText;
                rdpAagel.ForeColor = SystemColors.ActiveCaptionText;
                rdbNakdy.ForeColor = SystemColors.ActiveCaptionText;
                label10.ForeColor = SystemColors.ActiveCaptionText;
            }

            // تحميل الفروع
            var branches = dropDownBusiness.LoadBranches();

            CmbBranch.DataSource = branches;
            CmbBranch.DisplayMember = "Name";
            CmbBranch.ValueMember = "Id";

            // تحديد الفرع الحالي
            if (branches != null && branches.Any(x => x.Id == Program.currentBranch.Id))
                CmbBranch.SelectedValue = Program.currentBranch.Id;

            // تحميل المخازن الخاصة بالفرع
            LoadStores();

            cmbclients.DisplayMember = "Name";
            cmbclients.ValueMember = "Id";
            cmbclients.DataSource = dropDownBusiness.LoadAllVendors();
            cmbclients.SelectedIndex = -1;

            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

            // تحديد المتجر الافتراضي للفرع
            var currentBranch = Program.currentBranch;
            if (currentBranch?.PurchaseStoreId != null)
                cmbStores.SelectedValue = currentBranch.PurchaseStoreId;

            // ربط KeyPress لجميع TextBox المالية
            GunaTextBox[] financialTextBoxes = { txtTotal, txtDiscountPercentage, txtDiscountValue, txtVatPercent, txtVatValue, txtRest, txtPaid, txtFinal };
            foreach (var txt in financialTextBoxes)
            {
                if (txt != null)
                    txt.KeyPress += ImportantFunctions.textBox1_KeyPress;
            }

            // تشغيل المؤقتات
            timer1.Start();
            timer2.Interval = 2 * 1000 * 60; // كل دقيقتين
            timer2.Start();

            showCategories();

            try
            {
                int permessionNumber = 1;
                var maxNo = uow.db.tbl_purchase_bills
                    .Where(p => p.Branch_Id == Program.currentBranch.Id && p.SysK == uow.SysK && p.Is_Refund == Refund)
                    .Max(p => (int?)p.No);

                if (maxNo.HasValue)
                    permessionNumber += maxNo.Value;

                numPermissionNo.Value = permessionNumber;
                numPermissionNo.Enabled = false;
            }
            catch { }

            ApplyMoneySafeSettings();

            if (rdbNakdy.Checked)
                txtPaid.Enabled = false;
            else
                txtPaid.Enabled = true;

            if (billId != null)
            {
                currentBillId = billId;
                getUnFinishedOrderData(billId);
            }
            else
            {
                reset();
            }

            foreach (Control c in txtProduct.Controls)
            {
                if (c is TextBox)
                {
                    c.Click += TxtProduct_InnerClick;
                    c.Enter += TxtProduct_InnerClick;
                }
            }
        }

        private void FrmNewPurchaseBill_Load(object sender, EventArgs e)
        {
            loadItemNames();

            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.StartDailySessionFirst,
                    Messages.Warning,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                this.Close();
                return;
            }

            if (Program.currentBranch.AlwaysShowCategoriesinSaleScreen == true)
            {
                PanelNewCategories.Visible = true;
            }
            else
            {
                PanelNewCategories.Visible = false;
                showCategories();
            }

            // اظهار نوع السداد من الاعدادات
            if (Program.currentBranch.ShowPaymentType ?? false)
            {
                groupBox1.Visible = true;
            }
            else
            {
                groupBox1.Visible = false;
            }
        }

        private void FrmNewPurchaseBill_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer1.Dispose();
            timer2.Stop();
            timer2.Dispose();
            timo.Stop();
            timo.Dispose();

            getBillTotal();
        }

        #region Methods

        public void NewBill()
        {
            d.zeroTextBoxes(panel3);

            dgDetails.Rows.Clear();

            Accounts();

            int branchId = Convert.ToInt32(CmbBranch.SelectedValue);

            int nextBillNo = (uow.db.tbl_purchase_bills
                .Where(x =>
                    x.Branch_Id == branchId &&
                    x.SysK == uow.SysK &&
                    x.Is_Refund == IsRefund)
                .Max(x => (int?)x.No) ?? 0) + 1;

            numPermissionNo.Value = nextBillNo;

            txtExtrnalNo.Text = "0";
            txtNotes.Text = "";

            btnOrder.Enabled = true;
            btnOrder.Visible = true;
        }

        public void Accounts()
        {
            try
            {
                if (!decimal.TryParse(txtDiscountPercentage.Text, out decimal vatPercent))
                    vatPercent = 0;

                decimal priceTotal = 0;
                foreach (DataGridViewRow item in dgDetails.Rows)
                {
                    if (item.Cells[dgvtTotal.Name].Value != null &&
                        decimal.TryParse(item.Cells[dgvtTotal.Name].Value.ToString(), out decimal itemTotal))
                    {
                        priceTotal += itemTotal;
                    }
                }

                decimal vatValue = (vatPercent * priceTotal / 100).removeZeros();

                decimal finalTotal = (priceTotal + vatValue).removeZeros();
                decimal paid = finalTotal;
                decimal rest = (finalTotal - paid).removeZeros();

                txtTotal.Text = priceTotal.removeZeros().ToString();
                txtDiscountValue.Text = vatValue.ToString();
                txtFinal.Text = finalTotal.ToString();
                txtPaid.Text = paid.ToString();
                txtRest.Text = rest.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorInCalculations, ex.Message));
            }
        }

        public void reset()
        {
            currentBillId = null;
            isAdding = false;
            userHavePermission = false;

            int branchId = Convert.ToInt32(CmbBranch.SelectedValue);

            var branch = uow.db.tbl_branches
                .Where(x => x.Id == branchId && x.SysK == uow.SysK)
                .Select(x => new { x.VatPercent })
                .FirstOrDefault();

            rdbNakdy.Checked = true;
            cmbclients.SelectedIndex = -1;
            dgDetails.Rows.Clear();

            AfterDiscount = 0;
            AfterService = 0;
            AfterVat = 0;
            Final = 0;

            txtDiscountPercentage.Text = "0";
            txtVatPercent.Text = branch?.VatPercent?.ToString() ?? "0";
            txtPaid.Text = "0";
            txtRest.Text = "0";
            txtExtrnalNo.Text = "0";
            txtNotes.Text = "";

            foreach (TextBox txt in panelTotals.Controls.OfType<TextBox>())
            {
                txt.Text = "0";
            }

            Accounts();

            int nextBillNo = (uow.db.tbl_purchase_bills
                .Where(x => x.Branch_Id == branchId
                           && x.SysK == uow.SysK
                           && (IsRefund ? x.Is_Refund == true : x.Is_Refund != true))
                .Max(x => (int?)x.No) ?? 0) + 1;

            numPermissionNo.Value = nextBillNo;

            btnOrder.Enabled = true;
            btnOrder.Visible = true;

            cbUseMoneySafe.Checked = false;

            if (Program.currentBranch.MustUseMoneySafeForTrx == true)
            {
                cbUseMoneySafe.Enabled = false;
                cbUseMoneySafe.Checked = true;

                if (cmbMoneySafe.Items.Count > 0)
                {
                    rdbMainSafe.Checked = true;
                }
            }

            SetSafeFromRadio(rdbMainSafe, Program.Machine?.DefaultMainSafeId);
        }

        private void LoadStores()
        {
            if (CmbBranch.SelectedValue == null)
                return;

            cmbStores.DataSource = dropDownBusiness.LoadStores(Convert.ToInt32(CmbBranch.SelectedValue));
            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
        }

        public void LoadCategories(int? menuId = null)
        {
            try
            {
                panelCategoriesList.SuspendLayout();
                flowLayoutPanel1.SuspendLayout();

                panelCategoriesList.Visible = false;
                flowLayoutPanel1.Visible = false;

                panelCategoriesList.Controls.Clear();
                flowLayoutPanel1.Controls.Clear();

                string query = $@"SELECT Id, category_no, category_name
                         FROM tbl_categories
                         WHERE (IsDeleted <> 1)
                         AND (isVisable IS NULL OR isVisable = 1)
                         AND (Is_Additions IS NULL OR Is_Additions = 0)
                         AND SysK = '{Program.SysK}'";

                if (menuId.HasValue)
                {
                    query += $" AND (MenuId = {menuId.Value})";
                }

                query += " ORDER BY category_no";

                var dtcategories = ImportantFunctions.GetDataTable(query);

                if (dtcategories != null)
                {
                    foreach (DataRow item in dtcategories.Rows)
                    {
                        string id = item["Id"].ToString();
                        string name = item["category_name"].ToString();

                        GunaElipsePanel mainPanel = new GunaElipsePanel()
                        {
                            Size = new Size(150, 50),
                            Tag = "Category",
                            Name = "category_" + id,
                            BackColor = Color.Transparent
                        };

                        GunaButton btn = new GunaButton()
                        {
                            Text = name,
                            Dock = DockStyle.Fill,
                            Name = "lbl_" + id,
                            BaseColor = Color.FromArgb(0, 120, 215),
                            ForeColor = Color.White,
                            Font = new Font("Tahoma", 10, FontStyle.Bold),
                            Radius = 10,
                            OnHoverBaseColor = Color.FromArgb(0, 150, 255),
                            OnHoverForeColor = Color.White
                        };

                        btn.Click += pictureBox1_Click;
                        mainPanel.Controls.Add(btn);
                        panelCategoriesList.Controls.Add(mainPanel);

                        GunaElipsePanel newPanel = new GunaElipsePanel()
                        {
                            Size = new Size(150, 50),
                            Tag = "Category",
                            Name = "category_" + id,
                            BackColor = Color.Transparent
                        };

                        GunaButton newBtn = new GunaButton()
                        {
                            Text = name,
                            Dock = DockStyle.Fill,
                            Name = "lbl_" + id,
                            BaseColor = Color.FromArgb(0, 120, 215),
                            ForeColor = Color.White,
                            Font = new Font("Tahoma", 10, FontStyle.Bold),
                            Radius = 10,
                            OnHoverBaseColor = Color.FromArgb(0, 150, 255),
                            OnHoverForeColor = Color.White
                        };

                        newBtn.Click += pictureBox1_Click;
                        newPanel.Controls.Add(newBtn);
                        flowLayoutPanel1.Controls.Add(newPanel);
                    }
                }

                panelCategoriesList.Visible = true;
                flowLayoutPanel1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                panelCategoriesList.ResumeLayout();
                flowLayoutPanel1.ResumeLayout();
            }
        }

        public void LoadItems(string categoryId = null)
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();

            IQueryable<tbl_product> products = uow.db.tbl_product
                .Where(p =>
                    p.SysK == uow.SysK &&
                    p.Deleted != true &&
                    p.IsDeleted != true &&
                    p.IsNotVisible != true &&
                    p.tbl_categories.isVisable != false &&
                    (categoryId == null || p.Category_Id == categoryId)
                );

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var names = txtSearch.Text
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var item in names)
                {
                    string term = item;
                    products = products.Where(p => p.Name.Contains(term));
                }
            }

            var haveParentItems = uow.db.tbl_product
                .Where(p => p.parent_Id != null && p.Deleted != true && p.Category_Id == categoryId && p.SysK == uow.SysK)
                .Select(x => new { x.Id, x.parent_Id })
                .ToList();

            var ItemsX = products
                .Where(p => p.StockTypeIndex == 0)
                .OrderBy(p => p.No)
                .Take(2000)
                .Select(x => new
                {
                    x.Id,
                    x.No,
                    x.Name,
                    Image = x.ImagePath,
                    x.PurchasePrice,
                    x.parent_Id,
                    x.tbl_products_parents
                })
                .ToList();

            int index = 0;
            List<string> parentChoosenlst = new List<string>();
            CustomControls.CustomSaleBillPanel[] itemPnls = new CustomControls.CustomSaleBillPanel[ItemsX.Count];

            foreach (var item in ItemsX)
            {
                tbl_products_parents parent = null;

                if (haveParentItems.Select(x => x.Id).Contains(item.Id))
                {
                    parent = item.tbl_products_parents;
                }

                if (parent != null)
                {
                    if (parentChoosenlst.Contains(item.parent_Id))
                        continue;

                    parentChoosenlst.Add(item.parent_Id);
                }

                CustomControls.CustomSaleBillPanel pnlItem = new CustomControls.CustomSaleBillPanel()
                {
                    Name = item.parent_Id == null ? item.Id : item.parent_Id,
                    AccessibleName = item.Id,
                    AccessibleDescription = item.parent_Id == null ? "" : "P",
                    Tag = "Item",
                    Title = item.parent_Id == null ? item.Name : item.tbl_products_parents.Name,
                    Price = item.parent_Id == null ? item.PurchasePrice.ToString() : "",
                    ShowPrice = item.parent_Id == null,
                    TitleFontColor = Color.Black,
                    ImagePath = item.Image == null ? "" : imagePath + item.Image,
                    HavePicture = Program.Machine.ShowProductPicture == true,
                    UseBigSize = Program.Machine.ProductBigPicture == true,
                    TitleBackGroundColors = SystemColors.GradientActiveCaption
                };

                foreach (Control c in pnlItem.Controls)
                    foreach (Control cc in c.Controls)
                        cc.Click += pictureBox83_Click;

                itemPnls[index] = pnlItem;
                index++;
            }

            PanelItemsMaster.Controls.AddRange(itemPnls);
            showItems();
        }

        public void ChooseItem(string itemId, bool? isParent = false)
        {
            bool isAddition = false;

            if (isParent == true)
            {
                itemIdChoozen = null;
                frmChooseSize f = new frmChooseSize(itemId);
                f.ShowDialog();
                if (itemIdChoozen == null) return;
                itemId = itemIdChoozen;
                itemIdChoozen = null;
            }

            var pr = uow.db.tbl_product.FirstOrDefault(p => p.Id == itemId && p.SysK == uow.SysK);
            if (pr == null) return;

            if (pr.tbl_categories?.Is_Additions == true) isAddition = true;

            if (!isAddition)
            {
                isAdding = true;
                int index = -1;
                bool Exist = dgDetails.Rows.Cast<DataGridViewRow>().Any(r =>
                {
                    if (r.Cells[0].Value?.ToString() == itemId) { index = r.Index; return true; }
                    return false;
                });

                decimal.TryParse(txtVatPercent.Text, out decimal defaultVatPercent);
                decimal.TryParse(txtDiscountPercentage.Text, out decimal disPer);

                if (!Exist)
                {
                    decimal quantity = 1;
                    decimal price = pr.PurchasePrice ?? 0;
                    decimal total = price * quantity;
                    decimal disVal = Math.Round(disPer * total / 100, 2, MidpointRounding.AwayFromZero);
                    decimal totalAfterDis = total - disVal;
                    decimal vatValue = totalAfterDis * defaultVatPercent / 100;
                    decimal totalAfterVat = RoundCashier(totalAfterDis + vatValue);

                    dgDetails.Rows.Add(
                        itemId,
                        pr.Name,
                        quantity,
                        null,
                        price,
                        total,
                        disPer,
                        disVal.ToString("G29"),
                        totalAfterDis.ToString("G29"),
                        defaultVatPercent.ToString("G29"),
                        vatValue.ToString("G29"),
                        totalAfterVat.ToString("G29"),
                        true
                    );

                    var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units
                        .Where(p => p.Id == pr.UnitId
                                   || p.ParentUnitId == pr.UnitId
                                   || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null)
                                   || p.Id == pr.tbl_units.ParentUnitId)
                        .Distinct().ToList();
                    cmb.DataSource = unitsIDList;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = pr.UnitId;

                    dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
                }
                else
                {
                    if (index != -1)
                    {
                        var row = dgDetails.Rows[index];

                        decimal qu = 1 + Convert.ToDecimal(row.Cells[2].Value ?? 0);
                        if (qu <= 0) qu = 1;

                        decimal unPrice = Convert.ToDecimal(row.Cells[4].Value ?? 0);
                        decimal rowDisPer = Convert.ToDecimal(row.Cells[dgvtDisPer.Name].Value ?? 0);

                        decimal rowVatPercent = defaultVatPercent;
                        if (row.Cells[dgvtVatPer.Name].Value != null && !string.IsNullOrEmpty(row.Cells[dgvtVatPer.Name].Value.ToString()))
                        {
                            decimal.TryParse(row.Cells[dgvtVatPer.Name].Value.ToString(), out rowVatPercent);
                        }

                        decimal total = qu * unPrice;
                        decimal disVal = Math.Round(rowDisPer * total / 100, 2, MidpointRounding.AwayFromZero);
                        decimal totalAfterDis = total - disVal;

                        decimal vatValue = totalAfterDis * rowVatPercent / 100;
                        decimal totalAfterVat = RoundCashier(totalAfterDis + vatValue);

                        row.Cells[2].Value = qu.ToString("G29");
                        row.Cells[dgvtTotal.Name].Value = total.ToString("G29");
                        row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                        row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDis.ToString("G29");
                        row.Cells[dgvtVatPer.Name].Value = rowVatPercent.ToString("G29");
                        row.Cells[dgvtVatValue.Name].Value = vatValue.ToString("G29");
                        row.Cells[dgvtTotalAfterVat.Name].Value = totalAfterVat.ToString("G29");

                        dgDetails.CurrentCell = row.Cells[dgvtQ.Name];
                    }
                }

                getBillTotal();
                isAdding = false;
            }
            else
            {
                if (dgDetails.CurrentRow == null)
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectItemToAddTo);
                else
                    getBillTotal();
            }
        }

        public void ChooseComponent(string Id)
        {
            var pr = uow.db.tbl_component.FirstOrDefault(p => p.Id == Id && p.SysK == uow.SysK);
            if (pr == null) return;

            isAdding = true;

            int index = -1;
            bool Exist = dgDetails.Rows.Cast<DataGridViewRow>().Any(r =>
            {
                if (r.Cells[0].Value?.ToString() == Id) { index = r.Index; return true; }
                return false;
            });

            decimal.TryParse(txtVatPercent.Text, out decimal defaultVatPercent);
            decimal.TryParse(txtDiscountPercentage.Text, out decimal disPer);

            if (!Exist)
            {
                decimal quantity = 1;
                decimal price = pr.PurchasePrice ?? 0;
                decimal total = price * quantity;
                decimal disVal = Math.Round(disPer * total / 100, 2, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = total - disVal;
                decimal vatValue = totalAfterDis * defaultVatPercent / 100;
                decimal totalAfterVat = RoundCashier(totalAfterDis + vatValue);

                dgDetails.Rows.Add(
                    Id,
                    pr.Name,
                    quantity,
                    null,
                    price,
                    total,
                    disPer,
                    disVal.ToString("G29"),
                    totalAfterDis.ToString("G29"),
                    defaultVatPercent.ToString("G29"),
                    vatValue.ToString("G29"),
                    totalAfterVat.ToString("G29"),
                    false
                );

                var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                var unitsIDList = uow.db.tbl_units
                    .Where(p => p.Id == pr.UnitId
                               || p.ParentUnitId == pr.UnitId
                               || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null)
                               || p.Id == pr.tbl_units.ParentUnitId)
                    .Distinct().ToList();
                cmb.DataSource = unitsIDList;
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.Value = pr.UnitId;

                dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
            }
            else
            {
                if (index != -1)
                {
                    var row = dgDetails.Rows[index];

                    decimal qu = 1 + Convert.ToDecimal(row.Cells[2].Value ?? 0);
                    if (qu <= 0) qu = 1;

                    decimal unPrice = Convert.ToDecimal(row.Cells[4].Value ?? 0);
                    decimal rowDisPer = Convert.ToDecimal(row.Cells[dgvtDisPer.Name].Value ?? 0);

                    decimal rowVatPercent = defaultVatPercent;
                    if (row.Cells[dgvtVatPer.Name].Value != null && !string.IsNullOrEmpty(row.Cells[dgvtVatPer.Name].Value.ToString()))
                    {
                        decimal.TryParse(row.Cells[dgvtVatPer.Name].Value.ToString(), out rowVatPercent);
                    }

                    decimal total = qu * unPrice;
                    decimal disVal = Math.Round(rowDisPer * total / 100, 2, MidpointRounding.AwayFromZero);
                    decimal totalAfterDis = total - disVal;

                    decimal vatValue = totalAfterDis * rowVatPercent / 100;
                    decimal totalAfterVat = RoundCashier(totalAfterDis + vatValue);

                    row.Cells[2].Value = qu.ToString("G29");
                    row.Cells[dgvtTotal.Name].Value = total.ToString("G29");
                    row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                    row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDis.ToString("G29");
                    row.Cells[dgvtVatPer.Name].Value = rowVatPercent.ToString("G29");
                    row.Cells[dgvtVatValue.Name].Value = vatValue.ToString("G29");
                    row.Cells[dgvtTotalAfterVat.Name].Value = totalAfterVat.ToString("G29");
                }
            }

            getBillTotal();
            isAdding = false;
        }

        public void ChooseCategory(string CategoryId)
        {
            showItems();
            LoadItems(CategoryId);
        }

        private void getDiscountPerAndValue()
        {
            if (txtDiscountPercentage.Focused)
            {
                RefreshDiscountValue();
            }
            else if (txtDiscountValue.Focused)
            {
                GetDisPercentFromValue();
            }
            getBillTotal(true);
        }

        private void GetDisPercentFromValue()
        {
            try
            {
                inAccountLoop = true;
                decimal total = decimal.Parse(txtTotal.Text);
                decimal DiscountValue = (txtDiscountValue.Text == "") ? 0 : decimal.Parse(txtDiscountValue.Text);
                decimal disPercent = DiscountValue / total * 100;
                AfterDiscount = total - DiscountValue;

                if (txtDiscountValue.Focused)
                {
                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        row.Cells[dgvtDisPer.Name].Value = Math.Round(disPercent, 2, MidpointRounding.AwayFromZero).ToString("G29");
                        decimal itemTotal = decimal.Parse(row.Cells[dgvtTotal.Name].Value.ToString());
                        row.Cells[dgvtDisVal.Name].Value = Math.Round(disPercent * itemTotal / 100, 2, MidpointRounding.AwayFromZero).ToString("G29");
                    }
                }
                txtDiscountPercentage.Text = disPercent.ToString("G29");
                inAccountLoop = false;
            }
            catch
            {
                inAccountLoop = false;
            }
        }

        private void GetFinal()
        {
            try
            {
                Final = AfterVat.removeZeros();
                txtFinal.Text = (Math.Round(Final, 2, MidpointRounding.AwayFromZero)).removeZeros().ToString();

                txtPaid.Text = txtFinal.Text;
                txtRest.Text = "0";
            }
            catch { }
        }

        private void GetPaidAndRest()
        {
            try
            {
                if (txtPaid.Text != "" && decimal.Parse(txtPaid.Text) >= 0)
                {
                    txtRest.Text = Math.Round((Final - decimal.Parse(txtPaid.Text)), 2, MidpointRounding.AwayFromZero).ToString();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithSpace, ex.Message), Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private PurchaseBillDto GetPurchaseBillDtoFromForm()
        {
            var dto = new PurchaseBillDto
            {
                Id = currentBillId ?? Guid.NewGuid().ToString(),
                Client_Id = cmbclients.SelectedValue?.ToString(),
                Store_Id = cmbStores.SelectedValue?.ToString(),
                BranchId = (int)CmbBranch.SelectedValue,
                Session_Id = Program.Session_Id,
                UserId = Program.Casher_Id,
                Total = decimal.Parse(txtTotal.Text),
                DiscountPercent = decimal.Parse(txtDiscountPercentage.Text),
                DiscountValue = decimal.Parse(txtDiscountValue.Text),
                TotalAfterDiscount = decimal.Parse(txtTotal.Text) - decimal.Parse(txtDiscountValue.Text),
                VatPercent = decimal.Parse(txtVatPercent.Text),
                VatValue = decimal.Parse(txtVatValue.Text),
                TotalAfterVat = (decimal.Parse(txtTotal.Text) - decimal.Parse(txtDiscountValue.Text)) + decimal.Parse(txtVatValue.Text),
                FinalValue = decimal.Parse(txtFinal.Text),
                Paid = decimal.Parse(txtPaid.Text),
                Rest = decimal.Parse(txtRest.Text),
                ExternalBillNo = txtExtrnalNo.Text,
                IsRefund = IsRefund,
                TreasuryId = cbUseMoneySafe.Checked ? cmbMoneySafe.SelectedValue?.ToString() : null,
                Transactions = new List<PurchaseTransactionDto>(),
                PaymentTypeId = rdbNakdy.Checked ? "1" : "2",
                Notes = txtNotes.Text,
                Date = dtpDate.Value
            };

            int rowNo = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;

                dto.Transactions.Add(new PurchaseTransactionDto
                {
                    RowNo = rowNo++,
                    ItemId = row.Cells[barcode.Name].Value?.ToString(),
                    IsItem = Convert.ToBoolean(row.Cells[dgvchIsItem.Name].Value),
                    Quantity = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 0),
                    UnitPrice = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0),
                    TotalPrice = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0),
                    DiscountPercent = Convert.ToDecimal(row.Cells[dgvtDisPer.Name].Value ?? 0),
                    DiscountValue = Convert.ToDecimal(row.Cells[dgvtDisVal.Name].Value ?? 0),
                    VatPercent = Convert.ToDecimal(row.Cells[dgvtVatPer.Name].Value ?? 0),
                    VatValue = Convert.ToDecimal(row.Cells[dgvtVatValue.Name].Value ?? 0),
                    TotalAfterVat = Convert.ToDecimal(row.Cells[dgvtTotalAfterVat.Name].Value ?? 0),
                    UnitId = row.Cells[cmbUnitId.Name].Value?.ToString(),
                    BillId = dto.Id,
                    UserId = dto.UserId
                });
            }

            return dto;
        }

        public void LoadComponentsByCategory(string categoryId)
        {
            try
            {
                PanelItemsMaster.SuspendLayout();
                panelCategoriesList.Visible = false;
                PanelItemsMaster.Visible = false;
                PanelItemsMaster.Controls.Clear();

                var query = uow.db.tbl_component
                    .Where(p => p.IsDeleted != true && p.CategoryId == categoryId && p.SysK == uow.SysK);

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    var names = txtSearch.Text
                        .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    query = query.Where(p =>
                        names.All(n => p.Name.Contains(n))
                    );
                }

                var items = query
                    .OrderBy(p => p.No)
                    .Take(2000)
                    .Select(x => new
                    {
                        x.Id,
                        x.No,
                        x.Name,
                        x.Price,
                        x.PurchasePrice,
                        x.ImagePath
                    })
                    .ToList();

                var list = new List<CustomControls.CustomSaleBillPanel>();

                foreach (var item in items)
                {
                    var pnlItem = new CustomControls.CustomSaleBillPanel()
                    {
                        Name = item.Id.ToString(),
                        AccessibleName = item.Id.ToString(),
                        Tag = "Component",
                        Title = item.Name,
                        TitleBackGroundColors = SystemColors.GradientActiveCaption,
                        TitleFontColor = Color.Black,
                        Price = item.PurchasePrice.ToString(),
                        ImagePath = imagePath + item.ImagePath,
                        HavePicture = Program.Machine.ShowProductPicture ?? false,
                        UseBigSize = Program.Machine.ProductBigPicture ?? false
                    };

                    pnlItem.Click += pictureBox83_Click;

                    foreach (Control c in pnlItem.Controls)
                    {
                        c.Click += pictureBox83_Click;

                        foreach (Control cc in c.Controls)
                        {
                            cc.Click += pictureBox83_Click;
                        }
                    }
                    list.Add(pnlItem);
                }

                PanelItemsMaster.Controls.AddRange(list.ToArray());
                PanelItemsMaster.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                PanelItemsMaster.ResumeLayout();
                PanelItemsMaster.PerformLayout();
            }
        }

        public void LoadComponentCategories()
        {
            panelCategoriesList.Visible = true;
            PanelItemsMaster.Visible = false;

            panelCategoriesList.Controls.Clear();

            var categories = uow.db.tbl_ComponentCategories
                .Where(c => c.IsDeleted != true && c.SysK == uow.SysK)
                .OrderBy(c => c.No)
                .ToList();

            foreach (var cat in categories)
            {
                GunaElipsePanel pnl = new GunaElipsePanel()
                {
                    Size = new Size(150, 50),
                    Name = "compCat_" + cat.Id,
                    Tag = cat.Id,
                    BackColor = Color.Transparent
                };

                GunaButton btn = new GunaButton()
                {
                    Text = cat.Name,
                    Dock = DockStyle.Fill,
                    Tag = cat.Id,
                    Size = new Size(150, 50),
                    BaseColor = Color.FromArgb(230, 126, 34),
                    ForeColor = Color.White,
                    Font = new Font("Tahoma", 10, FontStyle.Bold),
                    Radius = 10,
                    OnHoverBaseColor = Color.FromArgb(211, 84, 0),
                    OnHoverForeColor = Color.White
                };

                btn.Click += ComponentCategory_Click;

                pnl.Controls.Add(btn);
                panelCategoriesList.Controls.Add(pnl);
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

        private void ApplyMoneySafeSettings()
        {
            d.MoneySafes(ref cmbMoneySafe);

            if (cmbMoneySafe.Items.Count > 0)
                cmbMoneySafe.SelectedIndex = 0;

            var branchSetting = uow.db.tbl_branches.AsNoTracking().FirstOrDefault(x => x.Id == Program.currentBranch.Id && x.SysK == Program.SysK);
            if (branchSetting != null && (branchSetting.UseMoneySafeWhileSaleing ?? false))
            {
                if (branchSetting.MustUseMoneySafeForTrx ?? false)
                {
                    GBMoneySAfes.Visible = true;
                    rdbMainSafe.Checked = true;

                    cbUseMoneySafe.Enabled = false;
                    cbUseMoneySafe.Checked = true;

                    cmbMoneySafe.Enabled = false;

                    if (cmbMoneySafe.Items.Count > 0)
                        cmbMoneySafe.SelectedIndex = 0;

                    rdbMainSafe_CheckedChanged(null, null);
                }
                else
                {
                    GBMoneySAfes.Hide();
                }
            }
            else
            {
                GBMoneySAfes.Hide();
                cmbMoneySafe.Hide();
                cbUseMoneySafe.Hide();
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
                        dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = "0";
                    else
                        dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value = "0";
                }
                else
                {
                    if (cbAllowMultiNum.Checked)
                    {
                        string oldQua = "";
                        if (changeQua)
                            oldQua = dgDetails.CurrentRow.Cells[dgvtQ.Name].Value?.ToString() ?? "0";
                        else
                            oldQua = dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value?.ToString() ?? "0";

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
                            dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = value;
                        else
                            dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value = value;
                    }
                }
            }
        }

        private void UpdateRowCalculations(int rowIndex, int columnIndex = -1, decimal? passedVatPercent = null)
        {
            if (isUpdating) return;

            try
            {
                isUpdating = true;
                if (rowIndex < 0 || rowIndex >= dgDetails.Rows.Count) return;

                var row = dgDetails.Rows[rowIndex];
                string columnName = columnIndex >= 0 ? dgDetails.Columns[columnIndex].Name : "";

                if (columnIndex >= 0 && dgDetails.Columns[columnIndex].Name == "cmbUnitId")
                {
                    string unitId = row.Cells[columnIndex].Value?.ToString();
                    string oldUnitId = row.Cells["dgvtOldUnitId"].Value?.ToString();

                    if (!string.IsNullOrEmpty(unitId) && unitId != oldUnitId)
                    {
                        double itemUnitPrice = Convert.ToDouble(row.Cells[dgvtPrice.Name].Value ?? 0);
                        bool isItem = Convert.ToBoolean(row.Cells[dgvchIsItem.Name].Value);
                        string itemId = row.Cells[0].Value?.ToString();

                        tbl_units itemUnit = null;

                        if (isItem)
                        {
                            var product = uow.db.tbl_product.FirstOrDefault(p => p.Id == itemId && p.IsDeleted != true && p.Deleted != true && p.SysK == uow.SysK);
                            itemUnit = product?.tbl_units;
                        }
                        else
                        {
                            var component = uow.db.tbl_component.FirstOrDefault(p => p.Id == itemId && p.IsDeleted != true && p.SysK == uow.SysK);
                            itemUnit = component?.tbl_units;
                        }

                        if (!string.IsNullOrEmpty(oldUnitId))
                        {
                            var oldUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == oldUnitId && p.SysK == uow.SysK);
                            if (oldUnit != null) itemUnit = oldUnit;
                        }

                        var newUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == unitId && p.SysK == uow.SysK);

                        if (itemUnit != null && newUnit != null && unitId != itemUnit.Id)
                        {
                            double currentQtyFromParent = Convert.ToDouble(itemUnit.QuantityFromParent ?? 1);
                            double newQtyFromParent = Convert.ToDouble(newUnit.QuantityFromParent ?? 1);

                            if (currentQtyFromParent > 0)
                            {
                                double newPrice = itemUnitPrice * (newQtyFromParent / currentQtyFromParent);
                                row.Cells[dgvtPrice.Name].Value = newPrice.ToString("G29");
                                row.Cells["dgvtOldUnitId"].Value = unitId;
                            }
                        }
                    }
                }

                decimal quantity = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value ?? 1);
                if (quantity <= 0) quantity = 1;

                decimal price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value ?? 0);
                if (price < 0) price = 0;

                decimal total = quantity * price;

                decimal disPer = Convert.ToDecimal(row.Cells[dgvtDisPer.Name].Value ?? 0);
                decimal disVal = Convert.ToDecimal(row.Cells[dgvtDisVal.Name].Value ?? 0);

                if (columnName == dgvtDisPer.Name)
                {
                    disVal = Math.Round(total * disPer / 100, 2, MidpointRounding.AwayFromZero);
                }
                else if (columnName == dgvtDisVal.Name)
                {
                    disPer = total != 0 ? Math.Round((disVal / total) * 100, 2) : 0;
                }
                else if (txtDiscountPercentage.Focused)
                {
                    decimal.TryParse(txtDiscountPercentage.Text, out disPer);
                    disVal = Math.Round(total * disPer / 100, 2, MidpointRounding.AwayFromZero);
                }

                decimal totalAfterDiscount = total - disVal;
                if (totalAfterDiscount < 0) totalAfterDiscount = 0;

                bool manualVat = row.Cells[dgvtVatValue.Name].Tag != null && Convert.ToBoolean(row.Cells[dgvtVatValue.Name].Tag);
                decimal rowVatPercent = 0;
                decimal vatValue = 0;

                if (totalAfterDiscount == 0)
                {
                    rowVatPercent = 0;
                    vatValue = 0;
                }
                else
                {
                    if (manualVat)
                    {
                        if (columnName == dgvtVatValue.Name)
                        {
                            decimal.TryParse(row.Cells[dgvtVatValue.Name].Value?.ToString(), out vatValue);
                            rowVatPercent = Math.Round((vatValue / totalAfterDiscount) * 100, 2);
                        }
                        else if (columnName == dgvtVatPer.Name)
                        {
                            decimal.TryParse(row.Cells[dgvtVatPer.Name].Value?.ToString(), out rowVatPercent);
                            vatValue = Math.Round(totalAfterDiscount * rowVatPercent / 100, 4);
                        }
                        else
                        {
                            decimal.TryParse(row.Cells[dgvtVatPer.Name].Value?.ToString(), out rowVatPercent);
                            vatValue = Math.Round(totalAfterDiscount * rowVatPercent / 100, 4);
                        }
                    }
                    else
                    {
                        if (passedVatPercent.HasValue)
                        {
                            rowVatPercent = passedVatPercent.Value;
                        }
                        else if (row.Cells[dgvtVatPer.Name].Value != null && !string.IsNullOrEmpty(row.Cells[dgvtVatPer.Name].Value.ToString()))
                        {
                            decimal.TryParse(row.Cells[dgvtVatPer.Name].Value.ToString(), out rowVatPercent);
                        }
                        else
                        {
                            decimal.TryParse(txtVatPercent.Text, out rowVatPercent);
                        }

                        vatValue = Math.Round(totalAfterDiscount * rowVatPercent / 100, 4);
                    }
                }

                decimal totalAfterVat = RoundCashier(totalAfterDiscount + vatValue);

                row.Cells[dgvtQ.Name].Value = quantity.ToString("G29");
                row.Cells[dgvtPrice.Name].Value = price.ToString("G29");
                row.Cells[dgvtTotal.Name].Value = total.ToString("G29");
                row.Cells[dgvtDisPer.Name].Value = disPer.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDiscount.ToString("G29");
                row.Cells[dgvtVatPer.Name].Value = rowVatPercent.ToString("G29");
                row.Cells[dgvtVatValue.Name].Value = vatValue.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = totalAfterVat.ToString("G29");

                if (dgDetails.Columns.Contains("dgvtPriceAfterVat"))
                {
                    decimal priceAfterVat = RoundCashier(price * (1 + rowVatPercent / 100));
                    row.Cells["dgvtPriceAfterVat"].Value = priceAfterVat.ToString("G29");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                isUpdating = false;
            }

            getBillTotal();
            calculateDiscountFromDataGridView();
            UpdateBottomVatTextBox();
        }

        private void UpdateBottomVatTextBox()
        {
            decimal totalVatAmount = 0;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;
                totalVatAmount += Convert.ToDecimal(row.Cells[dgvtVatValue.Name].Value ?? 0);
            }
        }

        private void getBillTotal(bool? WithoutCalcDis = false)
        {
            decimal itemsTotal = 0;
            decimal itemsTotalAfterDis = 0;
            decimal finalTotal = 0;

            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;

                decimal rowTotal = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
                decimal totalAfterDiscount = Convert.ToDecimal(row.Cells[dgvtTotalAfterDiscount.Name].Value ?? 0);
                decimal totalAfterVat = Convert.ToDecimal(row.Cells[dgvtTotalAfterVat.Name].Value ?? 0);

                itemsTotal += rowTotal;
                itemsTotalAfterDis += totalAfterDiscount;
                finalTotal += totalAfterVat;
            }

            txtTotal.Text = Math.Round(itemsTotal, 2).ToString("G29");
            txtFinal.Text = Math.Round(finalTotal, 2).ToString("G29");

            if (WithoutCalcDis != true)
                RefreshDiscountValue();

            GetVatValue();
            GetFinal();
        }

        private void GetVatValue()
        {
            if (isUpdating) return;

            try
            {
                decimal totalVat = 0;
                decimal totalAfterDiscount = 0;

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    decimal rowTotalAfterDis = Convert.ToDecimal(row.Cells[dgvtTotalAfterDiscount.Name].Value ?? 0);
                    decimal rowVat = Convert.ToDecimal(row.Cells[dgvtVatValue.Name].Value ?? 0);

                    totalAfterDiscount += rowTotalAfterDis;
                    totalVat += rowVat;
                }

                AfterDiscount = totalAfterDiscount;
                AfterVat = totalAfterDiscount + totalVat;

                txtVatValue.Text = totalVat.removeZerosToStr();

                if (totalAfterDiscount > 0)
                {
                    decimal globalVatPercent = Math.Round((totalVat / totalAfterDiscount) * 100, 2);

                    isUpdating = true;
                    txtVatPercent.Text = globalVatPercent.ToString("G29");
                    isUpdating = false;
                }
                else
                {
                    isUpdating = true;
                    txtVatPercent.Text = "0";
                    isUpdating = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RefreshDiscountValue()
        {
            if (isUpdating) return;

            try
            {
                decimal DiscountPercentage = (txtDiscountPercentage.Text == "") ? 0 : decimal.Parse(txtDiscountPercentage.Text);
                decimal total = string.IsNullOrEmpty(txtTotal.Text) ? 0 : decimal.Parse(txtTotal.Text);
                decimal disValue = DiscountPercentage * total / 100;
                AfterDiscount = total - disValue;

                if (txtDiscountPercentage.Focused)
                {
                    isUpdating = true;
                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        if (row.IsNewRow) continue;

                        row.Cells[dgvtDisPer.Name].Value = DiscountPercentage.ToString("G29");
                        decimal itemTotal = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
                        decimal disVal = Math.Round(DiscountPercentage * itemTotal / 100, 2, MidpointRounding.AwayFromZero);

                        row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                        row.Cells[dgvtTotalAfterDiscount.Name].Value = (itemTotal - disVal).ToString("G29");
                    }
                    isUpdating = false;
                }

                txtDiscountValue.Text = (Math.Round(disValue, 2, MidpointRounding.AwayFromZero)).ToString("G29");
            }
            catch
            {
                isUpdating = false;
            }
        }

        private void calculateDiscountFromDataGridView()
        {
            if (isUpdating) return;

            try
            {
                decimal total = 0;
                decimal disVal = 0;

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;
                    total += Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value ?? 0);
                    disVal += Convert.ToDecimal(row.Cells[dgvtDisVal.Name].Value ?? 0);
                }

                isUpdating = true;

                if (total > 0)
                {
                    txtDiscountPercentage.Text = Math.Round(disVal / total * 100, 2, MidpointRounding.AwayFromZero).ToString("G29");
                }
                else
                {
                    txtDiscountPercentage.Text = "0";
                }

                txtDiscountValue.Text = disVal.ToString("G29");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                isUpdating = false;
            }
        }

        private decimal RoundCashier(decimal value)
        {
            decimal rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);

            decimal integerPart = Math.Floor(rounded);
            decimal fraction = rounded - integerPart;

            if (fraction >= 0.9m)
                return integerPart + 1;

            return rounded;
        }

        private void getUnFinishedOrderData(string id)
        {
            isAdding = true;
            try
            {
                userHavePermission = uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.SysK == uow.SysK && p.PermissionID == 127)
                                      || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                var bill = uow.db.tbl_purchase_bills.FirstOrDefault(p => p.Id == id && p.SysK == uow.SysK);
                if (bill == null) return;

                numPermissionNo.Value = bill.No.GetValueOrDefault(1);

                txtNotes.Text = bill.Notes;

                if (!string.IsNullOrEmpty(bill.Client_Id))
                    cmbclients.SelectedValue = bill.Client_Id;

                dtpDate.Value = bill.Date;
                cmbStores.SelectedValue = bill.Store_Id;

                dgDetails.Rows.Clear();

                decimal globalVatPercent = bill.VatPercent.GetValueOrDefault();

                foreach (var tx in bill.tbl_Purchase_Bill_Transactions.Where(p => p.IsDeleted != true).OrderBy(p => p.No))
                {
                    bool isProduct = !string.IsNullOrEmpty(tx.ItemId);

                    string itemId = isProduct ? tx.ItemId : tx.Component_Id;
                    string itemName = isProduct ? tx.tbl_product?.Name ?? "" : tx.tbl_component?.Name ?? "";

                    decimal quantity = tx.Quantity.GetValueOrDefault(1);
                    if (quantity <= 0) quantity = 1;

                    decimal unitPrice = tx.UnitPrice.GetValueOrDefault(0);

                    decimal total = quantity * unitPrice;

                    decimal disPercent = tx.DiscountPercent.GetValueOrDefault(0);
                    decimal disValue = tx.DiscountValue.GetValueOrDefault(0);

                    decimal totalAfterDiscount = tx.TotalPrice.GetValueOrDefault(total - disValue);

                    decimal vatPercent = tx.VatPercent.GetValueOrDefault(globalVatPercent);
                    decimal vatValue = tx.VatValue.GetValueOrDefault();

                    if (vatValue != 0 && totalAfterDiscount != 0)
                        vatPercent = Math.Round((vatValue / totalAfterDiscount) * 100, 2);

                    if (vatValue == 0 && vatPercent != 0)
                        vatValue = Math.Round(totalAfterDiscount * vatPercent / 100, 2);

                    decimal totalAfterVat = RoundCashier(totalAfterDiscount + vatValue);

                    int rowIndex = dgDetails.Rows.Add(
                        itemId,
                        itemName,
                        quantity.ToString("G29"),
                        null,
                        unitPrice.ToString("G29"),
                        total.ToString("G29"),
                        disPercent.ToString("G29"),
                        disValue.ToString("G29"),
                        totalAfterDiscount.ToString("G29"),
                        vatPercent.ToString("G29"),
                        vatValue.ToString("G29"),
                        totalAfterVat.ToString("G29"),
                        isProduct
                    );

                    if (tx.VatValue.GetValueOrDefault() != 0)
                        dgDetails.Rows[rowIndex].Cells[dgvtVatValue.Name].Tag = true;

                    var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[rowIndex].Cells[3];

                    var unitsList = uow.db.tbl_units
                        .Where(p => p.Id == tx.UnitId
                                    || p.ParentUnitId == tx.UnitId
                                    || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null)
                                    || p.Id == tx.tbl_units.ParentUnitId)
                        .Distinct()
                        .ToList();

                    cmb.DataSource = unitsList;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = tx.UnitId;
                }

                decimal itemsTotal = 0;

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (decimal.TryParse(row.Cells[dgvtTotalAfterDiscount.Name].Value?.ToString(), out decimal totalAfterDiscount))
                        itemsTotal += totalAfterDiscount.removeZeros();
                }

                txtTotal.Text = Math.Round(itemsTotal, 2, MidpointRounding.AwayFromZero)
                    .removeZeros()
                    .ToString();

                txtDiscountPercentage.Text = bill.DiscountPercent.GetValueOrDefault().removeZeros().ToString();
                txtDiscountValue.Text = bill.DiscountValue.GetValueOrDefault().removeZeros().ToString();

                txtVatPercent.Text = globalVatPercent.removeZeros().ToString();
                txtVatValue.Text = bill.VatValue.GetValueOrDefault().removeZeros().ToString();

                txtFinal.Text = bill.FinalValue.GetValueOrDefault().removeZeros().ToString();
                txtPaid.Text = bill.Paid.GetValueOrDefault().removeZeros().ToString();
                txtRest.Text = bill.Rest.GetValueOrDefault().removeZeros().ToString();

                if (bill.Rest > 0)
                    rdpAagel.Checked = true;
                else rdbNakdy.Checked = true;

                var trx = uow.db.tbl_MoneySafeTrxs
                   .AsNoTracking()
                   .FirstOrDefault(p =>
                       p.PurchaseBillId == bill.Id &&
                       p.SysK == uow.SysK &&
                       p.IsDeleted != true
                   );

                if (trx != null)
                {
                    cbUseMoneySafe.Checked = true;
                    cmbMoneySafe.Enabled = true;
                    cmbMoneySafe.SelectedValue = trx.SafeId;

                    if (Program.currentBranch.MustUseMoneySafeForTrx == true)
                    {
                        if (trx.SafeId == Program.Machine?.DefaultMainSafeId)
                        {
                            rdbMainSafe.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (trx.SafeId == Program.Machine?.DefaultInstaSafeId)
                        {
                            rdbInsta.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else if (trx.SafeId == Program.Machine?.DefaultVodafoneCashSafeId)
                        {
                            rdbVodaCash.Checked = true;
                            cmbMoneySafe.Enabled = false;
                        }
                        else
                        {
                            rdbOther.Checked = true;
                            cmbMoneySafe.Enabled = true;
                        }
                    }
                    else
                    {
                        cmbMoneySafe.Enabled = true;
                    }
                }
                else
                {
                    cbUseMoneySafe.Checked = false;
                    cmbMoneySafe.SelectedIndex = -1;
                    cmbMoneySafe.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorFetchingData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                isAdding = false;
            }
        }

        public void SearchComponents()
        {
            try
            {
                PanelItemsMaster.SuspendLayout();
                PanelItemsMaster.Visible = false;
                PanelItemsMaster.Controls.Clear();

                var query = uow.db.tbl_component
                    .Where(p => p.IsDeleted != true && p.SysK == uow.SysK);

                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    var names = txtSearch.Text
                        .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    query = query.Where(p =>
                        names.All(n => p.Name.Contains(n))
                    );
                }

                var items = query
                    .OrderBy(p => p.No)
                    .Take(2000)
                    .ToList();

                var list = new List<CustomControls.CustomSaleBillPanel>();

                foreach (var item in items)
                {
                    var pnl = new CustomControls.CustomSaleBillPanel()
                    {
                        Name = item.Id.ToString(),
                        AccessibleName = item.Id.ToString(),
                        Tag = "Component",
                        Title = item.Name,
                        Price = item.PurchasePrice.ToString(),
                        ImagePath = imagePath + item.ImagePath,
                        HavePicture = Program.Machine.ShowProductPicture == true,
                        UseBigSize = Program.Machine.ProductBigPicture == true
                    };

                    pnl.Click += pictureBox1_Click;

                    foreach (Control c in pnl.Controls)
                    {
                        c.Click += pictureBox83_Click;

                        foreach (Control cc in c.Controls)
                        {
                            cc.Click += pictureBox83_Click;
                        }
                    }
                    list.Add(pnl);
                }

                PanelItemsMaster.Controls.AddRange(list.ToArray());
                PanelItemsMaster.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                PanelItemsMaster.ResumeLayout();
                PanelItemsMaster.PerformLayout();
            }
        }

        public void chooseItem()
        {
            if (Program.SaleScreenItemList != null && Program.SaleScreenItemList.Count > 0)
            {
                foreach (string itemId in Program.SaleScreenItemList)
                {
                    if (!string.IsNullOrWhiteSpace(itemId))
                    {
                        ChooseItem(itemId, false);
                    }
                }
            }
            Program.SaleScreenItemList = null;
        }

        private void loadItemNames(string storeId = null)
        {
            string query = $@"SELECT Name AS item_name, Barcode AS item_barcode, No AS FastCode 
                     FROM tbl_product 
                     WHERE (Deleted <> 1 OR Deleted IS NULL) 
                       AND (IsDeleted <> 1 OR IsDeleted IS NULL) 
                       AND (IsNotVisible <> 1 OR IsNotVisible IS NULL)
                       AND SysK = '{Program.SysK}'";

            DataTable dt = ImportantFunctions.GetDataTable(query);
            lstComplete.Clear();

            if (dt != null && dt.Rows.Count > 0)
            {
                lstComplete.AddRange(dt.Rows.OfType<DataRow>().Select(dr => new itemComplete
                {
                    barcode = dr["item_barcode"]?.ToString(),
                    Name = dr["item_name"]?.ToString(),
                    fastcode = dr["FastCode"]?.ToString()
                }).ToList());
            }

            lstItems.DisplayMember = "Name";
            lstItems.ValueMember = "barcode";
        }

        #endregion

        #region Buttons

        private async void btnOrder_Click(object sender, EventArgs e)
        {
            btnOrder.Enabled = false;
            Cursor.Current = Cursors.WaitCursor;

            try
            {
                if (cmbStores.SelectedValue == null)
                {
                    MessageBox.Show(Messages.SelectStoreName, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbStores.Focus();
                    return;
                }

                if (dgDetails.Rows.Count == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CompleteInvoiceData, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (rdpAagel.Checked && (cmbclients.SelectedValue == null || string.IsNullOrWhiteSpace(cmbclients.Text)))
                {
                    XtraMessageBox.Show(Messages.SelectSupplierForDeferred);
                    return;
                }

                foreach (var panel in panelTotals.Controls.OfType<Panel>())
                {
                    if (panel.Controls.OfType<TextBox>().Any(txt => string.IsNullOrWhiteSpace(txt.Text)))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            Messages.EnsureInvoiceCalculationsNoEmptyFields,
                            Messages.Attention,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        return;
                    }
                }

                if (cbUseMoneySafe.Checked && cmbMoneySafe.SelectedValue == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectSafeName, Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                PurchaseBillDto dto = GetPurchaseBillDtoFromForm();

                PurchasesBusiness bus = new PurchasesBusiness(uow);
                var bill = await bus.AddEditPurchaseBillAsync(currentBillId, dto);

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.InvoiceSavedSuccessfully,
                    Messages.Success,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                if (currentBillId == null)
                {
                    currentBillId = bill.Id;
                    reset();
                }
                else
                {
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorSavingInvoice, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnOrder.Enabled = true;
                Cursor.Current = Cursors.Default;
            }
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            panelCategoriesList.Visible = true;
            PanelItemsMaster.Visible = false;

            LoadComponentCategories();
        }

        private void ComponentCategory_Click(object sender, EventArgs e)
        {
            var btn = (GunaButton)sender;
            string categoryId = btn.Tag.ToString();

            LoadComponentsByCategory(categoryId);
        }

        private void button28_Click(object sender, EventArgs e)
        {
            setQuantity(((Button)sender).Tag.ToString());
        }

        private void btnTables_Click(object sender, EventArgs e)
        {
            new frmTablesViewerNew().ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            LoadCategories();
            showCategories();
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            setQuantity(((Button)sender).Tag.ToString());
        }

        private void button32_Click(object sender, EventArgs e)
        {
            string categoryID = ImportantFunctions.ExecuteScaler($@"select top 1 Id from tbl_categories where is_additions = 1 and (IsDeleted <> 1) and SysK = '{Program.SysK}'")?.ToString();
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

        private void btnDeleteRow_Click_1(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow != null)
            {
                if (dgDetails.SelectedCells.Count > 0)
                {
                    if (dgDetails.CurrentRow.Cells[0].Value != null)
                    {
                        if (userHavePermission || ImportantFunctions.CheckPermission(sender) == true)
                        {
                            dgDetails.Rows.Remove(dgDetails.CurrentRow);
                            getBillTotal();
                        }
                    }
                }
            }
            else
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddVendor_Click(object sender, EventArgs e)
        {
            FrmVendorsAddEdit f = new FrmVendorsAddEdit();
            f.ShowDialog();

            cmbclients.DisplayMember = "Name";
            cmbclients.ValueMember = "Id";
            cmbclients.DataSource = dropDownBusiness.LoadAllVendors();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            new FrmProductAddEditDev().ShowDialog();
        }

        private void btnAddComponent_Click(object sender, EventArgs e)
        {
            new frmComponentAddEdit().ShowDialog();
        }

        private void btnItemList_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            new frmAllItems().ShowDialog();

            chooseItem();
        }

        private void TxtProduct_InnerClick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProduct.Text) && lstItems.DataSource != null)
            {
                lstItems.Visible = true;
                lstItems.SelectedIndex = -1;
            }
        }

        #endregion

        #region TextBox

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text))
                return;

            isAdding = true;
            string barcode = txtBarcode.Text.Trim();

            var product = uow.db.tbl_product.FirstOrDefault(p => p.Barcode == barcode && p.SysK == uow.SysK && p.IsDeleted != true && p.Deleted != true);
            if (product == null)
            {
                isAdding = false;
                txtBarcode.Clear();
                txtBarcode.Focus();
                return;
            }

            int index = -1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.Cells[0].Value?.ToString() == product.Id)
                {
                    index = row.Index;
                    break;
                }
            }

            decimal vatPercent = 0;
            decimal.TryParse(txtVatPercent.Text, out vatPercent);
            decimal.TryParse(txtDiscountPercentage.Text, out decimal disPer);
            decimal price = product.PurchasePrice ?? 0;
            decimal quantity = 1;

            if (index == -1)
            {
                decimal total = price * quantity;
                decimal disValue = Math.Round(disPer * total / 100, 2, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = total - disValue;
                decimal vatValue = totalAfterDis * vatPercent / 100;
                decimal totalAfterVat = RoundCashier(totalAfterDis + vatValue);

                dgDetails.Rows.Add(
                    product.Id,
                    product.Name,
                    quantity.ToString("G29"),
                    null,
                    price.ToString("G29"),
                    total.ToString("G29"),
                    disPer.ToString("G29"),
                    disValue.ToString("G29"),
                    totalAfterDis.ToString("G29"),
                    vatPercent.ToString("G29"),
                    vatValue.ToString("G29"),
                    totalAfterVat.ToString("G29"),
                    true
                );

                var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                var unitsList = uow.db.tbl_units
                    .Where(u => u.Id == product.UnitId
                           || u.ParentUnitId == product.UnitId
                           || (u.ParentUnitId == product.tbl_units.ParentUnitId && u.ParentUnitId != null)
                           || u.Id == product.tbl_units.ParentUnitId)
                    .Distinct()
                    .ToList();

                cmb.DataSource = unitsList;
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.Value = product.UnitId;
            }
            else
            {
                var row = dgDetails.Rows[index];
                decimal existingQty = Convert.ToDecimal(row.Cells[2].Value ?? 0) + quantity;
                if (existingQty <= 0) existingQty = 1;

                decimal total = existingQty * price;
                decimal disValue = Math.Round(disPer * total / 100, 2, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = total - disValue;
                decimal vatValue = totalAfterDis * vatPercent / 100;
                decimal totalAfterVat = RoundCashier(totalAfterDis + vatValue);

                row.Cells[2].Value = existingQty.ToString("G29");
                row.Cells[dgvtTotal.Name].Value = total.ToString("G29");
                row.Cells[dgvtDisVal.Name].Value = disValue.ToString("G29");
                row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDis.ToString("G29");
                row.Cells[dgvtVatPer.Name].Value = vatPercent.ToString("G29");
                row.Cells[dgvtVatValue.Name].Value = vatValue.ToString("G29");
                row.Cells[dgvtTotalAfterVat.Name].Value = totalAfterVat.ToString("G29");

                dgDetails.CurrentCell = row.Cells[dgvtQ.Name];
            }

            getBillTotal();

            isAdding = false;
            txtBarcode.Clear();
            txtBarcode.Focus();
        }

        private void txtsalaServicePercent_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            GetPaidAndRest();
        }

        private void txtVatValue_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
        }

        private void txtDiscountValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getDiscountPerAndValue();
                getBillTotal();
            }
        }

        private void txtDiscountPercentage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getDiscountPerAndValue();
                getBillTotal();
            }
        }

        private void txtIntegerQuantit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtVatPercent_TextChanged(object sender, EventArgs e)
        {
            if (isUpdating) return;

            try
            {
                isUpdating = true;
                decimal.TryParse(txtVatPercent.Text, out decimal globalVatPercent);

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    row.Cells[dgvtVatValue.Name].Tag = false;
                    row.Cells[dgvtVatPer.Name].Value = globalVatPercent.ToString("G29");
                }
            }
            finally
            {
                isUpdating = false;
            }

            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;
                UpdateRowCalculations(row.Index);
            }
        }

        private void txtDiscountPercentage_DoubleClick(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            txtDiscountPercentage.ReadOnly = false;
            txtDiscountValue.ReadOnly = false;
            ((TextBox)sender).Focus();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                    return;

                if (panelCategoriesList.Visible)
                {
                    LoadItems();
                }
                else
                {
                    SearchComponents();
                }
            }
        }

        private void txtVatPercent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GetVatValue();
                getBillTotal();
            }
        }

        private void txtDiscountPercentage_TextChanged(object sender, EventArgs e)
        {
            getDiscountPerAndValue();
            getBillTotal();
        }

        private void txtDiscountValue_TextChanged(object sender, EventArgs e)
        {
            getDiscountPerAndValue();
            getBillTotal();
        }

        private void txtProduct_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtProduct.Text.Trim();

            if (!string.IsNullOrEmpty(searchText))
            {
                var data = lstComplete;
                var words = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var word in words)
                {
                    data = data.Where(p => !string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(word.ToLower())).ToList();
                }

                if (data.Count > 0)
                {
                    var firstPart = data.Where(p => p.Name.StartsWith(searchText, StringComparison.OrdinalIgnoreCase))
                                        .OrderBy(p => p.Name).ToList();
                    var secondPart = data.Where(p => !firstPart.Contains(p))
                                         .OrderBy(p => p.Name).ToList();

                    var finalData = new List<itemComplete>();
                    finalData.AddRange(firstPart);
                    finalData.AddRange(secondPart);

                    lstItems.DataSource = finalData;
                    lstItems.Visible = true;
                    lstItems.SelectedIndex = -1;
                    lstItems.BringToFront();
                }
                else
                {
                    lstItems.Visible = false;
                }
            }
            else
            {
                if (lstItems.DataSource != null)
                {
                    lstItems.Visible = true;
                    lstItems.SelectedIndex = -1;
                }
                else
                {
                    lstItems.Visible = false;
                }
            }
        }

        private void txtProduct_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                if (lstItems.Visible && lstItems.Items.Count > 0)
                {
                    lstItems.Focus();
                    lstItems.SelectedIndex = 0;
                    e.Handled = true;
                }
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                string searchText = txtProduct.Text.Trim();
                if (string.IsNullOrEmpty(searchText)) return;

                var matchedItem = lstComplete.FirstOrDefault(p =>
                    p.Name == searchText || p.fastcode == searchText || p.barcode == searchText);

                string barcodeToProcess = matchedItem != null ? matchedItem.barcode : searchText;

                txtBarcode.Text = barcodeToProcess;
                txtBarcode_KeyDown(txtBarcode, new KeyEventArgs(Keys.Enter));

                txtProduct.Clear();
                lstItems.Visible = false;
            }
        }

        private void txtProduct_Leave(object sender, EventArgs e)
        {
            if (!lstItems.Focused)
            {
                lstItems.Visible = false;
            }
        }

        private void lstItems_VisibleChanged(object sender, EventArgs e)
        {
            if (lstItems.Visible)
            {
                // مطابقة عرض الـ ListBox مع عرض txtProduct
                lstItems.Width = txtProduct.Width;

                // حساب الإحداثيات بناءً على مكان الـ txtProduct داخل الـ Container الخاص به
                Point point = txtProduct.PointToScreen(Point.Empty);
                point = panel5.PointToClient(point); // أو الـ Parent الحاوي المباشر

                // ضبط الموقع ليظهر تحته مباشرة دون أي مسافة فارغة
                lstItems.Location = new Point(point.X, point.Y + txtProduct.Height);

                lstItems.BringToFront();
            }
        }

        private void lstItems_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedValue != null)
            {
                string barcode = lstItems.SelectedValue.ToString();
                txtProduct.Clear();
                lstItems.Visible = false;

                txtBarcode.Text = barcode;
                txtBarcode_KeyDown(txtBarcode, new KeyEventArgs(Keys.Enter));
                txtProduct.Focus();
            }
        }

        private void lstItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lstItems.SelectedValue != null)
                {
                    string barcode = lstItems.SelectedValue.ToString();
                    txtProduct.Clear();
                    lstItems.Visible = false;

                    txtBarcode.Text = barcode;
                    txtBarcode_KeyDown(txtBarcode, new KeyEventArgs(Keys.Enter));
                    txtProduct.Focus();
                }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && lstItems.SelectedIndex == 0)
            {
                lstItems.Visible = false;
                txtProduct.Focus();
                txtProduct.SelectAll();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                lstItems.Visible = false;
                txtProduct.Focus();
                e.Handled = true;
            }
        }

        #endregion

        #region Panels

        private void panelCategorySample_Click(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.SteelBlue;
            string categoryId = ((Panel)sender).Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1];
            ChooseCategory(categoryId);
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

        private void panel82_Click(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.SteelBlue;
            if (((Panel)sender).Tag == (object)"Item")
                ChooseItem(((Panel)sender).Name);
            else
                ChooseComponent(((Panel)sender).Name);
        }

        private void panel82_MouseHover(object sender, EventArgs e)
        {
            Control control = ((Control)sender);
            control.BackColor = Color.AntiqueWhite;
        }

        private void panel82_MouseLeave(object sender, EventArgs e)
        {
            Control control = ((Control)sender);
            if (control.AccessibleDescription.ToLower() == "even")
            {
                control.BackColor = Color.Lavender;
            }
            else
            {
                control.BackColor = Color.White;
            }
        }

        private void panelCategoriesList_MouseEnter(object sender, EventArgs e)
        {
            panelCategoriesList.Focus();
        }

        private void PanelItemsMaster_MouseEnter(object sender, EventArgs e)
        {
            panelCategoriesList.Focus();
        }

        #endregion

        #region DataGridView

        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                getBillTotal();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithSpace, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            getBillTotal();
        }

        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgDetails.Columns[dgDetails.CurrentCell.ColumnIndex].Name == dgvtNotes.Name)
            {
                TextBox txtnote = e.Control as TextBox;
                if (txtnote != null)
                {
                    txtnote.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    txtnote.AutoCompleteMode = AutoCompleteMode.Suggest;
                    txtnote.AutoCompleteCustomSource = customeSource;
                }
            }
        }

        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            try
            {
                UpdateRowCalculations(e.RowIndex, e.ColumnIndex);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isUpdating) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dgDetails.Columns[e.ColumnIndex].Name;

            if (columnName != dgvtVatValue.Name && columnName != dgvtVatPer.Name && columnName != dgvtQ.Name &&
                columnName != dgvtDisPer.Name && columnName != dgvtDisVal.Name)
                return;

            try
            {
                if (columnName == dgvtVatValue.Name || columnName == dgvtVatPer.Name)
                {
                    var row = dgDetails.Rows[e.RowIndex];
                    row.Cells[dgvtVatValue.Name].Tag = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            UpdateRowCalculations(e.RowIndex, e.ColumnIndex);
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex == cmbUnitId.Index)
            {
                var oldUnit = dgDetails.Rows[e.RowIndex].Cells[cmbUnitId.Index].Value;
                dgDetails.Rows[e.RowIndex].Cells["dgvtOldUnitId"].Value = oldUnit;
            }
        }

        #endregion

        #region PictureBox

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Orange;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Transparent;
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

        private void pictureBox83_MouseHover(object sender, EventArgs e)
        {
            Control control = ((Control)sender).Parent;
            control.BackColor = Color.AntiqueWhite;
        }

        private void pictureBox83_MouseLeave(object sender, EventArgs e)
        {
            Control control = ((Control)sender).Parent;
            if (control.AccessibleDescription.ToLower() == "even")
            {
                control.BackColor = Color.Lavender;
            }
            else
            {
                control.BackColor = Color.White;
            }
        }

        #endregion

        #region Model

        class PurchaseBillItemView
        {
            public string Id { get; set; }
            public int No { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string ImagePath { get; set; }
        }

        public class itemComplete
        {
            public string barcode { get; set; }
            public string Name { get; set; }
            public string fastcode { get; set; }
        }

        #endregion

        #region Events

        private void calculatorNumbers1_UpdateState(object sender, EventArgs e)
        {
            setQuantity(((GunaButton)sender).Text.ToString());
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

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedValue != null)
            {
                LoadCategories((int?)cmbMenu.SelectedValue);
                showCategories();
            }
        }

        private void rbChangePrice_CheckedChanged(object sender, EventArgs e)
        {
            if (rbChangePrice.Checked)
                cbAllowMultiNum.Checked = true;
            else
                cbAllowMultiNum.Checked = false;
        }

        private void rdbMainSafe_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbMainSafe, Program.Machine?.DefaultMainSafeId);

        private void rdbInsta_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbInsta, Program.Machine?.DefaultInstaSafeId);

        private void rdbVodaCash_CheckedChanged(object sender, EventArgs e)
            => SetSafeFromRadio(rdbVodaCash, Program.Machine?.DefaultVodafoneCashSafeId);

        private void SetSafeFromRadio(RadioButton rdb, string safeId)
        {
            if (Program.currentBranch.MustUseMoneySafeForTrx == true && rdb.Checked == true)
            {
                cmbMoneySafe.SelectedValue = safeId;
                cmbMoneySafe.Enabled = false;
            }
        }

        private void rdbNakdy_CheckedChanged(object sender, EventArgs e)
        {
            txtPaid.Text = txtFinal.Text;
            txtPaid.Enabled = false;
        }

        private void rdpAagel_CheckedChanged(object sender, EventArgs e)
        {
            txtPaid.Text = "0";
            txtPaid.Enabled = true;
        }

        private void CmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CmbBranch.SelectedValue != null && int.TryParse(CmbBranch.SelectedValue.ToString(), out int branchId))
            {
                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = dropDownBusiness.LoadStoreByBranch(branchId);
            }
            else
            {
                cmbStores.DataSource = null;
            }
        }

        #endregion

        private void rdbOther_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbOther.Checked)
            {
                cmbMoneySafe.Enabled = true;
                cmbMoneySafe.Focus();
            }
            else
                cmbMoneySafe.Enabled = false;
        }
    }
}