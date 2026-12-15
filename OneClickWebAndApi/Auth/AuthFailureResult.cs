using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Web.Http;

namespace OneClickWebAndApi.Auth
{
    public class AuthFailureResult : IHttpActionResult
    {
        public AuthFailureResult(string reasonPhrase, HttpRequestMessage request)
        {
            this.ReasonPhrase = reasonPhrase;
            this.Request = request;
        }


        public string ReasonPhrase { get; set; }

        public HttpRequestMessage Request { get; set; }


        private HttpResponseMessage Execute()
        {
            // Dim response As HttpResponseMessage = New HttpResponseMessage(HttpStatusCode.Unauthorized)
            // Return response
            return Request.CreateResponse(HttpStatusCode.Unauthorized, (new { Message = "Invalid Token" }));
        }

        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(this.Execute());
        }
    }
}
