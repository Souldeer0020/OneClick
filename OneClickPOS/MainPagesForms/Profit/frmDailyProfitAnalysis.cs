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
    public partial class frmDailyProfitAnalysis : Form
    {
        private UnitOfWork uow;
        ImportantFunctions d;
        UserBusiness userBusiness;
        bool lang = System.Threading.Thread.CurrentThread.CurrentUICulture.Name.Contains("ar");

        public frmDailyProfitAnalysis()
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
                lblTitle.Text = "Daily Profit Analysis";
                cbBranch.Text = "Branch:";
                lblFrom.Text = "From:";
                lblTo.Text = "To:";
                btnViewReport.Text = "View Report";
                btnPrint.Text = "Print";
                lblSalesTitle.Text = "Total Sales";
                lblCostTitle.Text = "Total Cost";
                lblGainTitle.Text = "Gross Profit";
                lblSalTitle.Text = "Salaries";
                lblExpTitle.Text = "Expenses";
                lblNetTitle.Text = "Net Profit";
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

            DateTime start = dtpFrom.Value.Date;
            DateTime endDate = dtpTo.Value.Date;

            try
            {
                var resultData = await Task.Run(() =>
                {
                    DataTable spTable = new DataTable();
                    using (SqlConnection con = new SqlConnection(Program.CS))
                    using (SqlCommand cmd = new SqlCommand("sp_CalculateProfitByMethod", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 120;
                        cmd.Parameters.AddWithValue("@SysK", Program.SysK);
                        cmd.Parameters.AddWithValue("@FromDate", start);
                        cmd.Parameters.AddWithValue("@ToDate", endDate);
                        cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DefaultBranchId", defaultBranchId);
                        cmd.Parameters.AddWithValue("@ReportType", 2);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(spTable);
                        }
                    }

                    DataTable tdt = new DataTable();
                    tdt.Columns.Add("DayDate", typeof(string));
                    tdt.Columns.Add("Total", typeof(string));
                    tdt.Columns.Add("TotalPurchases", typeof(string));
                    tdt.Columns.Add("Profit", typeof(string));
                    tdt.Columns.Add("Salaries", typeof(string));
                    tdt.Columns.Add("TotalExpences", typeof(string));
                    tdt.Columns.Add("ProfitAfterExpances", typeof(string));

                    decimal totalSales = 0, totalCost = 0, totalExpences = 0, totalProfit = 0, totalNetProfit = 0, totalsalaries = 0;

                    for (DateTime currentDay = start; currentDay <= endDate; currentDay = currentDay.AddDays(1))
                    {
                        string dayStr = currentDay.ToString("yyyy/MM/dd");
                        DataRow spRow = spTable.AsEnumerable().FirstOrDefault(r => r.Field<string>("DayDate") == dayStr);

                        decimal sales = spRow != null ? spRow.Field<decimal>("TotalSales") : 0m;
                        decimal costs = spRow != null ? spRow.Field<decimal>("TotalCost") : 0m;
                        decimal expences = CalculateExpenses(currentDay, branchId);
                        decimal salaries = CalculateGivenSalaries(currentDay, branchId);

                        decimal profit = sales - costs;
                        decimal netProfit = profit - expences - salaries;

                        DataRow dr = tdt.NewRow();
                        dr["DayDate"] = dayStr;
                        dr["Total"] = Math.Round(sales, 2).ToString("0.##");
                        dr["TotalPurchases"] = Math.Round(costs, 2).ToString("0.##");
                        dr["Profit"] = Math.Round(profit, 2).ToString("0.##");
                        dr["Salaries"] = Math.Round(salaries, 2).ToString("0.##");
                        dr["TotalExpences"] = Math.Round(expences, 2).ToString("0.##");
                        dr["ProfitAfterExpances"] = Math.Round(netProfit, 2).ToString("0.##");
                        tdt.Rows.Add(dr);

                        totalSales += sales;
                        totalCost += costs;
                        totalsalaries += salaries;
                        totalExpences += expences;
                        totalProfit += profit;
                        totalNetProfit += netProfit;
                    }

                    return new { Table = tdt, totalSales, totalCost, totalsalaries, totalExpences, totalProfit, totalNetProfit };
                });

                dgDetails.DataSource = resultData.Table;
                FormatGrid();

                lblTotalFinal.Text = Math.Round(resultData.totalSales, 2).ToString("0.##");
                lblTotalCost.Text = Math.Round(resultData.totalCost, 2).ToString("0.##");
                lblTotalSalaries.Text = Math.Round(resultData.totalsalaries, 2).ToString("0.##");
                lblTotalExpences.Text = Math.Round(resultData.totalExpences, 2).ToString("0.##");
                lblTotalGain.Text = Math.Round(resultData.totalProfit, 2).ToString("0.##");
                lblNetProfit.Text = Math.Round(resultData.totalNetProfit, 2).ToString("0.##");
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

            dgDetails.Columns["DayDate"].HeaderText = lang ? "تاريخ اليوم" : "Date";
            dgDetails.Columns["Total"].HeaderText = lang ? "إجمالي المبيع" : "Total Sales";
            dgDetails.Columns["TotalPurchases"].HeaderText = lang ? "تكلفة المبيع" : "Cost";
            dgDetails.Columns["Profit"].HeaderText = lang ? "مجمل الربح" : "Gross Profit";
            dgDetails.Columns["Salaries"].HeaderText = lang ? "الرواتب" : "Salaries";
            dgDetails.Columns["TotalExpences"].HeaderText = lang ? "المصروفات" : "Expenses";
            dgDetails.Columns["ProfitAfterExpances"].HeaderText = lang ? "صافي الربح" : "Net Profit";

            dgDetails.Columns["Profit"].DefaultCellStyle.ForeColor = Color.FromArgb(13, 148, 136);
            dgDetails.Columns["Profit"].DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 250);

            dgDetails.Columns["TotalExpences"].DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            dgDetails.Columns["TotalExpences"].DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);

            dgDetails.Columns["ProfitAfterExpances"].DefaultCellStyle.ForeColor = Color.FromArgb(5, 150, 105);
            dgDetails.Columns["ProfitAfterExpances"].DefaultCellStyle.BackColor = Color.FromArgb(236, 253, 245);
        }

        private decimal CalculateExpenses(DateTime day, int? branchId = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.CS))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(Value), 0)
                    FROM tbl_expences
                    WHERE SysK = @SysK
                      AND ISNULL(IsDeleted, 0) = 0
                      AND ISNULL(IsExpenses, 1) = 1
                      AND (@BranchId IS NULL OR branchId = @BranchId)
                      AND CAST(Date_Time AS DATE) = @Day", con))
                {
                    cmd.Parameters.AddWithValue("@SysK", Program.SysK);
                    cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Day", day.Date);
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    return val != null && val != DBNull.Value ? Convert.ToDecimal(val) : 0m;
                }
            }
            catch { return 0m; }
        }

        private decimal CalculateGivenSalaries(DateTime day, int? branchId = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Program.CS))
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT ISNULL(SUM(Value), 0)
                    FROM tbl_given_salaries
                    WHERE SysK = @SysK
                      AND ISNULL(IsDeleted, 0) = 0
                      AND (@BranchId IS NULL OR BranchId = @BranchId)
                      AND CAST([Date] AS DATE) = @Day", con))
                {
                    cmd.Parameters.AddWithValue("@SysK", Program.SysK);
                    cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Day", day.Date);
                    con.Open();
                    object val = cmd.ExecuteScalar();
                    return val != null && val != DBNull.Value ? Convert.ToDecimal(val) : 0m;
                }
            }
            catch { return 0m; }
        }

        private void btnViewReport_Click(object sender, EventArgs e) => ShowData();

        private void frmDailyProfitAnalysis_Load(object sender, EventArgs e)
        {
            d.InsertIntoLog("tbl_SaleBills", "سجل الأرباح اليومي", "عرض", "عرض سجل الأرباح اليومي", null, null, null);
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
                    var report = await reportsBusiness.GetDailyProfitMarginReportAsync(
                        dtpFrom.Value, dtpTo.Value, branchId, "Date", true, lang);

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