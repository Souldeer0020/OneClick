using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace OneClickWebAndApi.Handlers
{
    public class LanguageHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {

            var lang = request.Headers.AcceptLanguage.FirstOrDefault()?.Value;
          
            if (string.IsNullOrEmpty(lang))
            {
                var cookie = HttpContext.Current?.Request?.Cookies["lang"];
                if (cookie != null)
                    lang = cookie.Value;
            }

            CultureHelper.SetCulture(lang);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
