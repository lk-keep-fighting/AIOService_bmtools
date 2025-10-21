using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.AutoMapper;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.MultiTenancy;
using Abp.Runtime.Security;
using Abp.UI;
using AIOService.Authorization;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using AIOService.Dto;
using AIOService.Editions;
using AIOService.IRepositories;
using AIOService.MultiTenancy.Dto;
using Microsoft.AspNetCore.Identity;

namespace AIOService.MultiTenancy
{
   // [AbpAuthorize(PermissionNames.Pages_Tenants)]  //注释，不然注册租户，前端在没有登录的情况下不允许调用方法
    public class TenantAppService : AIOServiceAppServiceBase, ITenantAppService
    {
        private readonly TenantManager _tenantManager;
        private readonly RoleManager _roleManager;
        private readonly EditionManager _editionManager;
        private readonly IAbpZeroDbMigrator _abpZeroDbMigrator;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IRepository<Tenant> _tenantRep;
        private readonly IFormRepository _formRepository;

        public TenantAppService(
            TenantManager tenantManager,
            RoleManager roleManager,
            EditionManager editionManager,
            IAbpZeroDbMigrator abpZeroDbMigrator,
            IPasswordHasher<User> passwordHasher,
            IRepository<Tenant> tenantRep,
            IFormRepository formRepository
            )
        {
            _tenantManager = tenantManager;
            _roleManager = roleManager;
            _editionManager = editionManager;
            _abpZeroDbMigrator = abpZeroDbMigrator;
            _passwordHasher = passwordHasher;
            _tenantRep = tenantRep;
            _formRepository = formRepository;
        }

        public ListResultDto<TenantListDto> GetTenants()
        {
            return new ListResultDto<TenantListDto>(
                ObjectMapper.Map<List<TenantListDto>>(
                    _tenantManager.Tenants.OrderBy(t => t.TenancyName).ToList()
                )
            );
        }

        //public bool CreateTenant(CreateTenantInput input)
        //{
        //    return false;
        //}
        public async Task CreateTenant(CreateTenantInput input)
        {
            //子域名不允许重复
            //Create tenant
            if (input == null)
            {
                throw new UserFriendlyException(string.Format("未接收到参数值！"));
            }
            if (string.IsNullOrEmpty(input.TenancyName))
            {
                throw new UserFriendlyException(string.Format("请输入域名！"));
            }
            if (string.IsNullOrEmpty(input.AdminEmailAddress))
            {
                throw new UserFriendlyException(string.Format("请输入邮箱！"));
            }
            if (string.IsNullOrEmpty(input.Name))
            {
                throw new UserFriendlyException(string.Format("请输入租户名称！"));
            }
            var tenantFirst= _tenantRep.FirstOrDefault(i => i.TenancyName.ToLower() == input.TenancyName.ToLower() && !i.IsDeleted);
            if (tenantFirst!=null && tenantFirst.Id>0)
            {
                throw new UserFriendlyException(string.Format("此域名[{0}]已被使用！",input.TenancyName));
            }
            var tenant = ObjectMapper.Map<Tenant>(input);
            tenant.ConnectionString = input.ConnectionString.IsNullOrEmpty()
                ? null
                : SimpleStringCipher.Instance.Encrypt(input.ConnectionString);

            var defaultEdition = await _editionManager.FindByNameAsync(EditionManager.DefaultEditionName);
            if (defaultEdition != null)
            {
                tenant.EditionId = defaultEdition.Id;
            }

            await TenantManager.CreateAsync(tenant);
            await CurrentUnitOfWork.SaveChangesAsync(); //To get new tenant's id.

            //Create tenant database
            //数据库不存在，从新创建。
            /*
             * 注意：通过ef创建数据库，则AIOService.EntityFrameworkCore下的Migrations文件夹中的创建表实体的只能有一个最新的
             */
            _abpZeroDbMigrator.CreateOrMigrateForTenant(tenant);

            //We are working entities of new tenant, so changing tenant filter
            using (CurrentUnitOfWork.SetTenantId(tenant.Id))
            {
                //Create static roles for new tenant
                CheckErrors(await _roleManager.CreateStaticRoles(tenant.Id));

                await CurrentUnitOfWork.SaveChangesAsync(); //To get static role ids

                //grant all permissions to admin role
                var adminRole = _roleManager.Roles.Single(r => r.Name == StaticRoleNames.Tenants.Admin);
                await _roleManager.GrantAllPermissionsAsync(adminRole);

                //Create admin user for the tenant
                var adminUser = User.CreateTenantAdminUser(tenant.Id, input.AdminEmailAddress);
                adminUser.Password = _passwordHasher.HashPassword(adminUser, User.DefaultPassword);
                CheckErrors(await UserManager.CreateAsync(adminUser));
                await CurrentUnitOfWork.SaveChangesAsync(); //To get admin user's id

                //Assign admin user to role!
                CheckErrors(await UserManager.AddToRoleAsync(adminUser, adminRole.Name));
                await CurrentUnitOfWork.SaveChangesAsync();
                //注册租户时，sql链接不为空，链接地址不是宿主地址，系统检测数据库是否存在固定函数
                if (!string.IsNullOrEmpty(input.ConnectionString) && !input.ConnectionString.Trim().Equals(AIOServiceConsts.ConnectionString.Trim()))
                {
                    //新数据库创建固定函数([dbo].[Func_SplitStrToTable]),表格多选字段列，展示所需。分隔字符串使用
                    if (!_formRepository.CreateFunction(input.ConnectionString))
                    {
                        throw new UserFriendlyException(string.Format("数据库创建失败！"));
                    }
                }
            }
        }

        public TenantListDto Get(TenantListDto input)
        {
            if (input.Id == 0)
            {
                return ObjectMapper.Map<TenantListDto>(_tenantManager.GetById(input.Id));
            }
            else
            {
                return ObjectMapper.Map<TenantListDto>(_tenantManager.FindByTenancyName(input.TenancyName));
            }
        }

        public PagedResultDto<TenantListDto> GetAll(QueryInput input)
        {
            throw new NotImplementedException();
        }

        public TenantListDto Create(CreateTenantInput input)
        {
            throw new NotImplementedException();
        }

        public TenantListDto Update(TenantListDto input)
        {
            throw new NotImplementedException();
        }

        public void Delete(EntityDto<int> input)
        {
            throw new NotImplementedException();
        }

     
    }
}