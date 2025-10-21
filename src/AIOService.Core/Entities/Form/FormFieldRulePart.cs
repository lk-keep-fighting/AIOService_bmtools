using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 字段值，配置索引
    /// </summary>
    [Table("AioFormFieldRulePart")]
    public class FormFieldRulePart : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get; set; }
        [MaxLength(36)]
        public string FormId { get; set; }
        [MaxLength(36)]
        public string FieldId { get; set; }
        public string PartValue { get; set; }
        public int Index { get; set; }
        public int? TenantId { get; set; }
    }
}
