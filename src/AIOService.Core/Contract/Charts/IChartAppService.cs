using System.Collections.Generic;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
namespace AIOService.ChartStore.Charts
{
    public interface IChartAppService : IApplicationService, ICrudAppService<ChartDto, string>
    {

    }
}