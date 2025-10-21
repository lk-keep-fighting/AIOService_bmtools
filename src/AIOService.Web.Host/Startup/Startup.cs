using System;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Cors.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Castle.Facilities.Logging;
using Swashbuckle.AspNetCore.Swagger;
using Abp.AspNetCore;
using Abp.Castle.Logging.Log4Net;
using Abp.Extensions;
using AIOService.Authentication.JwtBearer;
using AIOService.Configuration;
using AIOService.Identity;

using Abp.AspNetCore.SignalR.Hubs;
using Microsoft.AspNetCore;
using System.IO;
using AIOService.Controllers;
using AIOService.Utilities;
using System.Collections.Generic;
using AIOService.IRepositories;
using System.Collections;
using System.Data.SqlClient;
using AIOService.Extensions;
using Microsoft.Extensions.FileProviders;

namespace AIOService.Web.Host.Startup
{
    public class Startup
    {
        private const string _defaultCorsPolicyName = "localhost";
        private readonly IConfigurationRoot _appConfiguration;
        public Startup(IHostingEnvironment env)
        {
            _appConfiguration = env.GetAppConfiguration();
            string connStr = (_appConfiguration["ConnectionStrings:Default"] ?? "");   //从config中获取SQL连接中的数据库名
            SQLScript sQLScript = new SQLScript(env.WebRootPath, connStr);
            sQLScript.SqlStartup();   //执行.sql数据库脚本文件
        }

        public IServiceProvider ConfigureServices(IServiceCollection services)
        {
            // MVC
            services.AddMvc(
                options => options.Filters.Add(new CorsAuthorizationFilterFactory(_defaultCorsPolicyName))
            );

            IdentityRegistrar.Register(services);
            AuthConfigurer.Configure(services, _appConfiguration);

            //services.AddSignalR();

            // Configure CORS for angular2 UI
            services.AddCors(
                options => options.AddPolicy(
                    _defaultCorsPolicyName,
                    builder => builder
                        .WithOrigins(
                            // App:CorsOrigins in appsettings.json can contain more than one address separated by comma.
                            _appConfiguration["App:CorsOrigins"]
                                .Split(",", StringSplitOptions.RemoveEmptyEntries)
                                .Select(o => o.RemovePostFix("/"))
                                .ToArray()
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials()

                )
            );

            // Swagger - Enable this line and the related lines in Configure method to enable swagger UI
            var path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "AIOService.Application.xml");
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Info { Title = "AIOService API", Version = "v1" });
                options.DocInclusionPredicate((docName, description) => true);
                options.CustomSchemaIds(type => type.FullName); // 解决相同类名会报错的问题
                // options.OperationFilter<SecurityRequirementsOperationFilter>();
                // options.ResolveConflictingActions(i => i.First());
                options.IgnoreObsoleteActions();
                options.IncludeXmlComments(path, true);
                // options.TagActionsBy(i => i.RelativePath);
                // options.OrderActionsBy(o => o.RelativePath);
                // // Define the BearerAuth scheme that's in use
                options.AddSecurityDefinition("bearerAuth", new ApiKeyScheme()
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = "header",
                    Type = "apiKey"
                });

            });


            // Configure Abp and Dependency Injection
            return services.AddAbp<AIOServiceWebHostModule>(
                // Configure Log4Net logging
                options => options.IocManager.IocContainer.AddFacility<LoggingFacility>(
                    f => f.UseAbpLog4Net().WithConfig("log4net.config")
                )
            );
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            app.UseAbp(options => { options.UseAbpRequestLocalization = false; }); // Initializes ABP framework.

            app.UseCors(_defaultCorsPolicyName); // Enable CORS!

            app.UseDefaultFiles();
            app.UseStaticFiles();
            var _fileSavePath = _appConfiguration["File:SavePath"];//文件保存路径
            var _fullPath = Directory.GetCurrentDirectory() + "/" + _fileSavePath;//完整路径目录
            if (Directory.Exists(_fullPath) == false)
            {
                Directory.CreateDirectory(_fullPath);
            }
            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(_fullPath),
                RequestPath = "/" + _fileSavePath//文件请求路径
            });


            app.UseAuthentication();

            app.UseAbpRequestLocalization();

            //app.UseSignalR(routes =>
            //{
            //    routes.MapHub<AbpCommonHub>("/signalr");
            //});


            //添加http body 加密
            //app.UseHttpContextMiddleware();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "defaultWithArea",
                    template: "{area}/{controller=Home}/{action=Index}/{id?}");

                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });

            // Enable middleware to serve generated Swagger as a JSON endpoint
            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "AIOService API V1");
                // options.ShowExtensions();
            });
        }
    }
}
