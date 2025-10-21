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
    public interface IFormViewAppService : IApplicationService
    {
        // /// <summary>
        // /// 查询视图
        // /// </summary>
        // /// <param name="labelId">数据标签编号</param>
        // /// <param name="viewType">视图类型，0-列表，100~200</param>
        // /// <returns></returns>
        // List<JObject> QryView(int labelId,int viewType);
        PagedResultDto<JObject> QryPagedFormDatas(QryFormDataInput input);
    }
}
