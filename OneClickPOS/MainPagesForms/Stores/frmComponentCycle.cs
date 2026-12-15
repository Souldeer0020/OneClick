using static OneClickPOS.Data.ImportantFunctions;
using OneClickBusiness.MenuhatBusiness;
using System.Collections.Generic;
using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Data.SqlClient;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Data;
using OneClickData;
using System.Data;
using System.Linq;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Stores
{
    public partial class frmComponentCycle : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        tbl_component component;
        List<itemComplete> lstComplete = new List<itemComplete>();
        bool lstItemSend = false;
        bool loadData = true;

        public frmComponentCycle(string barcode = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(uow.CS);

            loadComponentNames();

            cartPanel.Visible = true;
            picExit.Visible = false;

            // استدعاء async بعد ظهور الفورم
            this.Shown += async (s, e) =>
            {
                if (!string.IsNullOrEmpty(barcode))
                {
                    // البحث عن الخامة بشكل async
                    component = await uow.db.tbl_component
                        .Where(p => p.IsDeleted != true && p.SysK == uow.SysK  && p.Barcode == barcode)
                        .FirstOrDefaultAsync();

                    if (component != null)
                    {
                        await GetComponentDataAsync();
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BarcodeNotAnyComponent);
                        this.Close();
                    }

                    barcode = null; // إعادة تعيين الباركود بعد الاستخدام
                }

                this.ActiveControl = txtCartBarcode;
                txtCartBarcode.Focus();
            };
        }

        private void frmComponentCycle_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_component", "سجل حركة الصنف", "عرض", "عرض سجل جركة الصنف", null, null, null);
        }
        
        private void frmComponentCycle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                e.Handled = true;
                picExit_Click(null, null);
            }
        }

        #region Buttons

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                tbl_component foundComponent = null;

                if (!string.IsNullOrWhiteSpace(txtCartBarcode.Text))
                {
                    string barcode = txtCartBarcode.Text.Trim();
                    foundComponent = await uow.db.tbl_component
                        .Where(p => p.IsDeleted != true && p.Barcode == barcode && p.SysK == uow.SysK)
                        .FirstOrDefaultAsync();

                    if (foundComponent == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BarcodeNotAnyComponent);
                        return;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(txtCartName.Text))
                {
                    string name = txtCartName.Text.Trim();
                    foundComponent = await uow.db.tbl_component
                        .Where(p => p.IsDeleted != true && p.Name == name && p.SysK == uow.SysK)
                        .FirstOrDefaultAsync();

                    if (foundComponent == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NameNotAnyComponent);
                        return;
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ComponentNotFoundWithData);
                    return;
                }

                // إذا تم العثور على الخامة
                component = foundComponent;
                await GetComponentDataAsync();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorSearchingComponent, ex.Message));
            }
        }

        private void picExit_Click(object sender, EventArgs e)
        {
            cartPanel.Visible = true;
            picExit.Visible = false;

            lblItemName.Text = Messages.ComponentCard;
            txtCartBarcode.Text = "";
            txtCartName.Text = "";
        }

        #endregion

        #region Mehtods

        private async Task GetComponentDataAsync()
        {
            try
            {
                var business = CreateComponentCycleBusiness();

                component = await Task.Run(() =>
                    business.GetComponent(component.Id, Program.SysK));

                // تحميل بيانات المخازن أولاً بشكل async
                await LoadStocksAsync();

                // تحديث واجهة المستخدم
                cartPanel.Visible = false;
                picExit.Visible = true;

                lblItemName.Text = component.Name ?? Messages.ComponentCard;
                txtBarcode.Text = component.Barcode ?? "";
                txtCategory.Text = component.tbl_ComponentCategories?.Name ?? "";
                txtUnit.Text = component.tbl_units?.Name ?? "";
                txtSalePrice.Text = (component.Price ?? 0).ToString("G29");
                txtPurchasePrice.Text = (component.PurchasePrice ?? 0).ToString("G29");
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorLoadingComponentData, ex.Message),
                    Messages.Error,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private async Task LoadSalesAndPurchasesAsync(string storeId = null)
        {
            try
            {
                var business = CreateComponentCycleBusiness();

                var result = await Task.Run(() =>
                    business.GetComponentCycle(
                        component.Id,
                        null,
                        Program.SysK,
                        storeId,
                        cbDateFrom.Checked ? dtpFrom.Value.Date : (DateTime?)null,
                        cbDateTo.Checked ? dtpTo.Value.Date.AddDays(1) : (DateTime?)null
                    )
                );

                picLoadSales.Visible = true;
                picLoadPurchases.Visible = true;
                picLoadInventory.Visible = true;

                // Purchases
                dgvPurchase.AutoGenerateColumns = false;
                dgvPurchase.DataSource = result.Purchases;

                // Sales
                dgvSales.AutoGenerateColumns = false;
                dgvSales.DataSource = result.Sales;

                // Inventory
                dgvInventory.AutoGenerateColumns = false;
                dgvInventory.DataSource = result.InventorySettlement;

                // Transfers
                dgvStoreTransfers.AutoGenerateColumns = false;
                dgvStoreTransfers.DataSource = result.StockTransfers;

                // Manufacturing
                dgvManufactoring.AutoGenerateColumns = false;
                dgvManufactoring.DataSource = result.Manufacturing;

                // Mortals
                dgvMortals.AutoGenerateColumns = false;
                dgvMortals.DataSource = result.Mortals;

                picLoadSales.Visible = false;
                picLoadPurchases.Visible = false;
                picLoadInventory.Visible = false;
            }
            catch (Exception ex)
            {
                picLoadSales.Visible = false;
                picLoadPurchases.Visible = false;
                picLoadInventory.Visible = false;

                DevExpress.XtraEditors.XtraMessageBox.Show(
                    string.Format(Messages.ErrorLoadingData, ex.Message)
                );
            }
        }

        private async Task LoadReportingAsync(string storeId = null)
        {
            try
            {
                var business = CreateComponentCycleBusiness();

                var result = await Task.Run(() =>
                    business.GetComponentCycle(
                        component.Id,
                        null,
                        Program.SysK,
                        storeId,
                        cbDateFrom.Checked ? dtpFrom.Value.Date : (DateTime?)null,
                        cbDateTo.Checked ? dtpTo.Value.Date.AddDays(1) : (DateTime?)null
                    )
                );

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = result.Reporting;

                // Headers
                if (dataGridView1.Columns.Contains("OperationNo"))
                    dataGridView1.Columns["OperationNo"].HeaderText = Messages.OperationNumber;

                if (dataGridView1.Columns.Contains("OperationName"))
                    dataGridView1.Columns["OperationName"].HeaderText = Messages.OperationType;

                if (dataGridView1.Columns.Contains("Date"))
                    dataGridView1.Columns["Date"].HeaderText = Messages.Date;

                if (dataGridView1.Columns.Contains("UnitName"))
                    dataGridView1.Columns["UnitName"].HeaderText = Messages.Unit;

                if (dataGridView1.Columns.Contains("Incoming"))
                    dataGridView1.Columns["Incoming"].HeaderText = Messages.In;

                if (dataGridView1.Columns.Contains("Outgoing"))
                    dataGridView1.Columns["Outgoing"].HeaderText = Messages.Out;

                if (dataGridView1.Columns.Contains("Balance"))
                    dataGridView1.Columns["Balance"].HeaderText = Messages.Balance;

                if (dataGridView1.Columns.Contains("ClientName"))
                {
                    dataGridView1.Columns["ClientName"].HeaderText = Messages.Client;
                    dataGridView1.Columns["ClientName"].Visible = false;
                }

                if (dataGridView1.Columns.Contains("StoreName"))
                {
                    dataGridView1.Columns["StoreName"].HeaderText = Messages.Store;
                    dataGridView1.Columns["StoreName"].Visible = false;
                }

                if (dataGridView1.Columns.Contains("UserName"))
                {
                    dataGridView1.Columns["UserName"].HeaderText = Messages.User;
                    dataGridView1.Columns["UserName"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in LoadSalessAndPurchasesAsync: " + ex.Message);
            }
        }

        private async Task LoadStocksAsync()
        {
            loadData = false;
            dgvStock.Rows.Clear();
            loadData = true;

            try
            {
                var business = CreateComponentCycleBusiness();

                var stockList = await Task.Run(() =>
                    business.GetComponentStockInfoForAllStores(
                        component.Id,
                        Program.SysK
                    )
                );

                dgvStock.Rows.Clear();

                foreach (var item in stockList)
                {
                    dgvStock.Rows.Add(
                        item.StoreId,
                        null, // branch_id مش راجع من البيزنس
                        item.StoreName,
                        item.OpenBalance,
                        item.StockIn,
                        item.StockOut,
                        item.Balance
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in LoadStocksAsync: " + ex.Message);
            }
        }

        private void loadComponentNames()
        {
            try
            {
                string query = @"
                               select Name, Barcode
                               from tbl_component
                               Where ISNULL(IsDeleted,0) <> 1
                               AND SysK = @SysK";

                var parameters = new List<SqlParameter>
                 {
                     new SqlParameter("@SysK", Program.SysK)
                 };

                DataTable dt = f.GetDataTable(query, parameters);


                lstComplete.AddRange(dt.Rows.OfType<DataRow>().Select(dr => new itemComplete { barcode = dr.Field<string>("Barcode"), Name = dr.Field<string>("Name") }).ToList());

                lstItems.DisplayMember = "Name";
                lstItems.ValueMember = "Barcode";
            }
            catch(Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorLoadingComponentData, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ComponentCycleBusiness CreateComponentCycleBusiness()
        {
            return new ComponentCycleBusiness(Program.CS);
        }

        #endregion

        #region TextBoxes

        private void txtCartName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                if (lstItems.Visible == true)
                {
                    lstItems.Focus();
                    lstItems.SelectedIndex = 0;
                }
                else
                {
                    txtCartName_TextChanged(null, null);
                }
            }
            if (lstItemSend == true)
            {
                txtCartName.Focus();
                lstItemSend = false;
            }
        }

        private void txtCartName_TextChanged(object sender, EventArgs e)
        {
            if (txtCartName.Text != "")
            {
                if (txtCartName.Text.Contains("+"))
                {
                    txtCartName.Text = txtCartName.Text.Replace("+", "");
                    lstItems.Visible = false;
                }

                if (txtCartName.Text.Trim() == "")
                {
                    return;
                }

                var data = lstComplete;
                var words = txtCartName.Text.Split(' ').ToArray();
                foreach (var word in words)
                {
                    data = data.Where(p => p.Name.ToLower().Contains(word.ToLower())).ToList();
                }
                if (data.Count > 0)
                {
                    var firstPart = data.Where(p => p.Name.StartsWith(txtCartName.Text)).OrderBy(p => p.Name).ToList();
                    var secondPart = data.Where(p => firstPart.Contains(p) == false).OrderBy(p => Name).ToList();

                    var data2 = new List<itemComplete>();
                    data2.AddRange(firstPart);
                    data2.AddRange(secondPart);
                    lstItems.DataSource = data2;
                    lstItems.Visible = true;
                    lstItems.SelectedIndex = -1;
                }
                else
                {
                    lstItems.Visible = false;
                }
            }
            else
            {
                lstItems.Visible = false;
            }
        }

        private void txtCartBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                btnSearch_Click(btnSearch, null);
            }
        }

        #endregion

        #region Lists

        private void lstItems_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedValue != null)
            {
                txtCartName.Text = ((itemComplete)lstItems.SelectedItem).Name.ToString();
                lstItemSend = true;
                btnSearch_Click(txtCartName, new KeyEventArgs(Keys.Enter));
            }
        }

        private void lstItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lstItems.SelectedValue != null)
                {
                    txtCartName.Text = ((itemComplete)lstItems.SelectedItem).Name.ToString();
                    lstItemSend = true;
                    btnSearch_Click(txtCartName, new KeyEventArgs(Keys.Enter));
                }
            }

            if (e.KeyCode == Keys.Up)
            {
                if (lstItems.SelectedIndex == 0)
                {
                    lstItems.Visible = false;
                    txtCartName.Focus();
                }
            }
        }

        #endregion

        #region DataGridView

        private async void dgvStock_SelectionChanged(object sender, EventArgs e)
        {
            if (!loadData)
                return;

            if (dgvStock.CurrentRow == null || dgvStock.CurrentRow.Cells.Count == 0)
                return;

            string storeId = dgvStock.CurrentRow.Cells[0].Value?.ToString();
            if (string.IsNullOrEmpty(storeId))
                return;

            try
            {
                // استدعاء الدوال async مع await
               
                await LoadSalesAndPurchasesAsync(storeId);
                await LoadReportingAsync(storeId);
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ بدل تجاهله
                Console.WriteLine("Error in dgvStock_SelectionChanged: " + ex.Message);
            }
        }

        #endregion

        private void label18_Click(object sender, EventArgs e)
        {

        }
    }
}
