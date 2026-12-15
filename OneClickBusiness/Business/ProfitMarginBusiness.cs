using OneClickBusiness.Base;
using OneClickBusiness.DTOs;
using OneClickBusiness.DTOS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace OneClickBusiness.Business
{
    public class ProfitMarginBusiness
    {
        private readonly UnitOfWork _uow;

        public ProfitMarginBusiness(UnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DailyProfitReportDTO> GetDailyProfitAnalysisAsync(
            DateTime fromDate,
            DateTime toDate,
            int? branchId,
            string sortColumn = "Date",
            bool isAscending = true)
        {
            var result = new DailyProfitReportDTO();
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;

            string sysK = _uow.SysK;
            int defaultBranchId = _uow.BranchId ?? 1;
            string connStr = _uow.db.Database.Connection.ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                await con.OpenAsync();

                int targetBranchId = branchId ?? defaultBranchId;
                result.CostMethod = await GetBranchCostMethodAsync(con, sysK, targetBranchId);

                DataTable spTable = await Task.Run(() =>
                    ExecuteProfitStoredProcedure(con, sysK, start, end, branchId, defaultBranchId));

                var expensesByDay = await GetDailyExpensesMapAsync(con, sysK, start, end, branchId);
                var salariesByDay = await GetDailySalariesMapAsync(con, sysK, start, end, branchId);

                for (DateTime currentDay = start; currentDay <= end; currentDay = currentDay.AddDays(1))
                {
                    string dayStr = currentDay.ToString("yyyy/MM/dd");
                    DataRow spRow = spTable.AsEnumerable()
                        .FirstOrDefault(r => r.Field<string>("DayDate") == dayStr);

                    decimal sales = spRow != null && spRow["TotalSales"] != DBNull.Value
                        ? Convert.ToDecimal(spRow["TotalSales"]) : 0m;

                    decimal cost = spRow != null && spRow["TotalCost"] != DBNull.Value
                        ? Convert.ToDecimal(spRow["TotalCost"]) : 0m;

                    decimal expenses = expensesByDay.ContainsKey(currentDay) ? expensesByDay[currentDay] : 0m;
                    decimal salaries = salariesByDay.ContainsKey(currentDay) ? salariesByDay[currentDay] : 0m;

                    decimal grossProfit = sales - cost;
                    decimal netProfit = grossProfit - expenses - salaries;

                    result.Rows.Add(new DailyProfitRowDTO
                    {
                        Date = currentDay,
                        DayDate = dayStr,
                        TotalSales = Math.Round(sales, 2),
                        TotalCost = Math.Round(cost, 2),
                        GrossProfit = Math.Round(grossProfit, 2),
                        Salaries = Math.Round(salaries, 2),
                        Expenses = Math.Round(expenses, 2),
                        NetProfit = Math.Round(netProfit, 2)
                    });

                    result.TotalSales += sales;
                    result.TotalCost += cost;
                    result.TotalGrossProfit += grossProfit;
                    result.TotalSalaries += salaries;
                    result.TotalExpenses += expenses;
                    result.TotalNetProfit += netProfit;
                }
            }

            result.TotalSales = Math.Round(result.TotalSales, 2);
            result.TotalCost = Math.Round(result.TotalCost, 2);
            result.TotalGrossProfit = Math.Round(result.TotalGrossProfit, 2);
            result.TotalSalaries = Math.Round(result.TotalSalaries, 2);
            result.TotalExpenses = Math.Round(result.TotalExpenses, 2);
            result.TotalNetProfit = Math.Round(result.TotalNetProfit, 2);

            result.Rows = ApplySorting(result.Rows, sortColumn, isAscending);

            return result;
        }

        private async Task<int> GetBranchCostMethodAsync(SqlConnection con, string sysK, int branchId)
        {
            int method = 1;
            using (SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(ProfitCostMethod, 1) FROM tbl_branches WHERE Id = @Id AND SysK = @SysK", con))
            {
                cmd.Parameters.AddWithValue("@Id", branchId);
                cmd.Parameters.AddWithValue("@SysK", sysK);
                object res = await cmd.ExecuteScalarAsync();
                if (res != null && res != DBNull.Value)
                    method = Convert.ToInt32(res);
                return method;
            }
        }

        private DataTable ExecuteProfitStoredProcedure(
            SqlConnection con, string sysK, DateTime start, DateTime end, int? branchId, int defaultBranchId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand("sp_CalculateProfitByMethod", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;
                cmd.Parameters.AddWithValue("@SysK", sysK);
                cmd.Parameters.AddWithValue("@FromDate", start);
                cmd.Parameters.AddWithValue("@ToDate", end);
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DefaultBranchId", defaultBranchId);
                cmd.Parameters.AddWithValue("@ReportType", 2);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        private async Task<Dictionary<DateTime, decimal>> GetDailyExpensesMapAsync(
      SqlConnection con, string sysK, DateTime start, DateTime end, int? branchId)
        {
            var map = new Dictionary<DateTime, decimal>();
            string query = @"
        SELECT CAST(Date_Time AS DATE) AS ExpenseDate, ISNULL(SUM(Value), 0) AS TotalVal
        FROM tbl_expences
        WHERE SysK = @SysK
          AND ISNULL(IsDeleted, 0) = 0
          AND (@BranchId IS NULL OR branchId = @BranchId)
          AND CAST(Date_Time AS DATE) BETWEEN @FromDate AND @ToDate
        GROUP BY CAST(Date_Time AS DATE)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@SysK", sysK);
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FromDate", start);
                cmd.Parameters.AddWithValue("@ToDate", end);

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        DateTime day = Convert.ToDateTime(reader["ExpenseDate"]).Date;
                        map[day] = Convert.ToDecimal(reader["TotalVal"]);
                    }
                }
            }
            return map;
        }

        private async Task<Dictionary<DateTime, decimal>> GetDailySalariesMapAsync(
            SqlConnection con, string sysK, DateTime start, DateTime end, int? branchId)
        {
            var map = new Dictionary<DateTime, decimal>();
            string query = @"
                SELECT CAST([Date] AS DATE) AS SalaryDate, ISNULL(SUM(Value), 0) AS TotalVal
                FROM tbl_given_salaries
                WHERE SysK = @SysK
                  AND ISNULL(IsDeleted, 0) = 0
                  AND (@BranchId IS NULL OR BranchId = @BranchId)
                  AND CAST([Date] AS DATE) BETWEEN @FromDate AND @ToDate
                GROUP BY CAST([Date] AS DATE)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@SysK", sysK);
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FromDate", start);
                cmd.Parameters.AddWithValue("@ToDate", end);

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        DateTime day = Convert.ToDateTime(reader["SalaryDate"]).Date;
                        map[day] = Convert.ToDecimal(reader["TotalVal"]);
                    }
                }
            }
            return map;
        }
        public async Task<int> GetBranchCostMethodAsync(int branchId)
        {
            string connStr = _uow.db.Database.Connection.ConnectionString;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    await con.OpenAsync();
                    return await GetBranchCostMethodAsync(con, _uow.SysK, branchId);
                }
            }
            catch
            {
                return 1;
            }
        }

        private List<DailyProfitRowDTO> ApplySorting(List<DailyProfitRowDTO> rows, string sortColumn, bool isAscending)
        {
            switch (sortColumn?.ToLower())
            {
                case "totalsales":
                    return isAscending ? rows.OrderBy(r => r.TotalSales).ToList() : rows.OrderByDescending(r => r.TotalSales).ToList();
                case "totalcost":
                    return isAscending ? rows.OrderBy(r => r.TotalCost).ToList() : rows.OrderByDescending(r => r.TotalCost).ToList();
                case "saleprofit":
                    return isAscending ? rows.OrderBy(r => r.GrossProfit).ToList() : rows.OrderByDescending(r => r.GrossProfit).ToList();
                case "salaries":
                    return isAscending ? rows.OrderBy(r => r.Salaries).ToList() : rows.OrderByDescending(r => r.Salaries).ToList();
                case "expenses":
                    return isAscending ? rows.OrderBy(r => r.Expenses).ToList() : rows.OrderByDescending(r => r.Expenses).ToList();
                case "netprofit":
                    return isAscending ? rows.OrderBy(r => r.NetProfit).ToList() : rows.OrderByDescending(r => r.NetProfit).ToList();
                case "date":
                default:
                    return isAscending ? rows.OrderBy(r => r.Date).ToList() : rows.OrderByDescending(r => r.Date).ToList();
            }
        }
        public async Task<DetailedProfitReportDTO> GetDetailedProfitMarginAsync(
    DateTime fromDate,
    DateTime toDate,
    int? branchId,
    string searchText = null,
    string sortColumn = "ItemName",
    bool isAscending = true)
        {
            var result = new DetailedProfitReportDTO();
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;

            string sysK = _uow.SysK;
            int defaultBranchId = _uow.BranchId ?? 1;
            string connStr = _uow.db.Database.Connection.ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                await con.OpenAsync();

                int targetBranchId = branchId ?? defaultBranchId;
                result.CostMethod = await GetBranchCostMethodAsync(con, sysK, targetBranchId);

                DataTable dt = await Task.Run(() =>
                {
                    DataTable spResult = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("sp_CalculateProfitByMethod", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 120;
                        cmd.Parameters.AddWithValue("@SysK", sysK);
                        cmd.Parameters.AddWithValue("@FromDate", start);
                        cmd.Parameters.AddWithValue("@ToDate", end);
                        cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DefaultBranchId", defaultBranchId);
                        cmd.Parameters.AddWithValue("@ReportType", 1);
                        cmd.Parameters.AddWithValue("@SearchText",
                            string.IsNullOrWhiteSpace(searchText) ? (object)DBNull.Value : searchText.Trim());

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(spResult);
                        }
                    }
                    return spResult;
                });

                foreach (DataRow row in dt.Rows)
                {
                    result.Rows.Add(new ItemProfitRowDTO
                    {
                        ItemId = dt.Columns.Contains("ItemId") && row["ItemId"] != DBNull.Value ? row["ItemId"].ToString() : "",
                        Barcode = dt.Columns.Contains("Barcode") && row["Barcode"] != DBNull.Value ? row["Barcode"].ToString() : "",
                        ItemName = dt.Columns.Contains("ItemName") && row["ItemName"] != DBNull.Value ? row["ItemName"].ToString() : "",
                        SoldQty = Math.Round(GetDecimalValue(row, "SoldQty"), 3),
                        AvgSellPrice = Math.Round(GetDecimalValue(row, "AvgSellPrice"), 2),
                        TotalSales = Math.Round(GetDecimalValue(row, "TotalSales"), 2),
                        AvgCostPrice = Math.Round(GetDecimalValue(row, "AvgCostPrice"), 2),
                        TotalCost = Math.Round(GetDecimalValue(row, "TotalCost"), 2),
                        NetProfit = Math.Round(GetDecimalValue(row, "NetProfit"), 2),
                        ProfitMarginPercent = Math.Round(GetDecimalValue(row, "ProfitMarginPercent"), 2)
                    });
                }
            }

            result.Rows = ApplyItemsSorting(result.Rows, sortColumn, isAscending);
            return result;
        }

        private decimal GetDecimalValue(DataRow row, string colName)
        {
            return (row.Table.Columns.Contains(colName) && row[colName] != DBNull.Value)
                ? Convert.ToDecimal(row[colName])
                : 0m;
        }

        private List<ItemProfitRowDTO> ApplyItemsSorting(List<ItemProfitRowDTO> rows, string sortColumn, bool isAscending)
        {
            switch (sortColumn?.ToLower())
            {
                case "barcode":
                    return isAscending ? rows.OrderBy(r => r.Barcode).ToList() : rows.OrderByDescending(r => r.Barcode).ToList();
                case "soldqty":
                    return isAscending ? rows.OrderBy(r => r.SoldQty).ToList() : rows.OrderByDescending(r => r.SoldQty).ToList();
                case "avgsellprice":
                    return isAscending ? rows.OrderBy(r => r.AvgSellPrice).ToList() : rows.OrderByDescending(r => r.AvgSellPrice).ToList();
                case "totalsales":
                    return isAscending ? rows.OrderBy(r => r.TotalSales).ToList() : rows.OrderByDescending(r => r.TotalSales).ToList();
                case "avgcostprice":
                    return isAscending ? rows.OrderBy(r => r.AvgCostPrice).ToList() : rows.OrderByDescending(r => r.AvgCostPrice).ToList();
                case "totalcost":
                    return isAscending ? rows.OrderBy(r => r.TotalCost).ToList() : rows.OrderByDescending(r => r.TotalCost).ToList();
                case "netprofit":
                    return isAscending ? rows.OrderBy(r => r.NetProfit).ToList() : rows.OrderByDescending(r => r.NetProfit).ToList();
                case "profitmarginpercent":
                    return isAscending ? rows.OrderBy(r => r.ProfitMarginPercent).ToList() : rows.OrderByDescending(r => r.ProfitMarginPercent).ToList();
                case "itemname":
                default:
                    return isAscending ? rows.OrderBy(r => r.ItemName).ToList() : rows.OrderByDescending(r => r.ItemName).ToList();
            }
        }
    }
}