namespace OneClickBusiness.VM
{
    public class CaptainAccountsVM
    {
        public int? Count { get; set; }
        public string TableNumber { get; set; }
        public string Date { get; set; }
        public string BillTime { get; set; }
        public decimal? FinalValue { get; set; }
        public decimal? Service { get; set; }
        public decimal? CashPaid { get; set; }
        public decimal? VisaPaid { get; set; }
        public string BranchName { get; set; }
    }

    public class CaptainAccountSummaryVM
    {
        public string BillTotal { get; set; }
        public string ServiceValue { get; set; }

    }
}
