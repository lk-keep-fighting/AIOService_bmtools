using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore;
using AIOService.Entities;
using AIOService.IRepositories;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System.Data.SqlClient;
using System.Data.Common;
using System.Data;
using AIOService.Dto;
using AIOService.Authorization.Users;
using System.Collections;
using Abp.Authorization.Users;
using MySql.Data.MySqlClient;
using AIOService.Dto.SqlDto;
using AIOService.Authorization.Roles;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class RoleRepository : AbpZeroTemplateRepositoryBase<Role>, IRepositories.IRoleRepository
    {
        public RoleRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        public List<UsersAllotRoleInputDto> GetUsersByRoleId(int roleId, int? tenantId)
        {
            List<UsersAllotRoleInputDto> list = new List<UsersAllotRoleInputDto>();
            AIOServiceDbContext db = this.Context;
            var q = from a in db.Users
                    join b in db.UserRoles.Where(i => i.RoleId == roleId) on a.Id equals b.UserId into c
                    from g in c.DefaultIfEmpty()
                    where a.TenantId == tenantId && a.IsDeleted == false
                    select new
                    {
                        UserId = a.Id,
                        a.Surname,
                        a.EmailAddress,
                        IsTrue = g == null ? false : true
                    };
            q.Distinct().ToList().ForEach(i =>
            {
                list.Add(new UsersAllotRoleInputDto()
                {
                    UserId = i.UserId,
                    UserName = i.Surname,
                    EmailAddress = i.EmailAddress,
                    IsTeam = i.IsTrue
                });
            });
            return list;
        }
        /// <summary>
        /// 批量解除用户和用户组关系
        /// </summary>
        /// <param name="roleId">用户组Id</param>
        /// <param name="userIds">用户Id</param>
        /// <param name="TenantId">租户</param>
        /// <returns></returns>
        public bool UnBindUsers(int roleId, List<long> userIds, int? tenantId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                db.UserRoles.RemoveRange(db.UserRoles.Where(i => i.RoleId == roleId && userIds.Contains(i.UserId) && i.TenantId == tenantId));
                if (db.SaveChanges() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 批量绑定用户与用户组关系
        /// </summary>
        /// <param name="list">用户组，用户关系实体</param>
        /// <returns></returns>
        public bool BindUsers(List<UserRole> list)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                db.UserRoles.AddRange(list);
                if (db.SaveChanges() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }


}