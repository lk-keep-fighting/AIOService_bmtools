using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface ICategoryRepository : IRepository<Entities.Category, string>
    {
        /// <summary>
        /// 删除(删除父级同时，删除子级)
        /// </summary>
        /// <param name="input">传Id</param>
        /// <returns></returns>
        bool Delete(EntityDto<string> input, int? TenantId, out string Msg);
        /// <summary>
        /// 获取子级ID
        /// </summary>
        /// <param name="input">传Id</param>
        /// <returns></returns>
        List<string> GetChildrenByIds(EntityDto<string> input, int? TenantId);
        /// <summary>
        /// 根据Id查询实体，不根据状态和租户查询
        /// </summary>
        /// <param name="Id">分类Id</param>
        /// <returns></returns>
        Category GetCategory(string Id);
    }
}
