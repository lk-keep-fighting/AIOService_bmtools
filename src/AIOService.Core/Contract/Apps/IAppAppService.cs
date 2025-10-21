using System.Collections.Generic;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
namespace AIOService.AppStore.Apps
{
    public interface IAppAppService : IApplicationService, ICrudAppService<AioAppDto, string>
    {

    }
}