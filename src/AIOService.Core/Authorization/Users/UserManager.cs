using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Configuration;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Organizations;
using Abp.Runtime.Caching;
using AIOService.Authorization.Roles;
using System.Linq;
using Abp;
using AIOService.Configuration;
using System.IO;

namespace AIOService.Authorization.Users
{
    public class UserManager : AbpUserManager<Role, User>
    {
        //public static string[] UserTeams { get; set; } = new string[] { };

        /// <summary>
        /// 用户对应角色编号缓存
        /// </summary>
        /// <typeparam name="long"></typeparam>
        /// <typeparam name="int"></typeparam>
        /// <returns></returns>
        IRepository<UserRole, long> _userRoleRep;
        public UserManager(
            RoleManager roleManager,
            UserStore store,
            IOptions<IdentityOptions> optionsAccessor,
            IPasswordHasher<User> passwordHasher,
            IEnumerable<IUserValidator<User>> userValidators,
            IEnumerable<IPasswordValidator<User>> passwordValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            IServiceProvider services,
            ILogger<UserManager<User>> logger,
            IPermissionManager permissionManager,
            IUnitOfWorkManager unitOfWorkManager,
            ICacheManager cacheManager,
            IRepository<OrganizationUnit, long> organizationUnitRepository,
            IRepository<UserOrganizationUnit, long> userOrganizationUnitRepository,
            IOrganizationUnitSettings organizationUnitSettings,
            ISettingManager settingManager,
             IRepository<UserRole, long> userRoleRep
            )
            : base(
                roleManager,
                store,
                optionsAccessor,
                passwordHasher,
                userValidators,
                passwordValidators,
                keyNormalizer,
                errors,
                services,
                logger,
                permissionManager,
                unitOfWorkManager,
                cacheManager,
                organizationUnitRepository,
                userOrganizationUnitRepository,
                organizationUnitSettings,
                settingManager)
        {
            _userRoleRep = userRoleRep;
            var cache = cacheManager;
        }



        /// <summary>
        /// 获取当前用户编号
        /// </summary>
        /// <value></value>
        public long CurUserId
        {
            get
            {
                var userId = AbpSession.UserId;
                if (userId == null)
                {
                    var IsAuthEnable = AppConfigurations.Get(Directory.GetCurrentDirectory())["Authentication:IsEnable"];
                    if (IsAuthEnable == "false")//关闭权限系统，默认使用admin
                    {
                        userId = UserStore.FindByNameAsync("admin").Result.Id;
                        AbpSession.Use(null, userId);
                    }
                    else return 0;
                }
                return AbpSession.UserId.Value;
            }
        }
        public int? CurTenantId { get { return AbpSession.TenantId; } }
        List<int> _curUserRoleIds;
        /// <summary>
        /// 获取当前用户所有的角色编号列表
        /// </summary>
        /// <returns></returns>
        public List<int> CurUserRoleIds
        {
            get
            {
                lock (this)
                {
                    _curUserRoleIds = GetCurUserRoleIds();
                    return _curUserRoleIds;
                }
            }
            set
            {
                _curUserRoleIds = value;
            }
        }
        AuthInfoDto _authInfo;
        public AuthInfoDto CurUserAuthInfo
        {
            get
            {
                _authInfo = GetCurUserAuthInfo();
                return _authInfo;
            }
            set
            {
                _authInfo = value;
            }
        }
        /// <summary>
        /// 获取权限认证相关信息
        /// </summary>
        /// <returns></returns>
        public AuthInfoDto GetCurUserAuthInfo()
        {
            var dto = new AuthInfoDto();
            dto.UserId = CurUserId;
            dto.RoleIds = CurUserRoleIds;
            dto.TenantId = AbpSession.TenantId;
            return dto;
        }

        public UserIdentifier GetUserIdentifier()
        {
            var uid = AbpSession.UserId.HasValue ? AbpSession.UserId.Value : -1;
            if (uid == -1)
                throw new Exception("用户未登录！");
            return new UserIdentifier(AbpSession.TenantId, uid);
        }

        public UserStore UserStore { get; set; }
        /// <summary>
        /// 获取当前用户的权限编号
        /// </summary>
        /// <returns></returns>
        public List<int> GetCurUserRoleIds()
        {
            if (!AbpSession.UserId.HasValue)
                throw new Exception("当前未登录！");
            List<int> roleids = new List<int>();
            _userRoleRep.GetAllList(i => i.UserId == AbpSession.UserId.Value).ForEach(i => roleids.Add(i.RoleId));
            return roleids;
        }
    }
}
