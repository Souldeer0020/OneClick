using Extension;
using One_Click.ReportMaker;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.PointOfService;
using Guna.UI.WinForms;
using OneClickBusiness.MenuhatBusiness;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS.Data;
using OneClickData.Models;
using OneClickData.Extentions;
using OneClickData.ModelsMenue;
using OneClickPOS.ReportMaker;
using System.Threading.Tasks;
using System.Data.Entity;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{

    public partial class FrmTakeAwayTouch : Form
    {


        decimal AfterDiscount = 0;
        decimal AfterService = 0;
        decimal AfterVat = 0;
        decimal Final = 0;
        string FailBillId;
        string itemImagePath = "";
        string currentBillId = null;
        public static string ClientId = null;
        bool innitialize = true;
        public static string spicy = null;
        public static string normal = null;
        bool? oldBillIsDone = null;
        string oldBillSessionId = null;
        bool isAdding = false;
        bool inAccountLoop = false;
        bool userHavePermission = false;
        string AdminEditBillId = null;
        public static string itemIdChoozen = "";
        public static decimal? cashPAid = null;
        public static decimal? VisaPaid = null;
        public static decimal? PAid = null;
        public static List<string> AdditionsId = new List<string>();
        public static List<trxAdditions> AdditionsList = new List<trxAdditions>();
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
        string LastSavedOrderId = null;
        public string[] Notes;
        public AutoCompleteStringCollection customeSource = new AutoCompleteStringCollection();
        private Timer timo = new Timer();
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        SaleBillBusiness billBusiness;

        public FrmTakeAwayTouch(string TableId = null, string billId = null, string AdminEditBillId = null, string tablesCategoryId = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            billBusiness = new SaleBillBusiness(uow);

            string locale = Program.currentBranch.Locale;

            if (locale == "مصري")
                button2.Text = "تيك اواي";
            else
                button2.Text = Messages.Safary;

            Notes = uow.db.tbl_sale_bill_transactions.Select(x => x.Notes).Where(p => p != null).Distinct().ToArray();
            customeSource.AddRange(Notes);
            //itemImagePath = db.tbl_cashier_machines.FirstOrDefault(p => p.Id == Program.Machine.Id).ItemsImagesBath + "/";
            Program.currentBranch.Id = Program.currentBranch.Id == 0 ? 1 : Program.currentBranch.Id;


            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStores(Program.currentBranch.Id);


            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();



            txtTotal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountPercentage.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountValue.KeyPress += ImportantFunctions.textBox1_KeyPress;

            txtRest.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPaid.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtFinal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtCount.KeyPress += ImportantFunctions.textBox1_KeyPress;

            //txtBarcode.KeyPress += Functions.textBox1_KeyPress;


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
            timer2.Start();
            timer2.Interval = 5 * 1000;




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
            if (uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).ShowPaymentType == null || uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id).ShowPaymentType == false)
            {


            }
            txtCount.Text = count.ToString();
            if (AdminEditBillId != null)
            {
                this.AdminEditBillId = AdminEditBillId;
                getForAdminEditting();
                goto P;
            }
            updateOrdersList();
            reset();


            type = 0;
            ChooseType();



            if (billId != null)
            {
                currentBillId = billId;
            }

            try
            {
                var casher = uow.db.tbl_users.FirstOrDefault(p => p.Id == Program.Casher_Id);
                if (casher.Is_Admin == true || casher.Is_SuperAdmin == true)
                {

                }
            }
            catch { }

            innitialize = false;



        P:;
        }



        public void getForAdminEditting()
        {
            var bill = uow.db.tbl_SaleBills.FirstOrDefault(p => p.Id == AdminEditBillId);
            if (bill != null)
            {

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
                    dgDetails.Rows.Add(isProduct ? tx.Product_Id : tx.ComponentId, isProduct ? tx.tbl_product.Name : tx.tbl_component.Name, tx.Quantity?.ToString("G29"), null, tx.UnitPrice?.ToString("G29"), tx.TotalBeforeDiscont?.ToString("G29"), tx.DiscountPercent.Value.ToString("G29"), tx.DiscountValue.Value.ToString("G29"), tx.TotalPrice.Value.ToString("G29"), isProduct, tx.Notes ?? "");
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

        public int GetCount()
        {
            var c = ImportantFunctions.GetDataTable($@"select MAX(Count) from tbl_SaleBills
                                              where
                                              BranchId ={Program.currentBranch.Id}").Rows[0][0];
            if (c == null || c.ToString() == "")
            {
                return 1;
            }
            else
            {
                return (int)c + 1;
            }
        }

        public int GetYearCount()
        {
            var c = ImportantFunctions.GetDataTable($@"select MAX(YearCount) from tbl_SaleBills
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

        public void reset()
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id && p.IsDeleted != true);

            int countPerSession = GetDailyCountPerTimes(type == 0 ? "تيك اواي" : (type == 1 ? "دليفري" : "صالة"));
            txtCountPerSession.Text = countPerSession.ToString();

            int count = GetCount();
            if (branch.IsCountPerSession == true)
            {
                txtCountPerSession.Visible = true;
                txtCount.Visible = false;
            }
            else
            {
                txtCountPerSession.Visible = false;
                txtCount.Visible = true;
            }
            try
            {

            }
            catch { }
            txtCount.Text = count.ToString();

            rdbCash.Checked = true;
            txtRest.Text = "0";
            dgDetails.Rows.Clear();

            AfterDiscount = 0;
            AfterService = 0;
            AfterVat = 0;
            Final = 0;
            txtDiscountPercentage.Text = branch.DiscountPercent != null ? branch.DiscountPercent.ToString() : "0";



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
        }



        public void LoadCategories(int? menuId = null)
        {
            #region Clear panel
            flowLayoutPanel1.SuspendLayout();
            var panelsToRemove = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>().Where(p => p.Visible).ToList();
            foreach (var pnl in panelsToRemove)
            {
                flowLayoutPanel1.Controls.Remove(pnl);
            }
            flowLayoutPanel1.Visible = false;
            #endregion

            #region Get categories
            string query = menuId != null
                ? $@"SELECT Id, category_no, category_name, IsDeleted, isVisable, branch_id
            FROM tbl_categories
            WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1) AND (Is_Additions IS NULL OR Is_Additions = 0) AND (MenuId = {menuId})
            ORDER BY category_no"
                : $@"SELECT Id, category_no, category_name, IsDeleted, isVisable, branch_id
            FROM tbl_categories
            WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1) AND (Is_Additions IS NULL OR Is_Additions = 0)
            ORDER BY category_no";

            var dtcategories = ImportantFunctions.GetDataTable(query);
            #endregion

            #region Prepare template controls once
            var templatePanel = flowLayoutPanel1.Controls.OfType<GunaElipsePanel>()
                                   .FirstOrDefault(p => p.Tag.ToString().Contains("Category"));
            if (templatePanel == null) return;

            var templateButton = templatePanel.Controls.OfType<GunaButton>()
                                   .FirstOrDefault(b => b.Tag.ToString().Contains("CategoryName"));
            if (templateButton == null) return;
            #endregion

            #region Create new panels
            int index = 0;
            foreach (DataRow row in dtcategories.Rows)
            {
                // إنشاء Panel جديد
                var newPanel = new GunaElipsePanel
                {
                    Size = templatePanel.Size,
                    Font = templatePanel.Font,
                    Tag = "Category",
                    Cursor = templatePanel.Cursor,
                    BorderStyle = templatePanel.BorderStyle,
                    BackgroundImage = templatePanel.BackgroundImage,
                    Visible = true,
                    Name = "category_" + row["Id"].ToString()
                };

                // إنشاء Button جديد
                var newButton = new GunaButton
                {
                    BaseColor = templateButton.BaseColor,
                    Radius = templateButton.Radius,
                    Image = templateButton.Image,
                    BorderSize = templateButton.BorderSize,
                    Dock = templateButton.Dock,
                    Font = templateButton.Font,
                    TextAlign = templateButton.TextAlign,
                    Tag = templateButton.Tag,
                    ForeColor = templateButton.ForeColor,
                    Text = row["category_name"].ToString(),
                    Name = "lbl_" + row["Id"].ToString(),
                    Size = templateButton.Size,
                    ImageSize = templateButton.Size,
                    OnHoverBaseColor = templateButton.OnHoverBaseColor,
                    OnHoverForeColor = templateButton.OnHoverForeColor
                };

                if (POSLanguageHelper.IsEnglish)
                {
                    newButton.TextAlign = HorizontalAlignment.Left;
                }

                newButton.Click += pictureBox1_Click;

                newPanel.Controls.Add(newButton);
                flowLayoutPanel1.Controls.Add(newPanel);

                index++;
            }
            #endregion

            flowLayoutPanel1.ResumeLayout();
            flowLayoutPanel1.Visible = true;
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

        public void updateOrdersList(string phone = null)
        {
            int rowIndex = 0;
            int columnIndex = 0;



            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);


            var currentOrders = uow.db.tbl_SaleBills.Where(p => p.IsDeleted != true && p.IsDone != true && p.is_refund != true).ToList()
                .Where(p => phone == null || (
                p.Client_Phone != null &&
                p.Client_Phone.Trim() == phone.ToString())
                || (p.TableId == null ? false : p.tbl_Tables.No.ToString().Equals(phone))
                ).OrderBy(p => p.Count).ToList().Select(x => new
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

            if (branch.SalesBySession == true)
            {
                try
                {
                    var casher = uow.db.tbl_users.FirstOrDefault(p => p.Id == Program.Casher_Id);
                    if (casher.Is_Admin != true || casher.Is_SuperAdmin != true)
                    {
                        currentOrders = currentOrders.Where(p => p.Session_Id == Program.Session_Id).ToList();
                    }
                }
                catch { }
            }


        }

        public void ChooseType()
        {
            if (type == 0)
            {
                button2.FlatStyle = FlatStyle.Flat;
            }

            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);


            int countPerSession = GetDailyCountPerTimes(type == 0 ? "تيك اواي" : (type == 1 ? "دليفري" : "صالة"));
            txtCountPerSession.Text = countPerSession.ToString();
        }

        int type = 0;

        private void frmMakeOrder1024_Load(object sender, EventArgs e)
        {
            if (AdminEditBillId == null)
            {
                if (Program.Session_Id == null)
                {

                    this.Close();

                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new frmMenuItem().Show();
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
            if (uow.db.ProductAdditions.Any(p => p.IsDeleted != true && p.ProductId == itemId) == true || pr.tbl_categories.Is_Additions == true)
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

                    if (pr.SpicyNormalPopUp == true)
                    {
                        FrmChooseSpicyNormal f = new FrmChooseSpicyNormal(itemId);
                        f.ShowDialog();
                        string notes = "";
                        if (normal != null)
                        {
                            notes = string.Format(Messages.PiecesNotes, normal, spicy);
                        }
                        else
                        {
                            notes = "";
                        }

                        decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                        decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                        decimal totalAfterDis = Math.Round(pr.PriceList - disVal, 4, MidpointRounding.AwayFromZero);
                        dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, pr.PriceList, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true, notes, null, dgDetails.RowCount + 1);
                        DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

                        var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                        cmb.DataSource = unitsIDList;

                        cmb.DisplayMember = "Name";
                        cmb.ValueMember = "Id";
                        cmb.Value = pr.UnitId;
                        dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];
                    }
                    else
                    {
                        decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                        decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                        decimal totalAfterDis = Math.Round(pr.PriceList - disVal, 4, MidpointRounding.AwayFromZero);
                        dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, pr.PriceList, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true, "", null, dgDetails.RowCount + 1);
                        DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

                        var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                        cmb.DataSource = unitsIDList;

                        cmb.DisplayMember = "Name";
                        cmb.ValueMember = "Id";
                        cmb.Value = pr.UnitId;
                        dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];

                        //  Sums(true);
                    }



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
                if (pr.tbl_categories.Is_Additions == true)
                {
                    if (dgDetails.CurrentRow == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectItemToAddTo);
                    }
                    else
                    {
                        decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                        decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                        var currentAdditionProductID = AdditionsList.FirstOrDefault(p => p.AdditionProductId == itemId && p.transactionProductId == dgDetails.CurrentRow.Cells[0].Value.ToString());
                        if (currentAdditionProductID == null)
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
                            int index = AdditionsList.IndexOf(currentAdditionProductID);
                            currentAdditionProductID.quantity += 1;
                            currentAdditionProductID.totalPrice = currentAdditionProductID.quantity * currentAdditionProductID.unitPrice;
                            AdditionsList[index] = currentAdditionProductID;
                        }
                        getBillTotal();
                    }
                }
                else
                {
                    //if (db.ProductAdditions.Any(p => p.IsDeleted != true && p.ProductId == itemId) == true)
                    //{
                    itemIdChoozen = null;

                    FrmChooseAdditions f = new FrmChooseAdditions(itemId);
                    f.ShowDialog();

                    bool? ExitsAdd = null;
                    int index = -1;

                    if (AdditionsId == null)
                    {
                        return;
                    }
                    else
                    {
                        foreach (DataGridViewRow item in dgDetails.Rows)
                        {
                            if (item.Cells[0].Value != null)
                            {
                                if (item.Cells[0].Value.ToString() == itemId)
                                {
                                    string ProductId = item.Cells[0].Value.ToString();
                                    int itemno = Convert.ToInt32(item.Cells[dgvtRowCount.Name].Value.ToString());
                                    var adds = AdditionsList.Where(x => x.ItemRowNo == itemno).Select(x => x.AdditionProductId).ToList();
                                    foreach (var itemadd in AdditionsId)
                                    {
                                        if (adds.Contains(itemadd) == false)
                                        {
                                            ExitsAdd = false;
                                            break;
                                        }

                                        if (AdditionsId.IndexOf(itemadd) == AdditionsId.Count - 1)
                                        {
                                            ExitsAdd = true;
                                            index = dgDetails.Rows.IndexOf(item);
                                            break;
                                        }
                                    }
                                    if (ExitsAdd == true)
                                    {
                                        break;
                                    }
                                }
                            }
                        }

                        if (ExitsAdd != true)
                        {


                            decimal disPer = decimal.Parse(txtDiscountPercentage.Text);
                            decimal disVal = Math.Round(disPer * pr.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                            decimal totalAfterDis = Math.Round(pr.PriceList - disVal, 4, MidpointRounding.AwayFromZero);
                            int no = dgDetails.RowCount + 1;
                            dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, pr.PriceList, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true, "", null, no);
                            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

                            var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                            cmb.DataSource = unitsIDList;

                            cmb.DisplayMember = "Name";
                            cmb.ValueMember = "Id";
                            cmb.Value = pr.UnitId;
                            dgDetails.CurrentCell = dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[dgvtQ.Name];

                            foreach (var item in AdditionsId)
                            {
                                var add_ = uow.db.tbl_product.FirstOrDefault(p => p.Id == item);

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
                                getBillTotal();

                            }
                            AdditionsId = null;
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
                    }
                }
            }
            getBillTotal();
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
                decimal disVal = Math.Round(disPer * pr.Price.Value / 100, 2, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = Math.Round(pr.Price.Value - disVal, 2, MidpointRounding.AwayFromZero);
                dgDetails.Rows.Add(Id, pr.Name, 1, null, pr.Price, pr.Price, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), false);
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


        private void button2_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 0;

            ChooseType();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 1;

            ChooseType();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ((Control)sender).Parent.BackColor = Color.SteelBlue;
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        public void ChooseCategory(string CategoryId)
        {
            showItems();
            LoadItems(CategoryId);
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

        private void panelCategoriesList_MouseEnter(object sender, EventArgs e)
        {

            //panelCategoriesList.Focus();
        }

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

        private void PanelItemsMaster_MouseEnter(object sender, EventArgs e)
        {

        }

        private void panel82_Click(object sender, EventArgs e)
        {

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

        }

        private void panel82_MouseHover(object sender, EventArgs e)
        {
            Control control = ((Control)sender);
            control.BackColor = Color.AntiqueWhite;
        }

        private void panel82_MouseLeave(object sender, EventArgs e)
        {

        }



        private void txtPhoneForDelivery_TextChanged(object sender, EventArgs e)
        {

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






        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                getBillTotal();
            }
            catch { }
        }



        private void getBillTotal(bool? WithoutCalcDis = false)
        {
            bool CalcTime2 = false;
            if (inAccountLoop == false)
            {
                decimal BillTotal = 0;
                decimal ItemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)row.Cells[3];
                    if (cmb.EditedFormattedValue != null)
                    {
                        string name = cmb.EditedFormattedValue.ToString();
                        if (name == "ساعة")
                        {
                            CalcTime2 = true;
                        }
                    }

                    decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                    ItemsTotal += total.removeZeros();
                }
                //lblItemsTotal.Text = Math.Round(ItemsTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                decimal AdditionsTotal = 0;

                foreach (var item in AdditionsList)
                {
                    AdditionsTotal += item.totalPrice.Value;
                }
                //lblAdditionsTotal.Text = Math.Round(AdditionsTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();

                BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = Math.Round(BillTotal, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                if (WithoutCalcDis != true)
                {
                    RefreshDiscountValue();
                }

                GetFinal();

            }
            try
            {
                if (Program.lineDisplay != null)
                {
                    if (Program.lineDisplay.State == ControlState.Busy)
                    {
                        Program.lineDisplay.ClearText();
                        Program.lineDisplay.DisplayText("Total : " + txtFinal.Text + " L.E");
                    }
                }
            }
            catch { DevExpress.XtraEditors.XtraMessageBox.Show("lineDisplay"); }
        }

        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {

            getBillTotal();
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

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            GetPaidAndRest();
        }

        private void txtDeliveryService_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
        }

        private async void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgDetails.RowCount > 0)
                {
                    btnOrder.Enabled = false;
                    tbl_clients client = null;

                    // check if Any Cell is Empty
                    foreach (var panel in (panelTotals.Controls.OfType<Panel>().ToList()))
                    {
                        if (panel.Controls.OfType<TextBox>().Any(p => p.Text.Trim() == ""))
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnsureInvoiceCalculationsNoEmptyFields);
                            btnOrder.Enabled = true;
                            return;
                        }
                    }





                    // Get Paid Value (Cah & Visa) 
                    if (rdbCash.Checked)
                    {

                        cashPAid = Convert.ToDecimal(txtFinal.Text);


                    }
                    else if (rdbVisa.Checked && VisaPaid == null)
                    {

                        VisaPaid = Convert.ToDecimal(txtFinal.Text);

                    }
                    else if (rbVisaCash.Checked)
                    {
                        if (Convert.ToDecimal(txtPaid.Text) != 0)
                        {
                            new frmVisaCashPayment(decimal.Parse(txtPaid.Text)).ShowDialog();
                            if (cashPAid == null || VisaPaid == null)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckPaidAmount);
                                cashPAid = null;
                                VisaPaid = null;
                                btnOrder.Enabled = true;
                                return;
                            }
                        }
                    }

                    if (currentBillId == null && AdminEditBillId == null && type == 0 && rdbCash.Checked && Program.Machine.AutoFinishTakeaway == true && uow.db.tbl_branches.Where(p => p.Id == Program.currentBranch.Id).Select(x => x.ShowPaymentScreen).FirstOrDefault() == true)
                    {
                        if (Convert.ToDecimal(txtPaid.Text) != 0)
                        {
                            new frmCashPay(decimal.Parse(txtPaid.Text)).ShowDialog();

                            if (PAid == null)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckPaidAmount);
                                btnOrder.Enabled = true;
                                return;
                            }
                        }
                    }


                    await CreateNewOrderNew(client);
                    btnOrder.Enabled = true;

                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AddItemsFirst);
                }
                AdditionsList.Clear();
                getBillTotal();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task CreateNewOrderNew(tbl_clients client)
        {
            try
            {
                int No = 1;

                List<SaleBillTransactionDto> saleBillTransactions = new List<SaleBillTransactionDto>();

                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    string TrxId = row.Cells[dgvtTransactionId.Name]?.Value?.ToString();
                    string ItemId = row.Cells[0]?.Value?.ToString();
                    string ItemName = row.Cells[1]?.Value?.ToString();

                    decimal.TryParse(row.Cells[2]?.Value?.ToString(), out decimal Quantity);
                    string UnitId = row.Cells[3]?.Value?.ToString();

                    decimal.TryParse(row.Cells[4]?.Value?.ToString(), out decimal UnitPrice);
                    decimal.TryParse(row.Cells[dgvtDisPer.Name]?.Value?.ToString(), out decimal disPer);
                    decimal.TryParse(row.Cells[dgvtDisVal.Name]?.Value?.ToString(), out decimal disVal);
                    bool.TryParse(row.Cells[dgvchIsItem.Name]?.Value?.ToString(), out bool IsItem);

                    string Notes = row.Cells[dgvtNotes.Name]?.Value?.ToString() ?? "";

                    saleBillTransactions.Add(new SaleBillTransactionDto()
                    {
                        Id = TrxId,
                        ComponentID = IsItem ? null : ItemId,
                        DiscountPercent = disPer,
                        DiscountValue = disVal,
                        ItemId = IsItem ? ItemId : null,
                        name = ItemName,
                        notes = Notes,
                        Quantity = Quantity,
                        relatedTrxID = null,
                        RowNo = No,
                        UnitId = UnitId,
                        UnitPrice = UnitPrice,
                        KitchenPrinded = (Program.Machine.PrintKitchen == true || Program.Machine.Print_Usage == true),
                    });

                    No++;
                }

                List<SaleBillTransactionDto> saleBillAdditions = new List<SaleBillTransactionDto>();

                foreach (trxAdditions ad in AdditionsList)
                {
                    var parent = dgDetails.Rows
                        .Cast<DataGridViewRow>()
                        .FirstOrDefault(row =>
                            row.Cells[dgvtRowCount.Name]?.Value?.ToString() ==
                            ad.ItemRowNo.ToString());

                    saleBillAdditions.Add(new SaleBillTransactionDto()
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
                        RowNo = No,
                        RelatedItemId = parent?.Cells[0]?.Value?.ToString(),
                        RelatedRowNo = parent != null ? dgDetails.Rows.IndexOf(parent) + 1 : 0,
                        UnitPrice = ad.unitPrice ?? 0,
                        UnitId = ad.unitId,
                        KitchenPrinded = (Program.Machine.PrintKitchen == true || Program.Machine.Print_Usage == true),
                    });

                    No++;
                }

                decimal.TryParse(txtTotal.Text, out decimal total);
                decimal.TryParse(txtDiscountPercentage.Text, out decimal discountPercent);
                decimal.TryParse(txtDiscountValue.Text, out decimal discountValue);
                decimal.TryParse(txtFinal.Text, out decimal final);
                decimal.TryParse(txtPaid.Text, out decimal paidText);

                SaleBillDto billDto = new SaleBillDto()
                {
                    BillDate = dateTimePicker1.Value,
                    StoreId = cmbStores.SelectedValue?.ToString(),
                    type = type,
                    Printed = false,
                    User_Id = Program.Casher_Id,
                    BranchId = Program.currentBranch.Id,
                    Session_Id =
                        (AdminEditBillId != null && oldBillSessionId != null)
                            ? oldBillSessionId
                            : (currentBillId != null && oldBillIsDone == true && oldBillSessionId != null)
                                ? oldBillSessionId
                                : Program.Session_Id,

                    Client_Id = client?.Id,
                    Client_Name = client?.client_name,
                    Client_Phone = client?.client_phone,
                    Client_Address = client?.client_address,

                    Total = Math.Round(total, 4).removeZeros(),
                    DiscountPercent = Math.Round(discountPercent, 4).removeZeros(),
                    DiscountValue = Math.Round(discountValue, 4).removeZeros(),
                    Service = 0,
                    VatPercent = 0,
                    VatValue = 0,
                    ChargingCost = 0,
                    FinalValue = Math.Round(final, 4).removeZeros(),
                    CashPaid = cashPAid ?? 0,
                    VisaPaid = VisaPaid ?? 0,
                    RestPaid = 0,
                    Paid = PAid ?? paidText,
                    Rest = PAid == null ? 0 : (PAid.Value - paidText),

                    paymentTypeId = 1,
                    Is_Cash = rdbCash.Checked,
                    SalaCaptinId = null,
                    TableId = null,
                    IsDone = (type == 0 && Program.Machine.AutoFinishTakeaway == true),
                    CountIsSessionNotTimes = Program.currentBranch.CountIsSessionNotTimes,
                    UseBillTypeInDailyCounts = Program.Machine.UseBillTypeInDailyCounts,

                    Transactions = saleBillTransactions,
                    Additions = saleBillAdditions,
                    DeliveryAreaCostId = null
                };

                if (type == 2)
                {
                    bool tableBusyState = await uow.db.tbl_SaleBills
                        .AnyAsync(p =>
                            p.IsDeleted != true &&
                            p.IsDone != true &&
                            p.TableId == billDto.TableId &&
                            p.Id != currentBillId)
                        .ConfigureAwait(false);

                    if (tableBusyState)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(
                            Messages.TableBusyCannotSave,
                            Messages.Attention,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Stop);

                        return;
                    }
                }

                var saleBill = await billBusiness
                    .AddEditSaleBillAsync(AdminEditBillId ?? currentBillId, uow.SysK, billDto)
                    .ConfigureAwait(false);

                // عمل Cast لـ object يحل مشكلة الـ Compiler Error
                if ((object)saleBill is string error)
                {
                    // ملاحظة: بما أنك استخدمت ConfigureAwait(false)، تأكد من عرض الرسالة على الـ UI Thread
                    this.Invoke(new Action(() => DevExpress.XtraEditors.XtraMessageBox.Show(error)));
                    return;
                }

                else if (saleBill is tbl_SaleBills newBill)
                {
                    FailBillId = newBill.Id;

                    d.InsertIntoLog(
                        "tbl_SaleBills",
                        " شاشة البيع ",
                        currentBillId == null ? "اضافة اوردر" : "تعديل اوردر",
                        currentBillId == null
                            ? "عمل اوردر ورقم الفاتورة هو " + newBill.Count
                            : "تعديل بيانات اوردر ورقم الفاتورة هو " + newBill.Count,
                        null,
                        null,
                        newBill.Id);

                    if (Program.Machine.PrintKitchen == true)
                        ReportFunctions.printBoon(newBill);

                    if (Program.Machine.Print_Usage == true && type != 2)
                        ReportFunctions.printReciveBoon(newBill);

                    if (type == 0 && Program.Machine.AutoFinishTakeaway == true && Program.Machine.AutoPrintTakeaway == true)
                    {
                        int? copies = Program.Machine.BillCopies > 0 ? Program.Machine.BillCopies : 1;

                        for (int i = 0; i < copies; i++)
                            ReportFunctions.printSaleBill2(newBill);
                    }

                    if (type == 1 && Program.Machine.AutoFinishDelivery == true)
                    {
                        var billEntity = await uow.db.tbl_SaleBills
                            .FindAsync(newBill.Id)
                            .ConfigureAwait(false);

                        FrmChooseDelivery frm = new FrmChooseDelivery(newBill.Id, false);
                        frm.ShowDialog();

                        updateOrdersList();

                        int? copies = Program.Machine.BillCopies > 0 ? Program.Machine.BillCopies : 1;

                        for (int i = 0; i < copies; i++)
                            ReportFunctions.printSaleBill2(newBill);
                    }
                }

                reset();
            }
            catch (Exception)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    Messages.ErrorTryAgainInvoiceReset);
            }
        }




        private void button4_Click_2(object sender, EventArgs e)
        {
            showItems();
            LoadComponents();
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

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (currentBillId == null)
            {
                if (dgDetails.CurrentRow != null)
                {
                    dgDetails.Rows.Remove(dgDetails.CurrentRow);
                    getBillTotal();
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                if (dgDetails.CurrentRow != null)
                {
                    if (dgDetails.SelectedCells.Count > 0)
                    {
                        if (dgDetails.CurrentRow.Cells[0].Value != null)
                        {
                            var billTx = itemTransaction(dgDetails.Rows.IndexOf(dgDetails.CurrentRow));
                            if (billTx == null || billTx.Count() == 0)
                            {
                                dgDetails.Rows.Remove(dgDetails.CurrentRow);
                                getBillTotal();
                            }
                            else
                            {
                                if (userHavePermission || ImportantFunctions.CheckPermission(sender) == true)
                                {

                                    dgDetails.Rows.Remove(dgDetails.CurrentRow);
                                    getBillTotal();
                                }
                            }
                        }
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            reset();
            AdditionsList.Clear();
            getBillTotal();
        }



        private void txtIntegerQuantit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
       (e.KeyChar != '.'))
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
            getBillTotal();
        }


        private void showItems()
        {
            if (PanelItemsMaster.Visible == false)
            {
                PanelItemsMaster.Visible = true;

            }
        }



        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string currancyName = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? Messages.EgyptianPoundShort;


                var Query = uow.db.tbl_product.Where(p => p.Deleted != true && p.tbl_categories.isVisable != false);


                var products = Query.Select(x => new
                {
                    x.Id,
                    x.No,
                    x.Name,
                    x.PriceList,
                    Image = x.ImagePath
                }).OrderBy(p => p.Name).Take(50);


                PanelItemsMaster.Visible = false;


                var PanelItems = PanelItemsMaster.Controls.OfType<Panel>().ToList();
                PanelItems.ForEach(x =>
                {
                    x.Visible = false;
                    x.Margin = new Padding(1);
                    x.Tag = "Item";
                });

                int index = 0;
                foreach (var item in products)
                {
                    var pnl = PanelItems.ToArray()[index];
                    pnl.Margin = new Padding(3, 3, 3, 3);
                    var pic = pnl.Controls.OfType<PictureBox>().FirstOrDefault();
                    var lblName = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Name");
                    lblName.Name = "ItemName_" + item.Id;
                    lblName.Text = item.Name.ToString();
                    lblName.BorderStyle = BorderStyle.None;
                    lblName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));

                    var lbl = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Price");
                    lbl.Name = "ItemPrice_" + item.Id;
                    lbl.Text = item.PriceList.ToString() + "  " + currancyName;
                    lbl.BorderStyle = BorderStyle.None;
                    lbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));

                    if (Program.Machine.ProductBigPicture == true)
                    {
                        if (Program.Machine.ShowProductPicture == true)
                            pnl.Size = new Size(175, 120);
                        else
                        {
                            pnl.Size = new Size(300, 47);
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

                    index++;
                }
                PanelItemsMaster.Visible = true;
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

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedValue != null)
            {
                LoadCategories((int?)cmbMenu.SelectedValue);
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

        public void LoadItems(string categoryId = null)
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();

            #region Get Products As Query
            IQueryable<tbl_product> products;
            if (categoryId == null)
            {

                products = uow.db.tbl_product.Where(p => p.Deleted != true && p.IsNotVisible != true && p.tbl_categories.isVisable != false);

            }
            else
            {
                products = uow.db.tbl_product.Where(p => p.Deleted != true && p.IsNotVisible != true && p.tbl_categories.isVisable != false && (p.Category_Id == categoryId || categoryId == null));
            }
            #endregion


            var haveParentItems = uow.db.tbl_product.Where(p => p.parent_Id != null && p.Deleted != true && p.Category_Id == categoryId).Select(x => new { x.Id, x.parent_Id }).ToList();

            #region get all items for selected Category
            var ItemsX = products.ToList().OrderBy(p => p.No).Take(2000).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                Image = x.ImagePath,
                x.PriceList,
                x.parent_Id,
                x.tbl_products_parents
            }).ToList();
            #endregion

            //#region create panels for Items
            int index = 0;
            List<string> parentChoosenlst = new List<string>();
            CustomControls.CustomTakeAwaySaleBillPanel[] itemPnls = new CustomControls.CustomTakeAwaySaleBillPanel[ItemsX.Count];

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

                CustomControls.CustomTakeAwaySaleBillPanel pnlItem = new CustomControls.CustomTakeAwaySaleBillPanel()
                {
                    Name = item.parent_Id == null ? item.Id : item.parent_Id,
                    AccessibleName = item.Id,
                    AccessibleDescription = item.parent_Id == null ? "" : "P",
                    Tag = "Item",
                    Title = item.parent_Id == null ? item.Name.ToString() : item.tbl_products_parents.Name,
                    Price = item.parent_Id == null ? item.PriceList.ToString() : "",
                    ShowPrice = item.parent_Id == null,
                    ImagePath = item.Image == null ? "" : imagePath + item.Image,

                };
                foreach (Control c in pnlItem.Controls)
                {
                    foreach (Control cc in c.Controls)
                    {
                        cc.Click += label90_Click;
                    }
                }
                //pnlItem.Click += pictureBox83_Click;
                itemPnls[index] = pnlItem;
                index++;
            }
            PanelItemsMaster.Controls.AddRange(itemPnls);
            PanelItemsMaster.Visible = true;
        }

        private void button33_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow != null)
            {
                string ProductId = dgDetails.CurrentRow.Cells[0].Value.ToString();
                var adds = AdditionsList.Where(x => x.transactionProductId == ProductId).ToList();
                frmAdditions frm = new frmAdditions(adds);
                frm.ShowDialog();
                getBillTotal();

            }


        }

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



        private void txtDiscountValue_TextChanged_1(object sender, EventArgs e)
        {
            if (txtDiscountValue.Focused)
            {
                getDiscountPerAndValue();

            }
        }



        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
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
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CannotModifyPreviousItemsUnits);
                                ((DataGridViewComboBoxCell)dgDetails.Rows[e.RowIndex].Cells[3]).Value = itemTx.FirstOrDefault().UnitId;
                            }
                        }

                        if (e.ColumnIndex == dgvtQ.Index)
                        {
                            if (Convert.ToDecimal(dgDetails.Rows[e.RowIndex].Cells[2].Value) < itemTx.FirstOrDefault().Quantity)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CannotReducePreviousItemsQty);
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




        bool panelitemsMaster = false;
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

        public int scrollValue = 0;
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


        private void dgDetails_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (currentBillId != null && ImportantFunctions.CheckPermission(btnDeleteRow) == false)
            {
                e.Cancel = true;
                return;
            }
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

        private void label1_Click(object sender, EventArgs e)
        {
            ChooseCategory(((Control)sender).Parent.Name.Split(new string[] { "category_" }, StringSplitOptions.None)[1]);
        }

        private void rbChangePrice_CheckedChanged_1(object sender, EventArgs e)
        {
            if (rbChangePrice.Checked)
                cbAllowMultiNum.Checked = true;
            else
                cbAllowMultiNum.Checked = false;
        }
    }
    public class trxAdditionsx
    {
        public string Id { get; set; }
        public string transactionProductId { get; set; }
        public string transactionProductName { get; set; }
        public string transactionId { get; set; }
        public int? transactionLineNo { get; set; }
        public string AdditionProductId { get; set; }
        public string AdditionProductName { get; set; }
        public Nullable<decimal> quantity { get; set; }
        public Nullable<decimal> unitPrice { get; set; }
        public Nullable<decimal> totalPrice { get; set; }
    }
    public class salebillparamsx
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
    }
}

