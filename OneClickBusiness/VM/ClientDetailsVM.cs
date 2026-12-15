using System;
using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class ClientDetailsVM
    {
        public string ClientNo { get; set; }
        public string AddDate { get; set; }
        public string ClientName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public decimal OpenBalance { get; set; }

        public List<ClientPreviousSaleBillVM> Bills { get; set; } = new List<ClientPreviousSaleBillVM>();
    }
    public class ClientPreviousSaleBillVM
    {
        public string Id { get; set; }
        public int BillNo { get; set; }
        public int? CountPerSession { get; set; }

        public DateTime BillDate { get; set; }
        public string DateString { get; set; }
        public string BillTime { get; set; }

        public string ClientName { get; set; }

        public decimal Total { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal TotalAfterDiscount { get; set; }

        public decimal Service { get; set; }
        public decimal TotalAfterService { get; set; }

        public decimal VatPercent { get; set; }
        public decimal VatValue { get; set; }
        public decimal TotalAfterVat { get; set; }

        public decimal ChargingCost { get; set; }
        public decimal FinalValue { get; set; }

        public decimal? Paid { get; set; }
        public decimal? Rest { get; set; }

        public string CasherName { get; set; }
        public string CasherId { get; set; }

        public string DeliveryManName { get; set; }
        public string SalaCaptainName { get; set; }

        public string ClientPhone { get; set; }
        public string ClientId { get; set; }

        public string Type { get; set; }
        public string BillType { get; set; }
    }

}
