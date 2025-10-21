using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using AIOService.Entities;
using Abp.Application.Services.Dto;
using AIOService.Dto;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 表单字段行，列可见范围明细
    /// </summary>
    [AutoMap(typeof(FormVisibility))]
    public class FormVisibilityDto: EntityDto
    {
        public FormVisibilityDto()
        {
            FormVisibilityDetailDto = new List<FormVisibilityDetailDto>();
        }
        public string FormId { get; set; }
        public string Name { get; set; }
        public bool IsDefault { get; set; }   //是否加载项
        public int TypeId { get; set; }  //1:系统标签,2:用户标签
        public int OrderNo { get; set; }  //排序
        public List<string> VisibleUsers { get; set; }
        public List<string> VisibleGroup { get; set; }
        public List<FormVisibilityDetailDto> FormVisibilityDetailDto { get; set; }   //表单字段行，列可见范围明细
    }
}
