using System.Threading.Tasks;
using Abp.Application.Services;
using AIOService.Sessions.Dto;

namespace AIOService.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
