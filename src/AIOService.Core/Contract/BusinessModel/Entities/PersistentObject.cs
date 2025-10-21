using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 持久化对象
    /// 完整的描述持久化相关的信息，不关注数据聚合展示，业务规则判断
    /// </summary>
    [Table("AioPersistentObject")]
    public class PersistentObject : Entity<string>, ISoftDelete
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        /// <summary>
        /// 持久化对象名称
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 对象类型
        /// 1-完全自定义表
        /// 10-自定义表，自动追加审计字段
        /// 2-受控表，不可改变表结构
        /// 21-受控表，可以添加列
        /// 3-视图对象，只能用于查询
        /// </summary>
        /// <value></value>
        public int Type { get; set; }
        /// <summary>
        /// 数据标识，对应表名，或其他存储结构的一级聚合根标识
        /// </summary>
        /// <value></value>
        [StringLength(30)]
        public string DataIndex { get; set; }
        [StringLength(30)]
        public string Version { get; set; }
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 备注描述，50个字段
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Memo { get; set; }
        /// <summary>
        /// 数据库名称，30个字段
        /// </summary>
        /// <value></value>
        [StringLength(30)]
        public string DataBase { get; set; }
        [InverseProperty("POEntity")]
        public virtual List<PersistentObjectField> Fields { get; set; }
    }
}
