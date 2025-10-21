using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Tags.Dto
{
    public class TagListItemDto:EntityDto<string>
    {
        public string Name { get; set; }
        public string PId { get; set; }
    }
}
