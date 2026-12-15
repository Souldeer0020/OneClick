using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Purchase
{
    public partial class FrmPurchaseBillDetail : Form
    {
        string id = null;
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public FrmPurchaseBillDetail(string InvoiceId, bool isRefund = false)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            panel3.BackColor = ImportantFunctions.color;
            panel5.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            label5.ForeColor = ImportantFunctions.foreColor;
            label12.ForeColor = ImportantFunctions.foreColor;
            label2.ForeColor = ImportantFunctions.foreColor;
            lblFinal.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            id = InvoiceId;

            if (isRefund)
            {
                lblState.Text = Messages.PurchaseReturnInvoiceDetails;
            }
            else
            {
                lblState.Text = Messages.PurchaseInvoiceDetails;
            }

            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.InvoiceNumber,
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
                Name = "Total_Price",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TaxValue,
                Width = 100,
                Name = "VatValue",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.TotalAfterTax,
                Width = 100,
                Name = "TotalAfterVat",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });
            dataGridView1.Columns.Add(new DataGridViewColumn()
            {
                HeaderText = Messages.Type,
                Width = 100,
                Name = "type",
                SortMode = DataGridViewColumnSortMode.Automatic,
                CellTemplate = new DataGridViewTextBoxCell() { }
            });

            ShowData();
        }

        private void FrmPurchaseBillDetail_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_purchase_bills", " سجل بيانات فاتورة شراء", "عرض", "عرض سجل بيانات فاتورة شراء", null, null, null);
        }

        #region Mehods
        
        private async void ShowData()
        {
            try
            {
                var business = CreateBillBusiness();

                var result = await business.GetPurchaseBillsDetailsAsync(id);

                #region Header

                lblVendorNo.Text = result.Summary.VendorNo;
                lblVatValue.Text = result.Summary.VatValue;
                lblVatPercent.Text = result.Summary.VatPercent;
                lblTotalAfterVat.Text = result.Summary.TotalAfterVat;
                lblDisValue.Text = result.Summary.DisValue;
                lblDisPercent.Text = result.Summary.DisPercent;
                lblTotalAfterDiscount.Text = result.Summary.TotalAfterDiscount;
                lblPaid.Text = result.Summary.Paid;
                lblRest.Text = result.Summary.Rest;
                lblBillTotal.Text = result.Summary.BillTotal;
                lblFinal.Text = result.Summary.Final;
                lblDeliveryService.Text = result.Summary.DeliveryService;

                lblBillDate.Text = result.Summary.BillDate;
                lblBillTime.Text = result.Summary.BillTime;

                lblCasher.Text = result.Summary.Casher;
                lblBillNo.Text = result.Summary.BillNo;

                lblVendorPhone.Text = result.Summary.VendorPhone;
                lblVendorName.Text = result.Summary.VendorName;

                lblStoreName.Text = result.Summary.StoreName;
                lblNotes.Text = result.Summary.Notes;

                #endregion

                #region Grid

                dataGridView1.Rows.Clear();

                foreach (var item in result.Data)
                {
                    dataGridView1.Rows.Add(
                    item.Id,
                    item.No,
                    item.ProductName,
                    item.Quantity,
                    item.UnitPrice,
                    item.TotalPrice,
                    item.VatValue,
                    item.TotalAfterVat,
                    item.Type
                    );
                }

                lblRowCount.Text = result.TotalCounts.ToString();

                #endregion
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private BillBusiness CreateBillBusiness()
        {
            return new BillBusiness(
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

    }
}
