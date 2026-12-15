using System;
using OneClickPOS.Data;
using System.Windows.Forms;
using OneClickBusiness.Base;
using OneClickBusiness.DTOS;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;

namespace OneClickPOS.Purchase
{
    public partial class frmPurchaseInvoiceDetailsVersions : Form
    {
        private string BillId = null;
        private UnitOfWork uow;
        private DropDownBusiness dropDownBusiness;
        private ImportantFunctions d;
        private PurchasesBusiness purchasesBusiness;

        public frmPurchaseInvoiceDetailsVersions(string InvoiceId, bool IsDeletedBills)
        {
            InitializeComponent();

            BillId = InvoiceId;

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);
            purchasesBusiness = new PurchasesBusiness(uow);

            lbFaceBook.Click += ImportantFunctions.btnFaceBookClick;
            lbInstagram.Click += ImportantFunctions.btnInstagramClick;
            lbTwitter.Click += ImportantFunctions.btnTwitterClick;

            SetupDetailsGrid();
        }
        
        #region Events

        private void frmInvoiceDetails_Load(object sender, EventArgs e)
        {
            LoadBillVersions();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            var selectedVersion = listBox1.SelectedItem as PurchaseBillVersionListItemDto;
            if (selectedVersion == null) return;

            LoadVersionData(selectedVersion.VersionId);
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            var selectedVersion = listBox1.SelectedItem as PurchaseBillVersionListItemDto;
            if (selectedVersion == null) return;

            LoadVersionData(selectedVersion.VersionId);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Messages.PrintingFromModificationsHistoryDisabled, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        #region Methods

        private void SetupDetailsGrid()
        {
            dgDetails.Columns.Clear();
            dgDetails.AutoGenerateColumns = false;

            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.Barcode, Name = "colBarcode", Width = 120 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.ItemName, Name = "colName", Width = 200 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.Unit, Name = "colUnit", Width = 80 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.Quantity, Name = "colQty", Width = 80 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.UnitPrice, Name = "colUnitPrice", Width = 90 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.DiscountValue, Name = "colDiscount", Width = 90 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.Total, Name = "colTotal", Width = 100 });
            dgDetails.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = Messages.Type, Name = "colNotes", Width = 150 });

        }

        private void LoadBillVersions()
        {
            if (string.IsNullOrWhiteSpace(BillId))
            {
                listBox1.DataSource = null;
                ClearInvoiceData();
                MessageBox.Show(Messages.NoSavedCopiesForInvoice, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var versions = purchasesBusiness.GetPurchaseBillVersions(BillId);

            listBox1.DataSource = null;

            if (versions != null && versions.Count > 0)
            {
                listBox1.DataSource = versions;
                listBox1.SelectedIndex = 0;
                LoadVersionData(versions[0].VersionId);
            }
            else
            {
                ClearInvoiceData();
                MessageBox.Show(Messages.NoSavedCopiesForInvoice, Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        private void LoadVersionData(long versionId)
        {
            try
            {
                var bill = purchasesBusiness.GetPurchaseBillVersionDetails(versionId);
                if (bill == null) return;

                lblBillNo.Text = (bill.BillNo?.ToString() ?? bill.VersionNo.ToString());
                lblBillDate.Text = bill.BillDateFormatted ?? "";
                lblBillTime.Text = bill.BillTimeFormatted ?? "";
                lblBranch.Text = bill.BranchName ?? "";
                lblStore.Text = bill.StoreName ?? "";

                lblClient.Text = bill.VendorName ?? "";
                lblClientPhone.Text = bill.VendorPhone ?? "";
                lblClientNo.Text = bill.VendorNo?.ToString() ?? "";
                lblNotes.Text = bill.Notes ?? "";

                lblBillTotal.Text = bill.Total.ToString("0.00");
                lblDisPercent.Text = bill.DiscountPercent.ToString("G29");
                lblDisValue.Text = bill.DiscountValue.ToString("0.00");
                lblTotalAfterDiscount.Text = bill.TotalAfterDiscount.ToString("0.00");
                lblVatPercent.Text = bill.VatPercent.ToString("G29");
                lblVatValue.Text = bill.VatValue.ToString("0.00");
                lblTotalAfterVat.Text = bill.TotalAfterVat.ToString("0.00");
                lblDeliveryService.Text = bill.ChargingCost.ToString("0.00");
                lblPaid.Text = bill.Paid.ToString("0.00");
                lblRest.Text = bill.Rest.ToString("0.00");

                lblCashPaid.Text = bill.CashPaid.ToString("0.00");
                lblVisaPaid.Text = bill.VisaPaid.ToString("0.00");
                lblPaymentType.Text = bill.PaymentType ?? "";
                lblPaymentMethod.Text = bill.PaymentMethod ?? "";

                lblCasher.Text = bill.CashierName ?? "";
                lblState.Text = bill.StateText ?? "";

                dgDetails.Rows.Clear();
                if (bill.Items != null)
                {
                    foreach (var item in bill.Items)
                    {
                        dgDetails.Rows.Add(
                            item.Barcode ?? "",
                            item.Name ?? "",
                            item.UnitName ?? "",
                            item.Quantity.ToString("0.##"),
                            item.UnitPrice.ToString("0.00"),
                            item.DiscountValue.ToString("0.00"),
                            item.TotalPrice.ToString("0.00"),
                            item.ItemType ?? ""
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorDisplayingInvoiceDetails, ex.Message), Messages.Warning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearInvoiceData()
        {
            lblBillNo.Text = "";
            lblBillTime.Text = "";
            lblBranch.Text = "";
            lblStore.Text = "";
            lblDisPercent.Text = "";
            lblDisValue.Text = "";
            lblTotalAfterDiscount.Text = "";
            lblBillDate.Text = "";
            lblNotes.Text = "";
            lblClientNo.Text = "";
            lblClientPhone.Text = "";
            lblClient.Text = "";
            lblVatPercent.Text = "";
            lblVatValue.Text = "";
            lblCasher.Text = "";
            lblTotalAfterVat.Text = "";
            lblDeliveryService.Text = "";
            lblPaid.Text = "";
            lblRest.Text = "";
            lblCashPaid.Text = "";
            lblVisaPaid.Text = "";

            lblPaymentType.Text = "";
            lblPaymentMethod.Text = "";

            dgDetails.Rows.Clear();
        }

        #endregion

    }
}
