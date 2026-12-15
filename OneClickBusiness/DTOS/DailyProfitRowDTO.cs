using System;
using System.Collections.Generic;

namespace OneClickBusiness.DTOs
{
    public class DailyProfitRowDTO
    {
        public DateTime Date { get; set; }
        public string DayDate { get; set; } // بصيغة yyyy/MM/dd للعرض
        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal GrossProfit { get; set; } // مجمل الربح
        public decimal Salaries { get; set; }
        public decimal Expenses { get; set; }
        public decimal NetProfit { get; set; }   // صافي الربح
    }

    public class DailyProfitReportDTO
    {
        public List<DailyProfitRowDTO> Rows { get; set; } = new List<DailyProfitRowDTO>();
        public decimal TotalSales { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalGrossProfit { get; set; }
        public decimal TotalSalaries { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal TotalNetProfit { get; set; }
        public int CostMethod { get; set; } // 1 = WAC, 2 = FIFO, 3 = LIFO
    }
}