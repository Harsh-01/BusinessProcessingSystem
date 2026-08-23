using System;
using System.Diagnostics;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Http.SelfHost;
using Bps.Api.Presentation;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Bps.Api
{
    public static class Program
    {
        public static void Main()
        {
            var configuration = new HttpSelfHostConfiguration("http://localhost:5357/");
            ApiConfiguration.Register(configuration);

            using (var server = new HttpSelfHostServer(configuration))
            {
                try
                {
                    server.OpenAsync().Wait();
                }
                catch (AggregateException exception)
                {
                    var error = exception.GetBaseException();
                    Console.Error.WriteLine("Could not start the API listener: " + error.Message);
                    Console.Error.WriteLine("If Bps.Api is already running, open http://localhost:5357/swagger/ui/index instead. Otherwise verify that port 5357 is available, then press Enter to close.");
                    Console.ReadLine();
                    return;
                }
                Console.WriteLine("BPS API is running at http://localhost:5357");
                Console.WriteLine("Swagger UI: http://localhost:5357/swagger/ui/index");
                Process.Start(new ProcessStartInfo
                {
                    FileName = "http://localhost:5357/swagger/ui/index",
                    UseShellExecute = true
                });
                Console.WriteLine("Press Enter to stop.");
                Console.ReadLine();
            }
        }
    }
}
