using System;
using System.Collections.Generic;
using System.Text;
using Abp.Domain.Repositories;

namespace AIOService.IRepositories
{
    public interface IAioViewRepository : IRepository<Entities.AioView, string>
    {
        /// <summary>
        /// 自定义交互界面
        /// 用户可自定义实现查询界面、数据维护界面、报表展示界面的任意拼接，实现系统界面的高度自定义
        /// </summary>
        /// <param name="formVisibility">主表</param>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        bool Create(Entities.AioView sysView, int? TenantId);
        /// <summary>
        /// 自定义交互界面
        /// 批量添加明细
        /// </summary>
        /// <param name="AIO_Sys_ViewDetail">明细</param>
        /// <returns></returns>
        bool CreateDetalist(List<Entities.AioViewPart> sys_ViewDetails, int? TenantId);
        /// <summary>
        /// 自定义交互界面
        /// </summary>
        /// <param name="AIO_Sys_View">主表</param>
        /// <param name="AIO_Sys_ViewDetail">明细</param>
        /// <returns></returns>
        bool ModifyList(Entities.AioView sys_View, int? TenantId);
        /// <summary>
        /// 删除主表+明细（业务删除）
        /// </summary>
        /// <param name="ID">主键</param>
        /// <returns></returns>
        bool Delete(List<string> IdLists);
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns></returns>
        bool DeleteDetails(List<int> IdLists);
        /// <summary>
        ///获取全部自定义交互界面
        /// </summary>
        /// <param name="UserId">当前用户</param>
        /// <param name="TenantId">当前租户</param>
        /// <returns></returns>
        List<Entities.AioView> QryALLList(long? UserId, int? TenantId);
        /// <summary>
        ///获取单个自定义交互界面信息
        /// </summary>
        /// <param name="Id">主表主键</param>
        /// <param name="TenantId">当前租户</param>
        /// <returns></returns>
        Entities.AioView QryALLById(string Id, int? TenantId);
    }
}
