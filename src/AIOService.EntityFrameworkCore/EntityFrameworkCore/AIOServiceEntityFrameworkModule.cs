using Abp.EntityFrameworkCore.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.EntityFrameworkCore;
using AIOService.EntityFrameworkCore.Seed;

namespace AIOService.EntityFrameworkCore
{
    [DependsOn(
        typeof(AIOServiceCoreModule), 
        typeof(AbpZeroCoreEntityFrameworkCoreModule))]
    public class AIOServiceEntityFrameworkModule : AbpModule
    {
        /* Used it tests to skip dbcontext registration, in order to use in-memory database of EF Core */
        public bool SkipDbContextRegistration { get; set; }

        public bool SkipDbSeed { get; set; }

        public override void PreInitialize()
        {
            Configuration.MultiTenancy.IsEnabled = true;   //是否启用多租户？默认值：否  张   
            if (!SkipDbContextRegistration)
            {
                Configuration.Modules.AbpEfCore().AddDbContext<AIOServiceDbContext>(options =>
                {
                    if (options.ExistingConnection != null)
                    {
                        AIOServiceDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
                    }
                    else
                    {
                        AIOServiceDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);  // options.ConnectionString;
                    }
                });
            }
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(AIOServiceEntityFrameworkModule).GetAssembly());
        }

        public override void PostInitialize()
        {
            if (!SkipDbSeed)
            {
                SeedHelper.SeedHostDb(IocManager);
            }
        }
    }
}
