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
    [AbpAuthorize]
    public class ConfigurationAppService : AIOServiceAppServiceBase, IConfigurationAppService
    {
        IRepository<AioConfig, string> _configRepo;
        public ConfigurationAppService(IRepository<AioConfig, string> configRepo)
        {
            _configRepo = configRepo;
        }
        public async Task ChangeUiTheme(ChangeUiThemeInput input)
        {
            await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
        }

        public AioConfigDto Get(EntityDto<string> input)
        {
            var entity = _configRepo.FirstOrDefault(input.Id);
            return ObjectMapper.Map<AioConfigDto>(entity);
        }

        public PagedResultDto<AioConfigDto> GetAll(PagedAndSortedResultRequestDto input)
        {
            var l = _configRepo.GetAll().OrderBy(x => x.Env);
            var res = new PagedResultDto<AioConfigDto>(l.Count(), ObjectMapper.Map<List<AioConfigDto>>(l.Skip(input.SkipCount).Take(input.MaxResultCount).ToList()));
            return res;
        }

        public AioConfigDto Create(AioConfigDto input)
        {
            var dto = _configRepo.Insert(ObjectMapper.Map<AioConfig>(input));
            return ObjectMapper.Map<AioConfigDto>(dto);
        }

        public AioConfigDto Update(AioConfigDto input)
        {
            var dto = _configRepo.Update(ObjectMapper.Map<AioConfig>(input));
            return ObjectMapper.Map<AioConfigDto>(dto);
        }

        public void Delete(EntityDto<string> input)
        {
            _configRepo.Delete(input.Id);
        }
    }
}
