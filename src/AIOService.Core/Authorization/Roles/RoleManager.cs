using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Abp.Authorization;
using Abp.Authorization.Roles;
using Abp.Domain.Uow;
using Abp.Runtime.Caching;
using Abp.Zero.Configuration;
using AIOService.Authorization.Users;
using AIOService.Dto;
using Abp.Authorization.Users;

namespace AIOService.Authorization.Roles
{
    public class RoleManager : AbpRoleManager<Role, User>
    {
        RoleStore roleStore;
        public RoleManager(
            RoleStore store,
            IEnumerable<IRoleValidator<Role>> roleValidators,
            ILookupNormalizer keyNormalizer,
            IdentityErrorDescriber errors,
            ILogger<AbpRoleManager<Role, User>> logger,
            IPermissionManager permissionManager,
            ICacheManager cacheManager,
            IUnitOfWorkManager unitOfWorkManager,
            IRoleManagementConfig roleManagementConfig)
            : base(
                  store,
                  roleValidators,
                  keyNormalizer,
                  errors, logger,
                  permissionManager,
                  cacheManager,
                  unitOfWorkManager,
                  roleManagementConfig)
        {
            roleStore = store;
        }
        public List<UsersAllotRoleInputDto> GetUsersByRoleId(int roleId, int? tenantId)
        {
            return roleStore.GetUsersByRoleId(roleId, tenantId);
        }
        /// <summary>
        /// 根据角色批量解绑用户
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="userIds"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public bool UnBindUsers(int roleId, List<long> userIds, int? tenantId)
        {
            return roleStore.UnBindUsers(roleId, userIds, tenantId);
        }
        /// <summary>
        /// 添加用户角色关系
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public bool BindUsers(List<UserRole> list)
        {
            return roleStore.BindUsers(list);
        }

        public void BatchDelete(List<int> input)
        {
            roleStore.BatchDelete(input);
        }

    }
}
