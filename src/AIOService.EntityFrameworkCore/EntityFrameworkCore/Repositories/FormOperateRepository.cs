using Abp.EntityFrameworkCore;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace AIOService.EntityFrameworkCore.Repositories
{
    public class FormOperateRepository : AbpZeroTemplateRepositoryBase<Entities.FormOperate, long>, IFormOperateRepository
    {
        public FormOperateRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="formOperate">FormOperate 实体</param>
        /// <param name="ManagementUsers"></param>
        /// <returns></returns>
//         public bool Create(Entities.FormOperate formOperate, string ManagementUsers, int? TenantId)
//         {
//             string SQL = @"/**添加操作按钮*/
// INSERT INTO FormOperate
//         (ApiAddress,
//           FormId,
//           Name,
//           Parameters,
//           VisibleGroup,
//           VisibleUsers,
//           IsDeleted,
//           OrderNo,
//           IsAsync,
//           TypeId,
//           ParsFormId,
//           DataIndex
//         )
// VALUES(N'" + (formOperate.ApiAddress ?? "") + @"', --ApiAddress - nvarchar(max)
//           '" + formOperate.FormId + @"', --FormId - int
//           N'" + (formOperate.Name ?? "") + @"', --Name - nvarchar(max)
//           N'" + (formOperate.Parameters ?? "") + @"', --Parameters - nvarchar(max)
//           N'" + (formOperate.VisibleGroup ?? "") + @"', --VisibleGroup - nvarchar(max)
//           N'" + (formOperate.VisibleUsers ?? "") + @"', --VisibleUsers - nvarchar(max)
//           0, --IsDeleted - bit
//           " + formOperate.OrderNo + @", -- OrderNo - int
//           " + (formOperate.IsAsync == false ? 0 : 1) + @",
//           '" + formOperate.TypeId + @"',
//           '" + formOperate.ParsFormId + @"',
//           '" + formOperate.DataIndex + @"'
//         ) ";
//             SQL += @"       
//         /*更新操作权限*/
//          UPDATE Form SET ManagementUsers ='" + ManagementUsers + @"' WHERE Id = '" + formOperate.FormId + "' ";
//             return ExecuteSql(SQL) > 0 ? true : false;
//         }

        /// <summary>
        /// 根据FormId获取按钮
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">用户ID</param>
        /// <param name="teamUser">用户组</param>
        /// <returns></returns>
        public List<Entities.FormOperate> FormOperAll(string FormId, long UserId, List<int> roleIds)
        {
            AIOServiceDbContext db = this.Context;
            var qry = from a in db.FormOperate
                      join b in db.Form on a.FormId equals b.Id
                      join ur in db.FormOperateUserRole on a.Id equals ur.OperateId
                      where a.IsDeleted == false && ur.FormId == FormId && (ur.UserId == UserId || roleIds.Contains(ur.RoleId.Value))
                      orderby a.OrderNo
                      select a;
            return qry.ToList();
        }
        /// <summary>
        /// 获取本地单个操作按钮
        /// </summary>
        /// <param name="formOperate"></param>
        /// <returns></returns>
        public Entities.FormOperate QryEntity(Entities.FormOperate formOperate)
        {
            AIOServiceDbContext db = this.Context;
            return db.FormOperate.IgnoreQueryFilters().FirstOrDefault(i => i.FormId == formOperate.FormId && i.Name == formOperate.Name);
        }
    }
}
