using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Data.SqlClient;
using System.Windows.Forms;
using OneClickPOS.Data;
using System.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.FrmReports
{
    public partial class frmInventoryReport : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmInventoryReport()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            #region Load DropDowns

            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "Id";
            cmbBranch.DataSource = dropDownBusiness.LoadBranches();

            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = dropDownBusiness.LoadCategories();
            
            cmbLang.SelectedIndex = 0;

            #endregion
        }

        private void frmInventoryReport_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_product", "تقرير استمارة جرد الأصناف", "عرض", "عرض تقرير استمارة جرد الأصناف", null, null, null);
        }

        #region Buttons

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string storeId = chStore.Checked ? cmbStores.SelectedValue?.ToString() : null;
            string categoryId = chCategory.Checked ? cmbCategory.SelectedValue?.ToString() : null;

            int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId);

            var bus = CreateInventorySettlementBusiness();

            var data = bus.GetInventorySettlementItemReport(categoryId, branchId, storeId, cmbLang.SelectedIndex);

            PrepareReport.ViewReport(
                data.Query,
                data.ReportName,
                data.ReportTitle,
                data.Pairs,
                null);
        }

        #endregion

        #region Methods

        private static DataTable GetDataTable(string SQL)
        {

            DataTable dt = new DataTable();
            using (SqlConnection Conn = new SqlConnection(Program.CS))
            {
                if (Conn.State != ConnectionState.Open)
                    Conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(SQL, Conn))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        private InventorySettlementBusiness CreateInventorySettlementBusiness()
        {
            return new InventorySettlementBusiness(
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

        #region DropDown

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // تأكد إن في قيمة مختارة
                if (cmbBranch.SelectedValue == null)
                    return;

                // أحياناً SelectedValue بيكون DataRowView وقت الربط
                if (cmbBranch.SelectedValue is DataRowView)
                    return;

                // تحويل آمن
                if (!int.TryParse(cmbBranch.SelectedValue.ToString(), out int branchId))
                    return;

                // تحميل البيانات
                var stores = dropDownBusiness.LoadStoreByBranch(branchId);

                // لو مفيش بيانات
                if (stores == null)
                {
                    cmbStores.DataSource = null;
                    return;
                }

                cmbStores.DisplayMember = "Name";
                cmbStores.ValueMember = "Id";
                cmbStores.DataSource = stores;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorLoadingStoresWithNewline, Environment.NewLine, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        #endregion

    }
}
