using System;
using System.Security.Principal;


public class CustomPrincipal : IPrincipal
{
    public IIdentity Identity { get; private set; }
    public CustomPrincipal(IIdentity identity)
    {
        Identity = identity;
    }
    public bool IsInRole(string role)
    {
        return false;
    }
    public string UserId { get; set; }
    public string Username { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; }
    public string SK { get; set; }
    public int BranchId { get; set; }
    public int MachineId { get; set; }
    public bool IsAdmin { get; set; }
    public string SessionKey { get; set; }

    public int[] Permissions { get; set; }
}
