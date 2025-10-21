using System.Collections.Generic;
using Abp.Application.Services;
namespace AIOService.PageStore.Pages
{
    public interface IPageEngineAppService : IApplicationService, ICrudAppService<PageEngineDto, string>
    {

    }
}