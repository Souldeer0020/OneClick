using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.Inventory
{
    public partial class frmPermissionDetails : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        private readonly string _invoiceId;

        public frmPermissionDetails(string InvoiceId)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            _invoiceId = InvoiceId;

            panel1.BackColor = ImportantFunctions.color;
            panel2.BackColor = ImportantFunctions.color;
            lblState.ForeColor = ImportantFunctions.foreColor;

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;
        }

        private async void frmPermissionDetails_Load(object sender, EventArgs e)
        {
            await LoadData();
            d.InsertIntoLog("tbl_stock_permissions", " سجل بيانات الأذن الداخلي", "عرض", "عرض سجل بيانات الأذن الداخلي", null, null, null);
        }

        #region Methods

        private async Task LoadData()
        {
            try
            {
                var bus = CreateInventoryVoucherBusiness();

                var result = await bus.GetVoucherDetails(_invoiceId);

                if (result == null)
                {
                    MessageBox.Show(Messages.DataNotFound);
                    return;
                }
                
                txtBillDate.Text = result.Data.Date;
                txtBillTime.Text = result.Data.Time;
                numNo.Value = result.Data.No;
                lblType.Text = (result.Data.Type == "اذن صرف" ? Messages.IssuePermission : Messages.ReceiptPermission).ToString(); ;
                txtCustomer.Text = result.Data.Customer;
                dgDetails.Rows.Clear();

                foreach (var item in result.Details)
                {
                    dgDetails.Rows.Add(
                        item.Barcode,
                        item.ProductName,
                        item.StockIn,
                        item.StockOut
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private InventoryVoucherBusiness CreateInventoryVoucherBusiness()
        {
            return new InventoryVoucherBusiness(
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
