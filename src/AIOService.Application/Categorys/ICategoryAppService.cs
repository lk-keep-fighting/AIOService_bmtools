using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Categorys.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Categorys
{
    public interface ICategoryAppService : IApplicationService
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        CategoryDto Create(CategoryDto input);
        /// <summary>
        /// 删除(删除父级同时，删除子级)
        /// </summary>
        /// <param name="input">传Id</param>
        void Delete(EntityDto<string> input);
        /// <summary>
        /// 查询所有集合
        /// </summary>
        /// <param name="input">占不用传参数</param>
        /// <returns></returns>
        List<CategoryDto> QryAll(string PId);
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        CategoryDto Update(CategoryDto input);
        /// <summary>
        /// 获取单个分类实体,返回中包括所有子级集合
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        CategoryDto Get(EntityDto<string> input);
        /// <summary>
        /// 获取单个分类实体,不包含子级
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        CategoryDto QryModel(EntityDto<string> input);
        List<CategoryDto> GetSelectList(string pId, string qryStr, int topNum);
    }
}
