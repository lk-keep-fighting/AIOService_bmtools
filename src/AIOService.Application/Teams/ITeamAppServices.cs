using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Teams.Dtos;
using AIOService.Entities;

namespace AIOService.Teams
{
    /// <summary>
    /// Team应用层服务的接口方法
    /// </summary>
    public interface ITeamAppService : IApplicationService
    {
        /// <summary>
        /// 获取Team的分页列表信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<RoleListDto>> GetPagedTeams(GetTeamsInput input);
        /// <summary>
        /// 获取Team的分页列表信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<RoleListDto>> QryTeams(QryTeamInput input);

        /// <summary>
        /// 通过指定id获取TeamListDto信息
        /// </summary>
        Task<RoleListDto> GetTeamByIdAsync(EntityDto<int> input);

        /// <summary>
        /// 导出Team为excel表
        /// </summary>
        /// <returns></returns>
        //  Task<FileDto> GetTeamsToExcel();
        /// <summary>
        /// MPA版本才会用到的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<GetTeamForEditOutput> GetTeamForEdit(NullableIdDto<int> input);

        //todo:缺少Dto的生成GetTeamForEditOutput
        /// <summary>
        /// 添加或者修改Team的公共方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        void CreateOrUpdateTeam(CreateOrUpdateTeamInput input);
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="input"></param>
        void BatchDeleteList(List<int> input);

        /// <summary>
        /// 删除Team信息的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task DeleteTeam(EntityDto<int> input);

        /// <summary>
        /// 批量删除Team
        /// </summary>
        Task BatchDeleteTeamsAsync(List<int> input);
    }
}
