using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.VisibilityStore.Visibility;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
    public interface IFormVisibilityRepository : IRepository<Entities.FormVisibility, long>
    {
        /// <summary>
        /// 创建标签并关联权限
        /// </summary>
        /// <param name="formVisibility"></param>
        /// <param name="userIds"></param>
        /// <param name="roleIds"></param>
        void Create(FormVisibility formVisibility, List<long> userIds, List<int> roleIds);
        /// <summary>
        /// 表单列，行可见范围；添加
        /// </summary>
        /// <param name="formVisibility">主表</param>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        // bool Create(Entities.FormVisibility formVisibility, int? TenantId);
        /// <summary>
        /// 表单列，行可见范围；添加明细
        /// </summary>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        // bool CreateDetalist(List<Entities.FormVisibilityDetail> formVisibilityDetailList, int? TenantId);
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ID">主键</param>
        /// <returns></returns>
        bool Delete(List<long> IdLists);
        /// <summary>
        /// 表单列，行可见范围；更新
        /// </summary>
        /// <param name="formVisibility">主表</param>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        bool ModifyList(Entities.FormVisibility formVisibility, int? TenantId);
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        List<Entities.FormVisibilityDetail> QryList(string FormId, string UserId, List<int> roleIds);
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        List<FormFilterDto> QryFilterList(string FormId, string UserId, List<int> roleIds);
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        List<Entities.FormVisibility> QryALLByFormIdList(string FormId, string UserId, List<int> roleIds);
        /// <summary>
        /// 根据Id获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        List<Entities.FormVisibility> QryALLByIdList(long Id, long UserId, List<int> roleIds);
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns></returns>
        bool DeleteDetails(List<long> IdLists);
        /// <summary>
        /// 更新单个明细
        /// </summary>
        /// <param name="formVisibilityDetail">明细实体</param>
        /// <returns>true,false</returns>
        bool ModifyDetail(Entities.FormVisibilityDetail formVisibilityDetail);
        /// <summary>
        /// 获取单个明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        // Entities.FormVisibilityDetail QryFormVisDetail(EntityDto<long> input);
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roldIds">当前登录用户所在的组</param>
        /// <returns></returns>
        //string QryALLByFormIdToJson(string FormId, string UserId, string[] roldIds);
        /// <summary>
        /// 根据Id获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        string QryALLByIdToJson(long Id, string UserId, List<int> roleIds);
        // /// <summary>
        // /// 根据TypeId获取表单相关行，列数据权限
        // /// </summary>
        // /// <param name="TypeId">标签类型  1:系统标签 2:用户标签</param>
        // /// <param name="UserId">当前登录用户</param>
        // /// <param name="roleIds">当前登录用户所在的组</param>
        // /// <returns></returns>
        // List<Entities.FormVisibility> QryALL(string FormId, int TypeId, long UserId, List<int> roleIds);
        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        /// <param name="FormId">表单Id</param>
        /// <returns></returns>
        List<Entities.FormVisibilityDetail> QryFormVisDetailList(List<long> VisIds, string FormId, long UserId, List<int> roleIds);
        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        ///<param name="FormId">表单Id</param>
        ///<param name="TypeId">1：系统标签  2：用户标签</param>
        ///<param name="listType">90:隐藏列  81:升序 82:降序</param>
        /// <returns></returns>
        List<Entities.FormVisibilityDetail> QryFormVisDetailList(List<long> VisIds, string FormId, List<int?> TypeId, List<string> listType, long UserId, List<int> roleIds);
        /// <summary>
        /// 根据TypeId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="listIds">ID集合</param>
        /// <param name="TypeId">标签类型  1:系统标签 2:用户标签</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        // List<Entities.FormVisibility> QryALL(string FormId, List<long> listIds, List<int?> TypeId, long UserId, List<int> roleIds);

        /// <summary>
        /// 根据TypeId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="listIds">ID集合</param>
        /// <param name="TypeId">标签类型  1:系统标签 2:用户标签</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        // List<Entities.FormVisibility> QryALL(string FormId, List<long> listIds, List<string> VisType, List<int?> TypeId, long UserId, List<int> roleIds);
        /// <summary>
        /// 根据表单Id,用户标签获取隐藏字段
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="listIds">ID集合</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        List<Entities.FormVisibilityDetail> QryVisFields(string FormId, List<long> listIds, long UserId, List<int> roleIds);
        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        ///<param name="FormId">表单Id</param>
        ///<param name="TypeId">1：系统标签  2：用户标签</param>
        ///<param name="listType">90:隐藏列  81:升序 82:降序 不包含</param>
        /// <returns></returns>
        // List<Entities.FormVisibilityDetail> QryFormVisDetails(List<long> VisIds, string FormId, List<int?> TypeId, List<string> listType, long UserId, List<int> roleIds);
        /// <summary>
        /// 根据TypeId获取表单相关行，列数据权限,（系统标签对创建人显示）
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="TypeId">标签类型  1:系统标签 2:用户标签</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        List<Entities.FormVisibility> QryALLList(string FormId, int TypeId, long UserId, List<int> roleIds);


        /// <summary>
        /// 根据TypeId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="TypeId">标签类型  1:系统标签 2:用户标签</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        // List<JObject> QryALLJObject(string FormId, int TypeId, long UserId, List<int> roleIds, int? TenantId);
        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        /// <param name="FormId">表单Id</param>
        /// <returns></returns>
        // List<JObject> QryFormVisDetailListJObject(List<long> VisIds, string FormId, long UserId, List<int> roleIds, int? TenantId);
        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        ///<param name="FormId">表单Id</param>
        ///<param name="TypeId">1：系统标签  2：用户标签</param>
        ///<param name="listType">90:隐藏列  81:升序 82:降序</param>
        /// <returns></returns>
        // List<JObject> QryFormVisDetailListJObject(List<long> VisIds, string FormId, List<int?> TypeId, List<string> listType, long UserId, List<int> roleIds, int? TenantId);


        /// <summary>
        /// 查询可见范围明细
        /// </summary>
        /// <param name="type">1-系统标签，2-用户标签</param>
        /// <param name="formId"></param>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        List<FormVisibilityDetail> QryVisbilityDetail(int type, string formId, long userId, List<int> roleIds, int? tenantId);
        /// <summary>
        /// 查询表单的数据标签明细条件
        /// </summary>
        /// <param name="type">1-系统标签，2用户标签</param>
        /// <param name="formIds"></param>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        List<FormVisibilityDetail> QryVisbilityDetail(int type, List<string> formIds, long userId, List<int> roleIds, int? tenantId);
        List<VisibilityDetail> QryVisbility(int type, List<string> formIds, long userId, List<int> roleIds);
    }
}
