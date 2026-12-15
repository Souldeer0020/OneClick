using OneClickWebAndApi.Models;
using System.Security.Claims;

namespace Extension
{
    public static class ClaimsPrincipalExtensions
    {
        public static CurrentUserInfo GetCurrentUser(this ClaimsPrincipal user)
        {
            if (user == null)
                return null;

            return new CurrentUserInfo
            {
                UserId = user.FindFirst("UserId")?.Value,
                UserName = user?.FindFirst("userFullName")?.Value,
                SysK = user.FindFirst("SysK")?.Value,
                SessionKey = user.FindFirst("SessionK")?.Value,
                SessionId = user.FindFirst("SessionId")?.Value,
                BranchId = int.TryParse(user.FindFirst("BranchId")?.Value, out var branchId) ? branchId : 0,
                MachineId = int.TryParse(user.FindFirst("MachineId")?.Value, out var machineId) ? machineId : 0,
                CompanyId = int.TryParse(user.FindFirst("CompanyId")?.Value, out var companyId) ? companyId : 0,
                IsAdmin = bool.TryParse(user.FindFirst("IsAdmin")?.Value, out var isAdmin) && isAdmin,
                LoginType = user.FindFirst("LoginType")?.Value,

            };
        }

    }
}
