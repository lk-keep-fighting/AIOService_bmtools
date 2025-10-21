using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System.ComponentModel.DataAnnotations;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 自定义表单信息
    /// </summary>
    [AutoMap(typeof(FormOperateStep))]
    public class FormOperatesStepDto : EntityDto<long>
    {

        public long OperateId { get; set; }

        //[ForeignKey("FormId")]
        //public Form FormEntity { get; set; }
        /// <summary>
        /// 操作代码，主要用作前端方便鉴权
        /// </summary>
        public long PId { get; set; }
        /// <summary>
        /// 操作类型,proc,api
        /// </summary>
        public int OrderNo { get; set; }
    }
}
