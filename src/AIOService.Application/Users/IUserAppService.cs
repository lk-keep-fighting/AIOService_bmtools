using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Users.Dto;
using System.Collections.Generic;
using AIOService.Dto;
using AIOService.Authorization.Users;
using AIOService.MultiTenancy;

namespace AIOService.Users
{
    public interface IUserAppService : IApplicationService//, //ICrudAppService<UserDto, long, QueryInput, CreateUserInput>
    {
        int? GetTenantIdByUserName(string userName);
        Task ProhibitPermission(ProhibitPermissionInput input);

        Task RemoveFromRole(long userId, string roleName);

        Task<ListResultDto<UserDto>> GetUsers();

        Task CreateUser(CreateUserInput input);

        //List<long> GetExecUserIdList(string execId);

        List<int> GetRelaTenantsByUserName(string userName);
        bool Update(CreateUserInput input);
        /// <summary>
        /// 启用/禁用用户   1
        /// </summary>
        /// <param name="UserId">用户Id</param>
        /// <param name="IsActive">true:启用 false:禁用</param>
        /// <returns></returns>
        bool ModifyUserIsActive(UserIsActive input);
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        UserDto Get(EntityDto<long> input);
        /// <summary>
        /// 更改租户名称和图标
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        bool ModifyTenant(TenantDto input);
        /// <summary>
        /// 根据当前登录用户获取租户信息
        /// </summary>
        /// <returns></returns>
        Tenant TenantEntity();
        /// <summary>
        /// 根据租户Id获取信息
        /// </summary>
        /// <param name="tenantId">租户Id</param>
        /// <returns></returns>
        Tenant TenantById(int? tenantId);
    }
}