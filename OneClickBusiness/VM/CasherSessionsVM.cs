using System;

namespace OneClickBusiness.VM
{
    public class CasherSessionsVM
    {
        public string CasherSessionId { get; set; }
        public Nullable<int> No { get; set; }
        public string DayInWeek { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string SessionStartTime { get; set; }
        public string SessionEndTime { get; set; }
        public string UserName { get; set; }
        public decimal? PreBalance { get; set; }
        public decimal? FinalBalance { get; set; }
        public decimal? CasherFinalValue { get; set; }
        public decimal? Difference { get; set; }
    }
}
