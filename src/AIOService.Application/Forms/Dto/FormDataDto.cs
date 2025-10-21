using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Dto;
using AIOService.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 自定义表单数据实体
    /// </summary>
    public class FormDataDto : EntityDto<string>
    {
        /// <summary>
        /// 表单模板Id
        /// </summary>
        [Required]
        public string FormId { get; set; }

        /// <summary>
        /// 表单信息
        /// </summary>
        public FormDto Form { get ; set; }

        /// <summary>
        /// 表单数据
        /// </summary>
        public PagedResultDto<JObject> FormData { get; set; }
    }

}
