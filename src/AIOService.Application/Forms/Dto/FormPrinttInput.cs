using Abp.Application.Services.Dto;
using Abp.AutoMapper;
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
    [AutoMap(typeof(FormPrint))]
    public class FormPrintDto : EntityDto
    {
        public string Name { get; set; }
        public string FormId { get; set; }
        /// <summary>
        /// 打印模板类型
        /// XLSX
        /// </summary>
        /// <value></value>
        public string TemplateType { get; set; }
        /// <summary>
        /// 打印模板
        /// </summary>
        /// <value></value>
        public string Template { get; set; }
        /// <summary>
        /// 打印的样式配置
        /// </summary>
        /// <value></value>
        public string Style { get; set; }
    }
}
