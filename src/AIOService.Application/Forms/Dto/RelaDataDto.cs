using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Dto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
    public class RelaDataDto 
    {
        public string FormId { get; set; }
        public string _id { get; set; }
        public Column[] SourceColumn { get; set; }
        public Column[] TagColumn { get; set; }
        public string type { get; set; }
        public Form Form { get; set; }
        public List<FormFieldDto> FormField { get; set; }
        public PagedResultDto<JObject> FormData { get; set; }
    }
}
