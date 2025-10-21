using Abp.Application.Services.Dto;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
    public interface IAioViewAppService
    {
        /// <summary>
        /// 用户可自定义实现查询界面、数据维护界面、报表展示界面的任意拼接，实现系统界面的高度自定义。
        /// </summary>
        /// <param name="input">主表，明细</param>
        /// <returns>true,false</returns>
        // bool CreateList(AioViewDto input);
        /// <summary>
        /// 批量添加明细
        /// </summary>
        /// <param name="input">明细</param>
        /// <returns>true,false</returns>
        // bool CreateDetails(List<AioViewPartDto> input);
        /// <summary>
        /// 表单列，行可见范围；主表，明细批量更新。明细不传值，则只添加主表
        /// </summary>
        /// <param name="input">主表,明细</param>
        /// <returns></returns>
        // bool ModifyList(AioViewDto input);
        /// <summary>
        /// 批量删除主单+明细
        /// </summary>
        /// <param name="input">主表，主键ID集合</param>
        /// <returns>true,fasle</returns>
        // void Delete(List<string> IdLists);
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns>true,false</returns>
        // void DeleteDetails(List<int> IdLists);
        /// <summary>
        /// 获取全部自定义交互界面信息
        /// </summary>
        /// <returns></returns>
        // List<AioView> QryAll();
        /// <summary>
        /// 根据值获取单个自定义交互界面信息
        /// </summary>
        /// <returns></returns>
        // AioView QryEntity(EntityDto<string> input);
    }
}
