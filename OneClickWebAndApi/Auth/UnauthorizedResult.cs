using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace OneClickWebAndApi.Auth
{
    public partial class UnJwtAuthenticationdResult : IHttpActionResult
    {

        public UnJwtAuthenticationdResult(AuthenticationHeaderValue authHeaderValue, IHttpActionResult innerResult) : base()
        {
            AuthHeaderValue = authHeaderValue;
            InnerResult = innerResult;
        }

        public AuthenticationHeaderValue AuthHeaderValue { get; set; }

        public IHttpActionResult InnerResult { get; set; }

    

        public async Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await InnerResult.ExecuteAsync(cancellationToken);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                if (response.Headers.WwwAuthenticate.All(h => (h.Scheme ?? "") != (AuthHeaderValue.Scheme ?? "")))
                {
                    response.Headers.WwwAuthenticate.Add(AuthHeaderValue);
                }

            }

            return response;
        }
    }
}