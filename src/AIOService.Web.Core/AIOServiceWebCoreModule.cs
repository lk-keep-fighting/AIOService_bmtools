using System;
using System.Reflection;
using System.Text;
using Abp.AspNetCore;
using Abp.AspNetCore.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.Configuration;
using AIOService.Authentication.JwtBearer;
using AIOService.Configuration;
using AIOService.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Abp.Configuration.Startup;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

#if FEATURE_SIGNALR
using Abp.Web.SignalR;
#endif

namespace AIOService
{
    [DependsOn(
         typeof(AIOServiceApplicationModule),
         typeof(AIOServiceEntityFrameworkModule),
         typeof(AbpAspNetCoreModule)
#if FEATURE_SIGNALR 
        ,typeof(AbpWebSignalRModule)
#endif
     )]
    public class AIOServiceWebCoreModule : AbpModule
    {
        private readonly IHostingEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public AIOServiceWebCoreModule(IHostingEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void PreInitialize()
        {
            Configuration.MultiTenancy.IsEnabled = true;
            AIOServiceConsts.ConnectionString =
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
                AIOServiceConsts.ConnectionStringName
            );

            //Use database for language management
            Configuration.Modules.Zero().LanguageManagement.EnableDbLocalization();

            Configuration.Modules.AbpAspNetCore()
                 .CreateControllersForAppServices(
                     typeof(AIOServiceApplicationModule).GetAssembly()
                 );

            ConfigureTokenAuth();
            Configuration.Modules.AbpWebCommon().SendAllExceptionsToClients = true;
            //Configuration.Modules.AbpWebCommon().MultiTenancy.DomainFormat = "{0}.aio315.com";
        }

        private void ConfigureTokenAuth()
        {
            IocManager.Register<TokenAuthConfiguration>();
            var tokenAuthConfig = IocManager.Resolve<TokenAuthConfiguration>();

            tokenAuthConfig.SecurityKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_appConfiguration["Authentication:JwtBearer:SecurityKey"]));
            tokenAuthConfig.Issuer = _appConfiguration["Authentication:JwtBearer:Issuer"];
            tokenAuthConfig.Audience = _appConfiguration["Authentication:JwtBearer:Audience"];
            tokenAuthConfig.SigningCredentials = new SigningCredentials(tokenAuthConfig.SecurityKey, SecurityAlgorithms.HmacSha256);
            tokenAuthConfig.Expiration = TimeSpan.FromDays(1);
            var nbf_offset = _appConfiguration["Authentication:JwtBearer:NotBefore_offset"];
            tokenAuthConfig.NotBefore_offset = TimeSpan.FromMilliseconds(nbf_offset == null ? 0 : double.Parse(nbf_offset));


            JToken appendDataMapJson = JToken.Parse(_appConfiguration["Authentication:JwtBearer:AppendDataMap"]);
            var childrenTokens = appendDataMapJson.Children();
            foreach (JProperty item in childrenTokens)
            {
                tokenAuthConfig.AppendDataMap.Add(item.Name, item.Value.ToString());
            }
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(AIOServiceWebCoreModule).GetAssembly());
        }
    }
}
