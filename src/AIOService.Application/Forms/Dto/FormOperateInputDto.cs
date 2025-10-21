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
    [AutoMap(typeof(FormOperateInputDto))]
    public class FormOperateInputDto : EntityDto<int>
    {
        /// <summary>
        /// 表单Id
        /// </summary>
        public string FormId { get; set; }
    }
}
