using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Forms.Dto;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AIOService.Forms
{
    /// <summary>
    /// 自定义表单服务
    /// </summary>
    public interface IFormAppService : IApplicationService
    {

        ///// <summary>
        ///// 通过给定条件获取Form表单分页列表信息
        ///// </summary>
        ///// <param name="input"></param>
        ///// <returns></returns>
        //PagedResultDto<FormDto> GetPagedForms(QueryInput input);
        /// <summary>
        /// 创建表单及表结构
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        // FormDto TemplateDownloadForm(AIOService.Core.Dto.FormDto input);

        /// <summary>
        /// 删除Form表单信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        void DeleteForm(EntityDto<string> input);


        /// <summary>
        /// 获取数据库所有表名
        /// </summary>
        /// <returns>name集合</returns>
        List<JObject> GetTables(string connectionId);
        List<JObject> GetTableFields(string FormId);
        /// <summary>
        /// 通过指定Id获取Form表单信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        FormDto Get(EntityDto<string> input);
    }
}
