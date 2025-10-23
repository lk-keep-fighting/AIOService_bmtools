using System;
using Microsoft.Extensions.Configuration;
using AspNetCoreHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;
using WebHostEnvironment = Microsoft.AspNetCore.Hosting.IWebHostEnvironment;

namespace AIOService.Configuration
{
    public static class HostingEnvironmentExtensions
    {
        public static IConfigurationRoot GetAppConfiguration(this AspNetCoreHostingEnvironment env)
        {
            return AppConfigurations.Get(env.ContentRootPath, env.EnvironmentName, IsDevelopment(env.EnvironmentName));
        }

        public static IConfigurationRoot GetAppConfiguration(this WebHostEnvironment env)
        {
            return AppConfigurations.Get(env.ContentRootPath, env.EnvironmentName, IsDevelopment(env.EnvironmentName));
        }

        private static bool IsDevelopment(string environmentName)
        {
            return string.Equals(environmentName, "Development", StringComparison.OrdinalIgnoreCase);
        }
    }
}
