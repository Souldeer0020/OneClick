namespace OneClickWebAndApi.Models
{
    public class CurrentUserInfo
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string SysK { get; set; }
        public string SessionKey { get; set; }
        public string SessionId { get; set; }
        public int BranchId { get; set; }
        public int MachineId { get; set; }
        public int CompanyId { get; set; }
        public bool IsAdmin { get; set; }
        public string LoginType { get; set; }

    }
}