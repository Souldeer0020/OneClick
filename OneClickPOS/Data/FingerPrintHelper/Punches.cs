using System;

namespace OneClickPOS.FingerPrintHelper
{
    [Serializable]
    public class Punches 
    {
        public virtual int id { get; set; }
        public virtual string pin { get; set; }
        public virtual DateTime punch_time { get; set; }
        public virtual int workcode { get; set; }
        public virtual int workstate { get; set; }
        public virtual string verifycode { get; set; }
        public virtual string operators { get; set; }
        public virtual string operator_reason { get; set; }
        public virtual DateTime? operator_time { get; set; }
        public virtual int IsSelect { get; set; }
        public virtual string punch_type { get; set; }
        public virtual int iuser1 { get; set; }
        public virtual int iuser2 { get; set; }
        public virtual long middleware_id { get; set; }
        public virtual string attendance_event { get; set; }
        public virtual int login_combination { get; set; }
        public virtual int status { get; set; }
        public virtual string annotation { get; set; }
        public virtual int processed { get; set; }
    }
}
