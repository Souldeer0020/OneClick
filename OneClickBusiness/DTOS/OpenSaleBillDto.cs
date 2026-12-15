using System;

namespace OneClickBusiness.DTOS
{
    public class OpenSaleBillDto
    {
        public string Id { get; set; }

        public int BillNumber { get; set; }
        public int? SessionBillNumber { get; set; }
        public string SessionId { get; set; }

        public string BillDate { get; set; }
        public string BillTime { get; set; }

        public int OrderType { get; set; }

        public decimal FinalValue { get; set; }
        public decimal PaidAmount { get; set; }

        public decimal CashPaid { get; set; }
        public decimal VisaPaid { get; set; }
        public decimal RemainingAmount { get; set; }

        public string CaptainName { get; set; }

        public string TableNumber { get; set; }
        public string TableCategoryName { get; set; }
        public string TableDisplayName { get; set; }

        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }

        public string UserName { get; set; }

        public int MinutesElapsed { get; set; }
        public int HoursElapsed { get; set; }

        public DateTime StartTime { get; set; }

        public bool? Printed { get; set; }
    }


}
