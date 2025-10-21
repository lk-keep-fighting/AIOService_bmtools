using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;

namespace AIOService.Web.Host.Startup
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .Build();
            var AppUrl = config["App:ServerRootAddress"];
            string[] urls = null;
            //未读取到，则默认127.0.0.1:5000
            if (string.IsNullOrEmpty(AppUrl)) urls = new string[] { "http://127.0.0.1:5000" };
            else
            {
                urls = AppUrl.Split(",");
            }
            var host = new WebHostBuilder()
                // .Configure(app => app.UseDeveloperExceptionPage())
                //.UseConfiguration(config)
                .UseKestrel(option =>
                {
                    option.Limits.KeepAliveTimeout = System.TimeSpan.FromMinutes(1);
                    option.Limits.RequestHeadersTimeout = System.TimeSpan.FromMinutes(1);
                })
                .UseContentRoot(Directory.GetCurrentDirectory())
                .UseIISIntegration()
                .UseStartup<Startup>()
                .UseUrls(urls)
                .Build();
            host.Run();
            // BuildWebHost(args).Run();
        }
    }
}
