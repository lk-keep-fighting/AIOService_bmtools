using Microsoft.AspNetCore.Identity;
using Abp.Authorization.Users;
using Abp.Configuration;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Zero.Configuration;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using AIOService.MultiTenancy;
using System.Threading.Tasks;
using Abp.Authorization;
using System.Linq;
using System.Collections.Generic;
using Abp.UI;
//using Abp.Authorization;

namespace AIOService.Authorization
{
    public class LogInManager : AbpLogInManager<Tenant, Role, User>
    {
        public LogInManager(
            UserManager userManager,
            IMultiTenancyConfig multiTenancyConfig,
            IRepository<Tenant> tenantRepository,
            IUnitOfWorkManager unitOfWorkManager,
            ISettingManager settingManager,
            IRepository<UserLoginAttempt, long> userLoginAttemptRepository,
            IUserManagementConfig userManagementConfig,
            IIocResolver iocResolver,
            IPasswordHasher<User> passwordHasher,
            RoleManager roleManager,
            UserClaimsPrincipalFactory claimsPrincipalFactory)
            : base(
                  userManager,
                  multiTenancyConfig,
                  tenantRepository,
                  unitOfWorkManager,
                  settingManager,
                  userLoginAttemptRepository,
                  userManagementConfig,
                  iocResolver,
                  passwordHasher,
                  roleManager,
                  claimsPrincipalFactory)
        {
        }
        [UnitOfWork]
        public async Task<AbpLoginResult<Tenant, User>> LoginByWebTokenAsync(string webUserId, string tenancyName = null, bool shouldLockout = true)
        {
            AbpLoginResult<Tenant, User> result;
            //Get and check tenant
            Tenant tenant = null;
            using (UnitOfWorkManager.Current.SetTenantId(null))
            {
                if (!MultiTenancyConfig.IsEnabled)
                {
                    tenant = await GetDefaultTenantAsync();
                }
                else if (!string.IsNullOrWhiteSpace(tenancyName))
                {
                    tenant = await TenantRepository.FirstOrDefaultAsync(t => t.TenancyName == tenancyName);
                    if (tenant == null)
                    {
                        result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.InvalidTenancyName);
                    }

                    if (!tenant.IsActive)
                    {
                        result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.TenantIsNotActive, tenant);
                    }
                }
            }

            var tenantId = tenant == null ? (int?)null : tenant.Id;
            using (UnitOfWorkManager.Current.SetTenantId(tenantId))
            {
                await UserManager.InitializeOptionsAsync(tenantId);

                var user = UserManager.Users.FirstOrDefault(u => u.TenantId == tenantId && u.WebUserId == webUserId);
                if (user == null)
                {
                    user = new User();
                    user.Name = webUserId;
                    user.Surname = webUserId;
                    //user = await source.Object.CreateUserAsync(webUserId, tenant);
                    user.EmailAddress = webUserId;
                    user.UserName = webUserId;
                    user.TenantId = tenantId;
                    user.WebUserId = webUserId;
                    //user.AuthenticationSource = source.Object.Name;
                    user.Password = "notset";//_passwordHasher.HashPassword(user, Guid.NewGuid().ToString("N").Left(16)); //Setting a random password since it will not be used
                    user.SetNormalizedNames();

                    if (user.Roles == null)
                    {
                        user.Roles = new List<UserRole>();
                        foreach (var defaultRole in RoleManager.Roles.Where(r => r.TenantId == tenantId && r.IsDefault).ToList())
                        {
                            user.Roles.Add(new UserRole(tenantId, user.Id, defaultRole.Id));
                        }
                    }

                    try
                    {
                        await UserManager.CreateAsync(user);
                        await UnitOfWorkManager.Current.SaveChangesAsync();
                    }
                    catch (System.Exception ex)
                    {
                        throw new UserFriendlyException(ex.ToString());
                    }
                }


                // result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.InvalidUserNameOrEmailAddress, tenant);

                if (await UserManager.IsLockedOutAsync(user))
                {
                    result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.LockedOut, tenant, user);
                }


                result = await CreateLoginResultAsync(user, tenant);
            }

            await SaveLoginAttemptAsync(result, tenancyName, webUserId);
            return result;
        }
        [UnitOfWork]
        public async Task<AbpLoginResult<Tenant, User>> LoginByWebTokenAsync(string webUserId, string tenancyName = null, string DefaultRole = null, bool shouldLockout = true)
        {
            AbpLoginResult<Tenant, User> result;
            //Get and check tenant
            Tenant tenant = null;
            using (UnitOfWorkManager.Current.SetTenantId(null))
            {
                if (!MultiTenancyConfig.IsEnabled)
                {
                    tenant = await GetDefaultTenantAsync();
                }
                else if (!string.IsNullOrWhiteSpace(tenancyName))
                {
                    tenant = await TenantRepository.FirstOrDefaultAsync(t => t.TenancyName == tenancyName);
                    if (tenant == null)
                    {
                        result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.InvalidTenancyName);
                    }

                    if (!tenant.IsActive)
                    {
                        result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.TenantIsNotActive, tenant);
                    }
                }
            }

            var tenantId = tenant == null ? (int?)null : tenant.Id;
            using (UnitOfWorkManager.Current.SetTenantId(tenantId))
            {
                await UserManager.InitializeOptionsAsync(tenantId);

                var user = UserManager.Users.FirstOrDefault(u => u.TenantId == tenantId && u.WebUserId == webUserId);
                if (user == null)
                {
                    user = new User();
                    user.Name = webUserId;
                    user.Surname = webUserId;
                    //user = await source.Object.CreateUserAsync(webUserId, tenant);
                    user.EmailAddress = webUserId;
                    user.UserName = webUserId;
                    user.TenantId = tenantId;
                    user.WebUserId = webUserId;
                    //user.AuthenticationSource = source.Object.Name;
                    user.Password = "notset";//_passwordHasher.HashPassword(user, Guid.NewGuid().ToString("N").Left(16)); //Setting a random password since it will not be used
                    user.SetNormalizedNames();

                    if (user.Roles == null)
                    {
                        user.Roles = new List<UserRole>();
                        foreach (var defaultRole in RoleManager.Roles.Where(r => r.TenantId == tenantId && r.IsDefault).ToList())
                        {
                            user.Roles.Add(new UserRole(tenantId, user.Id, defaultRole.Id));
                        }
                        // 品牌客户
                        if (DefaultRole == "1")
                        {
                            user.Roles.Add(new UserRole(tenantId, user.Id, 16));
                        }
                        // 成衣工厂 
                        if (DefaultRole == "2")
                        {
                            user.Roles.Add(new UserRole(tenantId, user.Id, 17));
                        }
                        // 面辅料供应商
                        if (DefaultRole == "3")
                        {

                        }
                    }

                    try
                    {
                        await UserManager.CreateAsync(user);
                        await UnitOfWorkManager.Current.SaveChangesAsync();
                    }
                    catch (System.Exception ex)
                    {
                        throw new UserFriendlyException(ex.ToString());
                    }
                }


                // result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.InvalidUserNameOrEmailAddress, tenant);

                if (await UserManager.IsLockedOutAsync(user))
                {
                    result = new AbpLoginResult<Tenant, User>(AbpLoginResultType.LockedOut, tenant, user);
                }


                result = await CreateLoginResultAsync(user, tenant);
            }

            await SaveLoginAttemptAsync(result, tenancyName, webUserId);
            return result;
        }

    }
}
