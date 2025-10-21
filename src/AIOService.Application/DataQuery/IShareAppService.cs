using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.DataQuery
{
    public interface IShareAppService : IApplicationService
    {
        PagedResultWithStatisticsDto<JObject> Query(QryFormDataInput input);
    }
}