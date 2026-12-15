using OneClickPOS.MainPagesForms;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickPOS.ReportMaker;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Data;
using Guna.UI.WinForms;
using System.Drawing;
using OneClickData;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.EmployeeServices
{
    public partial class frmEmployeeConsumptionAddEdit : Form
    {
        string imagePath = System.IO.Directory.GetCurrentDirectory() + "/Images/";
        public static string itemIdChoozen = "";
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        UserBusiness userBusiness;
        ImportantFunctions d;
        Functions f;

        string itemImagePath = "";
        public frmEmployeeConsumptionAddEdit()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(Program.CS);

            itemImagePath = uow.db.tbl_cashier_machines.FirstOrDefault(p => p.Id == Program.Machine.Id).ItemsImagesBath + "/";

            Program.currentBranch.Id = Program.currentBranch.Id == 0 ? 1 : Program.currentBranch.Id;

            txtCount.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtBarcode.KeyPress += ImportantFunctions.textBox1_KeyPress;

            #region Load DropDowns

            cmbEmployee.DisplayMember = "Name";
            cmbEmployee.ValueMember = "Id";
            cmbEmployee.DataSource = dropDownBusiness.LoadEmployessAsync();

            LoadBranches();

            #endregion

            timer1.Start();
            LoadCategories();
            var category = uow.db.tbl_categories.Where(p => p.IsDeleted != true).OrderBy(p => p.category_no).FirstOrDefault();

            if (cbCategoryVisible.Checked)
            {
                PanelNewCategories.Visible = true;
                btnCategory.Enabled = false;
            }
            else
            {
                PanelNewCategories.Visible = false;
                btnCategory.Enabled = true;
            }
        }

        #region Events

        private async void frmEmployeeConsumptionAddEdit_Load(object sender, EventArgs e)
        {
            if (Program.Session_Id == null)
            {
                Close();
                return;
            }

            await LoadNextNoAsync();
        }

        private void cmbBranches_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStoresForSelectedBranch();
            //LoadEmployeesForSelectedBranch();
        }

        private void cbCategoryVisible_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCategoryVisible.Checked)
            {
                PanelNewCategories.Visible = true;
                panelCategoriesList.Visible = false;
                btnCategory.Enabled = false;
            }
            else
            {
                PanelNewCategories.Visible = false;
                panelCategoriesList.Visible = true;
                btnCategory.Enabled = false;
            }
        }

        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.ColumnIndex == 3)
                {
                    string UnitId = dgDetails.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                    tbl_units ItemUnit = null;
                    decimal ItemUnitPrice = 0;
                    bool isItem = (bool)dgDetails.Rows[e.RowIndex].Cells[6].Value;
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
                        dgDetails.Rows[e.RowIndex].Cells[4].Value = newPrice;

                    }
                    dgDetails.Rows[e.RowIndex].Cells[5].Value = (decimal)dgDetails.Rows[e.RowIndex].Cells[4].Value * (decimal)dgDetails.Rows[e.RowIndex].Cells[2].Value;
                }
                decimal Quantity = Convert.ToDecimal(dgDetails.CurrentRow.Cells[2].Value);
                decimal Price = Convert.ToDecimal(dgDetails.CurrentRow.Cells[4].Value);
                decimal Total = Quantity * Price;
                dgDetails.CurrentRow.Cells[5].Value = Math.Round(Total, 2, MidpointRounding.AwayFromZero);
            }
            catch
            { }
        }

        #endregion

        #region Methods

        public async void Reset()
        {
            await LoadNextNoAsync();
            dgDetails.Rows.Clear();
        }

        private async Task LoadNextNoAsync()
        {
            var bus = CreateEmployeesBusiness();
            txtCount.Text = (await bus.GetEmployeeConsumptionNoAsync()).ToString();
        }

        public void LoadItems(string categoryId = null)
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();

            #region Get Products As Query
            IQueryable<tbl_product> products;

            products = uow.db.tbl_product.Where(p => p.Deleted != true && p.tbl_categories.isVisable != false && (p.Category_Id == categoryId || categoryId == null));

            if (!string.IsNullOrWhiteSpace(txtsearch.Text))
            {
                var names = txtsearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in names)
                    products = products.Where(p => p.Name.Contains(item));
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
                    TitleBackGroundColors = SystemColors.GradientInactiveCaption,
                    Tag = "Item",
                    Title = item.parent_Id == null ? item.Name.ToString() : item.tbl_products_parents.Name,
                    Price = item.parent_Id == null ? item.PriceList.ToString() : "",
                    ShowPrice = item.parent_Id == null,
                    ImagePath = item.Image == null ? "" : imagePath + item.Image,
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
                itemPnls[index] = pnlItem;
                index++;
            }
            PanelItemsMaster.Controls.AddRange(itemPnls);
            showItems();
        }

        public void LoadCategories()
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
                        TextAlign = POSLanguageHelper.IsEnglish ? HorizontalAlignment.Left : lblitemName.TextAlign,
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
                        TextAlign = POSLanguageHelper.IsEnglish ? HorizontalAlignment.Left : NewlblitemName.TextAlign,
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

        public void LoadComponents()
        {
            PanelItemsMaster.Visible = false;
            PanelItemsMaster.Controls.Clear();

            #region Get Products As Query
            IQueryable<tbl_component> components;
            components = uow.db.tbl_component.Where(p => p.IsDeleted != true);
            #endregion

            if (!string.IsNullOrWhiteSpace(txtsearch.Text))
            {
                var names = txtsearch.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var item in names)
                    components = components.Where(p => p.Name.Contains(item));
            }

            #region get all items for selected Category
            var ItemsX = components.ToList().OrderBy(p => p.No).Take(2000).Select(x => new
            {
                x.Id,
                x.No,
                x.Name,
                x.Price,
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
                    TitleBackGroundColors = SystemColors.GradientInactiveCaption,
                    Price = item.Price.ToString(),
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
                itemPnls[index] = pnlItem;
                index++;
            }
            PanelItemsMaster.Controls.AddRange(itemPnls);
            showItems();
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

        public void ChooseItem(string itemId, bool? isParent = false)
        {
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

                dgDetails.Rows.Add(itemId, pr.Name, 1, null, pr.PriceList, pr.PriceList, true);
                DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];

                var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                cmb.DataSource = unitsIDList;

                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.Value = pr.UnitId;
            }
            else
            {
                if (index != -1)
                {
                    int qu = 1 + (int.Parse)(dgDetails.Rows[index].Cells[2].Value.ToString());
                    decimal unPrice = (decimal)dgDetails.Rows[index].Cells[4].Value;
                    dgDetails.Rows[index].Cells[2].Value = qu.ToString();
                    dgDetails.Rows[index].Cells[5].Value = (qu * unPrice).ToString();
                    index = -1;
                }
            }
        }

        public void ChooseComponent(string Id)
        {
            var pr = uow.db.tbl_component.FirstOrDefault(p => p.Id == Id);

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

                dgDetails.Rows.Add(Id, pr.Name, 1, null, pr.Price, pr.Price, false);
                DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                var unitsIDList = uow.db.tbl_units.Where(p => p.Id == pr.UnitId || p.ParentUnitId == pr.UnitId || (p.ParentUnitId == pr.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == pr.tbl_units.ParentUnitId).Distinct().ToList();
                cmb.DataSource = unitsIDList;
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.Value = pr.UnitId;
            }
            else
            {
                if (index != -1)
                {
                    int qu = 1 + (int.Parse)(dgDetails.Rows[index].Cells[2].Value.ToString());
                    decimal unPrice = (decimal)dgDetails.Rows[index].Cells[4].Value;
                    dgDetails.Rows[index].Cells[2].Value = qu.ToString();
                    dgDetails.Rows[index].Cells[5].Value = (qu * unPrice).ToString();
                    index = -1;
                }
            }
        }

        public void ChooseCategory(string CategoryId)
        {
            showItems();
            LoadItems(CategoryId);
        }

        public async Task CreateNewOrderAsync(bool print)
        {
            // ===== تحقق من اختيار الموظف =====
            if (cmbEmployee.SelectedValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.CheckData);
                return;
            }

            // ===== تحقق من فتح الوردية =====
            if (Program.Session_Id == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.StartSessionFirst);
                return;
            }

            // ===== تحقق من وجود بيانات =====
            if (dgDetails.Rows.Count == 0)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NoDetailsToAdd);
                return;
            }

            // ===== تجهيز DTO =====
            var dto = new EmployeeConsumptionDTO
            {
                EmployeeId = cmbEmployee.SelectedValue.ToString(),
                BranchId = (int)cmbBranches.SelectedValue,
                Notes = txtNotes.Text,
                SessionId = Program.Session_Id,
                StoreId = cmbStores.SelectedValue?.ToString(), // مهم تبعته في DTO
                Details = new List<EmployeeConsumptionDetailDTO>()
            };

            int rowNo = 1;
            foreach (DataGridViewRow item in dgDetails.Rows)
            {
                if (item.IsNewRow) continue; // تجاهل الصفوف الفارغة

                var detailDto = new EmployeeConsumptionDetailDTO
                {
                    RowNo = rowNo,
                    Id = item.Cells[0].Value?.ToString(), // ItemId أو ComponentId
                    Name = item.Cells[1].Value?.ToString(),
                    Quantity = decimal.Parse(item.Cells[2].Value?.ToString() ?? "0"),
                    UnitId = item.Cells[3].Value?.ToString(),
                    Price = decimal.Parse(item.Cells[4].Value?.ToString() ?? "0"),
                    IsItem = bool.Parse(item.Cells[6].Value?.ToString() ?? "false")
                };

                if (detailDto.IsItem == false)
                {
                    detailDto.ComponentId = detailDto.Id;
                    detailDto.ItemId = null;
                }
                else
                {
                    detailDto.ItemId = detailDto.Id;
                    detailDto.ComponentId = null;
                }

                dto.Details.Add(detailDto);
                rowNo++;
            }

            // ===== استدعاء الدالة الجديدة =====
            try
            {
                var bus = CreateEmployeesBusiness();
                var consumption = await bus.AddEditEmployeeConsumptionAsync(dto, print);

                if (consumption != null && print)
                {
                    var firstDetail = await uow.db.tbl_employees_consumption_details
                        .FirstOrDefaultAsync(p => p.ConsumptionId == consumption.Id);

                    if (firstDetail != null)
                        ReportFunctions.printemployeeconsumption(firstDetail);
                }

                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.SavedSuccessfully, Messages.Save, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Reset();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorSavingData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches.Select(p => new { p.Id, p.branch_name }).ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                {
                    cmbBranches.SelectedValue = Program.currentBranch.Id;
                }

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(286);

                cmbBranches.Enabled = hasAccess;

                //LoadEmployeesForSelectedBranch();
                LoadStoresForSelectedBranch();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void LoadStoresForSelectedBranch()
        {
            if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
            {
                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = dropDownBusiness.LoadStores(branchId);

                if (cmbStores.Items.Count > 0)
                {
                    cmbStores.SelectedIndex = 0;
                }
            }
            else
            {
                cmbStores.DataSource = null;
            }
        }

        //private void LoadEmployeesForSelectedBranch()
        //{
        //    try
        //    {
        //        if (cmbBranches.SelectedValue != null && int.TryParse(cmbBranches.SelectedValue.ToString(), out int branchId))
        //        {
        //            var employeesList = dropDownBusiness.LoadEmployessAsync(branchId);

        //            if (employeesList != null && employeesList.Any())
        //            {
        //                cmbEmployee.DisplayMember = "Name";
        //                cmbEmployee.ValueMember = "Id";
        //                cmbEmployee.DataSource = employeesList;
        //                cmbEmployee.SelectedIndex = -1;
        //            }
        //            else
        //            {
        //                cmbEmployee.DataSource = null;
        //                cmbEmployee.SelectedIndex = -1;
        //            }
        //        }
        //        else
        //        {
        //            cmbEmployee.DataSource = null;
        //            cmbEmployee.SelectedIndex = -1;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show("حدث خطأ أثناء تحميل الموظفين: " + ex.Message);
        //    }
        //}

        private EmployeesBusiness CreateEmployeesBusiness()
        {
            return new EmployeesBusiness(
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

        #region Panels

        private void panelCategoriesList_MouseEnter(object sender, EventArgs e)
        {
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

        private void PanelItemsMaster_MouseEnter(object sender, EventArgs e)
        {
            panelCategoriesList.Focus();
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

        #endregion

        #region Buttons

        private void btnLoadComponent_Click(object sender, EventArgs e)
        {
            LoadComponents();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            showCategories();
        }

        private async void btnSave_Print_Click(object sender, EventArgs e)
        {
            await CreateNewOrderAsync(true);
        }

        private async void btnOrder_Click(object sender, EventArgs e)
        {
            await CreateNewOrderAsync(false);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var f = new frmAllEmployees();
            f.ShowDialog();

            if (f.selectedId != null)
            {
                cmbEmployee.SelectedValue = f.selectedId;
            }
            f.Dispose();
        }

        #endregion

        #region PictureBoxes

        private void pictureBox1_Click(object sender, EventArgs e)
        {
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

        #region Texts

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtBarcode.Text != "")
                {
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
                            dgDetails.Rows.Add(Product.Id, Product.Name, 1, null, Product.PriceList, Product.PriceList, true);
                            DataGridViewComboBoxCell cmb = (DataGridViewComboBoxCell)dgDetails.Rows[dgDetails.Rows.Count - 1].Cells[3];
                            var unitsIDList = uow.db.tbl_units.Where(p => p.Id == Product.UnitId || p.ParentUnitId == Product.UnitId || (p.ParentUnitId == Product.tbl_units.ParentUnitId && p.ParentUnitId != null) || p.Id == Product.tbl_units.ParentUnitId).Distinct().ToList();
                            cmb.DataSource = unitsIDList;

                            cmb.DisplayMember = "Name";
                            cmb.ValueMember = "Id";
                            cmb.Value = Product.UnitId;
                        }
                        else
                        {
                            if (index != -1)
                            {
                                int qu = 1 + (int.Parse)(dgDetails.Rows[index].Cells[2].Value.ToString());
                                decimal unPrice = (decimal)dgDetails.Rows[index].Cells[4].Value;
                                dgDetails.Rows[index].Cells[2].Value = qu.ToString();
                                dgDetails.Rows[index].Cells[5].Value = (qu * unPrice).ToString();
                                index = -1;
                            }
                        }
                    }
                }
            }
        }

        private void txtsearch_KeyDown(object sender, KeyEventArgs e)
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

        #endregion

    }
}

