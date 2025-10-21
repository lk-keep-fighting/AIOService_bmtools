using Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFormOperateRepository : IRepository<Entities.FormOperate, long>
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="formOperate">FormOperate 实体</param>
        /// <param name="ManagementUsers"></param>
        /// <returns></returns>
        // bool Create(Entities.FormOperate formOperate, string ManagementUsers, int? TenantId);
        /// <summary>
        /// 根据FormId获取按钮
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">用户ID</param>
        /// <param name="teamUser">用户组</param>
        /// <returns></returns>
        List<Entities.FormOperate> FormOperAll(string FormId, long UserId, List<int> roleIds);
        /// <summary>
        /// 获取本地单个操作按钮
        /// </summary>
        /// <param name="formOperate"></param>
        /// <returns></returns>
        Entities.FormOperate QryEntity(Entities.FormOperate formOperate);
    }
}
