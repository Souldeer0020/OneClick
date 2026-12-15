using DevExpress.ClipboardSource.SpreadsheetML;
using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickPOS;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using OneClickData.Extentions;
using OneClickData;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms.UserPermission
{
    public partial class FrmInvoiceDetail : Form
    {
        Functions d;
        string id = null;
        bool DeletedBill = false;
        
        string locale = Program.currentBranch.Locale;
        private UnitOfWork uow;
        public FrmInvoiceDetail(string InvoiceId, bool Deleted = false)
        {
            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id); d = new Functions(uow.db);

            InitializeComponent();
            
            panel1.BackColor = Data.ImportantFunctions.color;
            panel3.BackColor = Data.ImportantFunctions.color;
            panel5.BackColor = Data.ImportantFunctions.color;
            lblState.ForeColor = Data.ImportantFunctions.foreColor;
            label5.ForeColor = Data.ImportantFunctions.foreColor;
            label12.ForeColor = Data.ImportantFunctions.foreColor;
            label7.ForeColor = Data.ImportantFunctions.foreColor;
            lblFinal.ForeColor = Data.ImportantFunctions.foreColor;

            lbFaceBook.Click += Data.ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += Data.ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += Data.ImportantFunctions.btnTwitterClick;

            id = InvoiceId;
            DeletedBill = Deleted;

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ItemNumber,
                Width = 100,
                Name = "No",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.ItemName,
                Width = 150,
                Name = "Product_Name",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Quantity,
                Width = 100,
                Name = "Quantiy",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.UnitPrice,
                Width = 100,
                Name = "Unit_Price",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Total,
                Width = 100,
                Name = "TotalBeforeDiscont",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountPercentage,
                Width = 100,
                Name = "DiscountPercent",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.DiscountValue,
                Width = 100,
                Name = "DiscountValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalPrice,
                Width = 100,
                Name = "TotalPrice",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData(DeletedBill);

            if (locale == "سعودي")
            {
                label8.Text = "كابتن محلي";
                label9.Text = "اسم سائق التوصيل";
            }
            else
            {
                label8.Text = Messages.HallCaptainName;
                label9.Text = Messages.DeliveryDriverName;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ShowData(DeletedBill);
        }

        private void ShowData(bool DeletedBill = false)
        {
            try
            {
                var bill = uow.db.tbl_SaleBills.SingleOrDefault(p => p.Id == id);
                lblClientNo.Text = bill.tbl_clients != null ? bill.tbl_clients.client_no.ToString() : "";
                lblTotalAfterVat.Text = Math.Round(bill.TotalAfterVat.Value).removeZeros().ToString();
                lblDisValue.Text = Math.Round(bill.DiscountValue.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblDisPercent.Text = Math.Round(bill.DiscountPercent.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblVatValue.Text = Math.Round(bill.VatValue.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblVatPercent.Text = Math.Round(bill.VatPercent.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblTotalAfterDiscount.Text = Math.Round(bill.TotalAfterDiscount.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblPaid.Text = Math.Round(bill.Paid.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblRest.Text = Math.Round(bill.Rest.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblBillTotal.Text = Math.Round(bill.Total.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblFinal.Text = Math.Round(bill.FinalValue.Value, 2, MidpointRounding.AwayFromZero).removeZeros().ToString();
                lblDeliveryService.Text = bill.ChargingCost == null ? Messages.NotRegistered : bill.ChargingCost.ToString();
                lblService.Text = bill.Service == null ? Messages.NotRegistered : bill.Service.ToString();
                lblTotalAfterService.Text = bill.TotalAfterService == null ? lblTotalAfterDiscount.Text : bill.TotalAfterService.ToString();
                lblBillDate.Text = bill.Date.ToLongDateString();
                lblBillTime.Text = bill.Date.ToLongTimeString();
                lblBillNo.Text = bill.Count.ToString();
                lblCasher.Text = bill.tbl_users.user_name;
                lblClientPhone.Text = bill.Client_Phone;
                lblClient.Text = bill.Client_Name;
                lblAddresse.Text = bill.Client_Address;
                lblDeliveryMan.Text = bill.tbl_deliverymen == null ? Messages.NotRegistered : bill.tbl_deliverymen.de_name;
                lblTableNo.Text = bill.tbl_Tables == null ? Messages.NotRegistered : bill.tbl_Tables.No.ToString();
                lblType.Text = bill.type == null ? Messages.NotRegistered : bill.type.ToString();
                lblCaptin.Text = bill.SalaCaptinId == null ? Messages.NotRegistered : bill.tbl_SalaCaptain.sc_Name.ToString();
                lblPaymentType.Text = bill.paymentTypeId == 2 ? Messages.Agel : Messages.Nakdy;
                lblPaymentMethod.Text = bill.Is_Cash == true ? Messages.LabelCash : bill.CashPaid > 0 && bill.VisaPaid > 0 ? Messages.VisaAndCash : Messages.Visa;
            }
            catch
            {

            }
            try
            {
                dataGridView1.Rows.Clear();
                if (DeletedBill == true)
                {
                    var transactions = uow.db.tbl_sale_bill_transactions.Where(p => p.sale_bill_Id == id).OrderBy(p => p.No).ToList();
                    if (transactions != null)
                    {
                        foreach (var item in transactions.OrderBy(p => p.No))
                        {
                            string Product_Name = "";
                            string itemId = "";
                            if (item.Product_Id != null)
                            {
                                Product_Name = uow.db.tbl_product.FirstOrDefault(p => p.Id == item.Product_Id).Name;
                                itemId = uow.db.tbl_product.FirstOrDefault(p => p.Id == item.Product_Id).Id;
                            }
                            else
                            {
                                Product_Name = uow.db.tbl_component.FirstOrDefault(p => p.Id == item.ComponentId).Name;
                                itemId = uow.db.tbl_component.FirstOrDefault(p => p.Id == item.ComponentId).Id;
                            }
                            dataGridView1.Rows.Add(itemId, item.No, Product_Name, item.Quantity.Value.removeZeros(), item.UnitPrice.Value.removeZeros(), item.TotalBeforeDiscont.Value.removeZeros(), item.DiscountPercent.Value.removeZeros(), item.DiscountValue.Value.removeZeros(), item.TotalPrice.Value.removeZeros());
                        }
                    }
                    dataGridView1.Refresh();
                    lblRowCount.Text = dataGridView1.Rows.Count.ToString();
                }
                else
                {
                    var transactions = uow.db.tbl_sale_bill_transactions.Where(p => p.IsDeleted != true && p.sale_bill_Id == id).OrderBy(p => p.No).ToList();
                    if (transactions != null)
                    {
                        foreach (var item in transactions.OrderBy(p => p.No))
                        {
                            string Product_Name = "";
                            string itemId = "";
                            if (item.Product_Id != null)
                            {
                                Product_Name = uow.db.tbl_product.FirstOrDefault(p => p.Id == item.Product_Id).Name;
                                itemId = uow.db.tbl_product.FirstOrDefault(p => p.Id == item.Product_Id).Id;
                            }
                            else
                            {
                                Product_Name = uow.db.tbl_component.FirstOrDefault(p => p.Id == item.ComponentId).Name;
                                itemId = uow.db.tbl_component.FirstOrDefault(p => p.Id == item.ComponentId).Id;
                            }
                            dataGridView1.Rows.Add(itemId, item.No, Product_Name, item.Quantity.Value.removeZeros(), item.UnitPrice.Value.removeZeros(), item.TotalBeforeDiscont.Value.removeZeros(), item.DiscountPercent.Value.removeZeros(), item.DiscountValue.Value.removeZeros(), item.TotalPrice.Value.removeZeros());
                        }
                    }
                    dataGridView1.Refresh();
                    lblRowCount.Text = dataGridView1.Rows.Count.ToString();
                }
            }
            catch { }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ShowData(DeletedBill);
            }
        }
        private void btnCustomSearch_Click(object sender, EventArgs e)
        {
            ShowData(DeletedBill);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowData(DeletedBill);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ShowData(DeletedBill);
        }

        private void FrmInvoiceDetail_Load(object sender, EventArgs e)
        {

            d.InsertIntoLog("tbl_SaleBills", "سجل تفاصيل فواتير البيع", "عرض", "عرض سجل تفاصيل فواتير البيع", null, null,null,uow.UserId, null, uow.SysK);
        }
    }
}
