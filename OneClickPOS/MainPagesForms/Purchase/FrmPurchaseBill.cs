using Extension;
using One_Click.Data.ImportantFunctions;
using OneClickData.Model;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace One_Click.Purchase
{
    public partial class FrmPurchaseBill : Form
    {
        Entities db = new Entities(Functions.Con);
        Functions d = new Functions();
        bool isComponent = true;
    
        public FrmPurchaseBill()
        {
            InitializeComponent();
            
            
            txtTotal.KeyPress += Functions.textBox1_KeyPress;
            txtVatPercent.KeyPress += Functions.textBox1_KeyPress;
            txtVatValue.KeyPress += Functions.textBox1_KeyPress;
            txtFinal.KeyPress += Functions.textBox1_KeyPress;
            txtPaid.KeyPress += Functions.textBox1_KeyPress;
            txtRest.KeyPress += Functions.textBox1_KeyPress;
            txtExtrnalNo.KeyPress += Functions.textBox1_KeyPress;

            changeNewItemPrice();
            frmImportItems_Load(null, null);

            lbFaceBook.Click += Functions.btnFaceBookClick;
            lbInstagram.Click += Functions.btnInstagramClick;
            lbTwitter.Click += Functions.btnTwitterClick;
        }

        private void FrmPurchaseBill_Load(object sender, EventArgs e)
        {
            if (Program.Session_Id == null)
            {
                if (MessageBox.Show("هل تريد بداية وردية ؟", "انتبه", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    d.startNewSession();
                    if (Program.Session_Id == null)
                        this.Close();
                }
                else
                {
                    this.Close();
                }
            }
        }

        public class Purchasebillparams
        {
            public int No { get; set; }
            public decimal total { get; set; }
            public decimal DiscountVal { get; set; }
            public decimal vatPercent { get; set; }
            public decimal vatValue { get; set; }
            public decimal finalValue { get; set; }
            public decimal paid { get; set; }
            public decimal rest { get; set; }
            public string Client_Id { get; set; }
            public string ExternalBillNo { get; set; }
            public string Store_Id { get; set; }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                if (dataGridView1.SelectedCells.Count > 0)
                {
                    if (dataGridView1.CurrentRow.Cells[1].Value == null)
                    {
                        dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                    }
                    else
                    {
                        dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                    }
                }
                Accounts();
            }
            else
            {
                MessageBox.Show("يرجي تحديد صف", "انتبه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }
        public void Accounts()
        {
            try
            {
                decimal vatPercent = Convert.ToDecimal(txtVatPercent.Text);
                decimal priceTotal = 0;
                foreach(DataGridViewRow item in dataGridView1.Rows)
                {
                    priceTotal += decimal.Parse(item.Cells[8].Value.ToString());
                }
                
                decimal VatValue = (vatPercent * priceTotal / 100);

                txtTotal.Text = priceTotal.removeZeros().ToString();
                txtVatValue.Text = VatValue.removeZeros().ToString();
                txtFinal.Text = (priceTotal + VatValue).removeZeros().ToString();
                txtPaid.Text = (priceTotal + VatValue).removeZeros().ToString();
                txtRest.Text = ((decimal.Parse)(txtFinal.Text) - (decimal.Parse)(txtPaid.Text)).removeZeros().ToString();
            }
            catch { }
        }

        private void btnaddRow_Click(object sender, EventArgs e)
        {
            zeroNewItemPanal();
            changeUnit();
            PanalAddItem.Visible = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد الخروج؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        public void newBill ()
        {
            d.zeroTextBoxes(panel9);
            dataGridView1.Rows.Clear();
            Accounts();
            var Bill_nos = db.tbl_purchase_bills.Where(p => p.Branch_Id == Program.branch_Id && p.Is_Refund != true).ToList();
            numPermissionNo.Value = Bill_nos.Max( p => p.No).Value > 0 ? Bill_nos.Max(p => p.No).Value + 1 : 1;
            txtExtrnalNo.Text = "0";
        }

        private void butnSave_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0 && cmbclients.SelectedValue != null)
            {
                CreatePurchaseBill();
            }
            else
            {
                MessageBox.Show("اكمل بيانات الفاتورة");
            }
        }

        private void frmImportItems_Load(object sender, EventArgs e)
        {
            Functions.FillCmb(ref cmbStores, "store_name", "Id", "tbl_stores", $"branch_id = {Program.branch_Id}");
            Functions.FillCmb(ref cmbclients, "client_name", "Id", "tbl_clients", $" Is_Deleted <> 1 and Is_vendor = 'true' and branch_id ={Program.branch_Id}");
            Functions.FillCmb(ref cmbComponent, "Name", "Id", "tbl_component", " IsDeleted<>1 or IsDeleted is null");
            Functions.FillCmb(ref cmbProduct, "Name", "Id", "tbl_product", " Deleted<>1 or Deleted is null");
            Functions.FillCmb(ref cmbUnit, "Name", "Id", "tbl_units", " IsDeleted<>1 or IsDeleted is null");
            PanalAddItem.Visible = false;

            if (radComponent.Checked)
            {
                cmbProduct.Visible = false;
                cmbComponent.Visible = true;
            }
            else
            {

                cmbProduct.Visible = true;
                cmbComponent.Visible = false;

            }
            int PermessionNumber = 1;
            try
            {
                var Bill_nos = db.tbl_purchase_bills.Where(p => p.Branch_Id == Program.branch_Id).ToList();
                if (Bill_nos.Count != 0)
                {
                    int Count = (int)Bill_nos.Max(p => p.No);
                    PermessionNumber += Count;
                }

                numPermissionNo.Value = PermessionNumber;
                numPermissionNo.Enabled = false;
            }
            catch {}
        }

        private void btnCloseAddItemPanal_Click(object sender, EventArgs e)
        {
            PanalAddItem.Visible = false;
            zeroNewItemPanal();
        }

        public void zeroNewItemPanal()
        {
            numNewItemDiscount.Text = "0";
            numNewItemQuantity.Text = "1";
        }
        
        private void btnSaveNewItem_Click(object sender, EventArgs e)
        {
            if (radProduct.Checked)
            {
                if (cmbProduct.SelectedValue==null)
                {
                    MessageBox.Show("قم باختيار اسم الصنف");
                    return;
                }
            }
            if (radComponent.Checked)
            {
                if (cmbComponent.SelectedValue == null)
                {
                    MessageBox.Show("قم باختيار اسم الخامة");
                    return;
                }
            }
            bool isExist = false;
            foreach(DataGridViewRow item in dataGridView1.Rows)
            {
                string cID = cmbComponent.SelectedValue?.ToString();
                string pID = cmbProduct.SelectedValue?.ToString();
                var CurrentitemId = radProduct.Checked ? db.tbl_product.Where(p => p.Id == pID).FirstOrDefault().Id : db.tbl_component.Where(p => p.Id == cID).FirstOrDefault().Id;
                isExist = item.Cells[0].Value.ToString() == CurrentitemId;
                if (isExist)
                {
                    decimal UnitPrice = Convert.ToDecimal(numNewItemPrice.Value.removeZeros().ToString());
                    decimal Quantity = Convert.ToDecimal(numNewItemQuantity.Value) + Convert.ToDecimal(item.Cells[4].Value.ToString());
                    decimal discountPercent = numNewItemDiscount.Value.removeZeros();
                    decimal totalBeforeDiscount = Convert.ToDecimal(UnitPrice * Quantity).removeZeros();
                    string UnitName = db.tbl_units.FirstOrDefault(p => p.Id == cmbUnit.SelectedValue).Name;
                    
                    item.Cells[2].Value = UnitName;
                    item.Cells[3].Value = UnitPrice;
                    item.Cells[5].Value = totalBeforeDiscount;
                    item.Cells[4].Value = Quantity;
                    item.Cells[6].Value = discountPercent;
                    item.Cells[7].Value = (discountPercent * totalBeforeDiscount / 100);
                    item.Cells[8].Value = (totalBeforeDiscount - (discountPercent * totalBeforeDiscount / 100));
                }
            }
            if (!isExist)
            {
                if (radProduct.Checked)
                {
                    string pID = cmbProduct.SelectedValue.ToString();
                    string uId = cmbUnit.SelectedValue.ToString();
                    var item = db.tbl_product.Where(p => p.Id == pID).FirstOrDefault();
                    decimal UnitPrice = Convert.ToDecimal(numNewItemPrice.Value.removeZeros().ToString());
                    decimal Quantity = Convert.ToDecimal(numNewItemQuantity.Value);
                    decimal discountPercent = numNewItemDiscount.Value.removeZeros();
                    decimal totalBeforeDiscount = Convert.ToDecimal(UnitPrice * Quantity).removeZeros();
                    string UnitName = db.tbl_units.FirstOrDefault(p => p.Id == uId).Name;
                    dataGridView1.Rows.Add(item.Id, item.Name, UnitName, UnitPrice, Quantity, totalBeforeDiscount, discountPercent, (discountPercent * totalBeforeDiscount / 100), (totalBeforeDiscount - (discountPercent * totalBeforeDiscount / 100)), "صنف", uId);
                }
                if (radComponent.Checked)
                {
                    string cID = cmbComponent.SelectedValue.ToString();
                    string uID = cmbUnit.SelectedValue.ToString();
                    var item = db.tbl_component.Where(p => p.Id == cID).FirstOrDefault();
                    decimal UnitPrice = Convert.ToDecimal(numNewItemPrice.Value.removeZeros().ToString());
                    decimal Quantity = Convert.ToDecimal(numNewItemQuantity.Value);
                    decimal discountPercent = numNewItemDiscount.Value.removeZeros();
                    decimal totalBeforeDiscount = Convert.ToDecimal(UnitPrice * Quantity).removeZeros();
                    string UnitName = db.tbl_units.FirstOrDefault(p => p.Id == uID).Name;
                    dataGridView1.Rows.Add(item.Id, item.Name, UnitName, UnitPrice, Quantity, totalBeforeDiscount, discountPercent, (discountPercent * totalBeforeDiscount / 100), (totalBeforeDiscount - (discountPercent * totalBeforeDiscount / 100)), "خامة", uID);
                }
            }
            Accounts();
            zeroNewItemPanal();
            //PanalAddItem.Visible = false;
        }

        private void radProduct_CheckedChanged(object sender, EventArgs e)
        {
            if (radProduct.Checked)
            {
                cmbProduct.Visible = true;
                cmbComponent.Visible = false;
                isComponent = false;
            }
            changeNewItemPrice();
            changeUnit();
        }

        private void radComponent_CheckedChanged(object sender, EventArgs e)
        {
            if (radComponent.Checked)
            {
                cmbProduct.Visible = false;
                cmbComponent.Visible = true;
                isComponent = true;
            }
            changeNewItemPrice();
            changeUnit();
        }

        public void changeNewItemPrice()
        {
            try
            {
                if (radComponent.Checked)
                {
                    string cID = cmbComponent.SelectedValue.ToString();
                    numNewItemPrice.Value = Convert.ToDecimal(db.tbl_component.Where(p => p.Id == cID).ToList().FirstOrDefault().PurchasePrice);
                }
                else
                {
                    string pID = cmbProduct.SelectedValue.ToString();

                    numNewItemPrice.Value = db.tbl_product.Where(p => p.Id == pID).ToList().FirstOrDefault().PurchasePrice ?? 0;
                }
            }
            catch { }
        }

        private void cmbComponent_SelectedIndexChanged(object sender, EventArgs e)
        {
            changeNewItemPrice();
            changeUnit();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            changeNewItemPrice();
            changeUnit();
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtPaid.Text != "")
                {
                    decimal paid = Convert.ToDecimal(txtPaid.Text).removeZeros();
                    txtRest.Text = (Convert.ToDecimal(txtFinal.Text) - paid).removeZeros().ToString();
                }
                else
                {
                    txtRest.Text = Convert.ToDecimal(txtFinal.Text).removeZeros().ToString();
                }
            }
            catch { }
        }

        private void txtVatPercent_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Accounts();
            }
            catch {}
        }

        
        public void changeUnit()
        {
            try
            {
                string cID = cmbComponent.SelectedValue.ToString();
                string pID = cmbProduct.SelectedValue.ToString();

                string unitId = isComponent ? db.tbl_component.FirstOrDefault(p => p.Id == cID).UnitId : db.tbl_product.FirstOrDefault(p => p.Id == pID).UnitId;
                string mainUnit = db.tbl_units.FirstOrDefault(p => p.Id == unitId).IsMainUnit == true ? unitId : db.tbl_units.FirstOrDefault(p => p.Id == unitId).ParentUnitId;
                Functions.FillCmb(ref cmbUnit, "Name", "Id", "tbl_units", $"IsDeleted <> 1 and (ParentUnitId = '{mainUnit}' or Id = '{mainUnit}')");
                cmbUnit.SelectedValue = isComponent ? db.tbl_component.FirstOrDefault(p => p.Id == cID).UnitId : db.tbl_product.FirstOrDefault(p => p.Id == pID).UnitId;
            }
            catch { }
        }


        public tbl_purchase_bills AddPurchaseBill(Purchasebillparams Purchase)
        {
            var bill = new tbl_purchase_bills()
            {
                Id = Guid.NewGuid().ToString(),
                Date = txtPermissionDate.Value,
                Session_Id = Program.Session_Id,
                casher_Id = Program.Casher_Id,
                Client_Id = Purchase.Client_Id,
                Is_Refund = false,
                IsDeleted=false,
                No = Purchase.No,
                Branch_Id = Program.branch_Id,
                Store_Id = Purchase.Store_Id,
                Total = Purchase.total + Purchase.DiscountVal.removeZeros(),
                DiscountPercent = (Purchase.DiscountVal / (Purchase.total + Purchase.DiscountVal)).removeZeros() * 100,
                DiscountValue = Purchase.DiscountVal.removeZeros(),
                TotalAfterDiscount = Purchase.total.removeZeros(),
                VatPercent = Purchase.vatPercent.removeZeros(),
                VatValue = Purchase.vatValue.removeZeros(),
                TotalAfterVat = Purchase.finalValue.removeZeros(),
                ChargingCost = 0,
                FinalValue = Purchase.finalValue.removeZeros(),
                Paid = Purchase.paid.removeZeros(),
                Rest = Purchase.rest.removeZeros(),
                ExternalBillNo = Purchase.ExternalBillNo,
            };
            db.tbl_purchase_bills.Add(bill);
            db.SaveChanges();
            return bill;
        }

        public string AddTransaction(string BillId, int RowNo, string ComponentID, string ItemId, decimal Quantity, decimal UnitPrice, decimal DiscountPercent, decimal TotalBeforeDiscont, string UnitId)
        {
            decimal DiscountValue = DiscountPercent / 100 * (Quantity * UnitPrice);
            var transaction = new tbl_Purchase_Bill_Transactions()
            {
                Id = Guid.NewGuid().ToString(),
                Component_Id = ComponentID,
                ItemId = ItemId,
                Bill_Id = BillId,
                Quantity = Quantity,
                No = RowNo,
                UnitPrice = UnitPrice.removeZeros(),
                TotalBeforeDiscont = TotalBeforeDiscont.removeZeros(),
                DiscountPercent = DiscountPercent.removeZeros(),
                DiscountValue = DiscountValue.removeZeros(),
                TotalPrice = (Quantity * UnitPrice).removeZeros() - DiscountValue.removeZeros(),
                UnitId = UnitId
            };
            db.tbl_Purchase_Bill_Transactions.Add(transaction);
            db.SaveChanges();
            return transaction.Id;
        }

        public void CreatePurchaseBill()
        {
            if (Program.Session_Id != null)
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    decimal discuontValue = 0;
                    foreach (DataGridViewRow item in dataGridView1.Rows)
                    {
                        discuontValue += Convert.ToDecimal(item.Cells[7].Value.ToString());
                    }
                    Purchasebillparams Purchasebillparams = new Purchasebillparams()
                    {
                        No = Convert.ToInt32(numPermissionNo.Value),
                        finalValue = decimal.Parse(txtFinal.Text).removeZeros(),
                        Client_Id = (string)cmbclients.SelectedValue,
                        paid = decimal.Parse(txtPaid.Text).removeZeros(),
                        rest = decimal.Parse(txtRest.Text).removeZeros(),
                        total = decimal.Parse(txtTotal.Text).removeZeros(),
                        DiscountVal = discuontValue,
                        vatPercent = decimal.Parse(txtVatPercent.Text).removeZeros(),
                        vatValue = decimal.Parse(txtVatValue.Text).removeZeros(),
                        ExternalBillNo = txtExtrnalNo.Text.ToString(),
                        Store_Id = cmbStores.SelectedValue.ToString(),
                    };
                    if (Purchasebillparams.finalValue > 0)
                    {
                        var PurchaseBill = AddPurchaseBill(Purchasebillparams);
                        int No = 1;
                        bool IsItem = false;
                        var perm = d.InsertStockPermission(1, PurchaseBill.Id, Purchasebillparams.Store_Id, true);
                        foreach (DataGridViewRow item in dataGridView1.Rows)
                        {
                            decimal Quantity = decimal.Parse(item.Cells[4].Value.ToString());
                            decimal UnitPrice = decimal.Parse(item.Cells[3].Value.ToString());
                            decimal TotalBeforeDiscont = decimal.Parse(item.Cells[5].Value.ToString());
                            decimal DiscountPercent = decimal.Parse(item.Cells[6].Value.ToString());
                            string UnitId = item.Cells[10].Value.ToString();
                            var CurrentUnit = db.tbl_units.FirstOrDefault(p => p.Id == UnitId);



                            IsItem = item.Cells[9].Value.ToString() != "خامة";
                            string Id = item.Cells[0].Value.ToString();

                            AddTransaction(PurchaseBill.Id, No, IsItem == true ? null : Id, IsItem == true ? Id : null, Quantity.removeZeros(), UnitPrice.removeZeros(), DiscountPercent.removeZeros(), TotalBeforeDiscont.removeZeros(), UnitId);
                            d.InsertStockPermissionInfo(perm.id, IsItem == true ? null : Id, IsItem == true ? Id : null, No, Quantity.removeZeros(), 0, UnitId);
                            No++;

                            if (IsItem)
                            {
                                var product = db.tbl_product.FirstOrDefault(p => p.Id == Id);
                                if (UnitId == product.UnitId)
                                {
                                    product.PurchasePrice = UnitPrice;
                                }
                                else
                                {
                                    var currentUnit = db.tbl_units.FirstOrDefault(p => p.Id == UnitId);
                                    product.PurchasePrice = UnitPrice * (product.tbl_units.QuantityFromParent / currentUnit.QuantityFromParent);
                                }
                                db.SaveChanges();
                            }
                        }
                        d.InsertIntoLog("tbl_purchase_bills", "اضافة فاتورة شراء", "اضافة", " اضافة فاتورة شراء جديدة برقم" + PurchaseBill.No, null, null, PurchaseBill.Id);
                        MessageBox.Show("تم اضافة الطلب ", "الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        newBill();
                    }
                    else
                    {
                        MessageBox.Show("تأكد من صحة البيانات");
                    }
                }
            }
            else
            {
                 MessageBox.Show(" ابدأ الوردية اولا");
            }
        }

        private void btnAddVendor_Click(object sender, EventArgs e)
        {
            Vendors.frmVendorsAddEdit f = new Vendors.frmVendorsAddEdit();
            f.ShowDialog();
            Functions.FillCmb(ref cmbclients, "client_name", "Id", "tbl_clients", $" Is_Deleted <> 1 and Is_vendor = 'true' and branch_id ={Program.branch_Id}");
        }
    }
}
