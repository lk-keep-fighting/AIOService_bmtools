using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using AIOService.Dto;
using AIOService.Dto.SqlDto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IRoleRepository : IRepository<Role>
    {
        /// <summary>
        /// 根据角色获取已分配或未分配的用户
        /// </summary>
        /// <param name="RoleId">角色编号</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        List<UsersAllotRoleInputDto> GetUsersByRoleId(int roleId, int? tenantId);
        /// <summary>
        /// 根据角色批量解绑用户
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="userIds"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
         bool UnBindUsers(int roleId, List<long> userIds, int? tenantId);
         /// <summary>
         /// 添加用户角色关系
         /// </summary>
         /// <param name="list"></param>
         /// <returns></returns>
         bool BindUsers(List<UserRole> list);
    }
}