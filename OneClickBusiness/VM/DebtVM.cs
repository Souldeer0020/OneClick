namespace OneClickBusiness.VM
{
    public class DebtVM
    {
        public int No { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public decimal? Credit { get; set; }
    }

    public class DebtSummaryVM
    {
        public decimal TotalDebts { get; set; }
    }
}