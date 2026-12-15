using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.MenuhatBusiness;
using System.Collections.Generic;
using OneClickPOS.MainPagesForms;
using OneClickBusiness.Business;
using Microsoft.PointOfService;
using OneClickData.ModelsMenue;
using OneClickData.Extentions;
using OneClickPOS.ReportMaker;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.Sync;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using Guna.UI.WinForms;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System;

namespace OneClickPOS.PlayStation
{
    public partial class FrmPSSaleScreen : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        decimal AfterDiscount = 0;
        decimal AfterService = 0;
        decimal AfterVat = 0;
        decimal Final = 0;
        string FailBillId;
        public static string ClientId = null;
        bool userHavePermission = false;
        string oldBillSessionId = null;
        string AdminEditBillId = null;
        string currentBillId = null;
        bool? oldBillIsDone = null;
        bool inAccountLoop = false;
        string itemImagePath = "";
        bool innitialize = true;
        bool isAdding = false;
        public static string itemIdChoozen = "";
        public static decimal? cashPAid = null;
        public static decimal? VisaPaid = null;
        public static decimal? PAid = null;
        public static string normal = null;
        public static string spicy = null;
        public static int PSType = 0;
        public static List<string> AdditionsId = new List<string>();
        public static List<trxAdditions> AdditionsList = new List<trxAdditions>();
       
        public AutoCompleteStringCollection customeSource = new AutoCompleteStringCollection();
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
        private bool isOrderProcessing = false;
        private Timer timo = new Timer();
        string LastSavedOrderId = null;
        bool panelitemsMaster = false;
        bool isLoadingOldBill = false;
        public int scrollValue = 0;
        public string[] Notes;
        string _RoomId = null;
        int type = 0;

        public FrmPSSaleScreen(string TableId = null, string billId = null, string AdminEditBillId = null, string tablesCategoryId = null)
        {
            InitializeComponent();
            
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            
            _RoomId = TableId;
            if (billId == null)
            {
                btnEditOrder.Visible = false;
                btnEditOrder.Enabled = false;
            }
            else
            {
                btnEditOrder.Visible = true;
                btnEditOrder.Enabled = true;
            }
           
            label7.Text = uow.db.RoomDevices.FirstOrDefault(p => p.Id == _RoomId).Name;

            Notes = uow.db.tbl_sale_bill_transactions.Select(x => x.Notes).Where(p => p != null).Distinct().ToArray();
            customeSource.AddRange(Notes);
           
            Program.currentBranch.Id = Program.currentBranch.Id == 0 ? 1 : Program.currentBranch.Id;

            #region Load DropDowns

            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStores(Program.currentBranch.Id);
             
            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();

            #endregion

            txtTotal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountPercentage.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            txtRest.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPaid.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtFinal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtCount.KeyPress += ImportantFunctions.textBox1_KeyPress;

            txtTotal.Leave += ImportantFunctions.textBox2_Leave;
            txtDiscountPercentage.Leave += ImportantFunctions.textBox2_Leave;
            txtDiscountValue.Leave += ImportantFunctions.textBox2_Leave;

            txtRest.Leave += ImportantFunctions.textBox2_Leave;
            txtPaid.Leave += ImportantFunctions.textBox2_Leave;
            txtFinal.Leave += ImportantFunctions.textBox2_Leave;
            txtCount.Leave += ImportantFunctions.textBox2_Leave;

            if (Program.Machine.ShowItemDiscountInSaleScreen != true)
            {
                dgvtTotalAfterDiscount.Visible = false;
                dgvtDisPer.Visible = false;
                dgvtDisVal.Visible = false;
            }

            timer1.Start();
            timo.Start();
            timo.Interval = 500;
            timo.Tick += timo_Tick;
     
            if (uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 126) || Convert.ToBoolean(Program.CurrentUser.Is_Admin))
            {
                txtDiscountPercentage.ReadOnly = false;
                dgvtPrice.ReadOnly = false;
                txtDiscountValue.ReadOnly = false;
            }
            else
            {
                txtDiscountPercentage.ReadOnly = true;
                txtDiscountValue.ReadOnly = true;
            }

            int count = GetCount();
            if (uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).ShowVisaPayment == null || uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).ShowVisaPayment == false)
            {
                gBVisa.Visible = false;

            }
           
            txtCount.Text = count.ToString();
            if (AdminEditBillId != null)
            {
                this.AdminEditBillId = AdminEditBillId;
                getForAdminEditting();
                goto P;
            }
            updateOrdersList();
       
            type = 2;
            ChooseType();

            if (billId != null)
            {
                currentBillId = billId;
                getUnFinishedOrderData(billId);
            }
            
            innitialize = false;
            
            P:;
        }

        private void frmMakeOrder1024_Load(object sender, EventArgs e)
        {
            // لو مش شغال على فاتورة تعديل
            if (AdminEditBillId == null)
            {
                // لو مفيش session شغال
                if (Program.Session_Id == null)
                {
                    
                     this.Close();
                    
                }
            }
        }

        private void frmMakeOrder1026_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer1.Dispose();
            timo.Stop();
            timo.Dispose();
            AdditionsList.Clear();
            getBillTotal();
        }

        #region Methods

        public void reset()
        {
            FailBillId = null;
            btnEditOrder.Visible = false;
            btnEditOrder.Enabled = false;

            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);

            int countPerSession = GetDailyCountPerTimes("قاعة");
            txtCountPerSession.Text = countPerSession.ToString();

            int count = GetCount();
            if (branch != null && branch.IsCountPerSession == true)
            {
                txtCountPerSession.Visible = true;
                txtCount.Visible = false;
            }
            else
            {
                txtCountPerSession.Visible = false;
                txtCount.Visible = true;
            }

            txtCount.Text = count.ToString();
            txtRest.Text = "0";
            rdbCash.Checked = true;

            dgDetails.Rows.Clear();

            AfterDiscount = 0;
            AfterService = 0;
            AfterVat = 0;
            Final = 0;
            txtDiscountPercentage.Text = branch?.DiscountPercent?.ToString() ?? "0";

            foreach (TextBox item in panelTotals.Controls.OfType<TextBox>().ToList())
            {
                item.Text = "0";
            }

            updateOrdersList();

            txtPaid.Text = "0";
            txtRest.Text = "0";
            isAdding = false;
            userHavePermission = false;
            currentBillId = null;
            VisaPaid = null;
            cashPAid = null;
            btnOrder.Enabled = true;
            checkEdit();

            bool hasDiscountPermission = false;
            if (branch != null)
            {
                hasDiscountPermission = uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 126) || Convert.ToBoolean(Program.CurrentUser.Is_Admin);
            }

            txtDiscountPercentage.ReadOnly = !hasDiscountPermission;
            dgvtPrice.ReadOnly = !hasDiscountPermission;
            txtDiscountValue.ReadOnly = !hasDiscountPermission;

            btnOrder.Text = "START";

        }
        
        public int GetCount()
        {
            var c = ImportantFunctions.GetDataTable($@"select MAX(Count) from tbl_SaleBills where BranchId ={Program.currentBranch.Id}").Rows[0][0];
            if (c == null || c.ToString() == "")
            {
                return 1;
            }
            else
            {
                return (int)c + 1;
            }
        }

        public void ChooseType()
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);
            
            // حساب count per session
            int countPerSession = GetDailyCountPerTimes("قاعة");
            txtCountPerSession.Text = countPerSession.ToString();
        }

        public int GetYearCount()
        {
            var c = ImportantFunctions.GetDataTable($@"select MAX(YearCount) from tbl_SaleBills where BranchId ={Program.currentBranch.Id} and YEAR(Date)=YEAR(getdate())").Rows[0][0];
            if (c == null || c.ToString() == "")
            {
                return 1;
            }
            else
            {
                return (int)c + 1;
            }
        }

        public void LoadComponents()
        {
            string currancyName = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? "ج.م";
            var categories = uow.db.tbl_component.Where(p => p.IsDeleted != true).ToList().OrderBy(p => p.Name).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                x.Price,
                Image = x.ImagePath
            }).ToList();
            var PanelItems = PanelItemsMaster.Controls.OfType<Panel>().ToList();
            PanelItems.ForEach(x =>
            {
                x.Visible = false;
                x.Margin = new Padding(1);
                x.Tag = "Component";
            });
            int index = 0;

            foreach (var item in categories)
            {
                var pnl = PanelItems.ToArray()[index];
                var pic = pnl.Controls.OfType<PictureBox>().FirstOrDefault();

                if (Program.Machine.ProductBigPicture == true)
                {
                    if (Program.Machine.ShowProductPicture == true)
                        pnl.Size = new Size(175, 120);
                    else
                    {
                        pnl.Size = new Size(225, 47);
                        pic.Visible = false;
                    }
                }
                else
                {
                    if (Program.Machine.ShowProductPicture == true)
                        pnl.Size = new Size(115, 95);
                    else
                    {
                        pnl.Size = new Size(135, 47);
                        pic.Visible = false;
                    }
                }

                pnl.Visible = true;
                pnl.Name = item.Id;
                pnl.BorderStyle = BorderStyle.None;
                pic.Name = "Item_pic_" + item.Id;
                pic.ImageLocation = itemImagePath + item.Image;
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, pic.Width - 3, pic.Height - 3);
                Region rg = new Region(gp);
                pic.Region = rg;
                var lbl = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Price");
                lbl.Name = "ItemPrice_" + item.Id;
                lbl.Text = item.Price.ToString() + "  " + currancyName;
                lbl.BorderStyle = BorderStyle.None;
                var lblName = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Name");
                lblName.Name = "ItemName_" + item.Id;
                lblName.Text = item.Name.ToString();
                lblName.BorderStyle = BorderStyle.None;
                index++;
            }
        }

        public void getForAdminEditting()
        {
            var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == AdminEditBillId);
            if (bill != null)
            {
                oldBillSessionId = bill.Session_Id;
                oldBillIsDone = bill.IsDone;
                if (bill.type == "تيك اواي")
                {
                    type = 0;
                    ChooseType();
                }

                dateTimePicker1.Value = bill.Date;
                dgDetails.Rows.Clear();
                foreach (tbl_sale_bill_transactions tx in bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId == null).OrderBy(p => p.No))
                {
                    bool isProduct = tx.Product_Id != null ? true : false;
                    dgDetails.Rows.Add(isProduct ? tx.Product_Id : tx.ComponentId, isProduct ? tx.tbl_product.Name : tx.tbl_component.Name, tx.Quantity?.ToString("G29"), null, tx.UnitPrice?.ToString("G29"), tx.TotalBeforeDiscont?.ToString("G29"), tx.DiscountPercent.Value.ToString("G29"), tx.DiscountValue.Value.ToString("G29"), tx.TotalPrice.Value.ToString("G29"), isProduct, tx.Notes ?? "", false, tx.IsTimeStop ?? false, (tx.AddedDate ?? bill.Date).ToLongTimeString(), tx.Id, tx.No);
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units.Where(p => p.Id == tx.UnitId || p.ParentUnitId == tx.UnitId || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == tx.tbl_units.ParentUnitId).Distinct().ToList();
                    cmb.DataSource = unitsIDList;

                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = tx.UnitId;
                }
                foreach (tbl_sale_bill_transactions tx in bill.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId != null).OrderBy(p => p.No))
                {
                    var mainTrx = uow.db.tbl_sale_bill_transactions.FirstOrDefault(p => p.Id == tx.RelatedTransactionId);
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
                        transactionProductId = mainTrx.Product_Id,
                        transactionProductName = mainTrx.Name
                    });

                }
                decimal BillTotal = 0;
                decimal ItemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                    ItemsTotal += total.removeZeros();
                }

                decimal AdditionsTotal = 0;

                foreach (var item in AdditionsList)
                {
                    AdditionsTotal += item.totalPrice.Value;
                }
                txtCount.Text = bill.Count.ToString();
                txtCountPerSession.Text = bill.CountPerSession.ToString();
                dateTimePicker1.Value = bill.Date;
                cmbStores.SelectedValue = uow.db.tbl_stock_permissions.FirstOrDefault(p => p.ConstraintRowId == bill.Id && p.ConstraintTypeId == 2).store_id;


                BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = BillTotal.ToString();
                txtDiscountPercentage.Text = bill.DiscountPercent.Value.removeZeros().ToString();
                txtDiscountValue.Text = bill.DiscountValue.Value.removeZeros().ToString();

                txtFinal.Text = bill.FinalValue.Value.removeZeros().ToString();
                txtPaid.Text = bill.Paid.Value.removeZeros().ToString();
                txtRest.Text = bill.Rest.Value.removeZeros().ToString();

            }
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

                var c = ImportantFunctions.GetDataTable($@"select MAX(DailyCount) from tbl_SaleBills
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
                var c = ImportantFunctions.GetDataTable($@"select MAX(DailyCount) from tbl_SaleBills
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
        
        public void updateOrdersList(string phone = null)
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);

            // جلب الطلبات المفتوحة
            var currentOrdersQuery = uow.db.tbl_SaleBills
                .Where(p => p.IsDeleted != true && p.IsDone != true && p.is_refund != true);

            // تصفية حسب الهاتف أو رقم الطاولة إذا تم تمرير phone
            if (!string.IsNullOrEmpty(phone))
            {
                currentOrdersQuery = currentOrdersQuery.Where(p =>
                    (p.Client_Phone != null && p.Client_Phone.Trim() == phone)
                    || (p.TableId != null && p.tbl_Tables.No.ToString() == phone)
                );
            }

            // جلب البيانات كـ List ثم تحويلها للـ view model
            var currentOrdersList = currentOrdersQuery
                .OrderBy(p => p.Count)
                .ToList(); // ✅ جلب كل البيانات قبل أي دوال C# 

            // فلترة حسب الـ session إذا مطلوب
            if (branch != null && branch.SalesBySession == true)
            {
                var casher = uow.db.tbl_users.FirstOrDefault(p => p.Id == Program.Casher_Id);
                if (casher != null && casher.Is_Admin != true && casher.Is_SuperAdmin != true)
                {
                    currentOrdersList = currentOrdersList
                        .Where(p => p.Session_Id == Program.Session_Id)
                        .ToList();
                }
            }

            // تحويل البيانات للـ DataGridView أو أي binding
            var currentOrders = currentOrdersList.Select(x => new
            {
                x.Id,
                x.Count,
                x.CountPerSession,
                x.Session_Id,
                تاريخ = x.Date.ToString("yyyy-MM-dd"),
                وقت = x.Date.ToShortTimeString(),
                نوع = x.type,
                قيمة = x.FinalValue,
                مدفوع = x.Paid,
                كابتن = x.SalaCaptinId == null ? null : x.tbl_SalaCaptain.sc_Name,
                طاولة = x.TableId == null ? "" : x.tbl_Tables.No.ToString(),
                اسم_الصافة = x.TableId == null ? "" : $" ({x.tbl_Tables.TablesCategory.Name}) ",
                زبون = x.Client_Name,
                محمول = x.Client_Phone,
                عنوان = x.Client_Address,
                رقم_الطاولة = x.TableId == null ? "" : d.getTableName(x.tbl_Tables.No, x.tbl_Tables.Name),
                اسم_المستخدم = x.tbl_users?.user_name ?? "",
            }).ToList();
            
            getBillTotal();
        }

        public void LoadCategories(int? menuId = null)
        {
            #region clear panel from tables
            
            var Newpanels = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().Where(p => p.Visible != false).ToList();

            flowLayoutPanel1.Visible = false;
            
            foreach (Control item in Newpanels)
            {
                flowLayoutPanel1.Controls.Remove(item);
            }
            #endregion

            #region get all tables for selected Sala
            string query = menuId != null ? $@"SELECT Id, category_no, category_name, IsDeleted, isVisable, branch_id
                                               FROM          tbl_categories
                                               WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1 ) AND (Is_Additions IS NULL OR Is_Additions = 0)  and (MenuId = {menuId} )
                                               ORDER BY category_no" : $@"SELECT       Id, category_no, category_name, IsDeleted, isVisable, branch_id
                                               FROM          tbl_categories
                                               WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1) AND (Is_Additions IS NULL OR Is_Additions = 0) 
                                               ORDER BY category_no";

            var dtcategories = ImportantFunctions.GetDataTable(query);
            
            #endregion

            #region create panels for Items
            
            var NewpnlItems = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("Category")).FirstOrDefault();
            
            int index = 0;

            foreach (DataRow item in dtcategories.Rows)
            {
                var Newlbls = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().Take(dtcategories.Rows.Count).ToList();
                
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
                
                // اسم الطاولة
                
                var NewlblitemName = NewpnlItems.Controls.OfType<GunaButton>().OrderBy(p => p.TabIndex).Where(p => p.Tag.ToString().Contains("CategoryName")).FirstOrDefault();
                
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
                    Text = item["category_name"].ToString(),
                    Name = "lbl_" + item["Id"].ToString(),
                    Size = NewlblitemName.Size,
                    ImageSize = NewlblitemName.Size,
                    OnHoverBaseColor = NewlblitemName.OnHoverBaseColor,
                    OnHoverForeColor = NewlblitemName.OnHoverForeColor
                };

                #endregion

                NewlblItemNameNew.Click += pictureBox1_Click;
                
                NewmainPanel.Controls.Add(NewlblItemNameNew);
                
                flowLayoutPanel1.Controls.Add(NewmainPanel);

                index++;
            }
            
            flowLayoutPanel1.Visible = true;
        }

        public void ChooseCategory(string CategoryId)
        {
            LoadItems(CategoryId);
        }

        public void ChooseItem(string itemId, bool? isParent = false)
        {
            bool isAddition = false;
            
            // اختيار حجم الصنف لو هو Parent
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

            // جلب بيانات المنتج
            var pr = uow.db.tbl_product.FirstOrDefault(p => p.Id == itemId);
            if (pr == null) return;

            // التحقق إذا المنتج additions
            if (uow.db.ProductAdditions.Any(p => p.IsDeleted != true && p.ProductId == itemId) || pr.tbl_categories.Is_Additions == true)
            {
                isAddition = true;
            }
            
            // إضافة المنتج كـ item عادي
            if (!isAddition)
            {
                isAdding = true;
                bool Exist = false;
                int index = -1;

                foreach (DataGridViewRow item in dgDetails.Rows)
                {
                    if (item.Cells[0].Value != null && item.Cells[0].Value.ToString() == itemId)
                    {
                        Exist = true;
                        index = item.Cells[0].RowIndex;
                        break;
                    }
                }

                if (!Exist)
                {
                    decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                    decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                    decimal totalAfterDis = Math.Round(pr.PriceList - disVal, 4, MidpointRounding.AwayFromZero);

                    string notes = "";
                    if (pr.SpicyNormalPopUp == true)
                    {
                        FrmChooseSpicyNormal f = new FrmChooseSpicyNormal(itemId);
                        f.ShowDialog();
                        if (normal != null)
                            notes = $"عدد القطع عادي ({normal}) , سبايسي ({spicy})";
                    }

                    dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, pr.PriceList, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true, notes, false, false, DateTime.Now.ToLongTimeString(), null, dgDetails.RowCount + 1);

                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();

                    cmb.DataSource = unitsIDList;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = pr.UnitId;

                    dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
                }
                else if (index != -1)
                {
                    decimal qu = 1 + Convert.ToDecimal(dgDetails.Rows[index].Cells[2].Value);
                    decimal unPrice = Convert.ToDecimal(dgDetails.Rows[index].Cells[4].Value);
                    decimal disPer = Convert.ToDecimal(dgDetails.Rows[index].Cells[dgvtDisPer.Name].Value);

                    dgDetails.Rows[index].Cells[2].Value = qu.ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtTotal.Name].Value = (qu * unPrice).ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtDisVal.Name].Value = (disPer * (qu * unPrice) / 100).ToString("G29");
                    dgDetails.Rows[index].Cells[dgvtTotalAfterDiscount.Name].Value = ((qu * unPrice) - (disPer * (qu * unPrice) / 100)).ToString("G29");

                    dgDetails.CurrentCell = dgDetails.Rows[index].Cells[dgvtQ.Name];
                    getBillTotal();
                }

                isAdding = false;
            }
            else // التعامل مع الـ additions
            {
                if (pr.tbl_categories.Is_Additions == true)
                {
                    if (dgDetails.CurrentRow == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("يرجي اختبار صنف لعمل اضافة عليه");
                        return;
                    }

                    decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                    decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);

                    var currentAddition = AdditionsList.FirstOrDefault(p => p.AdditionProductId == itemId && p.transactionProductId == dgDetails.CurrentRow.Cells[0].Value.ToString());
                    if (currentAddition == null)
                    {
                        trxAdditions add = new trxAdditions()
                        {
                            AdditionProductId = itemId,
                            AdditionProductName = pr.Name,
                            Id = Guid.NewGuid().ToString(),
                            quantity = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtQ.Name].Value),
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
                        };
                        AdditionsList.Add(add);
                    }
                    else
                    {
                        currentAddition.quantity += 1;
                        currentAddition.totalPrice = currentAddition.quantity * currentAddition.unitPrice;
                    }

                    getBillTotal();
                }
                else
                {
                    // إذا في AdditionsId من اختيار المستخدم
                    itemIdChoozen = null;
                    FrmChooseAdditions f = new FrmChooseAdditions(itemId);
                    f.ShowDialog();

                    if (AdditionsId == null) return;

                    int no = dgDetails.RowCount + 1;
                    decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                    decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                    decimal totalAfterDis = Math.Round(pr.PriceList - disVal, 4, MidpointRounding.AwayFromZero);

                    dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, pr.PriceList, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true, "", false, false, DateTime.Now.ToLongTimeString(), null, no);

                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();

                    cmb.DataSource = unitsIDList;
                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = pr.UnitId;
                    dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];

                    foreach (var addId in AdditionsId)
                    {
                        var add_ = uow.db.tbl_product.FirstOrDefault(p => p.Id == addId);
                        trxAdditions add = new trxAdditions()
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
                        };
                        AdditionsList.Add(add);
                    }

                    AdditionsId = null;
                    getBillTotal();
                }
            }
            
            // تحديث الإجمالي
            getBillTotal();
        }

        public void ChooseComponent(string Id)
        {
            var pr = uow.db.tbl_component.FirstOrDefault(p => p.Id == Id);
            if (pr == null) return;

            isAdding = true;

            // تحقق من وجود الصنف مسبقاً في الـ DataGridView
            var existingRow = dgDetails.Rows
                                .Cast<DataGridViewRow>()
                                .FirstOrDefault(r => r.Cells[0].Value?.ToString() == Id);

            if (existingRow == null)
            {
                decimal disPer = decimal.TryParse(txtDiscountPercentage.Text, out var dp) ? dp : 0;
                decimal price = pr.Price ?? 0;
                decimal disVal = Math.Round(disPer * price / 100, 2, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = Math.Round(price - disVal, 2, MidpointRounding.AwayFromZero);

                dgDetails.Rows.Add(
                    Id,
                    pr.Name,
                    1,
                    null,
                    price,
                    price,
                    disPer,
                    disVal.ToString("G29"),
                    totalAfterDis.ToString("G29"),
                    false,
                    "",
                    false,
                    false,
                    DateTime.Now.ToLongTimeString(),
                    null,
                    dgDetails.RowCount + 1
                );

                // إعداد ComboBox للوحدات
                var cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                var parentUnitId = pr.tbl_units?.ParentUnitId;
                var unitsIDList = uow.db.tbl_units
                                    .Where(p => p.Id == pr.UnitId
                                             || p.ParentUnitId == pr.UnitId
                                             || (p.ParentUnitId == parentUnitId && p.ParentUnitId != null)
                                             || p.Id == parentUnitId)
                                    .Distinct()
                                    .ToList();

                cmb.DataSource = unitsIDList;
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.Value = pr.UnitId;
            }
            else
            {
                // زيادة الكمية وحساب الإجمالي
                if (int.TryParse(existingRow.Cells[2].Value?.ToString(), out int qu) &&
                    decimal.TryParse(existingRow.Cells[4].Value?.ToString(), out decimal unPrice))
                {
                    qu += 1;
                    existingRow.Cells[2].Value = qu.ToString("G29");
                    existingRow.Cells[dgvtTotal.Name].Value = (qu * unPrice).ToString("G29");
                }

                getBillTotal();
            }

            isAdding = false;
        }

        private void CalculateTimeRows()
        {
            // تحقق من وجود أي صف فعلي ليس NewRow
            var dataRows = dgDetails.Rows.Cast<DataGridViewRow>()
                             .Where(r => !r.IsNewRow)
                             .ToList();

            if (dataRows.Count == 0) return;

            // الصفوف اللي الوحدة بتاعتها "ساعة"
            var rows = dataRows
                       .Where(row => row.Cells[cmbUnitId.Name]?.FormattedValue?.ToString() == "ساعة")
                       .ToList();

            foreach (var row in rows)
            {
                // جلب transactionId أو barcode من الصف
                string txId = row.Cells[barcode.Name]?.Value?.ToString();

                if (string.IsNullOrEmpty(txId)) continue;
                
                var transaction = uow.db.tbl_sale_bill_transactions
                    .FirstOrDefault(x => x.sale_bill_Id == currentBillId && x.Product_Id == txId);

                if (transaction == null) continue;

                // حساب الوقت الكلي
                decimal totalMinutes = transaction.TotalMinutes ?? 0;

                if (transaction.IsTimeStop == false && transaction.TimeStartCurrentSession != null)
                {
                    totalMinutes += (decimal)(DateTime.Now - transaction.TimeStartCurrentSession.Value).TotalMinutes;
                }

                decimal hours = totalMinutes / 60;

                //// أقل حد للساعات
                //if (hours < 0.5m)
                //    hours = 0.5m;

                decimal price = decimal.TryParse(row.Cells[dgvtPrice.Name]?.Value?.ToString(), out var p) ? p : 0;

                decimal quantity = Math.Round(hours, 2);
                decimal total = quantity * price;

                decimal disPer = decimal.TryParse(row.Cells[dgvtDisPer.Name]?.Value?.ToString(), out var dp) ? dp : 0;
                decimal disVal = Math.Round(total * disPer / 100, 2);
                decimal totalAfterDiscount = total - disVal;

                // تحديث الجريد
                row.Cells[dgvtQ.Name].Value = quantity;
                row.Cells[dgvtTotal.Name].Value = total;
                row.Cells[dgvtDisVal.Name].Value = disVal;
                row.Cells[dgvtTotalAfterDiscount.Name].Value = totalAfterDiscount;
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

                txtDiscountPercentage.Text = (Math.Round(disPercent, 2, MidpointRounding.AwayFromZero)).ToString("G29");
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

                if (txtDiscountPercentage.Focused)
                {
                    foreach (DataGridViewRow row in dgDetails.Rows)
                    {
                        row.Cells[dgvtDisPer.Name].Value = DiscountPercentage;
                        decimal itemTotal = decimal.Parse(row.Cells[dgvtTotal.Name].Value.ToString());
                        row.Cells[dgvtDisVal.Name].Value = Math.Round(DiscountPercentage * itemTotal / 100).ToString("G29");
                    }
                }

                txtDiscountValue.Text = (Math.Round(disValue, 2, MidpointRounding.AwayFromZero)).ToString("G29");
                inAccountLoop = false;
            }
            catch
            {
                inAccountLoop = false;
            }
        }

        private void getBillTotal(bool WithoutCalcDis = false)
        {
            if (inAccountLoop) return;

            decimal ItemsTotal = 0;


            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                if (row.IsNewRow) continue;

                var cellValue = row.Cells[dgvtTotal.Name]?.Value;
                if (cellValue == null) continue;

                if (decimal.TryParse(cellValue.ToString(), out decimal total))
                {
                    ItemsTotal += total.removeZeros();
                }
            }
            
            decimal AdditionsTotal = AdditionsList.Sum(x => x.totalPrice ?? 0);

            decimal BillTotal = ItemsTotal + AdditionsTotal;

            txtTotal.Text = Math.Round(BillTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();

            if (!WithoutCalcDis)
                RefreshDiscountValue();

            GetFinal();

            try
            {
                if (Program.lineDisplay != null && Program.lineDisplay.State == ControlState.Busy)
                {
                    Program.lineDisplay.ClearText();
                    Program.lineDisplay.DisplayText("Total : " + txtFinal.Text + " L.E");
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("خطأ في Line Display: " + ex.Message);
            }
        }

        private void GetFinal()
        {
            try
            {
                Final = AfterDiscount.removeZeros();
                txtFinal.Text = (Math.Round(Final, 2, MidpointRounding.AwayFromZero)).removeZeros().ToString();
                if (Program.lineDisplay != null)
                {
                    Program.lineDisplay.ClearText();
                    Program.lineDisplay.DisplayText("Total : " + txtFinal.Text + " L.E");
                }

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

        private decimal TryParseDecimal(object value)
        {
            return decimal.TryParse(value?.ToString(), out decimal result) ? result : 0;
        }

        private bool TryParseBool(object value)
        {
            return bool.TryParse(value?.ToString(), out bool result) && result;
        }

        private DateTime TryParseDate(object value)
        {
            return DateTime.TryParse(value?.ToString(), out DateTime result) ? result : DateTime.Now;
        }

        private decimal SafeRound(string text)
        {
            return Math.Round(SafeParseDecimal(text), 4).removeZeros();
        }

        private decimal SafeParseDecimal(string text)
        {
            return decimal.TryParse(text, out decimal result) ? result : 0;
        }

        public async Task<bool> CreateNewOrderNewAsync(Entities dbContext, tbl_clients client, object sender)
        {
            try
            {
                // حساب الإجمالي قبل إنشاء الفاتورة
                getBillTotal();

                int No = 1;
                var saleBillTransactions = new List<SaleBillTransactionDto>();

                #region Main Transactions
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    string trxId = row.Cells[dgvtTransactionId.Name]?.Value?.ToString();
                    string itemId = row.Cells[0]?.Value?.ToString();
                    string itemName = row.Cells[1]?.Value?.ToString();
                    string unitId = row.Cells[3]?.Value?.ToString();
                    string notes = row.Cells[dgvtNotes.Name]?.Value?.ToString() ?? "";

                    decimal quantity = TryParseDecimal(row.Cells[2]?.Value);
                    decimal unitPrice = TryParseDecimal(row.Cells[4]?.Value);
                    decimal disPer = TryParseDecimal(row.Cells[dgvtDisPer.Name]?.Value);
                    decimal disVal = TryParseDecimal(row.Cells[dgvtDisVal.Name]?.Value);
                    bool isItem = TryParseBool(row.Cells[dgvchIsItem.Name]?.Value);
                    bool timeStop = TryParseBool(row.Cells[dgvChIsTimeStop.Name]?.Value);
                    DateTime addedDate = TryParseDate(row.Cells[dgvtAddedDateToCalcTime.Name]?.Value);

                    saleBillTransactions.Add(new SaleBillTransactionDto
                    {
                        Id = trxId,
                        ComponentID = isItem ? null : itemId,
                        DiscountPercent = disPer,
                        DiscountValue = disVal,
                        ItemId = isItem ? itemId : null,
                        name = itemName,
                        notes = notes,
                        Quantity = quantity,
                        relatedTrxID = null,
                        RowNo = No++,
                        UnitId = unitId,
                        UnitPrice = unitPrice,
                        KitchenPrinded = Program.Machine.PrintKitchen == true || Program.Machine.Print_Usage == true,
                        TimeStop = timeStop,
                        AddedDate = addedDate
                    });
                }
                #endregion

                #region Additions
                var saleBillAdditions = new List<SaleBillTransactionDto>();
                foreach (trxAdditions ad in AdditionsList)
                {
                    var parentRow = dgDetails.Rows.Cast<DataGridViewRow>()
                        .FirstOrDefault(r => r.Cells[dgvtRowCount.Name]?.Value?.ToString() == ad.ItemRowNo.ToString());
                    if (parentRow == null) continue;

                    saleBillAdditions.Add(new SaleBillTransactionDto
                    {
                        Id = ad.Id,
                        ComponentID = null,
                        DiscountPercent = 0,
                        DiscountValue = 0,
                        ItemId = ad.AdditionProductId,
                        name = ad.AdditionProductName,
                        notes = "",
                        Quantity = ad.quantity ?? 0,
                        relatedTrxID = null,
                        RowNo = No++,
                        RelatedItemId = parentRow.Cells[0]?.Value?.ToString(),
                        RelatedRowNo = dgDetails.Rows.IndexOf(parentRow) + 1,
                        UnitPrice = ad.unitPrice ?? 0,
                        UnitId = ad.unitId,
                        KitchenPrinded = Program.Machine.PrintKitchen == true || Program.Machine.Print_Usage == true,
                        TimeStop = false
                    });
                }
                #endregion

                #region Prepare SaleBillDto
                var billDto = new SaleBillDto
                {
                    StoreId = cmbStores.SelectedValue?.ToString(),
                    type = -1,
                    Printed = false,
                    User_Id = Program.Casher_Id,
                    BranchId = Program.currentBranch.Id,
                    Session_Id = AdminEditBillId != null && oldBillSessionId != null ? oldBillSessionId : currentBillId != null && oldBillIsDone == true && oldBillSessionId != null ? oldBillSessionId : Program.Session_Id,
                    Client_Id = client?.Id,
                    Client_Name = client?.client_name,
                    Client_Phone = client?.client_phone,
                    Client_Address = client?.client_address,
                    Total = SafeRound(txtTotal.Text),
                    DiscountPercent = SafeRound(txtDiscountPercentage.Text),
                    DiscountValue = SafeRound(txtDiscountValue.Text),
                    Service = 0,
                    VatPercent = 0,
                    VatValue = 0,
                    ChargingCost = 0,
                    FinalValue = SafeRound(txtFinal.Text),
                    CashPaid = cashPAid ?? 0,
                    VisaPaid = VisaPaid ?? 0,
                    RestPaid = 0,
                    Paid = PAid ?? SafeParseDecimal(txtPaid.Text),
                    Rest = PAid == null ? 0 : ((PAid - SafeParseDecimal(txtPaid.Text)) ?? 0),
                    paymentTypeId = 1,
                    Is_Cash = rdbCash.Checked,
                    SalaCaptinId = null,
                    TableId = null,
                    IsDone = false,
                    CountIsSessionNotTimes = Program.currentBranch.CountIsSessionNotTimes,
                    UseBillTypeInDailyCounts = Program.Machine.UseBillTypeInDailyCounts,
                    Transactions = saleBillTransactions,
                    Additions = saleBillAdditions,
                    DeviceId = _RoomId,
                    BillDate = dateTimePicker1.Value
                };
                #endregion

                // حفظ الفاتورة بشكل Async
                var bus = CreateSaleBillBusiness();

                var saleBillResult = await bus.AddEditSaleBillAsync(AdminEditBillId ?? currentBillId, uow.SysK, billDto);
                
                // تحويل لـ object بيخلي الـ Compiler يسمح بفحص النوع وقت التشغيل (Runtime)
                if ((object)saleBillResult is string msg)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(msg);
                    return false;
                }

                if (saleBillResult is tbl_SaleBills newBill)
                {
                    var billInDb = await dbContext.tbl_SaleBills.FindAsync(newBill.Id, uow.SysK);
                    if (billInDb != null)
                    {
                        billInDb.IsDone = (btnOrder.Text == "END" && sender == btnOrder);
                        await dbContext.SaveChangesAsync();
                    }

                    if (!(sender == btnEditOrder))
                        currentBillId = newBill.Id;

                    // سجل اللوج
                    await Task.Run(() =>
                    {
                        d.InsertIntoLog(
                            "tbl_SaleBills",
                            " شاشة البيع ",
                            sender == btnEditOrder ? "تعديل اوردر" : "اضافة اوردر",
                            sender == btnEditOrder
                                ? "تعديل بيانات اوردر ورقم الفاتورة هو " + newBill.Count
                                : "عمل اوردر ورقم الفاتورة هو " + newBill.Count,
                            null,
                            null,
                            newBill.Id
                        );
                    });

                    // الطباعة حسب الإعدادات
                    if (Program.Machine.PrintKitchen == true) ReportFunctions.printBoon(billInDb);
                    if (Program.Machine.Print_Usage == true && type != 2) ReportFunctions.printReciveBoon(billInDb);
                    if (type == 2 && btnOrder.Text == "END" && sender == btnOrder) ReportFunctions.printSaleBill2(billInDb);

                    // تحديث الواجهة بعد الحفظ
                    if (sender == btnOrder && btnOrder.Text == "END") reset();
                    else getUnFinishedOrderData(billInDb.Id);
                }

                // إذا كان تعديل
                if (AdminEditBillId != null)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("تم تعديل الفاتورة!!", "Success!!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }

                return true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    "حدث خطأ برجاء محاولة مره اخري وناسف لعمل الفاتورة من الاول\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }

        private void getUnFinishedOrderData(string id)
        {
            try
            {
                isLoadingOldBill = true;
                isAdding = true;
                btnOrder.Text = "END";
                btnEditOrder.Visible = true;
                btnEditOrder.Enabled = true;

                AdditionsList.Clear();
                
                userHavePermission = uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 127) || Convert.ToBoolean(Program.CurrentUser.Is_Admin);

                var bill = uow.db.tbl_SaleBills
                             .Include("tbl_sale_bill_transactions.tbl_units")
                             .Include("tbl_sale_bill_transactions.tbl_product")
                             .Include("tbl_sale_bill_transactions.tbl_component")
                             .FirstOrDefault(p => p.Id == id);

                if (bill == null)
                {
                    MessageBox.Show("الفاتورة غير موجودة");
                    return;
                }

                txtCount.Text = bill.Count.ToString() ?? "0";
                txtCountPerSession.Text = bill.CountPerSession?.ToString() ?? "0";

                rdbCash.Checked = bill.Is_Cash == true;
                rdbVisa.Checked = bill.Is_Cash != true;

                oldBillSessionId = bill.Session_Id;
                oldBillIsDone = bill.IsDone;

                dateTimePicker1.Value = bill.Date;
                dgDetails.Rows.Clear();

                #region Main Transactions

                var mainTransactions = bill.tbl_sale_bill_transactions
                    .Where(p => p.IsDeleted != true && p.RelatedTransactionId == null)
                    .OrderBy(p => p.No)
                    .ToList();

                foreach (var tx in mainTransactions)
                {
                    bool isProduct = tx.Product_Id != null;

                    dgDetails.Rows.Add(
                        isProduct ? tx.Product_Id : tx.ComponentId,
                        isProduct ? tx.tbl_product?.Name : tx.tbl_component?.Name,
                        tx.Quantity?.ToString("G29") ?? "0",
                        null,
                        tx.UnitPrice?.ToString("G29") ?? "0",
                        tx.TotalBeforeDiscont?.ToString("G29") ?? "0",
                        tx.DiscountPercent?.ToString("G29") ?? "0",
                        tx.DiscountValue?.ToString("G29") ?? "0",
                        tx.TotalPrice?.ToString("G29") ?? "0",
                        isProduct,
                        tx.Notes ?? "",
                        false,
                        tx.IsTimeStop ?? false,
                        tx.AddedDate ?? bill.Date,
                        tx.Id,
                        tx.No
                    );

                    var row = dgDetails.Rows[dgDetails.Rows.Count - 1];
                    var cmb = row.Cells[3] as DataGridViewComboBoxCell;

                    if (cmb != null)
                    {
                        var parentUnitId = tx.tbl_units?.ParentUnitId;

                        var unitsList = uow.db.tbl_units
                            .Where(p =>
                                p.Id == tx.UnitId ||
                                p.ParentUnitId == tx.UnitId ||
                                (parentUnitId != null && p.ParentUnitId == parentUnitId) ||
                                p.Id == parentUnitId)
                            .Distinct()
                            .ToList();

                        cmb.DataSource = unitsList;
                        cmb.DisplayMember = "Name";
                        cmb.ValueMember = "Id";
                        cmb.Value = tx.UnitId;
                    }
                }

                #endregion

                #region Additions

                var additionTransactions = bill.tbl_sale_bill_transactions
                    .Where(p => p.IsDeleted != true && p.RelatedTransactionId != null)
                    .OrderBy(p => p.No)
                    .ToList();

                foreach (var tx in additionTransactions)
                {
                    var mainTrx = mainTransactions
                                  .FirstOrDefault(p => p.Id == tx.RelatedTransactionId);

                    if (mainTrx == null) continue;

                    AdditionsList.Add(new trxAdditions
                    {
                        AdditionProductId = tx.Product_Id,
                        AdditionProductName = tx.Name,
                        Id = tx.Id,
                        quantity = tx.Quantity,
                        totalPrice = tx.TotalPrice ?? 0,
                        transactionId = tx.RelatedTransactionId,
                        transactionLineNo = mainTrx.No,
                        unitPrice = tx.UnitPrice ?? 0,
                        transactionProductId = mainTrx.Product_Id,
                        transactionProductName = mainTrx.Name
                    });
                }

                #endregion

                #region Totals

                decimal itemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    decimal.TryParse(row.Cells[dgvtTotal.Name].Value?.ToString(), out decimal rowTotal);
                    itemsTotal += rowTotal;
                }

                decimal additionsTotal = AdditionsList.Sum(p => p.totalPrice ?? 0);

                decimal billTotal = itemsTotal + additionsTotal;

                txtTotal.Text = billTotal.ToString("G29");
                txtFinal.Text = billTotal.ToString("G29");
                txtPaid.Text = billTotal.ToString("G29");

                txtDiscountPercentage.Text = bill.DiscountPercent?.removeZeros().ToString() ?? "0";
                txtDiscountValue.Text = bill.DiscountValue?.removeZeros().ToString() ?? "0";
                txtRest.Text = bill.Rest?.removeZeros().ToString() ?? "0";

                #endregion

                checkEdit();

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحميل الفاتورة:\n" + ex.Message);
            }
            finally
            {
                isAdding = false;
                isLoadingOldBill = false;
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
                }
            }
            else
            {
                dgDetails.AllowUserToDeleteRows = true;
                panel2.Enabled = true;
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

        private List<trxAdditions> itemTransaction_Local(DataGridViewRow row)
        {
            if (row == null || row.Cells[0].Value == null)
                return new List<trxAdditions>();

            int rowNo = Convert.ToInt32(row.Cells[dgvtRowCount.Name].Value);

            // جلب الإضافات المرتبطة بهذا الصف من القائمة المحلية
            var list = AdditionsList.Where(x => x.ItemRowNo == rowNo).ToList();

            return list;
        }
        
        private void UpClick(object sender, EventArgs e)
        {
            if (((Button)sender).AccessibleName == "1000")
            {

                panelitemsMaster = true;
                ScrollValue -= PanelItemsMaster.VerticalScroll.LargeChange;
            }
            else
            {
                ScrollValue -= flowLayoutPanel1.VerticalScroll.LargeChange;
            }
        }

        private void DownClick(object sender, EventArgs e)
        {
            if (((Button)sender).AccessibleName == "2000")
            {
                panelitemsMaster = true;
                ScrollValue += PanelItemsMaster.VerticalScroll.LargeChange;
            }
            else
            {
                ScrollValue += flowLayoutPanel1.VerticalScroll.LargeChange;
            }
        }

        public int ScrollValue
        {
            get
            {
                return scrollValue;
            }
            set
            {
                scrollValue = value;

                if (panelitemsMaster == true)
                {
                    if (scrollValue < PanelItemsMaster.VerticalScroll.Minimum)
                    {
                        scrollValue = PanelItemsMaster.VerticalScroll.Minimum;
                    }
                    if (scrollValue > PanelItemsMaster.VerticalScroll.Maximum)
                    {
                        scrollValue = PanelItemsMaster.VerticalScroll.Maximum;
                    }

                    PanelItemsMaster.VerticalScroll.Value = scrollValue;
                    PanelItemsMaster.PerformLayout();
                    panelitemsMaster = false;
                }
                else
                {
                    if (scrollValue < flowLayoutPanel1.VerticalScroll.Minimum)
                    {
                        scrollValue = flowLayoutPanel1.VerticalScroll.Minimum;
                    }
                    if (scrollValue > flowLayoutPanel1.VerticalScroll.Maximum)
                    {
                        scrollValue = flowLayoutPanel1.VerticalScroll.Maximum;
                    }
                    flowLayoutPanel1.VerticalScroll.Value = scrollValue;
                    flowLayoutPanel1.PerformLayout();
                }
            }
        }

        public void LoadItems(string categoryId = null)
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();
            
            #region Get Products As Query with Eager Loading
            IQueryable<tbl_product> products;

            if (categoryId == null)
            {
                products = uow.db.tbl_product
                                  .Include("tbl_categories")
                                  .Include("tbl_products_parents")
                                  .Where(p => p.Deleted != true
                                           && p.IsNotVisible != true
                                           && p.tbl_categories.isVisable != false);
            }
            else
            {
                products = uow.db.tbl_product
                                  .Include("tbl_categories")
                                  .Include("tbl_products_parents")
                                  .Where(p => p.Deleted != true
                                           && p.IsNotVisible != true
                                           && p.tbl_categories.isVisable != false
                                           && (p.Category_Id == categoryId || categoryId == null));
            }
            #endregion

            // ✅ الفلترة بالبحث
            string searchText = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(categoryId))
            {
                if (!string.IsNullOrEmpty(searchText))
                {
                    var names = searchText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string keyword in names)
                    {
                        string temp = keyword; // لتجنب مشاكل الـ closure
                        products = products.Where(p => p.Name.Contains(temp) || p.Barcode == temp);
                    }
                }
            }
            else
            {
                products = products.Where(p => p.Category_Id == categoryId);
            }

            // Load parent items
            var haveParentItems = uow.db.tbl_product
                                             .Where(p => p.parent_Id != null
                                                      && p.Deleted != true
                                                      && p.Category_Id == categoryId)
                                             .Select(x => new { x.Id, x.parent_Id })
                                             .ToList();

            #region get all items for selected Category
            var ItemsX = products
                         .Select(x => new
                         {
                             x.Id,
                             x.No,
                             x.Name,
                             Image = x.ImagePath,
                             x.PriceList,
                             x.parent_Id,
                             ParentName = x.tbl_products_parents != null ? x.tbl_products_parents.Name : null
                         })
                         .OrderBy(p => p.No)
                         .Take(2000)
                         .ToList();
            #endregion

            // Create panels for Items
            int index = 0;
            List<string> parentChoosenlst = new List<string>();
            CustomControls.CustomTakeAwaySaleBillPanel[] itemPnls = new CustomControls.CustomTakeAwaySaleBillPanel[ItemsX.Count];

            foreach (var item in ItemsX)
            {
                string parentId = item.parent_Id;
                if (haveParentItems.Select(x => x.Id).Contains(item.Id))
                {
                    if (parentChoosenlst.Contains(parentId))
                        continue;
                    parentChoosenlst.Add(parentId);
                }

                CustomControls.CustomTakeAwaySaleBillPanel pnlItem = new CustomControls.CustomTakeAwaySaleBillPanel()
                {
                    Name = parentId == null ? item.Id : parentId,
                    AccessibleName = item.Id,
                    AccessibleDescription = parentId == null ? "" : "P",
                    Tag = "Item",
                    Title = parentId == null ? item.Name : item.ParentName,
                    Price = parentId == null ? item.PriceList.ToString() : "",
                    ShowPrice = parentId == null,
                    ImagePath = item.Image == null ? "" : imagePath + item.Image,
                };

                foreach (Control c in pnlItem.Controls)
                {
                    foreach (Control cc in c.Controls)
                    {
                        cc.Click += label90_Click;
                    }
                }

                itemPnls[index] = pnlItem;
                index++;
            }

            PanelItemsMaster.Controls.AddRange(itemPnls);
            PanelItemsMaster.Visible = true;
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

        private SaleBillBusiness CreateSaleBillBusiness()
        {
            return new SaleBillBusiness(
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

        private void button1_Click(object sender, EventArgs e)
        {
            new frmMenuItem().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 2;
            ChooseType();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 1;
            ChooseType();
        }

        private async void btnOrder_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // منع الضغط المزدوج أو الزر مخفي بالفعل
            if (isOrderProcessing || !btn.Visible) return;

            isOrderProcessing = true;
            btn.Enabled = false;
            btn.Visible = false;

            try
            {
                // تحقق من وجود أصناف
                if (dgDetails.RowCount == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("يرجي إضافة الأصناف أولا");
                    return;
                }

                #region Validate Totals Panels
                foreach (var panel in panelTotals.Controls.OfType<Panel>())
                {
                    if (panel.Controls.OfType<TextBox>().Any(p => string.IsNullOrWhiteSpace(p.Text)))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            "تأكد من إدخال حسابات الفاتورة وعدم وجود خانات فارغة");
                        return;
                    }
                }
                #endregion

                #region Payment Handling (Cash/Visa)
                try
                {
                    if (rdbVisa.Checked)
                        VisaPaid = Convert.ToDecimal(txtPaid.Text);
                    else if (rdbCash.Checked)
                        cashPAid = Convert.ToDecimal(txtPaid.Text);
                    else if (rbVisaCash.Checked)
                    {
                        if (!decimal.TryParse(txtFinal.Text, out decimal finalValue))
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show("قيمة الإجمالي غير صحيحة");
                            return;
                        }

                        new frmVisaCashPayment(finalValue).ShowDialog();

                        if (cashPAid == null || VisaPaid == null)
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show("تأكد من المبلغ المدفوع");
                            cashPAid = null;
                            VisaPaid = null;
                            return;
                        }
                    }
                }
                catch
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("القيم المدخلة في المدفوع غير صحيحة");
                    return;
                }
                #endregion

                #region Create / Edit Order Async
                bool result = false;

                // وقف التايمرات أثناء الحفظ
                timer1.Stop();
                timo.Stop();

                try
                {
                    result = await CreateNewOrderNewAsync(uow.db, null, sender);
                }
                finally
                {
                    // شغلهم تاني مهما حصل
                    timer1.Start();
                    timo.Start();
                }

                if (!result)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء إنشاء الطلب");
                    return;
                }
                #endregion

                #region Reset / Refresh
                PAid = null;
                cashPAid = null;
                VisaPaid = null;
                AdditionsList.Clear();
                getBillTotal();

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    sender == btnEditOrder ? "تم تعديل الفاتورة!!" : "تم إضافة الطلب",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                #endregion
            }
            finally
            {
                isOrderProcessing = false;

                // بعد انتهاء كل العمليات سواء تعديل أو End، اعادة تفعيل الزرار وإظهاره
                btn.Enabled = true;
                btn.Visible = true;
            }
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            LoadComponents();
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("يرجي تحديد صف", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var currentRow = dgDetails.CurrentRow;

            // حالة الفاتورة الجديدة (لم يتم حفظها بعد)
            if (currentBillId == null)
            {
                dgDetails.Rows.Remove(currentRow);
                getBillTotal();
                return;
            }

            // حالة تعديل فاتورة موجودة
            if (currentRow.Cells[0].Value == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("يرجي تحديد صف صحيح", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // نجلب المعاملات المرتبطة بالصف من قائمة محلية وليس مباشرة من DbContext
                var billTxList = itemTransaction_Local(currentRow);

                if (billTxList == null || billTxList.Count == 0)
                {
                    dgDetails.Rows.Remove(currentRow);
                    getBillTotal();
                    return;
                }

                // تحقق من صلاحية المستخدم قبل الحذف
                if (userHavePermission || ImportantFunctions.CheckPermission(sender))
                {
                    dgDetails.Rows.Remove(currentRow);
                    getBillTotal();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("ليس لديك صلاحية لحذف هذا الصف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            //reset();
            AdditionsList.Clear();
            getBillTotal();
        }
        
        private void button28_Click(object sender, EventArgs e)
        {
            setQuantity(((Button)sender).Tag.ToString());
            getBillTotal();
        }

        private async void btnStopTime_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("برجاء تحديد الصف الخاص بالصنف ",
                 "تنبيه",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Warning);
                return;
            }

            // تأكد إن الوحدة = ساعة
            if (dgDetails.CurrentRow.Cells[cmbUnitId.Name].FormattedValue?.ToString() != "ساعة")
                return;

            string txId = dgDetails.CurrentRow.Cells[barcode.Name].Value?.ToString();
            if (string.IsNullOrEmpty(txId)) return;

            using (var transaction = uow.db.Database.BeginTransaction())
            {
                try
                {
                    // جلب المعاملة من قاعدة البيانات بشكل Async
                    var trx = await uow.db.tbl_sale_bill_transactions
                        .FirstOrDefaultAsync(p => p.sale_bill_Id == currentBillId && p.Product_Id == txId);

                    if (trx == null)
                        return;

                    // قلب الحالة
                    trx.IsTimeStop = !(trx.IsTimeStop ?? false);

                    // حفظ التغييرات في قاعدة البيانات بشكل Async
                    await uow.db.SaveChangesAsync();

                    // Commit الترانزاكشن
                    transaction.Commit();

                    // =========================
                    // تسجيل ServerChanges
                    // =========================
                    var serverChanges = new List<ServerChangeDTO>
                                                                {
                                                                    new ServerChangeDTO
                                                                    {
                                                                        connectionStr = uow.CS,
                                                                        action = ServerAction.Update,
                                                                        tableName = "tbl_sale_bill_transactions",
                                                                        keysValues = new List<KeyValuePair<string, string>>
                                                                        {
                                                                            new KeyValuePair<string, string>("Id", trx.Id)
                                                                        },
                                                                        machineId = uow.MachineId,
                                                                        synchronization = uow.sync,
                                                                        pos = uow.pos,
                                                                        SysK = uow.SysK
                                                                    }
                                                                };


                    foreach (var sc in serverChanges)
                        ServerChanges.SaveServerChanges(sc);

                    // =========================
                    // تسجيل Log
                    // =========================
                    await Task.Run(() =>
                    {
                        d.InsertIntoLog(
                            "tbl_sale_bill_transactions",
                            "شاشة البيع",
                            "تغيير حالة الوقت",
                            $"تم تغيير حالة الوقت للمنتج {txId} في الفاتورة {currentBillId} إلى {(trx.IsTimeStop == true ? "إيقاف" : "تشغيل")}",
                            null,
                            null,
                            currentBillId
                        );
                    });

                    // =========================
                    // تحديث واجهة المستخدم
                    // =========================
                    dgDetails.CurrentRow.Cells[dgvChIsTimeStop.Name].Value = trx.IsTimeStop;

                    bool isTimeStop = trx.IsTimeStop ?? false;
                    btnStopTime.Text = isTimeStop ? "تشغيل الوقت" : "إيقاف الوقت";
                    btnStopTime.BackColor = isTimeStop ? Color.Green : Color.Red;

                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        isTimeStop ? "تم إيقاف الوقت لهذا الصنف" : "تم تشغيل الوقت لهذا الصنف",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    DevExpress.XtraEditors.XtraMessageBox.Show(
                        "حدث خطأ أثناء تغيير حالة الوقت:\n" + ex.Message,
                        "خطأ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region TextBoxes

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            GetPaidAndRest();
        }

        private void txtDeliveryService_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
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

        private void txtDiscountValue_TextChanged_1(object sender, EventArgs e)
        {
            if (txtDiscountValue.Focused)
            {
                getDiscountPerAndValue();
            }
        }

        private void txtDiscountPercentage_DoubleClick(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            txtDiscountPercentage.ReadOnly = false;
            dgvtPrice.ReadOnly = false;
            txtDiscountValue.ReadOnly = false;
            ((TextBox)sender).Focus();
        }

        private void txtDiscountPercentage_TextChanged(object sender, EventArgs e)
        {
            if (txtDiscountPercentage.Focused)
                getDiscountPerAndValue();
        }

        #endregion

        #region DataGridView

        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                getBillTotal();
            }
            catch { }
        }

        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            getBillTotal();
        }

        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column1_KeyPress);
            if (dgDetails.CurrentCell.ColumnIndex == dgvtQ.Index || dgDetails.CurrentCell.ColumnIndex == dgvtPrice.Index || dgDetails.CurrentCell.ColumnIndex == dgvtTotal.Index || dgDetails.CurrentCell.ColumnIndex == dgvtTotalAfterDiscount.Index || dgDetails.CurrentCell.ColumnIndex == dgvtDisPer.Index || dgDetails.CurrentCell.ColumnIndex == dgvtDisVal.Index) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column1_KeyPress);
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

                }
            }
        }

        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isLoadingOldBill == false)
            {
                try
                {
                    if (dgDetails.Columns[e.ColumnIndex].Name == dgvtTotal.Name)
                    {
                        return;
                    }
                    if (dgDetails.Columns[e.ColumnIndex].Name == cmbUnitId.Name)
                    {
                        getBillTotal();
                    }
                    if (!isAdding)
                    {
                        var itemTx = itemTransaction(dgDetails.Rows.IndexOf(dgDetails.CurrentRow));
                        if (itemTx == null || itemTx.Count() == 0 || userHavePermission || txtDiscountPercentage.Focused)
                        {
                            if (e.ColumnIndex == cmbUnitId.Index)
                            {
                                string UnitId = dgDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                                tbl_units ItemUnit = null;
                                decimal ItemUnitPrice = 0;
                                bool isItem = (bool)dgDetails.Rows[e.RowIndex].Cells[dgvchIsItem.Name].Value;
                                string ItemId = dgDetails.Rows[e.RowIndex].Cells[0].Value.ToString();
                                if (isItem)
                                {
                                    var x = uow.db.tbl_product.FirstOrDefault(p => p.Id == ItemId);
                                    ItemUnit = x.tbl_units;
                                    ItemUnitPrice = x.PriceList;
                                }
                                else
                                {
                                    var x = uow.db.tbl_component.FirstOrDefault(p => p.Id == ItemId);
                                    ItemUnit = x.tbl_units;
                                    ItemUnitPrice = x.Price.Value;
                                }
                                if (UnitId == ItemUnit.Id)
                                {
                                    dgDetails.Rows[e.RowIndex].Cells[4].Value = ItemUnitPrice;
                                }
                                else
                                {
                                    var newUnit = uow.db.tbl_units.FirstOrDefault(p => p.Id == UnitId);
                                    decimal PriceForMainUnit = ItemUnitPrice / ItemUnit.QuantityFromParent.Value;
                                    decimal newPrice = PriceForMainUnit * newUnit.QuantityFromParent.Value;
                                    dgDetails.Rows[e.RowIndex].Cells[4].Value = newPrice.ToString("G29");
                                }
                                dgDetails.Rows[e.RowIndex].Cells[dgvtTotal.Name].Value = (Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[4].Value) * Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[2].Value)).ToString("G29");
                            }

                            decimal Quantity = Convert.ToDecimal(dgDetails.CurrentRow.Cells[2].Value);
                            decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[4].Value);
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


                                if (Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[2].Value) < itemTx.FirstOrDefault().Quantity && dgDetails.Rows[e.RowIndex].Cells[cmbUnitId.Name].FormattedValue.ToString() != "ساعة")
                                {
                                    DevExpress.XtraEditors.XtraMessageBox.Show("لا يمكن تقليل كميات الاصناف السابقة, برجاء مراجعة المالك");
                                    dgDetails.Rows[e.RowIndex].Cells[2].Value = itemTx.FirstOrDefault().Quantity.Value.ToString("G29");
                                }

                                decimal Quantity = Convert.ToDecimal(dgDetails.CurrentRow.Cells[2].Value);
                                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[4].Value);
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
                catch (Exception ex)
                {
                    //DevExpress.XtraEditors.XtraMessageBox.Show("CellValueChanged   " + ex.Message + " \n" + ex.InnerException?.Message ?? "");
                }
            }
        }

        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvtQ.Index || e.ColumnIndex == dgvtPrice.Index || e.ColumnIndex == dgvtDisPer.Index || e.ColumnIndex == dgvtDisVal.Index || e.ColumnIndex == dgvtTotal.Index || e.ColumnIndex == dgvtTotalAfterDiscount.Index)
            {
                string txt = dgDetails.CurrentRow.Cells[e.ColumnIndex].Value?.ToString();
                if (txt == ".")
                {
                    dgDetails.CurrentRow.Cells[e.ColumnIndex].Value = 1;
                }
            }

            if (dgDetails.Columns[e.ColumnIndex].Name == dgvtQ.Name)
            {

                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value);
                decimal Q = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtQ.Name].Value);
                dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Q * Price;
            }

            if (dgDetails.Columns[e.ColumnIndex].Name == dgvtPrice.Name)
            {

                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value);
                decimal Q = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtQ.Name].Value);
                dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Q * Price;
            }

            if (dgDetails.Columns[e.ColumnIndex].Name == dgvtTotal.Name)
            {
                decimal Total = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value);
                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[dgvtPrice.Name].Value);
                decimal Q = (Total / (Price == 0 ? 1 : Price));
                dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = Q;
            }

            if (e.ColumnIndex == dgvtQ.Index)
            {
                btnOrder.Focus();
            }
            
            getBillTotal();
        }

        private void dgDetails_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (currentBillId != null && ImportantFunctions.CheckPermission(btnDeleteRow) == false)
            {
                e.Cancel = true;
                return;
            }
        }

        private void dgDetails_SelectionChanged(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow.Cells[cmbUnitId.Name].FormattedValue.ToString() == "ساعة")
            {
                btnStopTime.Visible = true;
                if (Convert.ToBoolean(dgDetails.CurrentRow.Cells[dgvChIsTimeStop.Name].Value))
                {
                    btnStopTime.Enabled = false;
                }
                else
                {
                    btnStopTime.Enabled = true;
                }
            }
            else
            {
                btnStopTime.Visible = false;
            }
        }

        private void dgDetails_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgDetails.Rows[e.RowIndex];

            if (row.Cells[cmbUnitId.Name].FormattedValue?.ToString() != "ساعة")
            {
                btnStopTime.Text = "إيقاف الوقت";
                btnStopTime.Enabled = false;
                btnStopTime.BackColor = SystemColors.Control; // رجّع اللون الطبيعي
                return;
            }

            bool isTimeStop =
                Convert.ToBoolean(row.Cells[dgvChIsTimeStop.Name].Value ?? false);

            btnStopTime.Enabled = true;
            btnStopTime.Text = isTimeStop ? "تشغيل الوقت" : "إيقاف الوقت";
            btnStopTime.BackColor = isTimeStop ? Color.Green : Color.Red;
        }

        #endregion

        #region Events

        //Timer

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Program.SentItem)
            {
                ChooseItem(Program.ItemId);
                Program.SentItem = false;
                Program.ItemId = "";
            }
        }

        private void timo_Tick(object sender, EventArgs e)
        {
            CalculateTimeRows();
            getBillTotal();
        }

        //PictureBox

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ((Control)sender).Parent.BackColor = Color.SteelBlue;
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void pictureBox1_MouseHover(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.AntiqueWhite;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Transparent;
        }

        private void pictureBox83_MouseHover(object sender, EventArgs e)
        {
            Control control = ((Control)sender).Parent;
            control.BackColor = Color.AntiqueWhite;
        }

        //Panels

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
        
        private void panel82_MouseHover(object sender, EventArgs e)
        {
            Control control = ((Control)sender);
            control.BackColor = Color.AntiqueWhite;
        }
        
        //Labels

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAdditions frm = new frmAdditions(AdditionsList);
            frm.ShowDialog();
            getBillTotal();
        }

        private void label90_Click(object sender, EventArgs e)
        {

            Control control = ((Control)sender).Parent.Parent;
            control.BackColor = Color.SteelBlue;
            bool IsParent = control.AccessibleDescription == "P";
            if (control.Tag == (object)"Item")
                ChooseItem(control.Name, IsParent);
            else
                ChooseComponent(control.Name);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        //DropDowns

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedValue != null)
            {
                LoadCategories((int?)cmbMenu.SelectedValue);
            }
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
        
        //Radio Buttons

        private void rbChangePrice_CheckedChanged_1(object sender, EventArgs e)
        {
            if (rbChangePrice.Checked)
                cbAllowMultiNum.Checked = true;
            else
                cbAllowMultiNum.Checked = false;
        }

        #endregion

    }
}