using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace OneClickWebAndApi.Auth
{
    public class JwtAuthManager
    {
        public const string SecretKey = "JIOBLi6eVjBpvGtWBgJzjWd2QH0sOn5tI8rIFXSHKijXWEt/3J2jFYL79DQ1vKu+EtTYgYkwTluFRDdtF41yAQ==";

        public static string GenerateJWTToken(string systemDate, string userId, int? companyId, int? machineId, string userFullName, string sysK, string sessionId, bool? isAdmin, int? branchId, int expire_in_Minutes = 30, string sessionK = "", string loginType = "")
        {
            var symmetric_Key = Convert.FromBase64String(SecretKey);
            var token_Handler = new JwtSecurityTokenHandler();
            var now = DateTime.Now;
            var securitytokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[] {
                    new Claim("UserId", userId.ToString()),
                    new Claim("CompanyId", companyId.ToString()),
                    new Claim("MachineId", machineId.ToString()),
                    new Claim("SystemDate", systemDate),
                    new Claim("UserFullName", userFullName),
                    new Claim("IsAdmin", isAdmin.ToString()??"false"),
                    new Claim("SysK", sysK),
                    new Claim("SessionK", sessionK),
                    new Claim("SessionId", sessionId??""),
                    new Claim("BranchId", branchId.ToString()),
                    new Claim("LoginType", loginType),

                }),
                Expires = now.AddMinutes(Convert.ToInt32(expire_in_Minutes)),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetric_Key), SecurityAlgorithms.HmacSha256Signature)
            };
            var sToken = token_Handler.CreateToken(securitytokenDescriptor);
            var token = token_Handler.WriteToken(sToken);
            return token;
        }

        public static ClaimsPrincipal GetPrincipal(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;
                if (jwtToken == null)
                    return null;
                var symmetricKey = Convert.FromBase64String(SecretKey);
                var validationParameters = new TokenValidationParameters()
                {
                    RequireExpirationTime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(symmetricKey)
                };
                SecurityToken securityToken;
                var principal = tokenHandler.ValidateToken(token, validationParameters, out securityToken);
                return principal;
            }
            catch
            {
                return null;
            }
        }
    }
}
