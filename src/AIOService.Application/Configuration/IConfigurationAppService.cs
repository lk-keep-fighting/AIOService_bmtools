using System.Threading.Tasks;
using Abp.Application.Services;
using AIOService.ConfigStore.Configs;
using AIOService.Configuration.Dto;

namespace AIOService.Configuration
{
    public interface IConfigurationAppService : IApplicationService, ICrudAppService<AioConfigDto, string>
    {
        Task ChangeUiTheme(ChangeUiThemeInput input);
    }
}
