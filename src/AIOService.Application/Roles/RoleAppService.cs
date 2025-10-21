using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.IdentityFramework;
using Abp.UI;
using AIOService.Authorization;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using AIOService.Roles.Dto;
using AIOService.Dto;
using AIOService.Forms.Dto;
using Abp.Authorization.Users;

namespace AIOService.Roles
{
    [AbpAuthorize]
    public class RoleAppService : AsyncCrudAppService<Role, RoleDto, int, PagedResultRequestDto, CreateRoleDto, RoleDto>, IRoleAppService
    {
        private readonly RoleManager _roleManager;
        private readonly UserManager _userManager;

        public RoleAppService(IRepository<Role> repository, RoleManager roleManager, UserManager userManager)
            : base(repository)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }
        // /// <summary>
        // /// 获取当前租户所有角色
        // /// </summary>
        // /// <param name="input"></param>
        // /// <returns></returns>
        // public PagedResultDto<RoleDto> GetAllRoles()
        // {
        //     var list = _roleManager.Roles.Where(i => i.TenantId == AbpSession.TenantId);
        //     return new PagedResultDto<RoleDto>(list.Count(), ObjectMapper.Map<List<RoleDto>>(list));
        // }
        public override async Task<RoleDto> Create(CreateRoleDto input)
        {
            CheckCreatePermission();

            var role = ObjectMapper.Map<Role>(input);
            role.SetNormalizedName();

            CheckErrors(await _roleManager.CreateAsync(role));

            var grantedPermissions = PermissionManager
                .GetAllPermissions()
                .Where(p => input.Permissions.Contains(p.Name))
                .ToList();

            await _roleManager.SetGrantedPermissionsAsync(role, grantedPermissions);

            return MapToEntityDto(role);
        }

        public override async Task<RoleDto> Update(RoleDto input)
        {
            CheckUpdatePermission();

            var role = await _roleManager.GetRoleByIdAsync(input.Id);

            ObjectMapper.Map(input, role);

            CheckErrors(await _roleManager.UpdateAsync(role));

            var grantedPermissions = PermissionManager
                .GetAllPermissions()
                .Where(p => input.Permissions.Contains(p.Name))
                .ToList();

            await _roleManager.SetGrantedPermissionsAsync(role, grantedPermissions);

            return MapToEntityDto(role);
        }

        public override async Task Delete(EntityDto<int> input)
        {
            CheckDeletePermission();

            var role = await _roleManager.FindByIdAsync(input.Id.ToString());
            var users = await _userManager.GetUsersInRoleAsync(role.NormalizedName);

            foreach (var user in users)
            {
                CheckErrors(await _userManager.RemoveFromRoleAsync(user, role.NormalizedName));
            }

            CheckErrors(await _roleManager.DeleteAsync(role));
        }
        /// <summary>
        /// 批量删除角色，待完善，未验证管理员！！！
        /// </summary>
        /// <param name="input"></param>
        public void BatchDelete(List<int> input)
        {
            _roleManager.BatchDelete(input);
        }

        public Task<ListResultDto<PermissionDto>> GetAllPermissions()
        {
            var permissions = PermissionManager.GetAllPermissions();

            return Task.FromResult(new ListResultDto<PermissionDto>(
                ObjectMapper.Map<List<PermissionDto>>(permissions)
            ));
        }

        protected override IQueryable<Role> CreateFilteredQuery(PagedResultRequestDto input)
        {
            return Repository.GetAllIncluding(x => x.Permissions);
        }

        protected override async Task<Role> GetEntityByIdAsync(int id)
        {
            return await Repository.GetAllIncluding(x => x.Permissions).FirstOrDefaultAsync(x => x.Id == id);
        }

        protected override IQueryable<Role> ApplySorting(IQueryable<Role> query, PagedResultRequestDto input)
        {
            return query.OrderBy(r => r.DisplayName);
        }

        protected virtual void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }

        public async Task<GetRoleForEditOutput> GetRoleForEdit(EntityDto input)
        {
            var permissions = PermissionManager.GetAllPermissions();
            var role = await _roleManager.GetRoleByIdAsync(input.Id);
            var grantedPermissions = (await _roleManager.GetGrantedPermissionsAsync(role)).ToArray();
            var roleEditDto = ObjectMapper.Map<RoleEditDto>(role);

            return new GetRoleForEditOutput
            {
                Role = roleEditDto,
                Permissions = ObjectMapper.Map<List<FlatPermissionDto>>(permissions).OrderBy(p => p.DisplayName).ToList(),
                GrantedPermissionNames = grantedPermissions.Select(p => p.Name).ToList()
            };
        }
        /// <summary>
        /// 获取角色下的用户列表
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public List<UsersAllotRoleInputDto> GetUsersByRoleId(int roleId)
        {
            return _roleManager.GetUsersByRoleId(roleId, AbpSession.TenantId);
        }

        /// <summary>
        /// 批量绑定角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool BindUsers(RoleUsersBindInputDto input)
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
            return _roleManager.BindUsers(list);
        }
        /// <summary>
        /// 解绑用户角色
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool UnBindUsers(RoleUsersBindInputDto input)
        {
            if (input == null || input.RoleId == 0 || input.UserList == null || input.UserList.Count == 0)
            {
                throw new UserFriendlyException(string.Format("获取参数不正确！"));
            }
            return _roleManager.UnBindUsers(input.RoleId, input.UserList, AbpSession.TenantId);
        }
    }
}
