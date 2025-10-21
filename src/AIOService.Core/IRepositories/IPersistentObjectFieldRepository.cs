using System;
using System.Collections.Generic;
using System.Text;
using Abp.Domain.Repositories;
using AIOService.BusinessModelStore.BusinessModels;
using AIOService.Entities;

namespace AIOService.IRepositories
{
    public interface IPersistentObjectFieldRepository : IRepository<PersistentObjectField, string>
    {
        /// <summary>
        /// 获取FormField实体
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Entities.FormField GetFormField(string Id);
        /// <summary>
        /// 获取FormField集合
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        List<Entities.FormField> GetFormFieldALL(string FormId);
        /// <summary>
        /// 获取FormField集合
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        List<Entities.FormField> FormFieldALLByIsDeleted(string FormId);
        /// <summary>
        /// 获取表单的sql查询语句
        /// </summary>
        /// <param name="FormId"></param>
        /// <returns></returns>
        string GetFormData(string FormId, string InputStr);
    }
}
