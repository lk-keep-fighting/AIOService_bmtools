using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.TeamUserss.Dtos;
using AIOService.Entities;
using AIOService.Dto;
using AIOService.Forms.Dto;
using AIOService.Authorization.Roles;

namespace AIOService.TeamUserses
{
    /// <summary>
    /// TeamUsers应用层服务的接口方法
    /// </summary>
    public interface ITeamUsersAppService : IApplicationService
    {
        // /// <summary>
        // /// 获取TeamUsers的分页列表信息
        // /// </summary>
        // /// <param name="input"></param>
        // /// <returns></returns>
        // //Task<PagedResultDto<TeamUsersListDto>> GetPagedTeamUserss(GetTeamUserssInput input);
        // PagedResultDto<TeamUsersListDto> GetPagedTeamUserss(GetTeamUserssInput input);

        /// <summary>
        /// 通过指定id获取TeamUsersListDto信息
        /// </summary>
        Task<TeamUsersListDto> GetTeamUsersByIdAsync(EntityDto<int> input);

        /// <summary>
        /// 导出TeamUsers为excel表
        /// </summary>
        /// <returns></returns>
        //  Task<FileDto> GetTeamUserssToExcel();
        /// <summary>
        /// MPA版本才会用到的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<GetTeamUsersForEditOutput> GetTeamUsersForEdit(NullableIdDto<int> input);

        //todo:缺少Dto的生成GetTeamUsersForEditOutput
        /// <summary>
        /// 添加或者修改TeamUsers的公共方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task CreateOrUpdateTeamUsers(CreateOrUpdateTeamUsersInput input);

        /// <summary>
        /// 删除TeamUsers信息的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task DeleteTeamUsers(EntityDto<int> input);

        /// <summary>
        /// 批量删除TeamUsers
        /// </summary>
        Task BatchDeleteTeamUserssAsync(List<long> input);
        /// <summary>
        /// 根据用户组获取已分配或未分配的用户
        /// </summary>
        /// <param name="TeamId">用户组</param>
        /// <returns></returns>
        List<UsersAllotRoleInputDto> QryTeamUsersList(int TeamId);
        /// <summary>
        /// 批量解除用户和用户组关系
        /// </summary>
        /// <param name="TeamId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <returns></returns>
        bool TeamUnbindUsers(RoleUsersBindInputDto input);
        /// <summary>
        /// 批量绑定用户与用户组关系
        /// </summary>
        /// <param name="TeamId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <returns></returns>
        bool TeamBatchBindingUsers(RoleUsersBindInputDto input);
        /// <summary>
        /// 获取用户组集合
        /// </summary>
        /// <returns></returns>
        List<Role> QryTeamList();
    }
}
