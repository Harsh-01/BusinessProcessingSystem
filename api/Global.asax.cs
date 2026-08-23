using System.Web.Http;
using Bps.Api.Presentation;

namespace Bps.Api
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(ApiConfiguration.Register);
        }
    }
}
