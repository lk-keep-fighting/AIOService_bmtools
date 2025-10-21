using Abp.Domain.Repositories;
using AIOService.Dto;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFormForeignKeyRepository : IRepository<FormForeignKey, string>
    {
        /// <summary>
        /// 删除（关系表未删除）
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        bool Delete(List<string> list);
        /// <summary>
        /// 查询表单关联关系
        /// </summary>
        /// <param name="ForeignFormId">外键表单</param>
        /// <param name="FormId">表单</param>
        /// <returns></returns>
        List<FormForeignKeyDto> QryFormForeignList(string ForeignFormId, string FormId);
        /// <summary>
        /// 查找外关联表和字段
        /// </summary>
        /// <param name="ForeignFormId"></param>
        /// <returns></returns>
        List<FormForeignKeyDto> FormForeignKeysList(string ForeignFormId);
        /// <summary>
        /// 查询所有关系
        /// </summary>
        /// <param name="TenantId"></param>
        /// <returns></returns>
        List<FormForeignKeyDto> ALLList(int? TenantId);
    }
}
