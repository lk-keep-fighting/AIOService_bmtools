using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Newtonsoft.Json.Linq;

namespace AIOService.Dto
{
    public class PagedDataWithFieldDto
    {
        public List<FormFieldDto> Fields { get; set; }
        public PagedResultDto<JObject> Datas { get; set; }
    }
}
