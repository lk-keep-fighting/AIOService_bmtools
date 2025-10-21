using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using AIOService.ConfigStore.Configs;
using AIOService.Configuration.Dto;

namespace AIOService.Configuration
{
    public class OpenConfigurationAppService : AIOServiceAppServiceBase
    {
        IRepository<AioConfig, string> _configRepo;
        public OpenConfigurationAppService(IRepository<AioConfig, string> configRepo)
        {
            _configRepo = configRepo;
        }

        public AioConfigDto GetLoginPage()
        {
            var entity = _configRepo.FirstOrDefault("login-page");
            return ObjectMapper.Map<AioConfigDto>(entity);
        }
    }
}
