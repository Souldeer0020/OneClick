using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneClickWebAndApi.Data.ReportsDTO
{
    public class SaleBillsDto
    {
        public int? TakeAwayCount { get; set; }
        public decimal? TakeAwayTotal { get; set; }
        public int? DeliveryCount { get; set; }
        public decimal? DeliveryService { get; set; }
        public decimal? DeliveryTotal { get; set; }
        public int? SalaCount { get; set; }
        public decimal? SalaTotal { get; set; }
        public int? SalesCount { get; set; }
        public int? SalesAgelCount { get; set; }
        public decimal? SaleFinalTotals { get; set; }
        public decimal? SalesTotalDiscounts { get; set; }
        public decimal? SalesTotalService { get; set; }
        public decimal? SalePaidTotals { get; set; }
        public decimal? SalePaidVisaTotals { get; set; }
        public decimal? SaleRestTotals { get; set; }
        public decimal? SaleTaxTotals { get; set; }
        public int? SalesRefundCount { get; set; }
        public decimal? SalesRefundFinalTotals { get; set; }
        public decimal? SalesRefundPaidTotals { get; set; }
        public decimal? SalesRefundRestTotals { get; set; }
        public decimal? SalesRefundTaxTotals { get; set; }
    }
}
