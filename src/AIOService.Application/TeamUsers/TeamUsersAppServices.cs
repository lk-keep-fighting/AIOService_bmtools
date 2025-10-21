using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using System.Linq;
using Abp.Authorization;
using Abp.AutoMapper;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using AIOService.Entities;
using AIOService.TeamUserss.Dtos;
using AIOService.Dto;
using AIOService.IRepositories;
using AIOService.Forms.Dto;
using Abp.UI;
using System;
using Abp.Authorization.Users;
using AIOService.Authorization.Roles;

namespace AIOService.TeamUserses
{
    /// <summary>
    /// TeamUsers应用层服务的接口实现方法
    /// </summary>
    [Obsolete]
    public class TeamUsersAppService : AIOServiceAppServiceBase, ITeamUsersAppService
    {
        ////BCC/ BEGIN CUSTOM CODE SECTION
        ////ECC/ END CUSTOM CODE SECTION
        private readonly IRepository<UserRole, long> _teamusersRepository;
        private readonly IRepository<Role, int> _teamRepository;
        private readonly IFormDataRepository _teamUsersRepo;


        /// <summary>
        /// 构造函数
        /// </summary>
        public TeamUsersAppService(IRepository<UserRole, long> teamusersRepository, IFormDataRepository teamUsersRepo, IRepository<Role, int> teamRepository
        )
        {
            _teamusersRepository = teamusersRepository;
            _teamUsersRepo = teamUsersRepo;
            _teamRepository = teamRepository;
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 获取TeamUsers的分页列表信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<TeamUsersListDto>> GetPagedTeamUsers(GetTeamUserssInput input)
        {
            var query = _teamusersRepository.GetAll();
            //var query = _teamusersRepository.GetAllIncluding(i => i.UserEntity);
            //TODO:根据传入的参数添加过滤条件
            var teamusersCount = await query.CountAsync();

            var teamuserss = await query
                .OrderBy(input.Sorting).AsNoTracking()
                .PageBy(input)
                .ToListAsync();

            //var teamusersListDtos = ObjectMapper.Map<List <TeamUsersListDto>>(teamuserss);
            var teamusersListDtos = teamuserss.MapTo<List<TeamUsersListDto>>();

            return new PagedResultDto<TeamUsersListDto>(
                teamusersCount,
                teamusersListDtos
                );
        }
        /// <summary>
        /// 1
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Obsolete]
        public PagedResultDto<TeamUsersListDto> GetPagedTeamUserss(GetTeamUserssInput input)
        {
            // var query = _teamusersRepository.GetAllIncluding(i => i.);
            var query = _teamusersRepository.GetAll();
            //TODO:根据传入的参数添加过滤条件
            var teamusersCount = query.Count();

            if (teamusersCount > 0)
            {
                //var teamuserss = query
                //    .OrderBy(input.Sorting).AsNoTracking()
                //    .PageBy(input)
                //    .ToList();

                //var teamusersListDtos = ObjectMapper.Map<List <TeamUsersListDto>>(teamuserss);
                //var teamusersListDtos = teamuserss.MapTo<List<TeamUsersListDto>>();
                var teamusersListDtos = query.MapTo<List<TeamUsersListDto>>();
                return new PagedResultDto<TeamUsersListDto>(
                    teamusersCount,
                    teamusersListDtos
                    );
            }
            else return new PagedResultDto<TeamUsersListDto>();
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 通过指定id获取TeamUsersListDto信息
        /// </summary>
        public async Task<TeamUsersListDto> GetTeamUsersByIdAsync(EntityDto<int> input)
        {
            var entity = await _teamusersRepository.GetAsync(input.Id);

            return entity.MapTo<TeamUsersListDto>();
        }

        [Obsolete("未使用")]
        /// <summary>
        /// MPA版本才会用到的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<GetTeamUsersForEditOutput> GetTeamUsersForEdit(NullableIdDto<int> input)
        {
            var output = new GetTeamUsersForEditOutput();
            TeamUsersEditDto teamusersEditDto;

            if (input.Id.HasValue)
            {
                var entity = await _teamusersRepository.GetAsync(input.Id.Value);

                teamusersEditDto = entity.MapTo<TeamUsersEditDto>();

                //teamusersEditDto = ObjectMapper.Map<List <teamusersEditDto>>(entity);
            }
            else
            {
                teamusersEditDto = new TeamUsersEditDto();
            }

            output.TeamUsers = teamusersEditDto;
            return output;

        }
        [Obsolete("未使用")]
        /// <summary>
        /// 添加或者修改TeamUsers的公共方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task CreateOrUpdateTeamUsers(CreateOrUpdateTeamUsersInput input)
        {
            if (input.TeamUsers.Id.HasValue)
            {
                await UpdateTeamUsersAsync(input.TeamUsers);
            }
            else
            {
                await CreateTeamUsersAsync(input.TeamUsers);
            }
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 新增TeamUsers
        /// </summary>
        protected virtual async Task<TeamUsersEditDto> CreateTeamUsersAsync(TeamUsersEditDto input)
        {
            //TODO:新增前的逻辑判断，是否允许新增
            input.UId = AbpSession.UserId.Value;
            input.TenantId = AbpSession.TenantId;
            var entity = ObjectMapper.Map<UserRole>(input);

            entity = await _teamusersRepository.InsertAsync(entity);
            return entity.MapTo<TeamUsersEditDto>();
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 编辑TeamUsers
        /// </summary>
        protected virtual async Task UpdateTeamUsersAsync(TeamUsersEditDto input)
        {
            //TODO:更新前的逻辑判断，是否允许更新
            input.TenantId = AbpSession.TenantId;
            var entity = await _teamusersRepository.GetAsync(input.Id.Value);
            input.MapTo(entity);

            // ObjectMapper.Map(input, entity);
            await _teamusersRepository.UpdateAsync(entity);
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 删除TeamUsers信息的方法
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task DeleteTeamUsers(EntityDto<int> input)
        {

            //TODO:删除前的逻辑判断，是否允许删除
            await _teamusersRepository.DeleteAsync(input.Id);
        }
        [Obsolete("未使用")]
        /// <summary>
        /// 批量删除TeamUsers的方法
        /// </summary>
        public async Task BatchDeleteTeamUserssAsync(List<long> input)
        {
            //TODO:批量删除前的逻辑判断，是否允许删除
            await _teamusersRepository.DeleteAsync(s => input.Contains(s.Id));
        }
        /// <summary>
        /// 根据用户组获取已分配或未分配的用户  1
        /// </summary>
        /// <param name="TeamId">用户组</param>
        /// <returns></returns>
        [Obsolete("用role/GetUsersByRoleId替换")]
        public List<UsersAllotRoleInputDto> QryTeamUsersList(int TeamId)
        {
            return _teamUsersRepo.GetTeamUsersList(TeamId, AbpSession.TenantId);
        }
        /// <summary>
        /// 批量解除用户和用户组关系  1
        /// </summary>
        /// <param name="TeamId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <returns></returns>
         [Obsolete("迁移到role")]
        public bool TeamUnbindUsers(RoleUsersBindInputDto input)
        {
            if (input == null || input.RoleId == 0 || input.UserList == null || input.UserList.Count == 0)
            {
                throw new UserFriendlyException(string.Format("获取参数不正确！"));
            }
            return _teamUsersRepo.TeamUnbindUsers(input.RoleId, input.UserList, AbpSession.TenantId);
        }
        /// <summary>
        /// 批量绑定用户与用户组关系   1
        /// </summary>
        /// <param name="TeamId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <returns></returns>
        [Obsolete("迁移到role")]
        public bool TeamBatchBindingUsers(RoleUsersBindInputDto input)
        {
            if (input == null || input.RoleId == 0 || input.UserList == null || input.UserList.Count == 0)
            {
                throw new UserFriendlyException(string.Format("获取参数不正确！"));
            }
            List<UserRole> list = new List<UserRole>();
            foreach (var userid in input.UserList)
            {
                list.Add(new UserRole()
                {
                    UserId = userid,
                    TenantId = AbpSession.TenantId,
                    RoleId = input.RoleId
                });
            }
            return _teamUsersRepo.TeamBatchBindingUsers(list);
        }
        /// <summary>
        /// 获取用户组集合   1
        /// </summary>
        /// <returns></returns>
        [Obsolete]
        public List<Role> QryTeamList()
        {
            return _teamRepository.GetAll().Where(i => i.TenantId == AbpSession.TenantId && i.CreatorUserId == AbpSession.UserId).ToList();
        }
    }
}

