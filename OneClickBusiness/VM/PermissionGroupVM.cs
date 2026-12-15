using System.Collections.Generic;

namespace OneClickBusiness.VM
{
    public class PermissionGroupVM
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public List<PermissionItemVM> Permissions { get; set; }
    }
    public class PermissionItemVM
    {
        public int Id { get; set; }
        public int No { get; set; }
        public string PermissionName { get; set; }
        public bool HasPermission { get; set; }
    }
}
