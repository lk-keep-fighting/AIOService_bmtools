using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFormUserRoleRepository : IRepository<FormUserRole, long>, IRepositoryBase
    {
        /// <summary>
        /// 根据用户获取用户组
        /// </summary>
        /// <param name="TenantId">租户</param>
        /// <param name="UserId">用户</param>
        /// <returns></returns>
        List<UserRole> GetALLByTeamUsers(int? TenantId, long UserId);
        /// <summary>
        /// 获取用户组集合
        /// </summary>
        /// <param name="TenantId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        string[] GetTeamUserByTeamIds(int? TenantId, long UserId);
    }
}
