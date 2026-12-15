using OneClickBusiness.Base;
using OneClickBusiness.Business;
using OneClickBusiness.Resources;
using OneClickPOS.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.MainPagesForms
{
    public partial class frmItemsProfitMargin : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        UserBusiness userBusiness;
        bool lang = System.Threading.Thread.CurrentThread.CurrentUICulture.Name.Contains("ar");

        public frmItemsProfitMargin()
        {
            InitializeComponent();

            uow = new UnitOfWork(Program.CS, Program.SysK, Program.Machine.Id, Program.sync, Program.pos, Program.CurrentUser.Id, Program.currentBranch.Id);
            userBusiness = new UserBusiness(uow);
            d = new ImportantFunctions(uow);

            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;

            LoadBranches();
            ApplyLocalization();
            UpdateMethodBadge(Program.currentBranch?.Id ?? 1);
        }

        private void ApplyLocalization()
        {
            if (!lang)
            {
                this.RightToLeft = RightToLeft.No;
                this.RightToLeftLayout = false;
                lblTitle.Text = "Items Profit Margin Report";
                cbBranch.Text = "Branch:";
                lblFrom.Text = "From:";
                lblTo.Text = "To:";
                lblSearch.Text = "Search (Item / Barcode):";
                btnViewReport.Text = "View Report";
                btnPrint.Text = "Print";
                lblSalesTitle.Text = "Total Sales";
                lblCostTitle.Text = "Total Cost (COGS)";
                lblProfitTitle.Text = "Net Items Profit";
                lblMarginTitle.Text = "Avg Profit Margin %";
            }
        }

        private void LoadBranches()
        {
            try
            {
                cmbBranches.DataSource = uow.db.tbl_branches
                    .Where(p => p.SysK == Program.SysK && p.IsDeleted != true)
                    .Select(p => new { p.Id, p.branch_name })
                    .ToList();

                cmbBranches.DisplayMember = "branch_name";
                cmbBranches.ValueMember = "Id";

                if (Program.currentBranch != null)
                    cmbBranches.SelectedValue = Program.currentBranch.Id;

                bool hasAccess = userBusiness.IsAdmin(Program.Casher_Id) || Program.CurrentUserPermissions.Contains(173);
                cmbBranches.Enabled = hasAccess;
                cbBranch.Enabled = hasAccess;
                cbBranch.Checked = true;
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(string.Format(Messages.ErrorFetchingBranch, ex.Message));
            }
        }

        private void UpdateMethodBadge(int targetBranchId)
        {
            try
            {
                int method = 1;
                using (SqlConnection con = new SqlConnection(Program.CS))
                using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(ProfitCostMethod, 1) FROM tbl_branches WHERE Id = @Id AND SysK = @SysK", con))
                {
                    cmd.Parameters.AddWithValue("@Id", targetBranchId);
                    cmd.Parameters.AddWithValue("@SysK", Program.SysK);
                    con.Open();
                    object res = cmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                        method = Convert.ToInt32(res);
                }

                string methodName = method == 2 ? (lang ? "الوارد أولاً صادر أولاً (FIFO)" : "FIFO")
                                  : method == 3 ? (lang ? "الوارد أخيراً صادر أولاً (LIFO)" : "LIFO")
                                  : (lang ? "المتوسط المرجح (WAC)" : "Weighted Average");

                lblCurrentMethod.Text = (lang ? "السياسة: " : "Policy: ") + methodName;
            }
            catch { }
        }

        private async void ShowData()
        {
            btnViewReport.Enabled = false;
            pbLoading.Visible = true;
            dgDetails.Visible = false;

            int? branchId = (cbBranch.Checked && cmbBranches.SelectedValue != null)
                ? Convert.ToInt32(cmbBranches.SelectedValue)
                : (int?)null;

            int defaultBranchId = Program.currentBranch?.Id ?? 1;
            UpdateMethodBadge(branchId ?? defaultBranchId);

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;
            string searchText = txtSearch.Text.Trim();

            try
            {
                DataTable dt = await Task.Run(() =>
                {
                    DataTable result = new DataTable();
                    using (SqlConnection con = new SqlConnection(Program.CS))
                    using (SqlCommand cmd = new SqlCommand("sp_CalculateProfitByMethod", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 120;
                        cmd.Parameters.AddWithValue("@SysK", Program.SysK);
                        cmd.Parameters.AddWithValue("@FromDate", fromDate);
                        cmd.Parameters.AddWithValue("@ToDate", toDate);
                        cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DefaultBranchId", defaultBranchId);
                        cmd.Parameters.AddWithValue("@ReportType", 1);
                        cmd.Parameters.AddWithValue("@SearchText", string.IsNullOrEmpty(searchText) ? (object)DBNull.Value : searchText);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(result);
                        }
                    }
                    return result;
                });

                dgDetails.DataSource = dt;
                FormatGrid();
                CalculateCards(dt);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
            finally
            {
                pbLoading.Visible = false;
                dgDetails.Visible = true;
                btnViewReport.Enabled = true;
            }
        }

        private void FormatGrid()
        {
            if (dgDetails.Columns.Count == 0) return;

            dgDetails.Columns["ItemId"].Visible = false;
            if (dgDetails.Columns.Contains("AppliedMethod"))
                dgDetails.Columns["AppliedMethod"].Visible = false;

            dgDetails.Columns["Barcode"].HeaderText = lang ? "الباركود" : "Barcode";
            dgDetails.Columns["ItemName"].HeaderText = lang ? "اسم الصنف" : "Item Name";
            dgDetails.Columns["SoldQty"].HeaderText = lang ? "الكمية المباعة" : "Sold Qty";
            dgDetails.Columns["AvgSellPrice"].HeaderText = lang ? "متوسط سعر البيع" : "Avg Sell Price";
            dgDetails.Columns["TotalSales"].HeaderText = lang ? "إجمالي المبيعات" : "Total Sales";
            dgDetails.Columns["AvgCostPrice"].HeaderText = lang ? "متوسط التكلفة" : "Avg Cost";
            dgDetails.Columns["TotalCost"].HeaderText = lang ? "إجمالي التكلفة" : "Total Cost";
            dgDetails.Columns["NetProfit"].HeaderText = lang ? "صافي الربح" : "Net Profit";
            dgDetails.Columns["ProfitMarginPercent"].HeaderText = lang ? "هامش الربح %" : "Margin %";

            dgDetails.Columns["NetProfit"].DefaultCellStyle.ForeColor = Color.FromArgb(5, 150, 105);
            dgDetails.Columns["NetProfit"].DefaultCellStyle.BackColor = Color.FromArgb(236, 253, 245);

            dgDetails.Columns["ProfitMarginPercent"].DefaultCellStyle.ForeColor = Color.FromArgb(37, 99, 235);
            dgDetails.Columns["ProfitMarginPercent"].DefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
        }

        private void CalculateCards(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                lblTotalSales.Text = "0";
                lblTotalCost.Text = "0";
                lblTotalProfit.Text = "0";
                lblAvgMargin.Text = "0 %";
                return;
            }

            decimal totalSales = dt.AsEnumerable().Sum(r => r.Field<decimal>("TotalSales"));
            decimal totalCost = dt.AsEnumerable().Sum(r => r.Field<decimal>("TotalCost"));
            decimal totalProfit = dt.AsEnumerable().Sum(r => r.Field<decimal>("NetProfit"));
            decimal marginPercent = totalSales > 0 ? (totalProfit / totalSales) * 100m : 0m;

            lblTotalSales.Text = Math.Round(totalSales, 2).ToString("0.##");
            lblTotalCost.Text = Math.Round(totalCost, 2).ToString("0.##");
            lblTotalProfit.Text = Math.Round(totalProfit, 2).ToString("0.##");
            lblAvgMargin.Text = Math.Round(marginPercent, 2).ToString("0.##") + " %";
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ShowData();
        }

        private void btnViewReport_Click(object sender, EventArgs e) => ShowData();

        private void frmItemsProfitMargin_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "تقرير هامش ربح الأصناف", "عرض", "عرض تقرير هامش ربح الأصناف", null, null, null);
            ShowData();
        }

        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (ImportantFunctions.CheckPermission(sender) == false) return;

            try
            {
                int? branchId = (cbBranch.Checked && cmbBranches.SelectedValue != null)
                    ? Convert.ToInt32(cmbBranches.SelectedValue)
                    : (int?)null;

                    var reportsBusiness = new OneClickBusiness.Business.ReportsBusiness(uow);
                    var report = await reportsBusiness.GetDetailedProfitMarginReportAsync(
                        dtpFrom.Value, dtpTo.Value, branchId, txtSearch.Text, "ItemName", true, lang);

                    if (report.DataTable == null || report.DataTable.Rows.Count == 0)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show(lang ? "لا توجد بيانات !!" : "No data available!!");
                        return;
                    }

                    OneClickPOS.FrmReports.PrepareReport.ViewReport(
                        null, report.ReportName, report.ReportTitle, report.Pairs, report.DataTable);
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show(ex.Message);
            }
        }
    }
}