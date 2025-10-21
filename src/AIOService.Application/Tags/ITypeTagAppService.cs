using Abp.Application.Services;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Interface;
using AIOService.Tags.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Tags
{
    public interface ITypeTagAppService : IApplicationService, ISyncData<TypeTag>, ICrudAppService<TypeTagDto, string, QueryInput>, ISelectService<TypeTagDto>
    {
    }
}
