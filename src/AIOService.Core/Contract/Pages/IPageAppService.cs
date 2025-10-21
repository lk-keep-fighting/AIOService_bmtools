using System.Collections.Generic;
using Abp.Application.Services;
namespace AIOService.PageStore.Pages
{
    public interface IPageAppService : IApplicationService, ICrudAppService<PageDto, string, QueryPageInput>
    {

    }
}