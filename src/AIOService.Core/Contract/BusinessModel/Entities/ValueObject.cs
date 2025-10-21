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
    [Table("AioValueObject")]
    public class ValueObject : Entity<string>, ISoftDelete
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        /// <summary>
        /// 对象名称
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 数据标识，对应英文代码
        /// </summary>
        /// <value></value>
        [StringLength(30)]
        public string DataIndex { get; set; }
        [StringLength(36)]
        public string MappingPOId { get; set; }
        [ForeignKey("MappingPOId")]
        public PersistentObject MappingPOEntity { get; set; }
        [StringLength(30)]
        public string Version { get; set; }
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 备注描述，50个字段
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Memo { get; set; }
    }
}
