namespace OneClickBusiness.VM
{
    public class DueVM
    {
        public int? No { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone { get; set; }
        public decimal? Debit { get; set; }
    }

    public class DueSummaryVM
    {
        public decimal TotalDebts { get; set; }
    }
}
