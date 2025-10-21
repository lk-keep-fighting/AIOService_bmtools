using Abp.Application.Services;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Files.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Files
{
   public interface IFileResourcesAppService : IApplicationService, ICrudAppService<FileResourceDto, string, QueryInput>
    {
    }
}
