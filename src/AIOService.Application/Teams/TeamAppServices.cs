using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using System.Linq;
using Abp.AutoMapper;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using AIOService.Entities;
using AIOService.Teams.Dtos;
using System;
using AIOService.Authorization.Roles;
using AIOService.Roles.Dto;

namespace AIOService.Teams
{
    /// <summary>
    /// Team应用层服务的接口实现方法
    /// </summary>
    [Obsolete]
    public class TeamAppService : AIOServiceAppServiceBase, ITeamAppService
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION
        ////ECC/ END CUSTOM CODE SECTION
        private readonly IRepository<Role> _teamRepository;
        /// <summary>
        /// 构造函数
        /// </summary>
        public TeamAppService(IRepository<Role> teamRepository
            )
        {
            _teamRepository = teamRepository;
        }
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete]
        public PagedResultDto<RoleDto> GetAll(GetTeamsInput input)
        {
            //int? t = AbpSession.TenantId;
            //long? u = AbpSession.UserId;
            var list = _teamRepository.GetAllList(i => i.TenantId == AbpSession.TenantId);
            return new PagedResultDto<RoleDto>(list.Count(), ObjectMapper.Map<List<RoleDto>>(list));
        }

        /// <summary>
        /// 获取Team的分页列表信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete]
        public async Task<PagedResultDto<RoleListDto>> GetPagedTeams(GetTeamsInput input)
        {
            var query = _teamRepository.GetAll().Where(i => i.Name.Contains(input.Filter));
            //TODO:根据传入的参数添加过滤条件
            var teamCount = await query.CountAsync();

            var teams = await query
                .OrderBy(input.Sorting).AsNoTracking()
                .PageBy(input)
                .ToListAsync();

            //var teamListDtos = ObjectMapper.Map<List <TeamListDto>>(teams);
            var teamListDtos = teams.MapTo<List<RoleListDto>>();

            return new PagedResultDto<RoleListDto>(
                teamCount,
                teamListDtos
                );

        }

        /// <summary>
        /// 获取Team的分页列表信息    1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete]
        public async Task<PagedResultDto<RoleListDto>> QryTeams(QryTeamInput input)
        {
            var list = _teamRepository.GetAllIncluding(i => i.CreatorUser).Where(i => i.DisplayName.Contains(input.SearchValue) || i.Description.Contains(input.SearchValue)).ToList();
            return new PagedResultDto<RoleListDto>(list.Count(), ObjectMapper.Map<List<RoleListDto>>(list));
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 通过指定id获取TeamListDto信息
        /// </summary>
        public async Task<RoleListDto> GetTeamByIdAsync(EntityDto<int> input)
        {
            var entity = await _teamRepository.GetAsync(input.Id);

            return entity.MapTo<RoleListDto>();
        }
        [Obsolete("未使用")]
        /// <summary>
        /// MPA版本才会用到的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<GetTeamForEditOutput> GetTeamForEdit(NullableIdDto<int> input)
        {
            var output = new GetTeamForEditOutput();
            TeamEditDto teamEditDto;

            if (input.Id.HasValue)
            {
                var entity = await _teamRepository.GetAsync(input.Id.Value);

                teamEditDto = entity.MapTo<TeamEditDto>();

                //teamEditDto = ObjectMapper.Map<List <teamEditDto>>(entity);
            }
            else
            {
                teamEditDto = new TeamEditDto();
            }

            output.Team = teamEditDto;
            return output;

        }

        /// <summary>
        /// 添加或者修改Team的公共方法   1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete]
        public void CreateOrUpdateTeam(CreateOrUpdateTeamInput input)
        {
            try
            {
                if (input.Team.Id > 0)
                {
                    input.Team.TenantId = AbpSession.TenantId;
                    input.Team.UId = AbpSession.UserId ?? 0;
                    _teamRepository.Update(input.Team.Id, x =>
                    {
                        x.DisplayName = input.Team.Name;
                        x.Description = input.Team.Memo;
                    }
                    );
                    //_teamRepository.Update(new Role()
                    //{
                    //    DisplayName = input.Team.Name,
                    //    Description = input.Team.Memo,
                    //    CreatorUserId = AbpSession.UserId ?? 0,
                    //    Id = input.Team.Id,
                    //    Code = input.Team.Code
                    //});
                }
                else
                {
                    var Team = _teamRepository.Insert(new Role()
                    {
                        TenantId = AbpSession.TenantId,
                        CreatorUserId = AbpSession.UserId,
                        DisplayName = input.Team.Name,
                        Description = input.Team.Memo,
                        // Code = input.Team.Code
                    });
                }
            }
            catch (Exception ex)
            {

            }
        }
        /// <summary>
        /// 批量删除  1
        /// </summary>
        /// <param name="input"></param>
        [Obsolete("迁移到role")]
        public void BatchDeleteList(List<int> input)
        {
            _teamRepository.Delete(i => input.Contains(i.Id));
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 新增Team
        /// </summary>
        protected virtual async Task<TeamEditDto> CreateTeamAsync(TeamEditDto input)
        {
            //TODO:新增前的逻辑判断，是否允许新增
            var entity = ObjectMapper.Map<Role>(input);

            entity = await _teamRepository.InsertAsync(entity);
            return entity.MapTo<TeamEditDto>();
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 编辑Team
        /// </summary>
        protected virtual async Task UpdateTeamAsync(TeamEditDto input)
        {
            //TODO:更新前的逻辑判断，是否允许更新
            var entity = await _teamRepository.GetAsync(input.Id);
            input.MapTo(entity);

            // ObjectMapper.Map(input, entity);
            await _teamRepository.UpdateAsync(entity);
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 删除Team信息的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task DeleteTeam(EntityDto<int> input)
        {

            //TODO:删除前的逻辑判断，是否允许删除
            await _teamRepository.DeleteAsync(input.Id);
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 批量删除Team的方法
        /// </summary>
        public async Task BatchDeleteTeamsAsync(List<int> input)
        {
            //TODO:批量删除前的逻辑判断，是否允许删除
            await _teamRepository.DeleteAsync(s => input.Contains(s.Id));
        }

    }
}

