using System;

namespace OneClickBusiness.DTOS
{
    public class MoneySafesTrxsDto
    {
        public string BoxSessionId { get; set; }
        public int BoxId { get; set; }
        public string MoneySafeOperationId { get; set; }
        public decimal Money{ get; set; }
        public DateTime Date { get; set; }
        public string SafeId { get; set; }
        public string SecondarySafeId { get; set; }
        public string Notes { get; set; }
    }

    public class MoneySafesTrxsBillDto
    {
        public DateTime Date { get; set; }
        public decimal? MoneyIn { get; set; }
        public decimal? MoneyOut { get; set; }
        public string ConstraintId { get; set; }
        public string SafeId { get; set; }
        public int? CasherMachineId { get; set; }
        public string SessionId { get; set; }
        public string BillId { get; set; }
        public string ExpencesId { get; set; }
        public string EPaymentTrxId { get; set; }
        public string ClientPaymentId { get; set; }
        public string BoxInOutId { get; set; }
        public string InstallmentPaymentId { get; set; }
        public string UserId { get; set; }
        public string Notes { get; set; }
        public string SafeNotes { get; set; }
    }
}
