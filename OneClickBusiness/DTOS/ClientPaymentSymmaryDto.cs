namespace OneClickBusiness.DTOS
{
    class ClientPaymentSymmaryDto
    {
        public int? PaidCount { get; set; }
        public decimal? ClientpaidTotal { get; set; }
        public int? ReciveCount { get; set; }
        public decimal? ClientRecieveTotal { get; set; }
    }
}
