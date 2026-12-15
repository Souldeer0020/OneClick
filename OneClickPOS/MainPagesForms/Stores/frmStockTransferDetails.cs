using OneClickBusiness.Business;
using System.Threading.Tasks;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;

namespace OneClickPOS.Stores
{
    public partial class frmStockTransferDetails : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        
        string id = null;
        public frmStockTransferDetails(string Id)
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            id = Id;
        }

        private async void frmStockTransferDetails_Load(object sender, EventArgs e)
        {
            try
            {
                dgvDetails.AutoGenerateColumns = false;

                await ShowData();

                d.InsertIntoLog(
                    "tbl_stock_permissions_info",
                    " سجل تفاصيل التحويل المخزني",
                    "عرض",
                    "عرض سجل تفاصيل التحويل المخزني",
                    null, null, null
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #region Methods

        private async Task ShowData()
        {
            var inventoryTransferBusiness = CreateInventoryTransferBusiness();
            
            var result = await inventoryTransferBusiness.GetStockTransferByIdAsync(id);

            txtDate.Text = result.Date.ToString();
            txtNo.Text = result.No.ToString();
            txtTotals.Text = result.Total?.ToString("N3") ?? "0.000";

            txtStoreFrom.Text = result.StoreFromName;
            txtStoreTo.Text = result.StoreToName;

            txtManagerFrom.Text = result.ManagerFrom;
            txtManagerTo.Text = result.ManagerTo;

            txtProductCount.Text = result.ProductsCount.ToString();
            txtComponentCount.Text = result.ComponentsCount.ToString();

            dgvDetails.DataSource = result.Items;
            
            if (dgvDetails.Columns.Contains("colQuantity"))
            {
                dgvDetails.Columns["colQuantity"].DefaultCellStyle.Format = "N3";
            }

            if (dgvDetails.Columns.Contains("colUnitPrice"))
            {
                dgvDetails.Columns["colUnitPrice"].DefaultCellStyle.Format = "N3";
            }

            if (dgvDetails.Columns.Contains("colTotal"))
            {
                dgvDetails.Columns["colTotal"].DefaultCellStyle.Format = "N3";
            }
        }

        private InventoryTransferBusiness CreateInventoryTransferBusiness()
        {
            return new InventoryTransferBusiness(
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

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false)
                return;

            ReportMaker.ReportFunctions.printStockTransferDetails(id);
        }

        #endregion
    }
}
