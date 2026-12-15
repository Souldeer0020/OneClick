using System;

namespace OneClickBusiness.VM
{
    public class MoneySafesTrxsVM
    {
        public string Id { get; set; }
        public int No { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string MachineName { get; set; }
        public string SafeId{ get; set; }
        public string SafeName { get; set; }
        public string SecondarySafeId{ get; set; }
        public string ConstraintId { get; set; }
        public string ConstraintName { get; set; }
        public string ConstraintNameEn { get; set; }
        public decimal? MoneyIn { get; set; }
        public decimal? MoneyOut { get; set; }
        public string Session { get; set; }
        public string Notes { get; set; }
        public string SafeNotes { get; set; }
    }
}
