using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using AIOService.Configuration;

namespace AIOService.Web.Host.Startup
{
    [DependsOn(
       typeof(AIOServiceWebCoreModule))]
    public class AIOServiceWebHostModule: AbpModule
    {
        private readonly IHostingEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public AIOServiceWebHostModule(IHostingEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(AIOServiceWebHostModule).GetAssembly());
        }
    }
}
