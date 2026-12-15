using OneClickBusiness.SearchModel;
using OneClickWebAndApi.Auth;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Filters;

namespace OneClickWebAndApi.Auth
{
    public class JwtAuthentication : Attribute, IAuthenticationFilter
    {
        public string Realm { get; set; }
        public bool AllowMultiple
        {
            get
            {
                return false;
            }
        }

        private static bool ValidateToken(string token, out string systemDate, out string userId, out string userFullName,out string companyId, out string machineId, out string sysK, out string sessionKey, out string sessionId, out string isAdmin, out string branchId, out string loginType)
        {
            systemDate = null;
            userId = null;
            userFullName = null;
            companyId = null;
            machineId = null;
            sysK = null;
            sessionKey = null;
            sessionId = null;
            isAdmin = null;
            branchId = null;
            loginType = null;

            var simplePrinciple = JwtAuthManager.GetPrincipal(token);
            if (simplePrinciple == null)
                return false;
            var identity = simplePrinciple.Identity as ClaimsIdentity;
            if (identity == null)
                return false;
            if (!identity.IsAuthenticated)
                return false;
            var systemDateClaim = identity.FindFirst("SystemDate");
            var userIdClaim = identity.FindFirst("UserId");
            var userFullNameClaim = identity.FindFirst("UserFullName");
            var companyIdCliam = identity.FindFirst("CompanyId");
            var machineIdCliam = identity.FindFirst("MachineId");
            var sysKCliam = identity.FindFirst("SysK");
            var sessionKCliam = identity.FindFirst("SessionK");
            var sessionIdKCliam = identity.FindFirst("SessionId");
            var isAdminCliam = identity.FindFirst("IsAdmin");
            var branchIdCliam = identity.FindFirst("BranchId");
            var loginTypeCliam = identity.FindFirst("LoginType");

            systemDate = systemDateClaim?.Value;
            userId = userIdClaim?.Value;
            userFullName = userFullNameClaim?.Value;
            companyId = companyIdCliam?.Value;
            machineId = machineIdCliam?.Value;
            sysK = sysKCliam?.Value;
            sessionKey = sessionKCliam?.Value;
            sessionId = sessionIdKCliam?.Value;
            isAdmin = isAdminCliam?.Value;
            branchId = branchIdCliam?.Value;
            loginType = loginTypeCliam?.Value;

            if (string.IsNullOrEmpty(userId))
                return false;
            return true;
        }

    

        protected Task<IPrincipal> AuthJwtToken(string token)
        {
            string systemDate;
            string userId;
            string userFullName;
            string companyId;
            string machineId;
            string sysK;
            string sessionK;
            string sessionId;
            string isAdmin;
            string branchId;
            string loginType;

            if (ValidateToken(token,  out systemDate, out userId, out userFullName,out companyId, out machineId, out sysK, out sessionK, out sessionId, out isAdmin,out branchId, out loginType))
            {
                var claims = new List<Claim>()
                {
                    new Claim("UserId", userId),
                    new Claim("SystemDate", systemDate),
                    new Claim("UserFullName", userFullName),
                    new Claim("CompanyId", companyId),
                    new Claim("MachineId", machineId),
                    new Claim("SysK", sysK),
                    new Claim("SessionK", sessionK),
                    new Claim("SessionId", sessionId),
                    new Claim("IsAdmin", isAdmin),
                    new Claim("BranchId", branchId),
                    new Claim("LoginType", loginType),

                };
                var identity = new ClaimsIdentity(claims, "Jwt");
                IPrincipal user = new ClaimsPrincipal(identity);
                return Task.FromResult(user);
            }

            return Task.FromResult<IPrincipal>(null);
        }

        private void Challenge(HttpAuthenticationChallengeContext context)
        {
            string parameter = null;
            if (!string.IsNullOrEmpty(Realm))
                parameter = "realm=\"" + Realm + "\"";
            context.ChallengeWith("Bearer", parameter);
        }

        public async Task AuthenticateAsync(HttpAuthenticationContext context, CancellationToken cancellationToken)
        {
            var request = context.Request;
            var authorization = request.Headers.Authorization;

            if (authorization == null || authorization.Scheme != "Bearer" || string.IsNullOrEmpty(authorization.Parameter))
            {
                context.ErrorResult = new AuthFailureResult("JWT Token is Missing", request);
                return;
            }

            var token = authorization.Parameter;
            var principal = await AuthJwtToken(token);

            if (principal == null)
                context.ErrorResult = new AuthFailureResult("Invalid JWT Token", request);
            else
                context.Principal = principal;

            context.Principal = principal;
            Thread.CurrentPrincipal = principal;

            if (HttpContext.Current != null)
                HttpContext.Current.User = principal;
        }

        public Task ChallengeAsync(HttpAuthenticationChallengeContext context, CancellationToken cancellationToken)
        {
            Challenge(context);
            return Task.FromResult(0);
        }
    }

}
