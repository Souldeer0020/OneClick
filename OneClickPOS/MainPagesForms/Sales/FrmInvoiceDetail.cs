using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmInvoiceDetail : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        string id = null;
        bool DeletedBill = false;

        string locale = Program.currentBranch.Locale;

        public FrmInvoiceDetail(string InvoiceId, bool Deleted = false)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            panel1.BackColor = ImportantFunctions.color;
            panel3.BackColor = ImportantFunctions.color;
            panel5.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;
            label5.ForeColor = ImportantFunctions.foreColor;
            label12.ForeColor = ImportantFunctions.foreColor;
            label7.ForeColor = ImportantFunctions.foreColor;
            lblFinal.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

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

        private void FrmInvoiceDetail_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "سجل تفاصيل فواتير البيع", "عرض", "عرض سجل تفاصيل فواتير البيع", null, null, null);
        }

        #region Mehods

        private async void ShowData(bool DeletedBill = false)
        {
            try
            {
                var bus = CreateBillBusiness();

                var result = await bus.GetSaleBillsDetailsAsync(id, DeletedBill);

                var bill = result.Summary;
                lblClientNo.Text = bill.ClientNo;
                lblTotalAfterVat.Text = bill.TotalAfterVat;
                lblDisValue.Text = bill.DisValue;
                lblDisPercent.Text = bill.DisPercent;
                lblVatValue.Text = bill.VatValue;
                lblVatPercent.Text = bill.VatPercent;
                lblTotalAfterDiscount.Text = bill.TotalAfterDiscount;
                lblPaid.Text = bill.Bill_Paid;
                lblRest.Text = bill.Bill_Rest;
                lblBillTotal.Text = bill.BillTotal;
                lblFinal.Text = bill.Final;
                lblDeliveryService.Text = bill.DeliveryService;
                lblService.Text = bill.Service;
                lblTotalAfterService.Text = bill.TotalAfterService;
                lblBillDate.Text = bill.Date.ToLongDateString();
                lblBillTime.Text = bill.Date.ToLongTimeString();
                lblBillNo.Text = bill.BillNo;
                lblCasher.Text = bill.Casher;
                lblClientPhone.Text = bill.ClientPhone;
                lblClient.Text = bill.Client;
                lblAddresse.Text = bill.Addresse;
                lblDeliveryMan.Text = bill.DeliveryMan;
                lblTableNo.Text = bill.TableNo;
                lblType.Text = bill.Type;
                lblCaptin.Text = bill.Captin;
                lblPaymentType.Text = bill.PaymentType;
                lblPaymentMethod.Text = bill.PaymentMethod;

                dataGridView1.Rows.Clear();

                foreach (var item in result.Data)
                {
                    dataGridView1.Rows.Add(
                        item.ItemId,
                        item.No,
                        item.ProductName,
                        item.Quantity,
                        item.UnitPrice,
                        item.TotalBeforeDiscont,
                        item.DiscountPercent,
                        item.DiscountValue,
                        item.TotalPrice
                    );
                }

                lblRowCount.Text = result.TotalCounts.ToString();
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
