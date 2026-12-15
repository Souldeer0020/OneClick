using System;

namespace OneClickBusiness.VM
{
    public class ClientAccountSummaryVM
    {
        public int No { get; set; }
        public DateTime Date { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }
        public string Notes { get; set; }
        public string Depitor { get; set; }
        public string Creditor { get; set; }
        public string Balance { get; set; }
    }
    public class ClientStatementsSummary
    {

        public decimal TotalSales { get; set; }
        public decimal TotalRefundedSales { get; set; }
        public decimal? NetSales { get; set; }
        public decimal Balance { get; set; }
        public decimal Creditor { get; set; }
        public decimal Depitor { get; set; }
    }
    public class ClientStatementsDetailed
    {

        public decimal? TotalSales { get; set; }
        public decimal? TotalRefundedSales { get; set; }
        public decimal? NetSales { get; set; }
        public decimal TotalDepitor { get; set; }
        public decimal TotalCreditor { get; set; }
        public decimal TotalBalance { get; set; }
        public string CompanyName { get; set; }
        public int? ClientNo { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public string ClientAddress { get; set; }
    }

}
