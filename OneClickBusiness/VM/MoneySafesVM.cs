using System;

namespace OneClickBusiness.VM
{
    public class MoneySafesVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string BranchName { get; set; }
        public string Name { get; set; }
        public bool IsDefault { get; set; }
        public bool IsVisa { get; set; }
        public bool IsVisible { get; set; }
        public decimal? OpenBalance { get; set; }
        public int BranchId { get; set; }
    }

    public class SafeAccountVM
    {
        public string Id { get; set; }
        public DateTime Date { get; set; }
        public string OperationNo { get; set; }
        public string Statement { get; set; }
        public decimal depitor { get; set; }
        public decimal creditor { get; set; }
        public decimal balance { get; set; }
    }

    public class SafeStatementSummaryVM
    {
        public decimal OpeningBalance { get; set; }
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        public decimal FinalBalance { get; set; }
    }

    public class SafeBalanceDTO
    {
        public string SafeId { get; set; }
        public string SafeName { get; set; }
        public decimal TotalMoneyIn { get; set; }
        public decimal TotalMoneyOut { get; set; }
        public decimal Balance { get; set; }
    }
}
