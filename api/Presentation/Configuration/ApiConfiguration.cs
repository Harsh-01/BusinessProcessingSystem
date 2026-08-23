using System.Web.Http;
using System.Web.Http.Cors;
using Bps.Api.Presentation.Configuration;
using Newtonsoft.Json.Serialization;

namespace Bps.Api.Presentation
{
    public static class ApiConfiguration
    {
        public static void Register(HttpConfiguration config)
        {
            config.DependencyResolver = new ApiDependencyResolver();
            config.EnableCors(new EnableCorsAttribute("http://localhost:4200", "*", "*"));
            config.MapHttpAttributeRoutes();
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            config.Formatters.JsonFormatter.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
            SwaggerConfig.Register(config);
        }
    }
}
