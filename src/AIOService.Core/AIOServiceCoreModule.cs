using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Timing;
using Abp.Zero;
using Abp.Zero.Configuration;
using AIOService.Authorization;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using AIOService.BusinessModelStore.BusinessModels;
using AIOService.Configuration;
using AIOService.Core.FormEngine;
using AIOService.Core.FormEngine;
using AIOService.Localization;
using AIOService.MultiTenancy;
using AIOService.Timing;

namespace AIOService
{
    [DependsOn(typeof(AbpZeroCoreModule))]
    public class AIOServiceCoreModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.MultiTenancy.IsEnabled = true;
            Configuration.Auditing.IsEnabledForAnonymousUsers = true;

            // Declare entity types
            Configuration.Modules.Zero().EntityTypes.Tenant = typeof(Tenant);
            Configuration.Modules.Zero().EntityTypes.Role = typeof(Role);
            Configuration.Modules.Zero().EntityTypes.User = typeof(User);

            AIOServiceLocalizationConfigurer.Configure(Configuration.Localization);

            // Enable this line to create a multi-tenant application.
            Configuration.MultiTenancy.IsEnabled = AIOServiceConsts.MultiTenancyEnabled;

            // Configure roles
            AppRoleConfig.Configure(Configuration.Modules.Zero().RoleManagement);

            Configuration.Settings.Providers.Add<AppSettingProvider>();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(AIOServiceCoreModule).GetAssembly());
            IocManager.Register(typeof(DataFilter));
            IocManager.Register(typeof(DataCrud));
            IocManager.Register(typeof(FormCrud));
            IocManager.Register(typeof(SqlBuilder));
            IocManager.Register(typeof(FormMgr));
            IocManager.Register(typeof(FormAuthManager));
            IocManager.Register(typeof(AppAuthManager));
            IocManager.Register(typeof(WorkflowBuilder));
            IocManager.Register(typeof(QueryBuilder));
            IocManager.Register(typeof(InsertBuilder));
            IocManager.Register(typeof(FieldValueMgr));
        }

        public override void PostInitialize()
        {
            IocManager.Resolve<AppTimes>().StartupTime = Clock.Now;
        }
    }
}
