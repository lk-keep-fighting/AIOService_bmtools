using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Forms.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{
    public interface IFormFieldAppService : IApplicationService
    {
        string GetQuerySql(QueryFormDataInput input);

        /// <summary>
        /// 通过指定Id获取表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        FormFieldDto GetFormFieldById(EntityDto<string> input);

        /// <summary>
        /// 通过指定FormId获取表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        PagedResultDto<FormFieldDto> GetFormFieldByFormId(QueryFormDataInput input);

        /// <summary>
        /// 通过给定条件获取FormField表单字段分页列表信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        PagedResultDto<FormFieldDto> GetPagedFormField(QueryInput input);

        /// <summary>
        /// 添加或更新FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        void CreatOrUpdateFormField(CreatOrUpdateFormFieldInput input);

        /// <summary>
        /// 删除FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        void DeleteFormField(EntityDto<string> input);

        /// <summary>
        /// 批量删除FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        void BatchDeleteFormField(List<string> input);

        /// <summary>
        /// 批量软删除FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        void BatchDeleteFormFieldsBySoft(List<string> input);
        List<FormFieldDto> QryAll(FormFieldsTableDto input);
        FormFieldDto Create(FormFieldDto input);
        // /// <summary>
        // /// 在表中创建字段
        // /// </summary>
        // /// <param name="tableName"></param>
        // /// <param name="input"></param>
        // void Create2(string tableName, AIOService.Core.Dto.FormFields input);
    }
}
