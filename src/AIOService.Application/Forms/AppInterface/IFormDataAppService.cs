using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Forms.Dto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{

    /// <summary>
    /// 自定义表单数据服务
    /// </summary>
    public interface IFormDataAppService : IApplicationService //, ICrudAppService<FormDataDto, string, QueryFormDataInput>
    {
        /// <summary>
        /// 通过指定主键Id获取表单数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        PagedResultDto<JObject> GetFormDataById(QryFormDataByIdInput input);
        /// <summary>
        /// 添加FormData表单数据
        /// </summary>
        /// <param name="input">
        /// FormId:必要字段
        /// _id:自定义主键则为必要字段,否则可为空
        /// FormData:表单数据json字符串
        /// </param>
        /// <returns></returns>
        void CreatFormData(FormDataEditInput input);
        // JObject QryFormDataEntity(QryFormDataByIdInput input);
        JObject QryRelaField(FormRelaEditDto input, int? TenantId);
        /// <summary>
        /// 下载数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        bool CreateOrUpdate(JObject input);
    }
}
