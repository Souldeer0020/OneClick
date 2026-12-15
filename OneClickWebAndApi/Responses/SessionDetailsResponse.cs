namespace OneClickWebAndApi.Responses
{
    public class SessionDetailsResponse
    {
        public string SessionId { get; set; }
        public decimal OpenBalance { get; set; }
        public decimal InMoney { get; set; }
        public decimal VisaInMoney { get; set; }
        public decimal OutMoney { get; set; }
        public decimal Balance { get; set; }

    }
}
