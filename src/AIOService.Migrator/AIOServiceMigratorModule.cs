using Microsoft.Extensions.Configuration;
using Castle.MicroKernel.Registration;
using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using AIOService.Configuration;
using AIOService.EntityFrameworkCore;
using AIOService.Migrator.DependencyInjection;

namespace AIOService.Migrator
{
    [DependsOn(typeof(AIOServiceEntityFrameworkModule))]
    public class AIOServiceMigratorModule : AbpModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public AIOServiceMigratorModule(AIOServiceEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

            _appConfiguration = AppConfigurations.Get(
                typeof(AIOServiceMigratorModule).GetAssembly().GetDirectoryPathOrNull()
            );
        }

        public override void PreInitialize()
        {
            Configuration.MultiTenancy.IsEnabled = true;
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
                AIOServiceConsts.ConnectionStringName
            );

            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
            Configuration.ReplaceService(
                typeof(IEventBus), 
                () => IocManager.IocContainer.Register(
                    Component.For<IEventBus>().Instance(NullEventBus.Instance)
                )
            );
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(AIOServiceMigratorModule).GetAssembly());
            ServiceCollectionRegistrar.Register(IocManager);
        }
    }
}
