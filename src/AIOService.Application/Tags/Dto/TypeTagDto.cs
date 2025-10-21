using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Tags.Dto
{
    [AutoMap(typeof(TypeTag))]
    public class TypeTagDto : EntityDto<string>
    {
        public string Name { get; set; }
        /// <summary>
        /// 上级编号
        /// </summary>
        public string PId { get; set; }
        public string Memo { get; set; }
        public bool IsActive { get; set; }
    }
}
