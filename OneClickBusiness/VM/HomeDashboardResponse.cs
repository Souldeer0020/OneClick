using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickBusiness.VM
{
    public class HomeDashboardResponse
    {
        // ===== Orders / Tables =====
        public int CurrentOrdersCount { get; set; }
        public int DeletedOrdersCount { get; set; }
        public int DailyOrdersCount { get; set; }
        public int MonthlyOrdersCount { get; set; }

        public int AllTablesCount { get; set; }
        public int BusyTablesCount { get; set; }
        public int EmptyTablesCount { get; set; }

        public int CurrentTakeawayCount { get; set; }
        public int CurrentDeliveryCount { get; set; }

        // ===== Session Report (Nested) =====
        public SessionReportDto SessionReport { get; set; }
        public List<CurrentOrderDto> CurrentOrder { get; set; }
    }
    public class SessionReportDto
    {
        public decimal PreBalance { get; set; }


        // ===== Sales =====
        public decimal TotalSales { get; set; }
        public decimal TotalCashSales { get; set; }
        public decimal TotalVisaSales { get; set; }
        public decimal TotalAgelSales { get; set; }
        public decimal TotalRefundSales { get; set; }

        // ===== Purchases =====
        public decimal TotalPurchases { get; set; }
        public decimal TotalAgelPurchases { get; set; }
        public decimal TotalRefundPurchases { get; set; }

        // ===== Expenses =====
        public decimal TotalExpenses { get; set; }

        // ===== Cashbox =====
        public decimal TotalBoxIn { get; set; }
        public decimal TotalBoxOut { get; set; }

        // ===== External =====
        public decimal ReceivedFromClients { get; set; }
        public decimal PaidToVendors { get; set; }

        // ===== Employees =====
        public decimal EmployeeAdvances { get; set; }
        public decimal EmployeeSalaries { get; set; }

        // ===== Calculated =====
        public decimal NetCashSales => TotalCashSales - TotalRefundSales;
        public decimal NetPurchases => TotalPurchases - TotalRefundPurchases;

        public decimal FinalTotal { get; set; }
        public decimal Balance { get; set; }
    }
    public class CurrentOrderDto
    {
        public int Count { get; set; }

        public DateTime? Date { get; set; }

        public string Type { get; set; }

        public decimal? FinalValue { get; set; }
    }
    public class SaleBillDashboardDto
    {
        public bool? IsDone { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? is_refund { get; set; }
        public string TableId { get; set; }
        public string type { get; set; }
        public DateTime Date { get; set; }
    }
    public class SalesDashboardDto
    {
        public decimal TotalSales { get; set; }
        public decimal Cash { get; set; }
        public decimal Visa { get; set; }
        public decimal Agel { get; set; }
        public decimal Refunds { get; set; }
    }
    public class PurchaseDashboardDto
    {
        public decimal Purchases { get; set; }
        public decimal Agel { get; set; }
        public decimal Refunds { get; set; }
    }
    public class CurrentSessionDto
    {
        public string Id { get; set; }

        public decimal? PreBalance { get; set; }
    }
}
