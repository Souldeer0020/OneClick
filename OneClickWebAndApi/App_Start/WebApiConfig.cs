using Newtonsoft.Json.Serialization;
using OneClickWebAndApi.Auth;
using System.Web.Http;
using OneClickWebAndApi.Handlers;
using System.Web.Http.ExceptionHandling;

namespace OneClickWebAndApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {        // ✅ JSON settings (camelCase)
            var jsonFormatter = config.Formatters.JsonFormatter;
            jsonFormatter.SerializerSettings.ContractResolver =
                new CamelCasePropertyNamesContractResolver();

            //jsonFormatter.SerializerSettings.NullValueHandling =   
            //    NullValueHandling.Ignore; /// ماترجعش في الريسبونس  null عشان اي حاجه 

            config.MessageHandlers.Add(new JwtDelegatingHandler()); // DI عشان يتحقق من ال التوكن قبل ال  

            config.MessageHandlers.Add(new LanguageHandler());  // localization

            // Web API configuration and services
            config.Services.Replace(typeof(IExceptionHandler), new GlobalExceptionHandler());

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }
    }
}
