using Extension;
using One_Click.ReportMaker;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using Guna.UI.WinForms;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using OneClickPOS.Data;
using OneClickData.Extentions;
using OneClickData.Models;
using OneClickPOS.MainPagesForms;
using OneClickBusiness.DTOS;
using OneClickPOS.ReportMaker;
using OneClickPOS.Vendors;

namespace OneClickPOS.Purchase
{
    public partial class FrmNewRefundPurchaseBill : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        decimal AfterDiscount = 0;
        decimal AfterService = 0;
        decimal AfterVat = 0;
        decimal Final = 0;
      
        string currentBillId = null;
        public static string ClientId = null;
        bool innitialize = true;
        bool isAdding = false;
        bool inAccountLoop = false;
        bool userHavePermission = false;
        string AdminEditBillId = null;
        public static string itemIdChoozen = "";
        public static decimal? cashPAid = null;
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";       
        public string[] Notes;
        public AutoCompleteStringCollection customeSource = new AutoCompleteStringCollection();
        private Timer timo = new Timer();

        //private List<tbl_sale_bill_transactions> deleteTrx = new List<tbl_sale_bill_transactions> { };

        public FrmNewRefundPurchaseBill(string billId = null, string AdminEditBillId = null)
        {
           
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            // التأكد من فرع العمل الحالي
            Program.currentBranch.Id = Program.currentBranch.Id != 0 ? Program.currentBranch.Id : 1;

            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStores(Program.currentBranch.Id);

            cmbclients.DisplayMember = "Name";
            cmbclients.ValueMember = "Id";
            cmbclients.DataSource = dropDownBusiness.LoadAllSupplier();

            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

          
            // تحديد المتجر الافتراضي للفرع
            var currentBranch = Program.currentBranch;
            if (currentBranch?.PurchaseStoreId != null)
                cmbStores.SelectedValue = currentBranch.PurchaseStoreId;

            // ربط KeyPress لجميع TextBox المالية
            TextBox[] financialTextBoxes = { txtTotal, txtDiscountPercentage, txtDiscountValue, txtVatPercent, txtVatValue, txtRest, txtPaid, txtFinal };
            foreach (var txt in financialTextBoxes)
            {
                txt.KeyPress += ImportantFunctions.textBox1_KeyPress;
            }

            // تشغيل المؤقتات
            timer1.Start();
            timer2.Interval = 2 * 1000 * 60; // كل دقيقتين
            timer2.Start();

            // عرض التصنيفات
            showCategories();

            // إعادة تعيين النموذج
            reset();

            // تحديد رقم الفاتورة الجديد
            try
            {
                int permessionNumber = 1;
                var maxNo = uow.db.tbl_purchase_bills.Where(p => p.Branch_Id == Program.currentBranch.Id).Max(p => (int?)p.No);
                if (maxNo.HasValue)
                    permessionNumber += maxNo.Value;

                numPermissionNo.Value = permessionNumber;
                numPermissionNo.Enabled = false;
            }
            catch { }

            // تحميل بيانات فاتورة غير مكتملة إذا كان billId موجود
            if (billId != null)
            {
                currentBillId = billId;
                getUnFinishedOrderData(billId);
            }

        }

        private void calculatorNumbers1_UpdateState(object sender, EventArgs e)
        {
            setQuantity(((GunaButton)sender).Text.ToString());
        }

        public int GetDailyCountPerTimes(string type)
        {
            if (Program.currentBranch.CountIsSessionNotTimes != true)
            {
                TimeSpan tstart = (TimeSpan)(ImportantFunctions.ExecuteScaler("Select Top 1 DayStartTime from tbl_branches where Id=" + Program.currentBranch.Id) ?? new TimeSpan(00, 00, 00));
                DateTime startDate = DateTime.Now.Date;
                startDate = startDate.AddSeconds(tstart.TotalSeconds);
                TimeSpan tend = (TimeSpan)(ImportantFunctions.ExecuteScaler("Select Top 1 DayEndTime  from tbl_branches where Id=" + Program.currentBranch.Id) ?? new TimeSpan(23, 59, 59));
                DateTime endDate = DateTime.Now.Date;
                endDate = endDate.AddSeconds(tend.TotalSeconds);
                if (tend < tstart)
                {
                    endDate = endDate.AddDays(1);
                }
                if (startDate > DateTime.Now)
                {
                    startDate = startDate.AddDays(-1);
                }
                var differ = endDate - startDate;
                if (differ.Days == 1)
                {
                    endDate = endDate.AddDays(-1);
                }
                string where = "";
                if (Program.Machine.UseBillTypeInDailyCounts == true)
                {
                    where = where + $"type = N'{type}' and";
                }

                var c = ImportantFunctions.GetDataTable($@"select MAX(DailyCount) from tbl_purchase_bills
                                    where {where} 
                                    BranchId={Program.currentBranch.Id} and date <'{endDate.ToString("yyyy-MM-dd HH:mm:ss")}' and date > '{startDate.ToString("yyyy-MM-dd HH:mm:ss")}'
                                    ").Rows[0][0];
                if (c == null || c.ToString() == "")
                {
                    return 1;
                }
                else
                {
                    return (int)c + 1;
                }
            }
            else
            {
                var c = ImportantFunctions.GetDataTable($@"select MAX(DailyCount) from tbl_purchase_bills
                                    where
									Session_Id=N'{Program.Session_Id}' ").Rows[0][0];
                if (c == null || c.ToString() == "")
                {
                    return 1;
                }
                else
                {
                    return (int)c + 1;
                }
            }
        }

        

        public int GetYearCount()
        {
            var c = ImportantFunctions.GetDataTable($@"select MAX(YearCount) from tbl_purchase_bills
                                              where
                                               BranchId ={Program.currentBranch.Id} and YEAR(Date)=YEAR(getdate())").Rows[0][0];
            if (c == null || c.ToString() == "")
            {
                return 1;
            }
            else
            {
                return (int)c + 1;
            }
        }

    

        

        public void Accounts()
        {
            try
            {
                // التأكد من تحويل النسبة بشكل صحيح
                if (!decimal.TryParse(txtDiscountPercentage.Text, out decimal vatPercent))
                    vatPercent = 0;

                // حساب مجموع أسعار البنود
                decimal priceTotal = 0;
                foreach (DataGridViewRow item in dgDetails.Rows)
                {
                    if (item.Cells[dgvtTotal.Name].Value != null &&
                        decimal.TryParse(item.Cells[dgvtTotal.Name].Value.ToString(), out decimal itemTotal))
                    {
                        priceTotal += itemTotal;
                    }
                }

                // حساب قيمة الضريبة
                decimal vatValue = (vatPercent * priceTotal / 100).removeZeros();

                // حساب القيم النهائية
                decimal finalTotal = (priceTotal + vatValue).removeZeros();
                decimal paid = finalTotal; // افتراضياً مسدد بالكامل
                decimal rest = (finalTotal - paid).removeZeros();

                // تحديث TextBox
                txtTotal.Text = priceTotal.removeZeros().ToString();
                txtDiscountValue.Text = vatValue.ToString();
                txtFinal.Text = finalTotal.ToString();
                txtPaid.Text = paid.ToString();
                txtRest.Text = rest.ToString();
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ بدل تجاهله
                MessageBox.Show("حدث خطأ في الحسابات: " + ex.Message);
            }
        }

 

        public void reset()
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);
            cmbclients.SelectedIndex = -1;
            // إعادة تعيين DataGridView
            dgDetails.Rows.Clear();

            // إعادة تعيين القيم المالية
            AfterDiscount = 0;
            AfterService = 0;
            AfterVat = 0;
            Final = 0;

            // إعدادات النصوص من قاعدة البيانات أو الصفر
            txtDiscountPercentage.Text =   "0";
            txtVatPercent.Text = branch?.VatPercent.GetValueOrDefault().ToString() ?? "0";
            txtPaid.Text = "0";
            txtRest.Text = "0";

            // إعادة تعيين كل TextBox داخل panelTotals
            foreach (TextBox txt in panelTotals.Controls.OfType<TextBox>())
            {
                txt.Text = "0";
            }

            // إعادة تعيين حالات التحكم
            isAdding = false;
            userHavePermission = false;
            currentBillId = null;

            d.zeroTextBoxes(panel3);
            dgDetails.Rows.Clear();
            Accounts();
            var Bill_nos = uow.db.tbl_purchase_bills.Where(p => p.Branch_Id == Program.currentBranch.Id && p.Is_Refund == true).ToList();
            numPermissionNo.Value = Bill_nos.Max(p => p.No).Value > 0 ? Bill_nos.Max(p => p.No).Value + 1 : 1;
            txtExtrnalNo.Text = "0";
            btnOrder.Enabled = true;
            btnOrder.Visible = true;

        }


        public void LoadCategories(int? menuId = null)
        {
            try
            {
                #region clear panel from tables
                var panels = panelCategoriesList.Controls.OfType<GunaElipsePanel>().Where(p => p.Visible != false).ToList();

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
                string query = @"SELECT       Id, category_no, category_name, IsDeleted, isVisable, branch_id
                                                        FROM          tbl_categories
                                                        WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1) AND (Is_Additions IS NULL OR Is_Additions = 0) 
                                                        ORDER BY category_no";

                var dtcategories = ImportantFunctions.GetDataTable(query);

                #endregion

                #region create panels for Items
                var pnlItems = panelCategoriesList.Controls.OfType<GunaElipsePanel>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Category")).FirstOrDefault();

                var NewpnlItems = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Category")).FirstOrDefault();

                int index = 0;

                foreach (DataRow item in dtcategories.Rows)
                {
                    var lbls = panelCategoriesList.Controls.OfType<GunaElipsePanel>().Take(dtcategories.Rows.Count).ToList();

                    var Newlbls = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().Take(dtcategories.Rows.Count).ToList();

                    GunaElipsePanel mainPanel = new GunaElipsePanel()
                    {
                        Size = pnlItems.Size,
                        Font = pnlItems.Font,
                        Tag = "Category",
                        Cursor = pnlItems.Cursor,
                        BorderStyle = pnlItems.BorderStyle,
                        BackgroundImage = pnlItems.BackgroundImage,
                        Visible = true,
                        Name = "category_" + item["Id"].ToString(),
                    };

                    GunaElipsePanel NewmainPanel = new GunaElipsePanel()
                    {
                        Size = NewpnlItems.Size,
                        Font = NewpnlItems.Font,
                        Tag = "Category",
                        Cursor = NewpnlItems.Cursor,
                        BorderStyle = NewpnlItems.BorderStyle,
                        BackgroundImage = NewpnlItems.BackgroundImage,
                        Visible = true,
                        Name = "category_" + item["Id"].ToString(),
                    };
                    var lblitemName = pnlItems.Controls.OfType<GunaButton>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("CategoryName")).FirstOrDefault();

                    var NewlblitemName = NewpnlItems.Controls.OfType<GunaButton>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("CategoryName")).FirstOrDefault();

                    var lblindex = lbls[index];
                    var Newlblindex = Newlbls[index];

                    GunaButton lblItemNameNew = new GunaButton()
                    {
                        BaseColor = lblitemName.BaseColor,
                        Radius = lblitemName.Radius,
                        Image = lblitemName.Image,
                        BorderSize = lblitemName.BorderSize,
                        Dock = lblitemName.Dock,
                        Font = lblitemName.Font,
                        TextAlign = lblitemName.TextAlign,
                        Tag = lblitemName.Tag,
                        ForeColor = lblitemName.ForeColor,
                        Text = item["category_name"].ToString(),
                        Name = "lbl_" + item["Id"].ToString(),
                        Size = lblitemName.Size,
                        ImageSize = lblitemName.Size,
                        OnHoverBaseColor = lblitemName.OnHoverBaseColor,
                        OnHoverForeColor = lblitemName.OnHoverForeColor
                    };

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
                        Text = item["category_name"].ToString(),
                        Name = "lbl_" + item["Id"].ToString(),
                        Size = NewlblitemName.Size,
                        ImageSize = NewlblitemName.Size,
                        OnHoverBaseColor = lblitemName.OnHoverBaseColor,
                        OnHoverForeColor = lblitemName.OnHoverForeColor
                    };

                    #endregion
                    lblItemNameNew.Click += pictureBox1_Click;
                    NewlblItemNameNew.Click += pictureBox1_Click;

                    mainPanel.Controls.Add(lblItemNameNew);

                    NewmainPanel.Controls.Add(NewlblItemNameNew);

                    panelCategoriesList.Controls.Add(mainPanel);

                    flowLayoutPanel1.Controls.Add(NewmainPanel);

                    index++;
                }

                panelCategoriesList.Visible = true;

                flowLayoutPanel1.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            
        }

        public void LoadItems(string categoryId = null)
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();

            #region Get Products As Query
            IQueryable<tbl_product> products;

            products = uow.db.tbl_product.Where(p => p.Deleted != true && p.IsNotVisible != true && p.tbl_categories.isVisable != false && (p.Category_Id == categoryId || categoryId == null));
            // فلترة بالبحث
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var names = txtSearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in names)
                    products = products.Where(p => p.Name.Contains(item));
            }
            #endregion


            var haveParentItems = uow.db.tbl_product.Where(p => p.parent_Id != null && p.Deleted != true && p.Category_Id == categoryId).Select(x => new { x.Id, x.parent_Id }).ToList();

            #region get all items for selected Category
            var ItemsX = products.Where(p => p.StockTypeIndex == 0).ToList().OrderBy(p => p.No).Take(2000).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                Image = x.ImagePath,
                x.PurchasePrice,
                x.parent_Id,
                x.tbl_products_parents
            }).ToList();
            #endregion

            //#region create panels for Items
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
                    {
                        continue;
                    }
                    parentChoosenlst.Add(item.parent_Id);
                }

                CustomControls.CustomSaleBillPanel pnlItem = new CustomControls.CustomSaleBillPanel()
                {
                    Name = item.parent_Id == null ? item.Id : item.parent_Id,
                    AccessibleName = item.Id,
                    AccessibleDescription = item.parent_Id == null ? "" : "P",
                    Tag = "Item",
                    Title = item.parent_Id == null ? item.Name.ToString() : item.tbl_products_parents.Name,
                    Price = item.parent_Id == null ? item.PurchasePrice.ToString() : "",
                    ShowPrice = item.parent_Id == null,
                    TitleFontColor = Color.Black,
                    ImagePath = item.Image == null ? "" : imagePath + item.Image,
                    HavePicture = Program.Machine.ShowProductPicture == true,
                    UseBigSize = Program.Machine.ProductBigPicture == true,

                    TitleBackGroundColors = SystemColors.GradientActiveCaption
                };
                foreach (Control c in pnlItem.Controls)
                {
                    foreach (Control cc in c.Controls)
                    {
                        cc.Click += pictureBox83_Click;
                    }
                }
                //pnlItem.Click += pictureBox83_Click;
                itemPnls[index] = pnlItem;
                index++;
            }
            PanelItemsMaster.Controls.AddRange(itemPnls);
            showItems();
          
        }

        private void frmMakeOrder1024_Load(object sender, EventArgs e)
        {
            if (AdminEditBillId == null)
            {
                if (Program.Session_Id == null)
                {
                    
                        this.Close();
                    
                }
            }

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

        public void ChooseItem(string itemId, bool? isParent = false)
        {
            bool isAddition = false;
            if (isParent == true)
            {
                itemIdChoozen = null;
                frmChooseSize f = new frmChooseSize(itemId);
                f.ShowDialog();
                if (itemIdChoozen == null)
                {
                    return;
                }
                else
                {
                    itemId = itemIdChoozen;
                    itemIdChoozen = null;
                }
            }
            var pr = uow.db.tbl_product.FirstOrDefault(p => p.Id == itemId);
            if (pr.tbl_categories.Is_Additions == true)
            {
                isAddition = true;
            }
            if (!isAddition)
            {
                isAdding = true;
                bool Exist = false;
                int index = -1;
                foreach (DataGridViewRow item in dgDetails.Rows)
                {
                    if (item.Cells[0].Value != null)
                    {
                        if (item.Cells[0].Value.ToString() == itemId)
                        {
                            Exist = true;
                            index = item.Cells[0].RowIndex;
                            break;
                        }
                    }
                }
                if (Exist == false)
                {
                    decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                    decimal disVal = Math.Round(disPer * (pr.PurchasePrice ?? 0) / 100, 2, MidpointRounding.AwayFromZero);
                    decimal totalAfterDis = Math.Round((pr.PurchasePrice ?? 0) - disVal, 2, MidpointRounding.AwayFromZero);
                    dgDetails.Rows.Add(itemId, pr.Name, 1, null, (pr.PurchasePrice ?? 0), (pr.PurchasePrice ?? 0), disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true);
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

                    var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                    cmb.DataSource = unitsIDList;

                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = pr.UnitId;
                    dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
                    //getBillTotal();
                    //  Sums(true);
                }
                else
                {
                    if (index != -1)
                    {
                        decimal qu = 1 + (decimal.Parse)(dgDetails.Rows[index].Cells[2].Value.ToString());
                        decimal unPrice = Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value);
                        decimal disPer = Convert.ToDecimal(dgDetails.Rows[index].Cells[dgvtDisPer.Name].Value);
                        decimal disVal = Convert.ToDecimal(dgDetails.Rows[index].Cells[dgvtDisVal.Name].Value);
                        dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                        dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = (qu * unPrice).ToString("G29");
                        dgDetails.Rows[index].Cells[dgvtDisVal.Name].Value = (disPer * (qu * unPrice) / 100).ToString("G29");
                        dgDetails.Rows[index].Cells[dgvtTotalAfterDiscount.Name].Value = ((qu * unPrice) + (disPer * (qu * unPrice) / 100)).ToString("G29");
                        dgDetails.CurrentCell = dgDetails.Rows[index].Cells[dgvtQ.Name];

                        index = -1;
                        getBillTotal();
                    }
                }
                isAdding = false;
            }
            else
            {
                if (dgDetails.CurrentRow == null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("يرجي اختبار صنف لعمل اضافة عليه");
                }
                else
                {
                    getBillTotal();
                }
            }
        }

        public void ChooseComponent(string Id)
        {
            var pr = uow.db.tbl_component.FirstOrDefault(p => p.Id == Id);
            isAdding = true;
            bool Exist = false;
            int index = -1;
            foreach (DataGridViewRow item in dgDetails.Rows)
            {
                if (item.Cells[0].Value != null)
                {
                    if (item.Cells[0].Value.ToString() == Id)
                    {
                        Exist = true;
                        index = item.Cells[0].RowIndex;
                        break;
                    }
                }
            }
            if (Exist == false)
            {
                decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                decimal disVal = Math.Round(disPer * pr.PurchasePrice.Value / 100, 2, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = Math.Round(pr.PurchasePrice.Value - disVal, 2, MidpointRounding.AwayFromZero);
                dgDetails.Rows.Add(Id, pr.Name, 1, null, pr.PurchasePrice, pr.PurchasePrice, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), false);
                DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                cmb.DataSource = unitsIDList;
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.Value = pr.UnitId;
                //  Sums(true);
            }
            else
            {
                if (index != -1)
                {
                    int qu = 1 + (int.Parse)(dgDetails.Rows[index].Cells[2].Value.ToString());
                    decimal unPrice = Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value);
                    dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = (qu * unPrice).ToString("G29");
                    index = -1;
                    getBillTotal();
                }
            }
            isAdding = false;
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
          
        }

        public void ChooseCategory(string CategoryId/*, bool isProduct*/)
        {
            showItems();
            LoadItems(CategoryId);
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

        
        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedValue != null)
            {
                LoadCategories((int?)cmbMenu.SelectedValue);
                showCategories();
            }
        }

        private void panelCategorySample_Click(object sender, EventArgs e)
        {
            ((Panel)sender).BackColor = Color.SteelBlue;
            bool isProduct = ((Panel)sender).Tag.ToString().Contains("item");
            string categoryId = ((Panel)sender).Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1];
            ChooseCategory(categoryId/*, isProduct*/);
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

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarcode.Text != "")
                {
                    isAdding = true;
                    string barcode = txtBarcode.Text;
                    var Product = uow.db.tbl_product.FirstOrDefault(p => p.Barcode == barcode);
                    if (Product != null)
                    {
                        bool Exist = false;
                        int index = -1;
                        foreach (DataGridViewRow item in dgDetails.Rows)
                        {
                            if (item.Cells[0].Value != null)
                            {
                                if (item.Cells[0].Value.ToString() == Product.Id)
                                {
                                    Exist = true;
                                    index = item.Cells[0].RowIndex;
                                    break;
                                }
                            }
                        }
                        if (Exist == false)
                        {
                            decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                            decimal disVal = Math.Round(disPer * Product.PurchasePrice ?? 0 / 100, 2, MidpointRounding.AwayFromZero);
                            decimal totalAfterDis = Math.Round(Product.PurchasePrice ?? 0 - disVal, 2, MidpointRounding.AwayFromZero);
                            
                            dgDetails.Rows.Add(Product.Id, Product.Name, 1, null, Product.PurchasePrice, Product.PurchasePrice, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true);
                            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                            var unitsIDList = uow.db.tbl_units.Where(p => p.Id == Product.UnitId || p.ParentUnitId == Product.UnitId || (p.ParentUnitId == Product.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == Product.tbl_units.ParentUnitId).Distinct().ToList();
                            cmb.DataSource = unitsIDList;

                            cmb.DisplayMember = "Name";
                            cmb.ValueMember = "Id";
                            cmb.Value = Product.UnitId;
                            getBillTotal();
                            
                        }
                        else
                        {
                            if (index != -1)
                            {
                                int qu = 1 + (int.Parse)(dgDetails.Rows[index].Cells[2].Value.ToString());
                                decimal unPrice = Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value);
                                dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                                dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = (qu * unPrice).ToString("G29");
                                index = -1;
                                getBillTotal();
                            }
                        }
                    }
                    isAdding = false;
                }
            }
        }

        private void calculateDiscountFromDataGridView()
        {
            decimal total = 0;
            decimal disVal = 0;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                total += Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                disVal += Convert.ToDecimal(row.Cells[dgvtDisVal.Name].Value);
            }

            txtDiscountPercentage.Text = Math.Round(disVal / total * 100, 2, MidpointRounding.AwayFromZero).ToString("G29");
            txtDiscountValue.Text = disVal.ToString("G29");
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







        private void RefreshDiscountValue()
        {
            try
            {
                inAccountLoop = true;
                decimal DiscountPercentage = (txtDiscountPercentage.Text == "") ? 0 : decimal.Parse(txtDiscountPercentage.Text);
                decimal total = decimal.Parse(txtTotal.Text);
                decimal disValue = DiscountPercentage * total / 100;
                AfterDiscount = total - disValue;

                //if (txtDiscountPercentage.Focused)
                //{
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    row.Cells[dgvtDisPer.Name].Value = DiscountPercentage;
                    decimal itemTotal = decimal.Parse(row.Cells[dgvtTotal.Name].Value.ToString());
                    decimal disVal = Math.Round(DiscountPercentage * itemTotal / 100);
                    row.Cells[dgvtDisVal.Name].Value = disVal.ToString("G29");
                    row.Cells[dgvtTotalAfterDiscount.Name].Value = (itemTotal - disVal).ToString("G29");
                }
                //}

                txtDiscountValue.Text = (Math.Round(disValue, 2, MidpointRounding.AwayFromZero)).ToString("G29");
                inAccountLoop = false;
            }
            catch
            {
                inAccountLoop = false;
            }
        }







        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                getBillTotal();
            }
            catch { }
        }

        //private void getBillTotal(bool? WithoutCalcDis = false)
        //{
        //    bool CalcTime2 = false;
        //    if (inAccountLoop == false)
        //    {
        //        decimal BillTotal = 0;
        //        decimal ItemsTotal = 0;
        //        decimal total = 0;
        //        foreach (DataGridViewRow row in dgDetails.Rows)
        //        {
        //            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)row.Cells[3];

        //            decimal qua = Convert.ToDecimal(row.Cells[dgvtQ.Name].Value);
        //            decimal price = Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value);

        //            total = qua * price;
        //            row.Cells[dgvtTotal.Name].Value = total;

        //            ItemsTotal += total.removeZeros();
        //        }
        //        //lblItemsTotal.Text = Math.Round(ItemsTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
        //        decimal AdditionsTotal = 0;

        //        BillTotal = ItemsTotal + AdditionsTotal;
        //        txtTotal.Text = Math.Round(BillTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
        //        if (WithoutCalcDis != true)
        //        {
        //            RefreshDiscountValue();
        //        }
        //        GetVatValue();
        //        GetFinal();
        //    }
        //    try
        //    {

        //    }
        //    catch { DevExpress.XtraEditors.XtraMessageBox.Show("lineDisplay"); }
        //}
        private void getBillTotal(bool? WithoutCalcDis = false)
        {
            if (inAccountLoop) return;

            decimal itemsTotal = 0;

            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                try
                {
                    decimal quantity = row.Cells[dgvtQ.Name].Value != null
                        ? Convert.ToDecimal(row.Cells[dgvtQ.Name].Value)
                        : 0;

                    decimal unitPrice = row.Cells[dgvtPrice.Name].Value != null
                        ? Convert.ToDecimal(row.Cells[dgvtPrice.Name].Value)
                        : 0;

                    decimal total = (quantity * unitPrice).removeZeros();
                    row.Cells[dgvtTotal.Name].Value = total;

                    itemsTotal += total;
                }
                catch
                {
                    // لو حدث خطأ في صف محدد، يتم تجاهله مؤقتاً
                    continue;
                }
            }

            decimal additionsTotal = 0; // يمكن توسيع هذا لحساب إضافات الفاتورة
            decimal billTotal = itemsTotal + additionsTotal;

            txtTotal.Text = Math.Round(billTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();

            if (WithoutCalcDis != true)
                RefreshDiscountValue();

            GetVatValue();
            GetFinal();
        }


        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            getBillTotal();
        }

        private void txtsalaServicePercent_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
        }

        private void txtVatPercent_TextChanged(object sender, EventArgs e)
        {
            GetVatValue();
            getBillTotal();
        }

        private void GetVatValue()
        {
            try
            {
                decimal vatPercentage = (txtVatPercent.Text == "") ? 0 : decimal.Parse(txtVatPercent.Text);
                decimal vatValue = vatPercentage * AfterDiscount / 100;
                AfterVat = AfterDiscount.removeZeros() + vatValue.removeZeros();
                txtVatValue.Text = (Math.Round(vatValue, 2, MidpointRounding.AwayFromZero)).removeZeros().ToString();
            }
            catch { }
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
            catch { }
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            GetPaidAndRest();
        }

        private void txtVatValue_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
        }



        private async void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbStores.SelectedValue == null)
                {
                    MessageBox.Show("برجاء اختيار اسم المخزن", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbStores.Focus();
                    return;
                }

                if (dgDetails.RowCount == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("اكمل بيانات الفاتورة", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                btnOrder.Enabled = false;
                btnOrder.Visible = false;

                foreach (var panel in panelTotals.Controls.OfType<Panel>())
                {
                    if (panel.Controls.OfType<TextBox>().Any(txt => string.IsNullOrWhiteSpace(txt.Text)))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            "تأكد من إدخال حسابات الفاتورة وعدم وجود خانات فارغة",
                            "انتبه",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                        btnOrder.Enabled = true;
                        btnOrder.Visible = true;
                        return;
                    }
                }

                // إعداد DTO من واجهة المستخدم
                var purchaseDto = new PurchaseBillDto
                {
                    Id = currentBillId, // null → إضافة جديدة    
                    //No = int.TryParse(numPermissionNo.Value.ToString(), out var noValue) ? noValue : 0,
                    Session_Id = Program.Session_Id,
                    UserId = Program.Casher_Id,
                    Client_Id = (string)cmbclients.SelectedValue,
                    Store_Id = cmbStores.SelectedValue.ToString(),
                    Total = decimal.Parse(txtTotal.Text).removeZeros(),
                    DiscountValue = decimal.Parse(txtDiscountValue.Text).removeZeros(),
                    DiscountPercent = decimal.Parse(txtDiscountPercentage.Text).removeZeros(),
                    TotalAfterDiscount = decimal.Parse(txtFinal.Text) - decimal.Parse(txtVatValue.Text).removeZeros(),
                    VatPercent = decimal.Parse(txtVatPercent.Text).removeZeros(),
                    VatValue = decimal.Parse(txtVatValue.Text).removeZeros(),
                    TotalAfterVat = decimal.Parse(txtFinal.Text).removeZeros(),
                    //ChargingCost = 0 /*decimal.Parse(txtCharging.Text).removeZeros()*/,
                    FinalValue = decimal.Parse(txtFinal.Text).removeZeros(),
                    Paid = decimal.Parse(txtPaid.Text).removeZeros(),
                    Rest = decimal.Parse(txtRest.Text).removeZeros(),
                    ExternalBillNo = txtExtrnalNo.Text,
                    IsRefund = true,
                    Transactions = new List<PurchaseTransactionDto>()
                };

                // تحويل بيانات الداتا جريد إلى Transactions
                int rowNo = 1;
                foreach (DataGridViewRow item in dgDetails.Rows)
                {
                    bool isItem = (bool?)item.Cells[dgvchIsItem.Name].Value == true;
                    string id = item.Cells[0].Value.ToString();

                    purchaseDto.Transactions.Add(new PurchaseTransactionDto
                    {
                        Id = null, // جديد
                        RowNo = rowNo,
                        ItemId = isItem ? null : id,
                        ComponentID = isItem ? id : null,
                        Quantity = decimal.Parse(item.Cells[dgvtQ.Name].Value.ToString()).removeZeros(),
                        UnitPrice = decimal.Parse(item.Cells[dgvtPrice.Name].Value.ToString()).removeZeros(),
                        DiscountPercent = decimal.Parse(item.Cells[dgvtDisPer.Name].Value.ToString()).removeZeros(),
                        DiscountValue = decimal.Parse(item.Cells[dgvtDisVal.Name].Value.ToString()).removeZeros(),
                        TotalPrice = decimal.Parse(item.Cells[dgvtTotal.Name].Value.ToString()).removeZeros(),
                        UnitId = item.Cells[cmbUnitId.Name].Value.ToString()
                    });
                    rowNo++;
                }

                PurchasesBusiness bus = new PurchasesBusiness(uow);
                // استدعاء الدالة الجديدة async
                var savedBill = await bus.AddEditPurchaseBillAsync(currentBillId, purchaseDto);

                DevExpress.XtraEditors.XtraMessageBox.Show("تم حفظ الفاتورة بنجاح", "الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //if (DevExpress.XtraEditors.XtraMessageBox.Show("هل تريد طباعة فاتورة الشراء؟", "طباعة", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{
                //    ReportFunctions.printPurchaseBill(savedBill);
                //}

                // تحديث أو إعادة تعيين
                //currentBillId = savedBill.Id;
               
                reset();   // تنظيف الحقول
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show($"حدث خطأ أثناء الحفظ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnOrder.Enabled = true;
                btnOrder.Visible = true;
            }
        }




        public void LoadComponents()
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();

            #region Get Products As Query
            IQueryable<tbl_component> components;
            components = uow.db.tbl_component.Where(p => p.IsDeleted != true);
            #endregion

            #region get all items for selected Category
            // فلترة بالبحث
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var names = txtSearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in names)
                    components = components.Where(p => p.Name.Contains(item));
            }

            var ItemsX = components.ToList().OrderBy(p => p.No).Take(2000).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                x.Price,
                x.PurchasePrice,
                Image = x.ImagePath
            }).ToList();
            #endregion

            //#region create panels for Items
            int index = 0;

            CustomControls.CustomSaleBillPanel[] itemPnls = new CustomControls.CustomSaleBillPanel[ItemsX.Count];

            foreach (var item in ItemsX)
            {
                CustomControls.CustomSaleBillPanel pnlItem = new CustomControls.CustomSaleBillPanel()
                {
                    Name = item.Id,
                    AccessibleName = item.Id,
                    AccessibleDescription = "",
                    Tag = "Component",
                    Title = item.Name.ToString(),
                    TitleBackGroundColors = SystemColors.GradientActiveCaption,
                    TitleFontColor = Color.Black,
                    Price = item.PurchasePrice.ToString(),
                    //ShowPrice = item.parent_Id == null,
                    ImagePath = imagePath + item.Image,
                    HavePicture = Program.Machine.ShowProductPicture == true,
                    UseBigSize = Program.Machine.ProductBigPicture == true,
                };
                foreach (Control c in pnlItem.Controls)
                {
                    foreach (Control cc in c.Controls)
                    {
                        cc.Click += pictureBox83_Click;
                    }
                }
                //pnlItem.Click += pictureBox83_Click;
                itemPnls[index] = pnlItem;
                index++;
            }
            PanelItemsMaster.Controls.AddRange(itemPnls);
            showItems();
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            showItems();
            LoadComponents();
        }

        private IQueryable<tbl_Purchase_Bill_Transactions> itemTransaction(int rowIndex)
        {
            if (rowIndex >= 0 && dgDetails.Rows[rowIndex] != null)
            {
                var id = dgDetails.Rows[rowIndex].Cells[0].Value.ToString();
                bool isProduct = (bool)dgDetails.Rows[rowIndex].Cells[dgvchIsItem.Name].Value;
                var billTx = uow.db.tbl_Purchase_Bill_Transactions.Where(p => p.Bill_Id == currentBillId);
                if (isProduct)
                {
                    billTx = billTx.Where(p => p.ItemId == id && p.Component_Id == null);
                }
                else
                {
                    billTx = billTx.Where(p => p.ItemId == null && p.Component_Id == id);
                }
                return billTx;
            }
            return null;
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {

        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            //updateOrdersList();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            setQuantity(((Button)sender).Tag.ToString());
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
            //if (dgDetails.CurrentRow != null)
            //{
            //    dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = value;
            //}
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

        private void button28_Click(object sender, EventArgs e)
        {
            setQuantity(((Button)sender).Tag.ToString());
        }

        private void btnTables_Click(object sender, EventArgs e)
        {
            new frmTablesViewerNew().ShowDialog();
        }

        private void showCategories()
        {
            if (panelCategoriesList.Visible == false)
            {
                panelCategoriesList.Visible = true;
                PanelItemsMaster.Visible = false;
            }
            //if (panelCategoriesList.Visible == false)
            //{
            //    panelCategoriesList.Visible = true;
            //    PanelItemsMaster.Visible = false;
            //}
        }

        private void showItems()
        {
            if (PanelItemsMaster.Visible == false)
            {
                PanelItemsMaster.Visible = true;
                panelCategoriesList.Visible = false;
            }
            //if (panelCategoriesList.Visible == true)
            //{
            //    PanelItemsMaster.Visible = true;
            //    panelCategoriesList.Visible = false;
            //}
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            //LoadCategories(true, (int?)cmbMenu.SelectedValue);
            showCategories();
        }

        private void frmMakeOrder1026_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer1.Dispose();
            timer2.Stop();
            timer2.Dispose();
            timo.Stop();
            timo.Dispose();

            getBillTotal();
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
                DevExpress.XtraEditors.XtraMessageBox.Show("لاتوجد اضافات ");
            }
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

        private void txtDiscountValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getDiscountPerAndValue();
                getBillTotal();
            };
        }

        private void txtDiscountPercentage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getDiscountPerAndValue();
            };
        }

        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgDetails.RowCount > 0)
                {
                    if (dgDetails.Columns[e.ColumnIndex].Name == dgvtTotal.Name)
                    {
                        return;
                    }
                    if (!isAdding)
                    {
                        var itemTx = itemTransaction(dgDetails.Rows.IndexOf(dgDetails.CurrentRow));
                        if (itemTx == null || itemTx.Count() == 0 || userHavePermission || txtDiscountPercentage.Focused)
                        {
                            
                            if (e.ColumnIndex == cmbUnitId.Index)
                            {
                                string UnitId = dgDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                                string oldUnitId = dgDetails.Rows[e.RowIndex].Cells["dgvtOldUnitId"].Value?.ToString(); // ← الوحدة القديمة
                                tbl_units ItemUnit = null;
                                decimal? ItemUnitPrice = 0;
                                bool isItem = (bool)dgDetails.Rows[e.RowIndex].Cells[dgvchIsItem.Name].Value;
                                string ItemId = dgDetails.Rows[e.RowIndex].Cells[0].Value.ToString();
                                ItemUnitPrice = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value ?? 0);

                                if (isItem)
                                {
                                    var x = uow.db.tbl_product.FirstOrDefault(p => p.Id == ItemId);
                                    ItemUnit = x.tbl_units;
                                    ItemUnitPrice = ItemUnitPrice ?? x.PriceList;
                                }
                                else
                                {
                                    var x = uow.db.tbl_component.FirstOrDefault(p => p.Id == ItemId);
                                    ItemUnit = x.tbl_units;
                                    ItemUnitPrice = ItemUnitPrice ?? x.Price.Value;
                                }

                                // 🧩 لو الوحدة القديمة موجودة نستخدمها بدل ItemUnit
                                if (!string.IsNullOrEmpty(oldUnitId))
                                {
                                    var oldUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == oldUnitId);
                                    if (oldUnit != null)
                                        ItemUnit = oldUnit; // نحافظ على المنطق، بس بنخلي ItemUnit هي القديمة فعلاً
                                }

                                if (UnitId == ItemUnit.Id)
                                {
                                    if (AdminEditBillId != null)
                                    {
                                        var newUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == UnitId);
                                        decimal PriceForMainUnit = (ItemUnitPrice ?? 0) * (ItemUnit.QuantityFromParent.Value / newUnit.QuantityFromParent.Value);
                                        decimal newPrice = PriceForMainUnit * newUnit.QuantityFromParent.Value;
                                        dgDetails.Rows[e.RowIndex].Cells[4].Value = newPrice.ToString("G29");
                                    }
                                    else
                                    {
                                        var newUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == UnitId);
                                        decimal PriceForMainUnit = (ItemUnitPrice ?? 0) * (ItemUnit.QuantityFromParent.Value / newUnit.QuantityFromParent.Value);
                                        decimal newPrice = PriceForMainUnit * newUnit.QuantityFromParent.Value;
                                        dgDetails.Rows[e.RowIndex].Cells[4].Value = newPrice.ToString("G29");
                                    }
                                }
                                else
                                {
                                    var newUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == UnitId);
                                    decimal PriceForMainUnit = (ItemUnitPrice ?? 0) * (newUnit.QuantityFromParent.Value / ItemUnit.QuantityFromParent.Value);
                                    decimal newPrice = PriceForMainUnit;
                                    dgDetails.Rows[e.RowIndex].Cells[4].Value = newPrice.ToString("G29");
                                }

                                dgDetails.Rows[e.RowIndex].Cells[dgvtTotal.Name].Value =
                                    (Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[4].Value)
                                    * Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[2].Value)).ToString("G29");
                            }

                            decimal Quantity = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtQ.Name].Value);
                            decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value);
                            decimal Total = Quantity * Price;
                            dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Total.ToString("G29");

                            if (e.ColumnIndex == dgvtDisPer.Index)
                            {
                                if (dgDetails.CurrentCell.ColumnIndex == dgvtDisPer.Index)
                                {
                                    decimal disPer = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value.ToString());
                                    decimal disVal = disPer * Total / 100;
                                    dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = Math.Round(disVal, 2, MidpointRounding.AwayFromZero).ToString("G29");
                                    calculateDiscountFromDataGridView();
                                }
                            }

                            if (e.ColumnIndex == dgvtDisVal.Index)
                            {
                                if (dgDetails.CurrentCell.ColumnIndex == dgvtDisVal.Index)
                                {
                                    decimal disVal = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value.ToString());
                                    decimal disPer = disVal / Total * 100;
                                    dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value = Math.Round(disPer, 2, MidpointRounding.AwayFromZero).ToString("G29");
                                    calculateDiscountFromDataGridView();
                                }
                            }

                            decimal discountVal = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value.ToString());
                            dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = Total - discountVal;

                            getBillTotal();
                        }
                        else
                        {
                            if (e.ColumnIndex == cmbUnitId.Index)
                            {
                                if (dgDetails.Rows[e.RowIndex].Cells[3].Value.ToString() != itemTx.FirstOrDefault().UnitId)
                                {
                                    DevExpress.XtraEditors.XtraMessageBox.Show("لا يمكن تعديل وحدات الاصناف السابقة, برجاء مراجعة المالك");
                                    ((DataGridViewComboBoxCell)dgDetails.Rows[e.RowIndex].Cells[3]).Value = itemTx.FirstOrDefault().UnitId;
                                }
                            }

                            if (e.ColumnIndex == dgvtQ.Index)
                            {
                                if (Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[2].Value) < itemTx.FirstOrDefault().Quantity)
                                {
                                    DevExpress.XtraEditors.XtraMessageBox.Show("لا يمكن تقليل كميات الاصناف السابقة, برجاء مراجعة المالك");
                                    dgDetails.Rows[e.RowIndex].Cells[2].Value = itemTx.FirstOrDefault().Quantity.Value.ToString("G29");
                                }

                                decimal Quantity = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtQ.Name].Value);
                                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value);
                                decimal Total = Quantity * Price;
                                dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Math.Round(Total, 2, MidpointRounding.AwayFromZero).ToString("G29");

                                getBillTotal();
                            }

                            if (e.ColumnIndex == dgvtDisPer.Index)
                            {
                                decimal Total = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value.ToString());
                                decimal disPer = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value.ToString());
                                decimal disVal = disPer * Total / 100;
                                dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = Math.Round(disVal, 2, MidpointRounding.AwayFromZero).ToString("G29");
                                dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = Total - disVal;
                                calculateDiscountFromDataGridView();
                                getBillTotal();
                            }

                            if (e.ColumnIndex == dgvtDisVal.Index)
                            {
                                decimal Total = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value.ToString());
                                decimal disVal = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value.ToString());
                                decimal disPer = disVal / Total * 100;
                                dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value = Math.Round(disPer, 2, MidpointRounding.AwayFromZero).ToString("G29");
                                dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = Total - disVal;
                                calculateDiscountFromDataGridView();
                                getBillTotal();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //DevExpress.XtraEditors.XtraMessageBox.Show("CellValueChanged   " + ex.Message + " \n" + ex.InnerException?.Message ?? "");
            }
        }

        private void btnCalcTime_Click(object sender, EventArgs e)
        {
            if (currentBillId == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("قم ببدا الفاتورة اولا حتي تتمكن من حساب الوقت بناءا علي وقت بدء الفاتورة");
                return;
            }
            else
            {
                var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == currentBillId);
                DateTime billDate = bill.Date;
                DateTime billEndDate = DateTime.Now;
                var Minutes = (billEndDate - billDate).TotalMinutes;
                var Qu = Minutes / 60;
                if (Qu < 0.5)
                {
                    Qu = 0.5;
                }
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)row.Cells[3];
                    if (cmb.EditedFormattedValue != null)
                    {
                        string name = cmb.EditedFormattedValue.ToString();
                        if (name == "ساعة")
                        {
                            row.Cells[dgvtQ.Name].Value = Math.Round(Qu, 2);
                        }
                    }
                }
                getBillTotal();
            }
        }

        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.Columns[e.ColumnIndex].Name == dgvtTotal.Name)
            {
                decimal Total = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value);
                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value);
                decimal Q = (Total / (Price == 0 ? 1 : Price));
                dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = Q;
            }

            if (e.ColumnIndex == dgvtQ.Index || e.ColumnIndex == dgvtPrice.Index)
            {
                getBillTotal();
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

        private void btnAddVendor_Click(object sender, EventArgs e)
        {
            FrmVendorsAddEdit f = new FrmVendorsAddEdit();
            f.ShowDialog();


            cmbclients.DisplayMember = "Name";
            cmbclients.ValueMember = "Id";
            cmbclients.DataSource = dropDownBusiness.LoadAllSupplier();

        }

     
        private void getUnFinishedOrderData(string id)
        {
            isAdding = true;
            try
            {
               

                // التحقق من صلاحيات المستخدم
                userHavePermission = uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 127)
                                     || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                var bill = uow.db.tbl_purchase_bills.FirstOrDefault(p => p.Id == id);
                if (bill == null) return;

                // تعيين بيانات الفاتورة الأساسية
                numPermissionNo.Value = bill.No.GetValueOrDefault(1);
                if (!string.IsNullOrEmpty(bill.Client_Id))
                    cmbclients.SelectedValue = bill.Client_Id;
                txtPermissionDate.Value = bill.Date;
                cmbStores.SelectedValue = bill.Store_Id;

                // مسح بيانات التفاصيل السابقة
                dgDetails.Rows.Clear();

                // تعبئة التفاصيل
                foreach (var tx in bill.tbl_Purchase_Bill_Transactions.OrderBy(p => p.No))
                {
                    bool isProduct = !string.IsNullOrEmpty(tx.ItemId);
                    string itemId = isProduct ? tx.ItemId : tx.Component_Id;
                    string itemName = isProduct ? tx.tbl_product.Name : tx.tbl_component.Name;

                    dgDetails.Rows.Add(
                        itemId,
                        itemName,
                        tx.Quantity?.ToString("G29"),
                        null,
                        tx.UnitPrice?.ToString("G29"),
                        tx.TotalBeforeDiscont?.ToString("G29"),
                        tx.DiscountPercent?.ToString("G29"),
                        tx.DiscountValue?.ToString("G29"),
                        tx.TotalPrice?.ToString("G29"),
                        isProduct,
                        ""
                    );

                    // إعداد ComboBox للوحدات
                    var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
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

                // حساب المجموع الكلي
                decimal itemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (decimal.TryParse(row.Cells[dgvtTotal.Name].Value?.ToString(), out decimal total))
                        itemsTotal += total.removeZeros();
                }
                txtTotal.Text = Math.Round(itemsTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();

                // تحديث الحقول المالية
                txtDiscountPercentage.Text = bill.DiscountPercent.GetValueOrDefault().removeZeros().ToString();
                txtDiscountValue.Text = bill.DiscountValue.GetValueOrDefault().removeZeros().ToString();
                txtVatPercent.Text = bill.VatPercent.GetValueOrDefault().removeZeros().ToString();
                txtVatValue.Text = bill.VatValue.GetValueOrDefault().removeZeros().ToString();
                txtFinal.Text = bill.FinalValue.GetValueOrDefault().removeZeros().ToString();
                txtPaid.Text = bill.Paid.GetValueOrDefault().removeZeros().ToString();
                txtRest.Text = bill.Rest.GetValueOrDefault().removeZeros().ToString();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء جلب البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isAdding = false;
            }
        }


        class PurchaseBillItemView
        {
            public string Id { get; set; }
            public int No { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string ImagePath { get; set; }
        }
        
        private void panelCategoriesList_MouseEnter(object sender, EventArgs e)
        {
            panelCategoriesList.Focus();
        }

        private void PanelItemsMaster_MouseEnter(object sender, EventArgs e)
        {
            panelCategoriesList.Focus();
        }

        private void rbChangePrice_CheckedChanged(object sender, EventArgs e)
        {
            if (rbChangePrice.Checked)
                cbAllowMultiNum.Checked = true;
            else
                cbAllowMultiNum.Checked = false;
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
                DevExpress.XtraEditors.XtraMessageBox.Show("يرجي تحديد صف", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtDiscountValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (PanelItemsMaster.Controls.OfType<CustomControls.CustomSaleBillPanel>().Any(p => p.Tag?.ToString().Contains("Item") == true))
                {
                    LoadItems();
                }
                else
                {
                    LoadComponents();

                }
            }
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
    }
}

