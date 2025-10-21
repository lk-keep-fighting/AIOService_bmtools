using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 自定义表单信息
    /// </summary>
    [AutoMap(typeof(FormOperatesJurisdictionInputDto))]
    public class FormOperatesJurisdictionInputDto : EntityDto<int>
    {
        public FormOperatesJurisdictionInputDto()
        {
            VisibleUsers = new List<string>();
            VisibleGroup = new List<string>();
        }
        public List<string> VisibleUsers { get; set; }
        public List<string> VisibleGroup { get; set; }
        public string FormId { get; set; }
        public string Name { get; set; }
    }
}
