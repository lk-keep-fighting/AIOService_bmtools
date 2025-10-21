using Abp.Application.Services;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Forms.Dto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms
{

    /// <summary>
    /// 表单打印
    /// </summary>
    public interface IFormPrintAppService : IApplicationService, ICrudAppService<FormPrintDto>
    {

    }
}
