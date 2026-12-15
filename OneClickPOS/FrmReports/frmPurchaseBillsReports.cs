using OneClickBusiness.SearchModel;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Windows.Forms;
using OneClickPOS.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.FrmReports
{
    public partial class frmPurchaseBillsReports : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;

        public frmPurchaseBillsReports()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            d = new ImportantFunctions(uow);

            // أول اليوم 00:00:00
            dateTimePickerFrom.Value = DateTime.Today;

            // آخر اليوم 23:59:59
            dateTimePickerTo.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
        }

        private void frmPurchaseBillsReports_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_purchase_bills", "تقرير فواتير المشتريات", "عرض", "عرض تقرير فواتير المشتريات", null, null, null);

            var Data = ImportantFunctions.GetDataTable($@"SELECT   tbl_casher_sessions.Id, tbl_casher_sessions.No as [#], tbl_users.user_name as [{Messages.Cashier}], tbl_casher_sessions.DateFrom as [{Messages.Start}], tbl_casher_sessions.DateTo as [{Messages.End}]
                                 FROM   tbl_casher_sessions INNER JOIN
                                 tbl_users ON tbl_casher_sessions.Casher_Id = tbl_users.Id
                                 ORDER BY tbl_casher_sessions.No DESC");

            dgvSessions.DataSource = Data;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSessions.CurrentRow != null)
                {
                    string sessionId = chSession.Checked ? dgvSessions.CurrentRow.Cells["Id"].Value?.ToString() : null;

                    PurchaseBillsSM sm = new PurchaseBillsSM
                    {
                        FromDate = chFromDate.Checked ? dateTimePickerFrom.Value : (DateTime?)null,
                        ToDate = chToDate.Checked ? dateTimePickerTo.Value : (DateTime?)null,
                        FromNum = chfrom.Checked ? (int?)numericUpDownfrom.Value : null,
                        ToNum = chTo.Checked ? (int?)numericUpDownto.Value : null,
                        IsRefund = cbBillType.Checked ? cmbBillType.SelectedIndex == 1 : (bool?)null,
                        VendorId = chNameClient.Checked ? cmbClient.SelectedValue?.ToString() : null
                    };

                    var data = new PurchasesBusiness(uow).GetPurchaseBillReport(sm, sessionId);

                    PrepareReport.ViewReport(
                        data.Query,
                        data.ReportName,
                        data.ReportTitle,
                        data.Pairs,
                        null
                    );
                }


            }
            catch (Exception ex) { }
        }

        private void dgvSessions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
