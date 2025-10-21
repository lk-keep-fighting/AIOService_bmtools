using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    [AutoMap(typeof(FormField))]
    public class FormFieldLayoutDto : EntityDto<string>
    {
        public string Id { get; set; }

        public int? X { get; set; }
        public int? Y { get; set; }
        public int? W { get; set; }
        public int? H { get; set; }
    }
}
