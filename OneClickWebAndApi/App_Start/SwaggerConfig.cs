using System.Web.Http;
using WebActivatorEx;
using OneClickWebAndApi;
using Swashbuckle.Application;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace OneClickWebAndApi
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                {
                    c.SingleApiVersion("v1", "OneClickWebAndApi");

                    // --- Add Bearer Token Support ---
                    c.ApiKey("Bearer")
                        .Description("JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"")
                        .Name("Authorization")
                        .In("header");
                })
                .EnableSwaggerUi(c =>
                {
                    // Optionally, you can force Swagger UI to automatically add the "Bearer " prefix
                    c.EnableApiKeySupport("Authorization", "header");

                });
        }
    }
}
