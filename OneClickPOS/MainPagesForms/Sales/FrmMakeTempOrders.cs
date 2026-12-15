using static OneClickBusiness.Sync.ServerChanges;
using OneClickBusiness.MenuhatBusiness;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.ModelsMenue;
using OneClickData.Extentions;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.Sync;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickPOS.Customrs;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Data;
using System.Drawing;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmMakeTempOrders : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        
        decimal AfterDiscount = 0;
        decimal AfterService = 0;
        decimal AfterVat = 0;
        decimal Final = 0;
        string itemImagePath = "";
        string currentBillId = null;
        public static string ClientId = null;
        bool innitialize = true;
        bool isAdding = false;
        bool inAccountLoop = false;
        bool userHavePermission = false;
        string AdminEditBillId = null;
        public static string itemIdChoozen = "";
        public static string _BillId = null;
        public static List<string> AdditionsId = new List<string>();
        public static decimal? cashPAid = null;
        public static decimal? VisaPaid = null;
        public static decimal? PAid = null;
        public static List<trxAdditions> AdditionsList = new List<trxAdditions>();
        //List<string> userCategories = new List<string> { };
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
        string LastSavedOrderId = null;
        public string[] Notes;
        public AutoCompleteStringCollection customeSource = new AutoCompleteStringCollection();
        private Timer timo = new Timer();
        
        public FrmMakeTempOrders(string TableId = null, string billId = null, string AdminEditBillId = null, string tablesCategoryId = null)
        {
            InitializeComponent();
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            if (Program.currentBranch.Id != 0)
            {
                int BranchId = (Program.currentBranch.Id);
            }

            timo.Tick += timo_tick;
            timo.Interval = 2000;
            timo.Start();

            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = dropDownBusiness.LoadBranches();
            
            Notes = uow.db.TempTransactions.Select(x => x.Notes).Where(p => p != null).Distinct().ToArray();
            customeSource.AddRange(Notes);

            Program.currentBranch.Id = Program.currentBranch.Id == 0 ? 1 : Program.currentBranch.Id;

            cmbStores.DisplayMember = "Name";
            cmbStores.ValueMember = "Id";
            cmbStores.DataSource = dropDownBusiness.LoadStores(Program.currentBranch.Id);

            cmbMenu.DisplayMember = "Name";
            cmbMenu.ValueMember = "Id";
            cmbMenu.DataSource = dropDownBusiness.LoadItemMenues();
            
            ImportantFunctions.setAutoCompleteTextBox(txtClientNameForDelivery, "client_name", "tbl_clients", " (Is_Deleted<>1 or Is_Deleted is null)", "client_name");
            ImportantFunctions.setAutoCompleteTextBox(txtPhoneForDelivery, "client_phone", "tbl_clients", " (Is_Deleted<>1 or Is_Deleted is null)", "client_phone");
            
            txtTotal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountPercentage.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDiscountValue.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtsalaServicePercent.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtSalaServiceValue.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtVatPercent.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtVatValue.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtRest.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtPaid.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtFinal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtCount.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtDeliveryService.KeyPress += ImportantFunctions.textBox1_KeyPress;
            //txtBarcode.KeyPress += Functions.textBox1_KeyPress;
            txtPhoneForDelivery.KeyPress += ImportantFunctions.textBox1_KeyPress;
            
            txtTotal.Leave += ImportantFunctions.textBox2_Leave;
            txtDiscountPercentage.Leave += ImportantFunctions.textBox2_Leave;
            txtDiscountValue.Leave += ImportantFunctions.textBox2_Leave;
            txtsalaServicePercent.Leave += ImportantFunctions.textBox2_Leave;
            txtSalaServiceValue.Leave += ImportantFunctions.textBox2_Leave;
            txtVatPercent.Leave += ImportantFunctions.textBox2_Leave;
            txtVatValue.Leave += ImportantFunctions.textBox2_Leave;
            txtRest.Leave += ImportantFunctions.textBox2_Leave;
            txtPaid.Leave += ImportantFunctions.textBox2_Leave;
            txtFinal.Leave += ImportantFunctions.textBox2_Leave;
            txtCount.Leave += ImportantFunctions.textBox2_Leave;
            txtDeliveryService.Leave += ImportantFunctions.textBox2_Leave;
            txtPhoneForDelivery.Leave += ImportantFunctions.textBox2_Leave;
            
            if (Program.Machine.ShowItemDiscountInSaleScreen != true)
            {
                dgvtTotalAfterDiscount.Visible = false;
                dgvtDisPer.Visible = false;
                dgvtDisVal.Visible = false;
            }
            
            LoadCategories((int?)cmbMenu.SelectedValue);
            showCategories();
            
            if (uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 126) || Convert.ToBoolean(Program.CurrentUser.Is_Admin))
            {
                txtDiscountPercentage.ReadOnly = false;
                txtDiscountValue.ReadOnly = false;
            }
            else
            {
                txtDiscountPercentage.ReadOnly = true;
                txtDiscountValue.ReadOnly = true;
            }
            
            if (uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 210) || Convert.ToBoolean(Program.CurrentUser.Is_Admin))
            {
                dgvtTotal.ReadOnly = false;
                dgvtPrice.ReadOnly = false;
                dgvtTotalAfterDiscount.ReadOnly = false;
                rbChangePrice.Visible = true;
            }
            else
            {
                dgvtTotal.ReadOnly = true;
                dgvtPrice.ReadOnly = true;
                dgvtTotalAfterDiscount.ReadOnly = true;
                rbChangePrice.Visible = false;
            }
            
            int count = GetCount();
            
            txtCount.Text = count.ToString();
            if (AdminEditBillId != null)
            {
                this.AdminEditBillId = AdminEditBillId;
                getForAdminEditting();
                goto P;
            }

            reset();

            button1.FlatStyle = FlatStyle.System;

            type = 1;
            ChooseType();
            
            if (billId != null)
            {
                _BillId = billId;
                getUnFinishedOrderData(billId);
            }

            try
            {
                var casher = uow.db.tbl_users.FirstOrDefault(p => p.Id == Program.Casher_Id);
                if (casher.Is_Admin == true || casher.Is_SuperAdmin == true)
                {
                    //CasherName.Visible = true;
                }
            }
            catch { }

            innitialize = false;
            
            if (uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 203) == false && Convert.ToBoolean(Program.CurrentUser.Is_Admin) == false)
            {
                txtSalaServiceValue.ReadOnly = true;
                txtsalaServicePercent.ReadOnly = true;
            }

            if (uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 204) == false && Convert.ToBoolean(Program.CurrentUser.Is_Admin) == false)
            {
                txtVatValue.ReadOnly = true;
                txtVatPercent.ReadOnly = true;
            }

        P:;
        }

        private void timo_tick(object sender, EventArgs e)
        {
            if (uow.db.TempSaleBills.Where(p => p.IsAccepted != true && p.User_Id == Program.CurrentUser.Id).Count() != 0)
            {

                gunaAdvenceButton2.Image = Properties.Resources.Notify31;
            }
            else
            {
                gunaAdvenceButton2.Image = Properties.Resources.Ellipse_365;
            }
        }
        
        public void getForAdminEditting()
        {
            var bill = uow.db.TempSaleBills.FirstOrDefault(p => p.Id == AdminEditBillId);
            if (bill != null)
            {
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

                int No = 1;
                foreach (TempTransaction tx in bill.TempTransactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId == null).OrderBy(p => p.No))
                {
                    bool isProduct = tx.Product_Id != null ? true : false;
                    dgDetails.Rows.Add(isProduct ? tx.Product_Id : tx.ComponentId, isProduct ? tx.tbl_product.Name : tx.tbl_component.Name, tx.Quantity?.ToString("G29"), null, tx.UnitPrice?.ToString("G29"), tx.TotalBeforeDiscont?.ToString("G29"), tx.DiscountPercent.Value.ToString("G29"), tx.DiscountValue.Value.ToString("G29"), tx.TotalPrice.Value.ToString("G29"), isProduct, tx.Notes ?? "", null, No, tx.Id);
                    No++;
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units.Where(p => p.Id == tx.UnitId || p.ParentUnitId == tx.UnitId || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == tx.tbl_units.ParentUnitId).Distinct().ToList();
                    cmb.DataSource = unitsIDList;

                    cmb.DisplayMember = "Name";
                    cmb.ValueMember = "Id";
                    cmb.Value = tx.UnitId;
                }
                foreach (TempTransaction tx in bill.TempTransactions.Where(p => p.IsDeleted != true && p.RelatedTransactionId != null).OrderBy(p => p.No))
                {
                    var mainTrx = uow.db.tbl_sale_bill_transactions.FirstOrDefault(p => p.Id == tx.RelatedTransactionId);
                    int itemRowNo = Convert.ToInt32(dgDetails.Rows.Cast<DataGridViewRow>().FirstOrDefault(row => row.Cells[dgvtTransactionId.Name].Value.ToString() == mainTrx.Id)?.Cells[dgvtRowCount.Name].Value);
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
                        transactionProductName = mainTrx.Name,
                        ItemRowNo = itemRowNo
                    });
                }

                decimal BillTotal = 0;
                decimal ItemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                    ItemsTotal += total.removeZeros();
                }
                lblItemsTotal.Text = Math.Round(ItemsTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();
                decimal AdditionsTotal = 0;

                foreach (var item in AdditionsList)
                {
                    AdditionsTotal += item.totalPrice.Value;
                }
                txtCount.Text = bill.Count.ToString();

                dateTimePicker1.Value = bill.Date;
                cmbStores.SelectedValue = uow.db.tbl_stock_permissions.FirstOrDefault(p => p.ConstraintRowId == bill.Id && p.ConstraintTypeId == 2).store_id;
                lblAdditionsTotal.Text = Math.Round(AdditionsTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();

                BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = BillTotal.ToString();
                txtDiscountPercentage.Text = bill.DiscountPercent.Value.removeZeros().ToString();
                txtDiscountValue.Text = bill.DiscountValue.Value.removeZeros().ToString();
                try
                {
                    if (bill.Service != 0)
                    {
                        txtsalaServicePercent.Text = Math.Round((100 * bill.Service / bill.TotalAfterDiscount).Value, 4).removeZeros().ToString();
                    }
                    else
                    {
                        txtsalaServicePercent.Text = "0";
                    }
                }
                catch
                {

                }
                
                txtSalaServiceValue.Text = bill.Service.Value.removeZeros().ToString();
                txtVatPercent.Text = bill.VatPercent.Value.removeZeros().ToString();
                txtVatValue.Text = bill.VatValue.Value.removeZeros().ToString();
                txtDeliveryService.Text = bill.ChargingCost.Value.removeZeros().ToString();
                txtFinal.Text = bill.FinalValue.Value.removeZeros().ToString();
            }
        }



        public int GetCount()
        {
            var c = ImportantFunctions.GetDataTable($@"select MAX(Count) from TempSaleBills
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


        public void reset()
        {
            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);



            int count = GetCount();


            txtCount.Text = count.ToString();


            txtRest.Text = "0";
            dgDetails.Rows.Clear();
            txtClientNameForDelivery.Text = "";
            txtPhoneForDelivery.Text = "";

            AfterDiscount = 0;
            AfterService = 0;
            AfterVat = 0;
            Final = 0;
            txtDiscountPercentage.Text = branch.DiscountPercent != null ? branch.DiscountPercent.ToString() : "0";

            if (type == 2)
            {
                txtsalaServicePercent.Text = branch.ServecePercent != null ? branch.ServecePercent.ToString() : "0";
            }
            txtVatPercent.Text = branch.VatPercent != null ? branch.VatPercent.ToString() : "0";
            if (type == 1)
            {
                txtDeliveryService.Text = type != 1 ? "0" : branch.ChargingCost != null ? branch.ChargingCost.ToString() : "0";

            }
            richTextBox1.Text = "";
            foreach (TextBox item in panelTotals.Controls.OfType<TextBox>().ToList())
            {
                item.Text = "0";
            }


            txtPaid.Text = "0";
            txtRest.Text = "0";
            isAdding = false;
            userHavePermission = false;
            _BillId = null;
            VisaPaid = null;
            cashPAid = null;
            btnOrder.Enabled = true;
            checkEdit();
            AdditionsList.Clear();

            if (uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 126) || Convert.ToBoolean(Program.CurrentUser.Is_Admin))
            {
                txtDiscountPercentage.ReadOnly = false;

                txtDiscountValue.ReadOnly = false;
            }
            else
            {
                txtDiscountPercentage.ReadOnly = true;
                txtDiscountValue.ReadOnly = true;
            }
            PAid = null;
        }

        public void LoadCategories(int? menuId = null)
        {
            panelCategoriesList.Visible = false;
            string query = menuId != null ? $@"SELECT       Id, category_no, category_name, IsDeleted, isVisable, branch_id
                                                        FROM          tbl_categories
                                                        WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1 ) AND (Is_Additions IS NULL OR Is_Additions = 0)  and (MenuId = {menuId} )
                                                        ORDER BY category_no" : $@"SELECT       Id, category_no, category_name, IsDeleted, isVisable, branch_id
                                                        FROM          tbl_categories
                                                        WHERE (IsDeleted <> 1) AND (isVisable IS NULL OR isVisable = 1) AND (Is_Additions IS NULL OR Is_Additions = 0) 
                                                        ORDER BY category_no";


            var dtcategories = ImportantFunctions.GetDataTable(query);


            var categoryPanels = panelCategoriesList.Controls.OfType<Panel>().ToList();
            categoryPanels.ForEach(x =>
            {
                x.Visible = false;
            });
            int index = 0;

            foreach (DataRow item in dtcategories.Rows)
            {
                var pnl = categoryPanels.ToArray()[index];
                pnl.Visible = true;
                pnl.BorderStyle = BorderStyle.None;
                pnl.BackgroundImage = OneClickPOS.Properties.Resources.rectangle;
                pnl.BackColor = Color.Transparent;
                pnl.BackgroundImageLayout = ImageLayout.Stretch;
                pnl.Name = "category_" + item["Id"].ToString();
                pnl.Margin = new Padding(1, 3, 1, 3);
                pnl.Size = new Size(130, 60);

                var lbl = pnl.Controls.OfType<Label>().FirstOrDefault();
                lbl.BackColor = Color.Transparent;
                lbl.Name = "lbl_" + item["Id"].ToString();
                lbl.Text = item["category_name"].ToString();
                lbl.Font = new Font("Cairo", 10, FontStyle.Bold);
                index++;
            }
            panelCategoriesList.Visible = false;

        }
        public void LoadItems(string categoryId = null)
        {
            string currancyName = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id)?.LogoUrl ?? "ج.م";
            PanelItemsMaster.Visible = false;
            var categories = uow.db.tbl_product.Where(p => p.Deleted != true && p.IsNotVisible != true && p.tbl_categories.isVisable != false && (p.Category_Id == categoryId || categoryId == null)).ToList().OrderBy(p => p.No).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                x.PriceList,
                Image = x.ImagePath /*== null ? "groceries.png" : x.ImagePath*/,
                x.parent_Id,
                x.tbl_products_parents
            }).ToList();
            List<string> parentIdsInserted = new List<string>();
            var PanelItems = PanelItemsMaster.Controls.OfType<Panel>().ToList();
            PanelItems.ForEach(x =>
            {
                x.Visible = false;
                x.Margin = new Padding(1);
                x.Tag = "Item";
            });
            int index = 0;
            foreach (var item in categories)
            {
                if (item.parent_Id != null && parentIdsInserted.Contains(item.parent_Id))
                {
                    continue;
                }
                else
                {
                    parentIdsInserted.Add(item.parent_Id);

                }

                var pnl = PanelItems.ToArray()[index];
                pnl.Margin = new Padding(3, 3, 3, 3);

                var pic = pnl.Controls.OfType<PictureBox>().FirstOrDefault();
                var lblName = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Name");
                lblName.Name = "ItemName_" + item.parent_Id == null ? item.Id : item.parent_Id;
                lblName.Text = item.parent_Id == null ? item.Name.ToString() : item.tbl_products_parents.Name;
                lblName.BorderStyle = BorderStyle.None;
                lblName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
                lblName.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                var lbl = pnl.Controls.OfType<Label>().FirstOrDefault(p => p.Tag == (object)"Price");
                lbl.Name = "ItemPrice_" + item.parent_Id == null ? item.Id : item.parent_Id;
                lbl.Text = item.parent_Id == null ? item.PriceList.ToString() + "  " + currancyName : "";
                lbl.BorderStyle = BorderStyle.None;
                lbl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
                lbl.Size = new Size(136, 32);
                lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                if (item.parent_Id != null)
                {
                    lbl.Visible = false;
                    lblName.Size = new Size(lblName.Size.Width, 45);
                }
                else
                {
                    lbl.Visible = true;
                    lblName.Size = new Size(lblName.Size.Width, 25);
                }
                if (Program.Machine.ProductBigPicture == true)
                {
                    if (Program.Machine.ShowProductPicture == true)
                    {
                        pnl.Size = new Size(175, 120);
                        lbl.Size = new Size(175, 32);
                    }
                    else
                    {
                        pnl.Size = new Size(225, 47);
                        lbl.Size = new Size(225, 32);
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
                pnl.Name = item.parent_Id == null ? item.Id : item.parent_Id;
                pnl.AccessibleDescription = item.parent_Id == null ? "" : "P";
                pnl.BorderStyle = BorderStyle.None;
                pic.Name = "Item_pic_" + item.Id;
                pic.ImageLocation = imagePath + item.Image;

                pic.SizeMode = PictureBoxSizeMode.Zoom;
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                gp.AddEllipse(0, 0, pic.Width - 3, pic.Height - 3);
                Region rg = new Region(gp);
                pic.Region = rg;

                index++;
            }
            PanelItemsMaster.Visible = true;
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



        public void ChooseType()
        {
            if (type == 1)
            {

                button1.FlatStyle = FlatStyle.Flat;
            }

            var branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);

            if (type == 0)
            {
                if (Program.Machine.ShowTikwayClient != true)
                {
                    panel190.Visible = false;
                }
                else
                {
                    panel190.Visible = true;

                }



                gbDelivery.Visible = false;


                txtDeliveryService.Text = "0";
                txtDeliveryService.Enabled = false;

                txtsalaServicePercent.Text = "0";
                txtSalaServiceValue.Text = "0";
                txtSalaServiceValue.Enabled = false;
                txtsalaServicePercent.Enabled = false;
                pnlSalaService.Visible = false;
                pnlDeliveryService.Visible = true;
                pnlDeliveryService.Enabled = false;




            }
            else if (type == 1)
            {
                panel190.Visible = true;

                gbDelivery.Visible = true;

                txtDeliveryService.Text = branch.ChargingCost != null ? branch.ChargingCost.ToString() : "0";
                txtDeliveryService.Enabled = true;

                if (txtPhoneForDelivery.Text.Trim() != null && txtPhoneForDelivery.Text.Trim() != "")
                {
                    var client = uow.db.tbl_clients.FirstOrDefault(p => p.client_phone == txtPhoneForDelivery.Text);
                    if (client != null)
                    {
                        var lSale = client.TempSaleBills.LastOrDefault();
                        if (lSale != null)
                        {
                            txtDeliveryService.Text = lSale.ChargingCost.ToString();
                        }
                    }
                }

                txtsalaServicePercent.Text = "0";
                txtSalaServiceValue.Text = "0";
                txtSalaServiceValue.Enabled = false;
                txtsalaServicePercent.Enabled = false;
                pnlSalaService.Visible = false;
                pnlDeliveryService.Visible = true;
                pnlDeliveryService.Enabled = true;

            }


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

                        var currentAdditionProductID = AdditionsList.FirstOrDefault(p => p.AdditionProductId == itemId && p.transactionProductId == dgDetails.CurrentRow.Cells[0].Value.ToString());
                        if (currentAdditionProductID == null)
                        {
                            trxAdditions add = new trxAdditions()
                            {
                                AdditionProductId = itemId,
                                AdditionProductName = pr.Name,
                                Id = Guid.NewGuid().ToString(),
                                quantity = 1,
                                totalPrice = pr.PriceList,
                                unitPrice = pr.PriceList,
                                transactionLineNo = dgDetails.CurrentRow.Index,
                                transactionProductId = dgDetails.CurrentRow.Cells[0].Value.ToString(),
                                transactionProductName = dgDetails.CurrentRow.Cells[1].Value.ToString(),
                                ItemRowNo = Convert.ToInt32(dgDetails.CurrentRow.Cells[dgvtRowCount.Name].Value),
                                transactionId = dgDetails.CurrentRow.Cells[dgvtTransactionId.Name].Value?.ToString(),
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



                    if (AdditionsId == null)
                    {
                        return;
                    }
                    else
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
                                transactionLineNo = dgDetails.CurrentRow.Index,
                                transactionProductId = dgDetails.CurrentRow.Cells[0].Value.ToString(),
                                transactionProductName = dgDetails.CurrentRow.Cells[1].Value.ToString(),
                                ItemRowNo = no
                            };
                            AdditionsList.Add(add);
                            getBillTotal();

                        }
                        AdditionsId = null;
                    }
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
                decimal disVal = Math.Round(disPer * pr.Price.Value / 100, 4, MidpointRounding.AwayFromZero);
                decimal totalAfterDis = Math.Round(pr.Price.Value - disVal, 4, MidpointRounding.AwayFromZero);
                dgDetails.Rows.Add(Id, pr.Name, 1, null, pr.Price, pr.Price, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), false, "", null, dgDetails.RowCount + 1);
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
            //button34.Visible = false;
            ChooseType();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 1;
            //button34.Visible = false;
            ChooseType();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            type = 2;
            //button34.Visible = true;
            ChooseType();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ((Control)sender).Parent.BackColor = Color.Transparent;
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
            pnl.BackColor = Color.Transparent;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            var pnl = ((Control)sender);
            pnl.BackColor = Color.Transparent;
        }

        private void panelCategoriesList_MouseEnter(object sender, EventArgs e)
        {
            if (txtPhoneForDelivery.Focused == true || txtClientNameForDelivery.Focused == true || richTextBox1.Focused == true) ;

            else
                panelCategoriesList.Focus();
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



        private void panel82_Click(object sender, EventArgs e)
        {

            Control control = ((Control)sender);

            control.BackColor = Color.SteelBlue;
            bool IsParent = control.AccessibleDescription == "P";
            if (control.Tag == (object)"Item")
                ChooseItem(((Control)sender).Name, IsParent);
            else
                ChooseComponent(((Control)sender).Name);
        }

        private void pictureBox83_Click(object sender, EventArgs e)
        {
            Control control = ((Control)sender).Parent;
            control.BackColor = Color.SteelBlue;
            bool IsParent = control.AccessibleDescription == "P";
            if (control.Tag == (object)"Item")
                ChooseItem(((Control)sender).Parent.Name, IsParent);
            else
                ChooseComponent(((Control)sender).Parent.Name);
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
                            decimal disVal = Math.Round(disPer * Product.PriceList / 100, 4, MidpointRounding.AwayFromZero);
                            decimal totalAfterDis = Math.Round(Product.PriceList - disVal, 4, MidpointRounding.AwayFromZero);
                            // dgDetails.Rows.Add(Product.Id, Product.Name, 1,Product.UnitId, Product.PriceList, Product.PriceList);
                            dgDetails.Rows.Add(Product.Id, Product.Name, 1, null, Product.PriceList, Product.PriceList, disPer, disVal.ToString("G29"), totalAfterDis.ToString("G29"), true, "", null, dgDetails.RowCount + 1);
                            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                            var unitsIDList = uow.db.tbl_units.Where(p => p.Id == Product.UnitId || p.ParentUnitId == Product.UnitId || (p.ParentUnitId == Product.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == Product.tbl_units.ParentUnitId).Distinct().ToList();
                            cmb.DataSource = unitsIDList;

                            cmb.DisplayMember = "Name";
                            cmb.ValueMember = "Id";
                            cmb.Value = Product.UnitId;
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
                    }
                    txtBarcode.Text = "";
                    isAdding = false;
                }
                else if (dgDetails.RowCount > 0)
                {
                    e.Handled = true;
                    dgDetails.Focus();
                    dgDetails.Rows[dgDetails.RowCount - 1].Selected = true;
                    dgDetails.CurrentCell = dgDetails.Rows[dgDetails.RowCount - 1].Cells[dgvtQ.Name];
                    //dgDetails.Rows[dgDetails.RowCount - 1].Cells[dgvtQ.Name]
                }
            }
        }

        private void txtPhoneForDelivery_TextChanged(object sender, EventArgs e)
        {
            if (txtClientNo.Focused == false && txtPhoneForDelivery.Focused == true)
            {
                if (txtPhoneForDelivery.Text.Length > 6)
                {
                    var client = uow.db.tbl_clients.FirstOrDefault(p => p.client_phone == txtPhoneForDelivery.Text);
                    if (client != null)
                    {

                        txtClientNameForDelivery.Text = client.client_name;
                        richTextBox1.Text = client.client_address;
                        txtClientNo.Text = client.client_no?.ToString();
                        //var lSale = client.TempSaleBills.LastOrDefault();
                        var lSale = uow.db.TempSaleBills.Where(p => p.Client_Id == client.Id && p.ChargingCost != 0).OrderByDescending(p => p.Date).FirstOrDefault();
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
                        richTextBox1.Text = "";
                    }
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

            txtDiscountPercentage.Text = Math.Round(disVal / total * 100, 4, MidpointRounding.AwayFromZero).ToString("G29");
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

        private void getSevicePerAndValue()
        {
            if (txtsalaServicePercent.Focused)
            {
                RefreshServiceValue();
            }
            else if (txtSalaServiceValue.Focused)
            {
                GetServicePercentFromValue();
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
                        row.Cells[dgvtDisPer.Name].Value = Math.Round(disPercent, 4, MidpointRounding.AwayFromZero).ToString("G29");
                        decimal itemTotal = decimal.Parse(row.Cells[dgvtTotal.Name].Value.ToString());
                        row.Cells[dgvtDisVal.Name].Value = Math.Round(disPercent * itemTotal / 100, 4, MidpointRounding.AwayFromZero).ToString("G29");
                    }
                }

                txtDiscountPercentage.Text = (Math.Round(disPercent, 4, MidpointRounding.AwayFromZero)).ToString("G29");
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

                txtDiscountValue.Text = (Math.Round(disValue, 4, MidpointRounding.AwayFromZero)).ToString("G29");
                inAccountLoop = false;
            }
            catch
            {
                inAccountLoop = false;
            }
        }


        private void GetServicePercentFromValue()
        {
            try
            {
                decimal ServicetValue = (txtSalaServiceValue.Text == "") ? 0 : decimal.Parse(txtSalaServiceValue.Text);
                decimal ServicePercent = 0;
                if (ServicetValue != 0)
                {
                    ServicePercent = ServicetValue / AfterDiscount * 100;
                }
                AfterService = AfterDiscount + ServicetValue;

                txtsalaServicePercent.Text = (Math.Round(ServicePercent, 4, MidpointRounding.AwayFromZero)).ToString();
            }
            catch { }
        }

        private void RefreshServiceValue()
        {
            try
            {
                if (txtSalaServiceValue.Focused == false)
                {
                    decimal ServicePercentage = (txtsalaServicePercent.Text == "") ? 0 : decimal.Parse(txtsalaServicePercent.Text);
                    decimal ServicetValue = ServicePercentage * AfterDiscount / 100;
                    AfterService = AfterDiscount + ServicetValue;
                    txtSalaServiceValue.Text = (Math.Round(ServicetValue, 4, MidpointRounding.AwayFromZero)).ToString();
                }
            }
            catch { }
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

            if (inAccountLoop == false)
            {
                decimal BillTotal = 0;
                decimal ItemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)row.Cells[3];


                    decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                    ItemsTotal += total.removeZeros();
                }
                lblItemsTotal.Text = Math.Round(ItemsTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();
                decimal AdditionsTotal = 0;

                foreach (var item in AdditionsList)
                {
                    AdditionsTotal += item.totalPrice.Value;
                }
                lblAdditionsTotal.Text = Math.Round(AdditionsTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();

                BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = Math.Round(BillTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();
                if (WithoutCalcDis != true)
                {
                    RefreshDiscountValue();
                }
                RefreshServiceValue();
                GetVatValue();
                GetVatPer();
                GetFinal();

            }


        }

        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {

            getBillTotal();
        }



        private void txtsalaServicePercent_TextChanged(object sender, EventArgs e)
        {
            //if (Functions.CheckPermission(sender, false, true) == false)
            //    return;
            if (txtsalaServicePercent.Focused)
                getSevicePerAndValue();

        }

        private void txtVatPercent_TextChanged(object sender, EventArgs e)
        {
            if (txtVatPercent.Focused)
            {
                GetVatValue();
            }


            getBillTotal();
        }

        private void GetVatValue()
        {
            try
            {

                decimal vatPercentage = (txtVatPercent.Text == "") ? 0 : decimal.Parse(txtVatPercent.Text);
                decimal vatValue = vatPercentage * AfterService / 100;
                AfterVat = AfterService.removeZeros() + vatValue.removeZeros();
                txtVatValue.Text = (Math.Round(vatValue, 4, MidpointRounding.AwayFromZero)).removeZeros().ToString();



            }

            catch { }
        }

        private void GetVatPer()
        {
            try
            {

                decimal vatValue = (txtVatValue.Text == "") ? 0 : decimal.Parse(txtVatValue.Text);
                decimal vatPerventage = vatValue / AfterService * 100;
                AfterVat = AfterService.removeZeros() + vatValue.removeZeros();
                txtVatPercent.Text = (Math.Round(vatPerventage, 4, MidpointRounding.AwayFromZero)).removeZeros().ToString();



            }

            catch { }
        }

        private void GetFinal()
        {
            try
            {
                decimal deliveryService = (txtDeliveryService.Text == "") ? 0 : decimal.Parse(txtDeliveryService.Text);
                Final = AfterVat.removeZeros() + deliveryService.removeZeros();
                txtFinal.Text = (Math.Round(Final, 4, MidpointRounding.AwayFromZero)).removeZeros().ToString();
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
                    txtRest.Text = Math.Round((Final - decimal.Parse(txtPaid.Text)), 4, MidpointRounding.AwayFromZero).ToString();
                }
            }
            catch { }
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            GetPaidAndRest();
        }

        private void txtSalaServiceValue_TextChanged(object sender, EventArgs e)
        {

            //if (Functions.CheckPermission(sender, false, false) == false)
            //    return;
            if (txtSalaServiceValue.Focused)
                getSevicePerAndValue();


        }

        private void txtVatValue_TextChanged(object sender, EventArgs e)
        {
            if (txtVatValue.Focused)
            {
                GetVatPer();
            }

            getBillTotal();
        }

        private void txtDeliveryService_TextChanged(object sender, EventArgs e)
        {
            getBillTotal();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (txtClientNameForDelivery.Text != "" && txtPhoneForDelivery.Text.Length > 4)
            {
                SaveClientWithServerChanges(txtClientNameForDelivery.Text, txtPhoneForDelivery.Text, richTextBox1.Text);
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully);
            }
        }



        private async void btnOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgDetails.RowCount == 0)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.AddItemsFirst);
                    return;
                }

                // تعطيل الزر مؤقتًا
                btnOrder.Enabled = false;

                // التأكد من خانات الفاتورة
                foreach (var panel in panelTotals.Controls.OfType<Panel>())
                {
                    if (panel.Controls.OfType<TextBox>().Any(p => string.IsNullOrWhiteSpace(p.Text)))
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.EnsureInvoiceCalculationsNoEmptyFields);
                        btnOrder.Enabled = true;
                        return;
                    }
                }

                // إعداد الخدمة للتوصيل
                if (type == 1)
                {
                    txtsalaServicePercent.Text = "0";
                    txtSalaServiceValue.Text = "0";
                }

                // استدعاء الدالة الموحدة للإضافة أو التعديل
                await CreateNewOrderAsync();

                // إعادة تمكين الزر وتهيئة العناصر
                btnOrder.Enabled = true;
                txtBarcode.Focus();
                AdditionsList.Clear();
                getBillTotal();
            }
            catch (Exception ex)
            {
                btnOrder.Enabled = true;
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorSavingInvoice, ex.Message));
            }
        }


        public async Task CreateNewOrderAsync()
        {
            if (dgDetails.Rows.Count == 0) return;

            if (type == 1 && txtPhoneForDelivery.Text.Length < 5)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ClientDataRequiredForDelivery);
                return;
            }

            tbl_clients client = null;
            if (type == 1)
                client = SaveClientWithServerChanges(txtClientNameForDelivery.Text, txtPhoneForDelivery.Text, richTextBox1.Text);

            cashPAid = Convert.ToDecimal(txtPaid.Text);

            // ====== إعداد DTO ======
            var saleDto = new SaleBillDto
            {
                Id = null, // جديد
                User_Id = Program.Casher_Id,
                type = type,
                Client_Id = client?.Id,
                Client_Name = client?.client_name,
                Client_Phone = client?.client_phone,
                Client_Address = client?.client_address,
                Total = Math.Round(decimal.Parse(txtTotal.Text), 4).removeZeros(),
                DiscountPercent = Math.Round(decimal.Parse(txtDiscountPercentage.Text), 4).removeZeros(),
                DiscountValue = Math.Round(decimal.Parse(txtDiscountValue.Text), 4).removeZeros(),
                Service = Math.Round(decimal.Parse(txtSalaServiceValue.Text), 4).removeZeros(),
                ChargingCost = Math.Round(decimal.Parse(txtDeliveryService.Text), 4).removeZeros(),
                VatPercent = Math.Round(decimal.Parse(txtVatPercent.Text), 4).removeZeros(),
                VatValue = Math.Round(decimal.Parse(txtVatValue.Text), 4).removeZeros(),
                IsDone = false,
                StoreId = cmbStores.SelectedValue.ToString(),
                Transactions = new List<SaleBillTransactionDto>(),
                Additions = new List<SaleBillTransactionDto>()
            };

            int rowNo = 1;

            // ====== تجهيز Transactions من dgDetails ======
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                bool IsItem = bool.Parse(row.Cells[dgvchIsItem.Name].Value.ToString());
                string Id = row.Cells[0].Value.ToString();
                decimal Quantity = decimal.Parse(row.Cells[2].Value.ToString());
                decimal UnitPrice = decimal.Parse(row.Cells[4].Value.ToString());
                string UnitId = row.Cells[3].Value.ToString();
                decimal disPer = decimal.Parse(row.Cells[dgvtDisPer.Name].Value.ToString());
                decimal disVal = decimal.Parse(row.Cells[dgvtDisVal.Name].Value.ToString());
                string Notes = row.Cells[dgvtNotes.Name].Value != null ? row.Cells[dgvtNotes.Name].Value.ToString() : "";

                saleDto.Transactions.Add(new SaleBillTransactionDto
                {
                    Id = null,
                    ComponentID = IsItem ? null : Id,
                    ItemId = IsItem ? Id : null,
                    name = row.Cells[1].Value.ToString(),
                    Quantity = Quantity,
                    UnitId = UnitId,
                    UnitPrice = UnitPrice,
                    DiscountPercent = disPer,
                    DiscountValue = disVal,
                    notes = Notes,
                    RowNo = rowNo++
                });
            }

            // ====== تجهيز Additions ======
            foreach (var ad in AdditionsList)
            {
                var AddedProduct = uow.db.tbl_product.FirstOrDefault(p => p.Id == ad.AdditionProductId);
                string RelatedTrxID = dgDetails.Rows.Cast<DataGridViewRow>()
                                        .FirstOrDefault(r => r.Cells[dgvtRowCount.Name].Value.ToString() == ad.ItemRowNo.ToString())
                                        ?.Cells[dgvtTransactionId.Name].Value?.ToString();

                saleDto.Additions.Add(new SaleBillTransactionDto
                {
                    Id = null,
                    ComponentID = null,
                    ItemId = ad.AdditionProductId,
                    name = ad.AdditionProductName,
                    Quantity = ad.quantity ?? 0,
                    UnitId = AddedProduct?.UnitId,
                    UnitPrice = ad.unitPrice ?? 0,
                    DiscountPercent = 0,
                    DiscountValue = 0,
                    notes = "",
                    RowNo = rowNo++,
                    relatedTrxID = RelatedTrxID
                });
            }

            // ====== إضافة أو تعديل الفاتورة المؤقتة ======
            var saleBill = await AddEditTempSaleBillAsync(saleDto);
            if (saleBill == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ErrorSavingInvoiceTryAgain);
                reset();
                return;
            }

            LastSavedOrderId = saleBill.Id;

            // ====== تحديث dgDetails TransactionId بعد الحفظ ======
            foreach (var trx in saleDto.Transactions)
            {
                var row = dgDetails.Rows.Cast<DataGridViewRow>()
                            .FirstOrDefault(r => r.Cells[1].Value.ToString() == trx.name);
                if (row != null) row.Cells[dgvtTransactionId.Name].Value = trx.Id;
            }

            d.InsertIntoLog("TempSaleBills", " شاشة البيع ", "اضافة اوردر", $"عمل اوردر ورقم الفاتورة هو {saleBill.Count}", null, null, saleBill.Id);

            reset();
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
                        CreatedUserId = currentUserId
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
                        pos = uow.pos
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
                        pos = uow.pos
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
                    Is_Deleted = false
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
                    pos = uow.pos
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
                        CreatedUserId = currentUserId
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
                        pos = uow.pos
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
                        CreatedUserId = currentUserId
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
                        pos = uow.pos
                    });
                }
            }

            uow.db.SaveChanges();

            foreach (var sc in serverChanges)
                ServerChanges.SaveServerChanges(sc);

            return client;
        }



        private void button4_Click_2(object sender, EventArgs e)
        {
            showItems();
            LoadComponents();
        }




        private void getUnFinishedOrderData(string id)
        {
            try
            {

                getBillTotal();
                AdditionsList.Clear();

                isAdding = true;
                userHavePermission = uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 127) || Convert.ToBoolean(Program.CurrentUser.Is_Admin);
                TempSaleBill bill = uow.db.TempSaleBills.FirstOrDefault(p => p.Id == id);
                txtCount.Text = bill.Count.ToString();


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
                    bool isProduct = tx.Product_Id != null ? true : false;
                    dgDetails.Rows.Add(isProduct ? tx.Product_Id : tx.ComponentId, isProduct ? tx.tbl_product.Name : tx.tbl_component.Name, tx.Quantity?.ToString("G29"), null, tx.UnitPrice?.ToString("G29"), tx.TotalBeforeDiscont?.ToString("G29"), tx.DiscountPercent.Value.ToString("G29"), tx.DiscountValue.Value.ToString("G29"), tx.TotalPrice.Value.ToString("G29"), isProduct, tx.Notes ?? "", null, no, tx.Id);
                    no++;
                    DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                    var unitsIDList = uow.db.tbl_units.Where(p => p.Id == tx.UnitId || p.ParentUnitId == tx.UnitId || (p.ParentUnitId == tx.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == tx.tbl_units.ParentUnitId).Distinct().ToList();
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
                        transactionProductId = mainTrx.Product_Id,
                        transactionProductName = mainTrx.Name,
                        ItemRowNo = ItemRowNo,
                    });
                }
                decimal BillTotal = 0;
                decimal ItemsTotal = 0;
                foreach (DataGridViewRow row in dgDetails.Rows)
                {
                    decimal total = Convert.ToDecimal(row.Cells[dgvtTotal.Name].Value);
                    ItemsTotal += total.removeZeros();
                }
                lblItemsTotal.Text = Math.Round(ItemsTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();
                decimal AdditionsTotal = 0;

                foreach (var item in AdditionsList)
                {
                    AdditionsTotal += item.totalPrice.Value;
                }
                lblAdditionsTotal.Text = Math.Round(AdditionsTotal, 4, MidpointRounding.AwayFromZero).removeZeros().ToString();

                BillTotal = ItemsTotal + AdditionsTotal;
                txtTotal.Text = BillTotal.ToString();
                txtDiscountPercentage.Text = bill.DiscountPercent.Value.removeZeros().ToString();
                txtDiscountValue.Text = bill.DiscountValue.Value.removeZeros().ToString();
                txtsalaServicePercent.Text = (100 * bill.Service / bill.TotalAfterDiscount).Value.removeZeros().ToString();
                txtSalaServiceValue.Text = bill.Service.Value.removeZeros().ToString();
                txtVatPercent.Text = bill.VatPercent.Value.removeZeros().ToString();
                txtVatValue.Text = bill.VatValue.Value.removeZeros().ToString();
                txtDeliveryService.Text = bill.ChargingCost.Value.removeZeros().ToString();

                txtFinal.Text = ((BillTotal + bill.Service.Value + bill.VatValue.Value + bill.ChargingCost ?? 0) - bill.DiscountValue.Value).removeZerosToStr();

                txtPaid.Text = ((BillTotal + bill.Service.Value + bill.VatValue.Value + bill.ChargingCost ?? 0) - bill.DiscountValue.Value).removeZerosToStr();


                checkEdit();
                isAdding = false;
            }
            catch
            {
                isAdding = false;
            }
        }

        private void checkEdit()
        {
            if (_BillId != null)
            {
                dgDetails.AllowUserToDeleteRows = false;
                if (!userHavePermission)
                {
                    panel2.Enabled = false;
                    gbDelivery.Enabled = false;

                }
            }
            else
            {
                dgDetails.AllowUserToDeleteRows = true;
                panel2.Enabled = true;
                gbDelivery.Enabled = true;

            }
        }



        private IQueryable<TempTransaction> itemTransaction(int rowIndex)
        {
            if (rowIndex >= 0 && dgDetails.Rows[rowIndex] != null)
            {
                var id = dgDetails.Rows[rowIndex].Cells[0].Value.ToString();
                bool isProduct = (bool)dgDetails.Rows[rowIndex].Cells[dgvchIsItem.Name].Value;
                var billTx = uow.db.TempTransactions.Where(p => p.IsDeleted != true && p.tempsale_bill_Id == _BillId);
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
            if (_BillId == null)
            {
                if (dgDetails.CurrentRow != null)
                {
                    int no = Convert.ToInt32(dgDetails.CurrentRow.Cells[dgvtRowCount.Name].Value.ToString());
                    var adds = AdditionsList.Where(x => x.ItemRowNo == no).ToList();
                    if (adds == null || adds.Count() == 0)
                    {

                    }
                    else
                    {
                        foreach (var item in adds)
                        {
                            AdditionsList.Remove(item);
                        }
                    }
                    dgDetails.Rows.Remove(dgDetails.CurrentRow);
                    getBillTotal();
                }
                else
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (panelCategoriesList.Visible == true)
            {
                PanelItemsMaster.Visible = true;
                panelCategoriesList.Visible = false;
            }
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            showCategories();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }


        private void dgDetails_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            string phone = txtPhoneForDelivery.Text;
            var client = uow.db.tbl_clients.FirstOrDefault(p => p.client_phone == phone);
            frmCustomerOrders frm = new frmCustomerOrders(client);
            frm.ShowDialog();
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
                showCategories();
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
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SelectRow, Messages.Attention, MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void panel65_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtDiscountValue_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter){

            //};
        }

        private void txtDiscountPercentage_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtDiscountValue_TextChanged_1(object sender, EventArgs e)
        {
            if (txtDiscountValue.Focused)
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
                    var client = uow.db.tbl_clients.FirstOrDefault(p => p.client_no == ClientNo);
                    if (client != null)
                    {

                        txtClientNameForDelivery.Text = client.client_name;
                        richTextBox1.Text = client.client_address;
                        txtPhoneForDelivery.Text = client.client_phone?.ToString();

                        var lSale = uow.db.TempSaleBills.Where(p => p.Client_Id == client.Id && p.ChargingCost != 0).OrderByDescending(p => p.Date).FirstOrDefault();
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
                        dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Math.Round(Total, 4).ToString("G29");

                        if (e.ColumnIndex == dgvtDisPer.Index)
                        {
                            if (dgDetails.CurrentCell.ColumnIndex == dgvtDisPer.Index)
                            {
                                decimal disPer = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value.ToString());
                                decimal disVal = disPer * Total / 100;
                                dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = Math.Round(disVal, 4, MidpointRounding.AwayFromZero).ToString("G29");
                                calculateDiscountFromDataGridView();
                            }
                        }

                        if (e.ColumnIndex == dgvtDisVal.Index)
                        {
                            if (dgDetails.CurrentCell.ColumnIndex == dgvtDisVal.Index)
                            {
                                decimal disVal = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value.ToString());
                                decimal disPer = disVal / Total * 100;
                                dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value = Math.Round(disPer, 4, MidpointRounding.AwayFromZero).ToString("G29");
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
                            dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value = Math.Round(Total, 4, MidpointRounding.AwayFromZero).ToString("G29");

                            getBillTotal();
                        }

                        if (e.ColumnIndex == dgvtDisPer.Index)
                        {
                            decimal Total = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value.ToString());
                            decimal disPer = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value.ToString());
                            decimal disVal = disPer * Total / 100;
                            dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value = Math.Round(disVal, 4, MidpointRounding.AwayFromZero).ToString("G29");
                            dgDetails.CurrentRow.Cells[dgvtTotalAfterDiscount.Name].Value = Total - disVal;
                            calculateDiscountFromDataGridView();
                            getBillTotal();
                        }

                        if (e.ColumnIndex == dgvtDisVal.Index)
                        {
                            decimal Total = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtTotal.Name].Value.ToString());
                            decimal disVal = decimal.Parse(dgDetails.CurrentRow.Cells[dgvtDisVal.Name].Value.ToString());
                            decimal disPer = disVal / Total * 100;
                            dgDetails.CurrentRow.Cells[dgvtDisPer.Name].Value = Math.Round(disPer, 4, MidpointRounding.AwayFromZero).ToString("G29");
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
                dgDetails.CurrentRow.Cells[dgvtQ.Name].Value = Math.Round(Q, 4);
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

            txtDiscountValue.ReadOnly = false;
            ((TextBox)sender).Focus();
            //txtDiscountPercentage.Focus();
        }

        private void txtDiscountPercentage_TextChanged(object sender, EventArgs e)
        {
            if (txtDiscountPercentage.Focused)
                getDiscountPerAndValue();
        }



        private void btnOrder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Add)
            {
                txtBarcode.Focus();
            }
        }



        private void dgDetails_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (_BillId != null && ImportantFunctions.CheckPermission(btnDeleteRow) == false)
            {
                e.Cancel = true;
                return;
            }
        }

        private void panel182_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblItemsTotal_Leave(object sender, EventArgs e)
        {

        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmMakeOrder1026_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCategories_Click(null, null);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                btnCategories_Click(null, null);
                // Handle key at form level.
                // Do not send event to focused control by returning true.
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void rbChangePrice_CheckedChanged(object sender, EventArgs e)
        {
            if (rbChangePrice.Checked)
                cbAllowMultiNum.Checked = true;
            else
                cbAllowMultiNum.Checked = false;
        }

        public class tempsalebillparams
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
            public bool IsAccepted { get; set; }

        }

        private void gunaAdvenceButton2_Click(object sender, EventArgs e)
        {
            FrmNotAcceptedTempBills f = new FrmNotAcceptedTempBills();
            f.ShowDialog();
            dgDetails.Rows.Clear();
            getUnFinishedOrderData(_BillId);

        }




        public async Task<TempSaleBill> AddEditTempSaleBillAsync(SaleBillDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));

            string failBillId = null;
            var serverChangesList = new List<ServerChangeDTO>();

            using (var db = new Entities(uow.CS))
            using (var dbTran = db.Database.BeginTransaction())
            {
                try
                {
                    // ====== prepare bill ======
                    var billId = dto.Id ?? Guid.NewGuid().ToString();
                    failBillId = billId;

                    var bill = await db.TempSaleBills.FindAsync(billId);
                    bool isNewBill = bill == null;

                    if (isNewBill)
                    {
                        bill = new TempSaleBill { Id = billId };
                        db.TempSaleBills.Add(bill);
                    }

                    // ====== set bill properties ======
                    bill.Date = DateTime.Now;
                    bill.User_Id = dto.User_Id;
                    bill.type = dto.type == -1 ? "قاعة" : dto.type == 0 ? "تيك اواي" :
                                dto.type == 1 ? "دليفري" : dto.type == 2 ? "صالة" : "بالسيارة";
                    bill.Client_Id = dto.Client_Id;
                    bill.Client_Name = dto.Client_Name;
                    bill.Client_Phone = dto.Client_Phone;
                    bill.Client_Address = dto.Client_Address;
                    bill.Total = dto.Total ?? 0;
                    bill.DiscountPercent = dto.DiscountPercent ?? 0;
                    bill.DiscountValue = dto.DiscountValue ?? 0;
                    bill.TotalAfterDiscount = (dto.Total ?? 0) - (dto.DiscountValue ?? 0);
                    bill.Service = dto.Service ?? 0;
                    bill.TotalAfterService = bill.TotalAfterDiscount + (dto.Service ?? 0);
                    bill.VatPercent = dto.VatPercent ?? 0;
                    bill.VatValue = dto.VatValue ?? 0;
                    bill.TotalAfterVat = bill.TotalAfterService + (dto.VatValue ?? 0);
                    bill.ChargingCost = dto.ChargingCost ?? 0;
                    bill.FinalValue = bill.TotalAfterVat + (dto.ChargingCost ?? 0);
                    bill.IsAccepted = dto.IsDone;
                    bill.IsDeleted = false;
                    bill.CreatedDate = isNewBill ? DateTime.Now : bill.CreatedDate;
                    bill.LastModifiedDate = isNewBill ? (DateTime?)null : DateTime.Now;
                    bill.CreatedUserId = isNewBill ? Program.Casher_Id : bill.CreatedUserId;
                    bill.LastActionUserId = Program.Casher_Id;

                    // ====== ServerChange for bill ======
                    serverChangesList.Add(new ServerChangeDTO
                    {
                        connectionStr = uow.CS,
                        action = isNewBill ? ServerAction.Insert : ServerAction.Update,
                        tableName = "TempSaleBills",
                        keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", bill.Id) },
                        machineId = uow.MachineId,
                        synchronization = uow.sync,
                        pos = uow.pos
                    });

                    // ====== handle stock permission ======
                    var perm = await AddEditTempStockPermissionAsync(db, null, new StockPermissionDto
                    {
                        BranchId = bill.BranchId ?? Program.currentBranch.Id,
                        ConstraintId = bill.Id,
                        ConstraintTypeId = 2, // إخراج
                        IsIn = false,
                        SessionId = uow.SessionId,
                        StoreId = dto.StoreId,
                        UserId = bill.User_Id
                    }, serverChangesList);

                    if (perm == null)
                        throw new Exception(Messages.ErrorSavingTempInvoiceIssueVoucher);

                    // ====== handle transactions ======
                    var trxIdsFromDto = new List<string>();

                    if (dto.Transactions != null)
                    {
                        int rowNo = 1;
                        foreach (var trxDto in dto.Transactions)
                        {
                            trxDto.BillId = bill.Id;
                            trxDto.RowNo = rowNo++;

                            var trx = await AddEditTempTransactionAsync(db, trxDto.Id, trxDto, serverChangesList, perm.Id);
                            if (trx == null) throw new Exception(string.Format(Messages.ErrorSavingItem, trxDto?.name));

                            trxIdsFromDto.Add(trx.Id);
                        }
                    }

                    if (dto.Additions != null)
                    {
                        foreach (var addDto in dto.Additions)
                        {
                            addDto.BillId = bill.Id;

                            var addTrx = await AddEditTempTransactionAsync(db, addDto.Id, addDto, serverChangesList, perm.Id);
                            if (addTrx == null) throw new Exception(string.Format(Messages.ErrorSavingItem, addDto?.name));

                            trxIdsFromDto.Add(addTrx.Id);
                        }
                    }

                    // ====== mark old transactions not in DTO as deleted ======
                    var existingTrxs = db.TempTransactions.Where(p => p.tempsale_bill_Id == bill.Id && p.IsDeleted != true).ToList();
                    foreach (var oldTrx in existingTrxs)
                    {
                        if (!trxIdsFromDto.Contains(oldTrx.Id))
                        {
                            oldTrx.IsDeleted = true;
                            oldTrx.LastModifiedDate = DateTime.Now;
                            oldTrx.LastActionUserId = Program.Casher_Id;

                            serverChangesList.Add(new ServerChangeDTO
                            {
                                connectionStr = uow.CS,
                                action = ServerAction.Update,
                                tableName = "TempTransactions",
                                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", oldTrx.Id) },
                                machineId = uow.MachineId,
                                synchronization = uow.sync,
                                pos = uow.pos
                            });

                            // ====== mark related StockPermissionInfo as deleted ======
                            var infos = db.tbl_stock_permissions_info.Where(p => p.TransactionId == oldTrx.Id && p.IsDeleted != true).ToList();
                            foreach (var info in infos)
                            {
                                info.IsDeleted = true;
                                info.LastModifiedDate = DateTime.Now;
                                info.LastActionUserId = Program.Casher_Id;

                                serverChangesList.Add(new ServerChangeDTO
                                {
                                    connectionStr = uow.CS,
                                    action = ServerAction.Update,
                                    tableName = "tbl_stock_permissions_info",
                                    keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                                    machineId = uow.MachineId,
                                    synchronization = uow.sync,
                                    pos = uow.pos
                                });
                            }
                        }
                    }

                    // ====== save changes & commit ======
                    await db.SaveChangesAsync();
                    dbTran.Commit();

                    // ====== execute server changes ======
                    foreach (var sc in serverChangesList)
                        ServerChanges.SaveServerChanges(sc);

                    // ====== log insertion ======
                    await InsertLogAsync($"تم إضافة/تعديل فاتورة مؤقتة: {bill.Id}", bill.User_Id);

                    return bill;
                }
                catch (Exception ex)
                {
                    try { dbTran.Rollback(); } catch { }
                    return null;
                }
            }
        }


        // ====== Helpers for Temp ======
        private async Task<tbl_stock_permissions> AddEditTempStockPermissionAsync(Entities db, string oldPermId, StockPermissionDto dto, List<ServerChangeDTO> serverChanges)
        {
            var No = (await db.tbl_stock_permissions.MaxAsync(p => (int?)p.No) ?? 0) + 1;
            var storeManager = await db.tbl_stores.Where(p => p.Id == dto.StoreId).Select(p => p.store_resident).FirstOrDefaultAsync() ?? "";

            tbl_stock_permissions perm = string.IsNullOrEmpty(oldPermId)
                ? new tbl_stock_permissions { Id = Guid.NewGuid().ToString(), date = DateTime.Now, No = No, SessionId = dto.SessionId }
                : await db.tbl_stock_permissions.FindAsync(oldPermId);

            perm.branch_id = dto.BranchId;
            perm.ConstraintTypeId = dto.ConstraintTypeId;
            perm.ConstraintRowId = dto.ConstraintId;
            perm.store_id = dto.StoreId;
            perm.store_manager = storeManager;
            perm.type = dto.IsIn ? "اذن استلام" : "اذن صرف";
            perm.IsDeleted = false;
            perm.CreatedDate = perm?.CreatedDate ?? DateTime.Now;
            perm.LastModifiedDate = DateTime.Now;
            perm.CreatedUserId = perm?.CreatedUserId ?? dto.UserId;
            perm.LastActionUserId = dto.UserId;

            if (string.IsNullOrEmpty(oldPermId)) db.tbl_stock_permissions.Add(perm);

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = uow.CS,
                action = string.IsNullOrEmpty(oldPermId) ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_stock_permissions",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", perm.Id) },
                machineId = uow.MachineId,
                synchronization = uow.sync,
                pos = uow.pos
            });

            return perm;
        }

        private async Task<TempTransaction> AddEditTempTransactionAsync(Entities db, string oldTrxId, SaleBillTransactionDto dto, List<ServerChangeDTO> serverChanges, string stockPermId)
        {
            // حساب تكلفة العنصر
            decimal itemCost = await new ItemBusiness(uow.CS).CalculateItemCost(dto.ItemId, uow.SysK);

            var Units = await db.tbl_units.FirstOrDefaultAsync(p => p.Id == dto.UnitId);
            var item = await db.tbl_product.FirstOrDefaultAsync(p => p.Id == dto.ItemId);

            decimal totalCost = itemCost * (dto.Quantity * Units.QuantityFromParent.Value / item.tbl_units.QuantityFromParent.Value);

            // جلب أو إنشاء المعاملة
            var trx = string.IsNullOrEmpty(oldTrxId)
                ? new TempTransaction { Id = Guid.NewGuid().ToString(), tempsale_bill_Id = dto.BillId }
                : await db.TempTransactions.FindAsync(oldTrxId);

            trx.No = dto.RowNo;
            trx.ComponentId = dto.ComponentID;
            trx.Product_Id = dto.ItemId;
            trx.Name = dto.name;
            trx.UnitId = dto.UnitId;
            trx.Quantity = dto.Quantity;
            trx.UnitPrice = dto.UnitPrice;
            trx.TotalBeforeDiscont = dto.Quantity * dto.UnitPrice;
            trx.DiscountPercent = dto.DiscountPercent;
            trx.DiscountValue = dto.DiscountValue;
            trx.TotalPrice = (dto.Quantity * dto.UnitPrice) - dto.DiscountValue;
            trx.UnitCost = itemCost;
            trx.TotalCost = totalCost;
            trx.IsDeleted = false;
            trx.CreatedDate = trx?.CreatedDate ?? DateTime.Now;
            trx.LastModifiedDate = DateTime.Now;
            trx.CreatedUserId = trx?.CreatedUserId ?? dto.UserId;
            trx.LastActionUserId = dto.UserId;

            if (string.IsNullOrEmpty(oldTrxId)) db.TempTransactions.Add(trx);

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = uow.CS,
                action = string.IsNullOrEmpty(oldTrxId) ? ServerAction.Insert : ServerAction.Update,
                tableName = "TempTransactions",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", trx.Id) },
                machineId = uow.MachineId,
                synchronization = uow.sync,
                pos = uow.pos
            });

            // ===== Add/Edit StockPermissionInfo بنفس نمط الـ DTO =====
            var permInfoDto = new StockPermissionInfoDto
            {
                StockPermissionId = stockPermId,
                TransactionId = trx.Id,
                ComponentId = dto.ComponentID,
                ItemId = dto.ItemId,
                No = dto.RowNo,
                InQuantity = 0,
                OutQuantity = dto.Quantity,
                UnitId = dto.UnitId,
                UserId = dto.UserId
            };

            await AddEditTempStockPermissionInfoAsync(db, null, permInfoDto, serverChanges);

            return trx;
        }

        private async Task<tbl_stock_permissions_info> AddEditTempStockPermissionInfoAsync(Entities db, string oldInfoId, StockPermissionInfoDto dto, List<ServerChangeDTO> serverChanges)
        {
            tbl_stock_permissions_info info;

            if (!string.IsNullOrEmpty(oldInfoId))
            {
                info = await db.tbl_stock_permissions_info.FirstOrDefaultAsync(p => p.Id == oldInfoId);
                if (info == null)
                {
                    info = new tbl_stock_permissions_info { Id = oldInfoId };
                    db.tbl_stock_permissions_info.Add(info);
                }
            }
            else
            {
                // بحث عن info قديم مرتبط بنفس trx + component + item
                info = await db.tbl_stock_permissions_info
                               .FirstOrDefaultAsync(p => p.TransactionId == dto.TransactionId &&
                                                         p.component_Id == dto.ComponentId &&
                                                         p.ItemId == dto.ItemId);
                if (info == null)
                {
                    info = new tbl_stock_permissions_info { Id = Guid.NewGuid().ToString() };
                    db.tbl_stock_permissions_info.Add(info);
                }
            }

            info.stock_permission_id = dto.StockPermissionId;
            info.ItemId = dto.ItemId;
            info.component_Id = dto.ComponentId;
            info.No = dto.No;
            info.stock_in = (double)dto.InQuantity;
            info.stock_out = (double)dto.OutQuantity;
            info.TrxUnitId = dto.UnitId;
            info.TransactionId = dto.TransactionId;
            info.IsDeleted = false;
            info.CreatedDate = info?.CreatedDate ?? DateTime.Now;
            info.LastModifiedDate = DateTime.Now;
            info.CreatedUserId = info?.CreatedUserId ?? dto.UserId;
            info.LastActionUserId = dto.UserId;

            serverChanges.Add(new ServerChangeDTO
            {
                connectionStr = uow.CS,
                action = string.IsNullOrEmpty(oldInfoId) ? ServerAction.Insert : ServerAction.Update,
                tableName = "tbl_stock_permissions_info",
                keysValues = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("Id", info.Id) },
                machineId = uow.MachineId,
                synchronization = uow.sync,
                pos = uow.pos
            });

            return info;
        }


        // ====== Insert Log Helper ======
        private async Task InsertLogAsync(string message, string userId)
        {
            var log = new tbl_Log
            {
                Id = Guid.NewGuid().ToString(),
                Discription = message,
                CreatedDate = DateTime.Now,
                User_Id = userId
            };
            uow.db.tbl_Log.Add(log);
            await uow.db.SaveChangesAsync();
        }

    }

}

