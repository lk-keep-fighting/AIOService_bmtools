using Abp.Application.Services;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Tags
{
    public interface ITagAppService : IApplicationService, ISyncData<Tag>
    {
    }
}
