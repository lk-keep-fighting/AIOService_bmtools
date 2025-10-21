using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Forms.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{
    public interface IFormVisibilityAppService : IApplicationService
    {
        List<Entities.FormVisibilityDetail> QryList(GetFormDataByFormIdInput input);
        /// <summary>
        /// 表单列，行可见范围. 主表，明细批量添加。明细不传值，则只添加主表
        /// </summary>
        /// <param name="input">主表，明细</param>
        /// <returns>true,false</returns>
        bool CreateList(FormVisibilityDto input);
        /// <summary>
        /// 批量添加,编辑明细；编辑主单
        /// </summary>
        /// <param name="input">明细</param>
        /// <returns>true,false</returns>
        // bool CreateDetails(List<FormVisibilityDetailDto> input);
        /// <summary>
        /// 表单列，行可见范围；主表，明细批量更新。明细不传值，则只添加主表
        /// </summary>
        /// <param name="input">主表,明细</param>
        /// <returns></returns>
        bool ModifyList(FormVisibilityDto input);
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="input">主表，主键ID</param>
        /// <returns></returns>
        void Delete(List<long> IdLists);
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// 返回主表+明细集合
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <returns></returns>
        List<Entities.FormVisibility> QryALLByFormIdList(GetFormDataByFormIdInput input);
        /// <summary>.
        /// 根据Id获取表单相关行，列数据权限
        /// 返回主表+明细集合
        /// </summary>
        /// <param name="Id">主键ID</param>
        /// <returns></returns>
        List<Entities.FormVisibility> QryALLByIdList(EntityDto<long> input);
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns>true,false</returns>
        void DeleteDetails(List<long> IdLists);
        /// <summary>
        /// 修改明细
        /// </summary>
        /// <param name="input">明细主键</param>
        void ModifyDetail(FormVisibilityDetailDto input);
        /// <summary>
        /// 获取单个明细
        /// </summary>
        /// <param name="input">明细ID</param>
        /// <returns>FormVisibilityDetail类</returns>
        Entities.FormVisibilityDetail QryFormVisDetail(EntityDto<long> input);
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="UserTeams">当前登录用户所在的组</param>
        /// <returns></returns>
        //string QryALLByFormIdToJson(GetFormDataByFormIdInput input);
        /// <summary>
        /// 获取标签
        /// </summary>
        /// <param name="TypeId">标签类型  1：系统标签  2：用户标签</param>
        /// <returns></returns>
        List<FormVisibility> QryALL(QueryFormVisInput input);
        /// <summary>
        /// 获取系统标签
        /// </summary>
        /// <returns></returns>
        List<FormVisibility> QrySysTags(string formId);
        /// <summary>
        /// 获取用户自定义标签
        /// </summary>
        /// <returns></returns>
        List<FormVisibility> QryUserTags(string formId);
        /// <summary>
        /// 查询表单系统标签明细
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        List<FormVisibilityDetail> QrySysTagDetail(string formId);
    }
}
