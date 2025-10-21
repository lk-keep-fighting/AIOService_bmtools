using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Categorys.Dto
{
    [AutoMap(typeof(Category))]
    public class CategoryDto : EntityDto<string>
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PId { get; set; }
        public int? TenantId { get; set; }
        public int? OrderNo { get; set;}
        public string IconFile { get; set; }
        public List<CategoryDto> Children { get; set; }
    }
}
