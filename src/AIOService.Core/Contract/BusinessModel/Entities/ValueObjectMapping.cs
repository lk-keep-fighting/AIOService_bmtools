using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 值对象，基于持久化对象
    /// 关注业务聚合、规则判断需求
    /// </summary>
    [Table("AioValueObjectMapping")]
    public class ValueObjectMapping : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [StringLength(36)]
        public string VOFieldId { get; set; }
        /// <summary>
        /// 映射的poFieldId
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string MappingPOFieldId { get; set; }
        /// <summary>
        /// 为引用的外键所在表需要显示的字段编号
        /// 逗号分隔，最多可配置10个
        /// </summary>
        /// <value></value>
        [StringLength(369)]
        public string RefDisplayPOFieldIds { get; set; }
    }
}
