using System.Net.Http;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace OneClickWebAndApi.Auth
{
    public class JwtDelegatingHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var auth = request.Headers.Authorization;

            if (auth != null && auth.Scheme == "Bearer")
            {
                var principal = ValidateToken(auth.Parameter);
                if (principal != null)
                {
                    Thread.CurrentPrincipal = principal;
                    if (HttpContext.Current != null)
                        HttpContext.Current.User = principal;
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }

        private ClaimsPrincipal ValidateToken(string token)
        {
            var simplePrincipal = JwtAuthManager.GetPrincipal(token);
            if (simplePrincipal == null) return null;

            var identity = simplePrincipal.Identity as ClaimsIdentity;
            if (identity == null || !identity.IsAuthenticated)
                return null;

            return new ClaimsPrincipal(identity);
        }
    }

}
