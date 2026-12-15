
namespace OneClickBusiness.VM
{
    public class UserVM
    {
        public string Id { get; set; }
        public int? No { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool Authourized { get; set; }
        public bool IsAdmin { get; set; }
        public string BranchName { get; set; }
        public int? BranchId { get; set; }
        public string Password { get; set; }
    }

}
