namespace OneClickBusiness.VM
{
    public class UserPermissionsVM
    {
        public int Id { get; set; }
        public int No { get; set; }
        public string PermissionName { get; set; }
        public string UserName { get; set; }
        public bool HasPermission { get; set; }
        public int GroupId { get; set; }
        public string PermissionGroupName { get; set; }
    }
}
