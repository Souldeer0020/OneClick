using static OneClickPOS.Data.ImportantFunctions;
using OneClickBusiness.MenuhatBusiness;
using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickData.ModelsMenue;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Data.SqlClient;
using System.Windows.Forms;
using OneClickData.Models;
using System.Data.Entity;
using OneClickPOS.Data;
using OneClickData;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Stores
{
    public partial class frmItemCycle : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        Functions f;

        tbl_product item;
        List<itemComplete> lstComplete = new List<itemComplete>();
        bool lstItemSend = false;

        public frmItemCycle(string barcode = null)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            f = new Functions(uow.CS);

            loadItemNames();

            cartPanel.Visible = true;
            pictureBox1.Visible = false;

            // استخدام حدث Shown لتشغيل async بعد تحميل الفورم
            this.Shown += async (s, e) =>
            {
                if (!string.IsNullOrEmpty(barcode))
                {
                    // البحث عن الصنف بشكل async
                    var bus = CreateItemCycleBusiness();

                    item = await Task.Run(() =>
                            bus.GetItemByBarcodeOrName(
                                barcode,
                                null,
                                Program.SysK));

                    if (item != null)
                    {
                        GetItemData();
                    }
                    else
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BarcodeNotAnyItem);
                        this.Close();
                    }
                }

                this.ActiveControl = txtCartBarcode;
                txtCartBarcode.Focus();
            };

            dgvPurchase.AutoGenerateColumns = false;
            dgvSales.AutoGenerateColumns = false;
            dgvInventory.AutoGenerateColumns = false;
            dgvStoreTransfers.AutoGenerateColumns = false;
            dgvMortals.AutoGenerateColumns = false;
            dataGridView1.AutoGenerateColumns = false;
        }

        private void frmItemCycle_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_product", " سجل حركة الصنف", "عرض", "عرض سجل جركة الصنف", null, null, null);
        }

        private void frmItemCycle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                e.Handled = true;
                pictureBox1_Click(null, null);
            }
        }

        #region Buttons

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                tbl_product foundItem = null;

                var bus = CreateItemCycleBusiness();

                if (!string.IsNullOrWhiteSpace(txtCartBarcode.Text))
                {
                    foundItem = await Task.Run(() =>
                        bus.GetItemByBarcodeOrName(
                            txtCartBarcode.Text.Trim(),
                            null,
                            Program.SysK));

                    if (foundItem == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.BarcodeNotAnyItem);
                        return;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(txtCartName.Text))
                {
                    foundItem = await Task.Run(() =>
                        bus.GetItemByBarcodeOrName(
                            null,
                            txtCartName.Text.Trim(),
                            Program.SysK));

                    if (foundItem == null)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(Messages.NameNotAnyItem);
                        return;
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ItemNotFoundWithData);
                    return;
                }

                item = foundItem;
                GetItemData();
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorSearchingItem, ex.Message));
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            cartPanel.Visible = true;
            pictureBox1.Visible = false;

            lblItemName.Text = Messages.ItemCard;
            txtCartBarcode.Text = "";
            txtCartName.Text = "";
        }

        #endregion

        #region Mehtods

        private async void GetItemData()
        {
            try
            {
                var bus = CreateItemCycleBusiness();

                item = await Task.Run(() =>
                    bus.GetItem(item.Id, Program.SysK));

                LoadStocks();

                cartPanel.Visible = false;
                pictureBox1.Visible = true;

                lblItemName.Text = item.Name ?? Messages.ItemCard;
                txtBarcode.Text = item.Barcode ?? "";
                txtCategory.Text = item.tbl_categories?.category_name ?? "";
                txtUnit.Text = item.tbl_units?.Name ?? "";
                txtSalePrice.Text = item.PriceList.ToString("G29");
                txtPurchasePrice.Text = (item.PurchasePrice ?? 0).ToString("G29");

                picLoadSales.Visible = true;
                picLoadPurchases.Visible = true;
                picLoadInventory.Visible = true;

                var result = await Task.Run(() =>
                    bus.GetItemCycle(
                        item.Id,
                        null,
                        Program.SysK,
                        null,
                        null,
                        null));
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingItemData, ex.Message));
            }
            finally
            {
                picLoadSales.Visible = false;
                picLoadPurchases.Visible = false;
                picLoadInventory.Visible = false;
            }
        }

        private void LoadStocks()
        {
            try
            {
                dgvStock.Rows.Clear();

                var bus = CreateItemCycleBusiness();

                var stocks = bus.GetItemStockInfoForAllStores(
                    item.Id,
                    Program.SysK
                );

                foreach (var s in stocks)
                {
                    dgvStock.Rows.Add(
                        s.StoreId,
                        null,
                        s.StoreName,
                        s.OpenBalance,
                        s.StockIn,
                        s.StockOut,
                        s.Balance
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingStock, ex.Message));
            }
        }

        private void loadItemNames()
        {
            string query = @"
                             select Name, Barcode 
                             from tbl_product 
                             Where (ISNULL(tbl_product.IsDeleted, 0) <> 1) 
                             AND tbl_product.SysK = @SysK";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@SysK", Program.SysK)
            };

            DataTable dt = f.GetDataTable(query, parameters);
            lstComplete.AddRange(dt.Rows.OfType<DataRow>().Select(dr => new itemComplete { barcode = dr.Field<string>("Barcode"), Name = dr.Field<string>("Name") }).ToList());

            lstItems.DisplayMember = "Name";
            lstItems.ValueMember = "Barcode";
        }

        private ItemCycleBusiness CreateItemCycleBusiness()
        {
            return new ItemCycleBusiness(Program.CS);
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
                string barcode = lstItems.SelectedValue.ToString();
                txtCartName.Text = "";
                txtCartBarcode.Text = barcode;
                lstItemSend = true;
                btnSearch_Click(txtCartBarcode, new KeyEventArgs(Keys.Enter));
            }
        }

        private void lstItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (lstItems.SelectedValue != null)
                {
                    string barcode = lstItems.SelectedValue.ToString();
                    txtCartName.Text = "";

                    txtCartBarcode.Text = barcode;
                    lstItemSend = true;
                    btnSearch_Click(txtCartBarcode, new KeyEventArgs(Keys.Enter));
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
            try
            {
                if (dgvStock.CurrentRow == null)
                    return;

                string storeId = dgvStock.CurrentRow.Cells[0].Value?.ToString();
                if (string.IsNullOrEmpty(storeId))
                    return;

                DateTime? fromDate = cbDateFrom.Checked ? dtpFrom.Value.Date : (DateTime?)null;
                DateTime? toDate = cbDateTo.Checked ? dtpTo.Value.Date : (DateTime?)null;

                picLoadSales.Visible = true;
                picLoadPurchases.Visible = true;
                picLoadInventory.Visible = true;

                var bus = CreateItemCycleBusiness();

                var result = await Task.Run(() =>
                    bus.GetItemCycle(
                        item.Id,
                        null,
                        Program.SysK,
                        storeId,
                        fromDate,
                        toDate
                    )
                );

                BindAllData(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorSelectingStore, ex.Message));
            }
            finally
            {
                picLoadSales.Visible = false;
                picLoadPurchases.Visible = false;
                picLoadInventory.Visible = false;
            }
        }

        private void BindAllData(ItemCycleVM result)
        {
            // Purchases
            dgvPurchase.DataSource = result.Purchases;
            txtRefundedPurchased.Text = result.Totals.TotalRefundPurchasesQuantity.ToString("G29");
            txtPurchasedQ.Text = result.Totals.TotalPurchasesQuantity.ToString("G29");
            txtNetPurchases.Text = (result.Totals.TotalPurchasesQuantity - result.Totals.TotalRefundPurchasesQuantity).ToString("G29");

            // Sales
            dgvSales.DataSource = result.Sales;
            txtRefundedSQ.Text = result.Totals.TotalRefundSalesQuantity.ToString("G29");
            txtSoldQ.Text = result.Totals.TotalSalesQuantity.ToString("G29");
            txtNetSales.Text = (result.Totals.TotalSalesQuantity - result.Totals.TotalRefundSalesQuantity).ToString("G29");

            // Inventory
            dgvInventory.DataSource = result.InventorySettlement;

            // Transfers
            dgvStoreTransfers.DataSource = result.StockTransfers;
            txtStockin.Text = result.Totals.TotalTransferInQuantity.ToString("G29");
            txtStockout.Text = result.Totals.TotalTransferOutQuantity.ToString("G29");

            // Motrals
            dgvMortals.DataSource = result.Mortals;

            // Gain %
            if (result.ItemInfo.PurchasePrice == 0)
                txtGainPercent.Text = "100";
            else
            {
                var gain = ((result.ItemInfo.SalePrice - result.ItemInfo.PurchasePrice) / result.ItemInfo.PurchasePrice) * 100;
                txtGainPercent.Text = Math.Round(gain, 2).ToString();
            }

            // 🔥 حركة الصنف
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = result.Reporting;
        }

        #endregion
    }
}
