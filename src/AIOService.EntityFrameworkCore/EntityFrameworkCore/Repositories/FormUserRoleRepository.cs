using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using AIOService.Entities;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Abp.EntityFrameworkCore;
using Abp.Application.Services.Dto;
using System.Collections;
using AIOService.Dto;
using Abp.Domain.Uow;
using AIOService.Authorization.Users;
using Abp.Authorization.Users;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class FormUserRoleRepository : AbpZeroTemplateRepositoryBase<FormUserRole, long>, IFormUserRoleRepository
    {
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        public FormUserRoleRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider, IUnitOfWorkManager unitOfWorkManager) : base(dbContextProvider)
        {
            _unitOfWorkManager = unitOfWorkManager;
        }

        /// <summary>
        /// 根据用户获取用户组
        /// </summary>
        /// <param name="TenantId">租户</param>
        /// <param name="UserId">用户</param>
        /// <returns></returns>
        public List<UserRole> GetALLByTeamUsers(int? TenantId, long UserId)
        {
            List<UserRole> teamUsers = new List<UserRole>();
            //登录时,获取用户组，因TeamUsers类继承IMayHaveTenant，导致TeamUsers表中存在登录用户所在租户的用户组信息，但无法获取。测试时注释IMayHaveTenant继承可以获取信息，登录成功后调用此方法可获取。就登录时调用无法获取，固用此方法
            using (_unitOfWorkManager.Current.SetTenantId(TenantId))
            {
                try
                {
                    AIOServiceDbContext db = this.Context;
                    var q = from a in db.UserRoles where a.UserId == UserId && a.TenantId == TenantId select a;
                    q.ToList().ForEach(i =>
                    {
                        teamUsers.Add(new UserRole()
                        {
                            Id = i.Id,
                            RoleId = i.RoleId,
                            TenantId = i.TenantId,
                            UserId = i.UserId
                        });
                    });
                }
                catch
                {
                    return teamUsers;
                }
            }
            return teamUsers;
        }
        /// <summary>
        /// 获取用户组
        /// </summary>
        /// <param name="TenantId"></param>
        /// <param name="UserId"></param>
        /// <returns></returns>
        public string[] GetTeamUserByTeamIds(int? TenantId, long UserId)
        {
            string[] str = new string[] { };
            string TeamIds = "";
            try
            {
                AIOServiceDbContext db = this.Context;
                var q = from a in db.UserRoles where a.UserId == UserId && a.TenantId == TenantId select a;
                q.ToList().ForEach(i =>
                {
                    if (string.IsNullOrEmpty(TeamIds)) TeamIds = i.RoleId.ToString();
                    else TeamIds += "," + i.RoleId.ToString();
                });
                if (!string.IsNullOrEmpty(TeamIds)) str = TeamIds.Split(',');
                return str;
            }
            catch
            {
                return str;
            }
        }
    }
}
