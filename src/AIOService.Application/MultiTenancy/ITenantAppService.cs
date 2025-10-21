using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.MultiTenancy.Dto;
using AIOService.Dto;

namespace AIOService.MultiTenancy
{
    public interface ITenantAppService : IApplicationService, ICrudAppService<TenantListDto, int, QueryInput, CreateTenantInput, TenantListDto, TenantListDto>
    {
        ListResultDto<TenantListDto> GetTenants();

        Task CreateTenant(CreateTenantInput input);
    }
}
