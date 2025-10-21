using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单报表
    /// </summary>
    [Table("AioFormPrint")]
    public class FormPrint : Entity
    {
        public FormPrint()
        {
        }
        /// <summary>
        /// 模板名称
        /// </summary>
        /// <value></value>
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(36)]
        public string FormId { get; set; }
        /// <summary>
        /// 打印模板类型
        /// XLSX
        /// </summary>
        /// <value></value>
        [MaxLength(10)]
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
