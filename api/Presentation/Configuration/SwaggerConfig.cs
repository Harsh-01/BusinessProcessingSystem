using System.Web.Http;
using Swashbuckle.Application;

namespace Bps.Api.Presentation.Configuration
{
    public static class SwaggerConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config
                .EnableSwagger(c => c.SingleApiVersion("v1", "Business Processing System API"))
                .EnableSwaggerUi();
        }
    }
}
