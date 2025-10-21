using System.Collections.Generic;
using Abp.Authorization.Roles;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using AIOService.Authorization.Users;
using AIOService.Dto;
using AIOService.IRepositories;

namespace AIOService.Authorization.Roles
{
    public class RoleStore : AbpRoleStore<Role, User>
    {
        IRoleRepository roleRepository;
        public RoleStore(
            IUnitOfWorkManager unitOfWorkManager,
            IRoleRepository _roleRepository,
            IRepository<RolePermissionSetting, long> rolePermissionSettingRepository)
            : base(
                unitOfWorkManager,
                _roleRepository,
                rolePermissionSettingRepository)
        {
            roleRepository = _roleRepository;
        }

        public List<UsersAllotRoleInputDto> GetUsersByRoleId(int roleId, int? tenantId)
        {
            return roleRepository.GetUsersByRoleId(roleId, tenantId);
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
            return roleRepository.UnBindUsers(roleId, userIds, tenantId);
        }
        /// <summary>
        /// 添加用户角色关系
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public bool BindUsers(List<UserRole> list)
        {
            return roleRepository.BindUsers(list);
        }

        public void BatchDelete(List<int> list)
        {
            roleRepository.Delete(i => list.Contains(i.Id));
        }
    }
}
