using System.Collections.Generic;
using OneClickBusiness.Business;
using OneClickBusiness.Base;
using System.Data.SqlClient;
using System.Windows.Forms;
using OneClickData.Models;
using OneClickPOS.Data;
using System.Linq;
using System.Data;
using System;
using OneClickBusiness.Resources;

namespace OneClickPOS.MainPagesForms
{
    public partial class FrmCloseBox : Form
    {
        private UnitOfWork uow;
        DropDownBusiness dropDownBusiness;
        ImportantFunctions d;
        string Casher_Id = Program.Casher_Id;
        SessionBusiness sessionbus;

        public FrmCloseBox()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            dropDownBusiness = new DropDownBusiness(uow);
            sessionbus = new SessionBusiness(uow);
            d = new ImportantFunctions(uow);

            txtBiiTotal.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtOutBox.KeyPress += ImportantFunctions.textBox1_KeyPress;
            txtInBox.KeyPress += ImportantFunctions.textBox1_KeyPress;

            var locale = Program.currentBranch.Locale;

            cbDeliveryAccounts.Text = locale == "مصري"
            ? Messages.PrintDriversAccount 
            : Messages.PrintDeliveryDriversAccount;


            bool isAdmin = Program.CurrentUser.Is_Admin ?? false;

            bool canViewSessionDetails = isAdmin || uow.db.UsersPermissions.Any(p => p.UserId == Program.Casher_Id && p.PermissionID == 201);

            cbSessionDetails.Visible = canViewSessionDetails;
            cbSessionDetails.Checked = canViewSessionDetails;

            cbPrintSales.Visible = canViewSessionDetails;
            cbDeliveryAccounts.Visible = canViewSessionDetails;

            this.Load += FrmCloseBox_LoadAsync;
        }

        private async void FrmCloseBox_LoadAsync(object sender, EventArgs e)
        {
            // جلب آخر جلسة
            var session = uow.db.tbl_casher_sessions
                .Where(p => p.Id == Program.Session_Id)
                .OrderByDescending(p => p.DateFrom)
                .FirstOrDefault();

            if (session != null && session.Status == true)
            {
                // جلب بيانات الجلسة بشكل async

                var sessionbus = new SessionBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
                var s = await sessionbus.GetSessionTotalAsync(Program.Session_Id, Program.SysK);

                if (s != null)
                {
                    txtBiiTotal.Text = s.Balance.ToString("0.##");
                    txtOutBox.Text = s.OutMoney.ToString("0.##");
                    txtInBox.Text = s.InMoney.ToString("0.##");
                    txtPreBalance.Text = s.openBalance.ToString("0.##");
                    txtVisa.Text = s.VisaInMoney.ToString("0.##");

                    txtRealExisted.Focus();
                }
            }

            txtRealExisted.Focus();
        }

        #region Methods

        private void LoadViewSoldItemsCache()
        {
            string connectionString = Program.CS; 

            string sql = @"
                           IF OBJECT_ID('dbo.ViewSoldItemsCache', 'U') IS NULL
                           BEGIN
                               SELECT * INTO dbo.ViewSoldItemsCache
                               FROM dbo.View_SoldItems;
                           
                               CREATE INDEX IX_SoldItemsCache_Date ON dbo.ViewSoldItemsCache(Date);
                           END
                           ELSE
                           BEGIN
                               TRUNCATE TABLE dbo.ViewSoldItemsCache;
                           
                               INSERT INTO dbo.ViewSoldItemsCache
                               SELECT * FROM dbo.View_SoldItems;
                           END
                           ";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    //MessageBox.Show("تم إنشاء أو تحديث الكاش بنجاح ✅", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(Messages.ErrorExecutingQuery, ex.Message,Environment.NewLine), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Buttons

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!ImportantFunctions.CheckValid(this))
                return;

            tbl_branches branch = uow.db.tbl_branches.FirstOrDefault(p => p.Id == Program.currentBranch.Id);

            if (branch.SalesBySession == true &&
                uow.db.tbl_SaleBills.Any(p => p.Session_Id == Program.Session_Id &&
                                              p.IsDeleted != true &&
                                              p.IsDone != true &&
                                              p.is_refund != true))
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.MustEndAllInvoicesInShiftFirst);
                return;
            }

            tbl_casher_sessions session = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == Program.Session_Id);

            if (session == null || session.Status == false)
                return;

            // ===============================
            // Close session (async, server side)
            // ===============================

            var sessionBusiness = new SessionBusiness(new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id));
            bool isClosed = await sessionBusiness.CloseSessionAsync(
                session.Id,
                Convert.ToDecimal(txtBiiTotal.Text),
                Convert.ToDecimal(txtRealExisted.Text)
            );

            if (!isClosed)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(Messages.ShiftNotClosed);
                return;
            }

            // ===============================
            // Reports & calculations
            // ===============================
            try
            {
                if (cbSessionDetails.Checked)
                {
                    ReportMaker.ReportFunctions.PrintAllDetailsReport(session.Id);
                    ReportMaker.ReportFunctions.printExpensesSessionReport(session.Id);
                }

                if (cbPrintSales.Checked)
                {
                    LoadViewSoldItemsCache();

                    string reportName =POSLanguageHelper.IsEnglish? "ProductCollectionSession_80mm-EN.rpt" : "ProductCollectionSession_80mm.rpt";

                    
                    Dictionary<string, object> pairs = new Dictionary<string, object>();

                    DataTable Data = d.GetItemsSoldQuantityAdo(null, session.Id, null, null, null, null, "", null, null, null);

                    tbl_casher_sessions sess = uow.db.tbl_casher_sessions.FirstOrDefault(p => p.Id == session.Id);

                    pairs.Add("CasherName", sess.tbl_users.user_name);
                    pairs.Add("startDate", sess.DateFrom.Value.ToString("yyyy/MM/dd"));

                    decimal? saleFinalTotals = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.Total) ?? 0;

                    decimal? salesTotalDiscounts = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.DiscountValue) ?? 0;

                    decimal? salesTotalService = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.Service) ?? 0;

                    decimal? salesTotalDeliveryService = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.ChargingCost) ?? 0;

                    decimal? saleTaxTotals = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.VatValue) ?? 0;

                    decimal? SalesCount = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Count();

                    decimal? CashPaid = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.CashPaid) ?? 0;

                    decimal? VisaPaid = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.VisaPaid) ?? 0;

                    decimal? RefundTax = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund == true)
                        .Sum(p => (decimal?)p.VatValue) ?? 0;

                    decimal? RefundService = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund == true)
                        .Sum(p => (decimal?)p.Service) ?? 0;

                    decimal? RefundDelivery = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund == true)
                        .Sum(p => (decimal?)p.ChargingCost) ?? 0;

                    decimal? RefundDiscount = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund == true)
                        .Sum(p => (decimal?)p.DiscountValue) ?? 0;

                    decimal? RefundCount = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund == true)
                        .Count();

                    decimal? TotalRefundValue = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund == true)
                        .Sum(p => (decimal?)p.FinalValue) ?? 0;

                    decimal? TotalValue = uow.db.tbl_SaleBills
                        .Where(p => p.IsDeleted != true && p.IsDone == true && p.Session_Id == session.Id && p.is_refund != true)
                        .Sum(p => (decimal?)p.FinalValue) ?? 0;

                    decimal? TotalDiscountsAfterRefund = salesTotalDiscounts - RefundDiscount;
                    decimal? TotalTaxAfterRefund = saleTaxTotals - RefundTax;
                    decimal? TotalServiceAfterRefund = salesTotalService - RefundService;
                    decimal? TotalDeliveryAfterRefund = salesTotalDeliveryService - RefundDelivery;

                    decimal? TotalValueAfterRefund = TotalValue - TotalRefundValue;
                    decimal? totalcashpaid = CashPaid - TotalRefundValue;

                    pairs.Add("TotalItems", saleFinalTotals);
                    pairs.Add("TotalRefundItems", TotalRefundValue);
                    pairs.Add("ItemsCount", SalesCount);
                    pairs.Add("RefundCount", RefundCount);
                    pairs.Add("TotalDis", TotalDiscountsAfterRefund);
                    pairs.Add("TotalVat", TotalTaxAfterRefund);
                    pairs.Add("TotalService", TotalServiceAfterRefund);
                    pairs.Add("TotalDeliveryService", TotalDeliveryAfterRefund);
                    pairs.Add("NetValue", TotalValueAfterRefund);
                    pairs.Add("CashPaid", totalcashpaid);
                    pairs.Add("VisaPaid", VisaPaid);

                    ReportMaker.PrepareReport.ViewReport(null, reportName, Messages.ItemsSummary, pairs, Data);
                }

                if (cbDeliveryAccounts.Checked)
                {
                    var deliveries = session.tbl_SaleBills.Where(p => p.DeliveryManId != null)
                                                          .Select(p => p.DeliveryManId)
                                                          .Distinct()
                                                          .ToList();
                    foreach (var item in deliveries)
                        ReportMaker.ReportFunctions.printDeliveryAccountReport(session.Id, item);
                }
            }
            catch { }

            Program.Session_Id = null;

            d.InsertIntoLog("tbl_casher_sessions", "انهاء يومية مستخدم", "غلق الصندوق", "انهاء يومية مستخدم", null, null, null);

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region TextBoxes

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtInBox.Text = (decimal.Parse(txtBiiTotal.Text) - decimal.Parse(txtOutBox.Text)).ToString();
            }
            catch(Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.GeneralErrorWithSpace, ex.Message), Messages.Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
        
    }
}
