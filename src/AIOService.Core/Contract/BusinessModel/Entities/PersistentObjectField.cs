using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    [Table("AioPersistentObjectField")]
    public class PersistentObjectField : Entity<string>, ISoftDelete
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        /// <summary>
        /// 字段名称
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 数据类型
        /// number
        /// string
        /// date
        /// time
        /// bool
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string DataType { get; set; }
        /// <summary>
        /// 数据类型在数据库的描述，如string对应varchar
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string DataTypeInDb { get; set; }
        /// <summary>
        /// 数据长度，小数点长度在DataDecimalLength
        /// </summary>
        /// <value></value>
        public int DataLength { get; set; }
        /// <summary>
        /// 小数长度
        /// </summary>
        /// <value></value>
        public int DataDecimalLength { get; set; }
        [StringLength(100)]
        public string DefaultValue { get; set; }
        /// <summary>
        /// 数据标识，对应表名，或其他存储结构的一级聚合根标识
        /// </summary>
        /// <value></value>
        [StringLength(30)]
        public string DataIndex { get; set; }
        [StringLength(30)]
        public string Version { get; set; }
        /// <summary>
        /// 是否必须，类似于是否为null，但是否为null无法覆盖undefined、空值
        /// 如果是必须，则必须存储值，未传入可通过默认值赋值，若默认值Null，则报错
        /// </summary>
        /// <value></value>
        public bool IsRequired { get; set; }
        /// <summary>
        /// 是否为主键
        /// </summary>
        /// <value></value>
        public bool IsPrimaryKey { get; set; }
        /// <summary>
        /// 是否唯一值
        /// </summary>
        /// <value></value>
        public bool IsUnique { get; set; }
        /// <summary>
        /// 引用的外键列所属对象编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string RefPOId { get; set; }
        /// <summary>
        /// 引用的外键列编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string RefFieldId { get; set; }
        /// <summary>
        /// 当为视图对象时有值，为引用的外键所在表需要显示的字段编号
        /// 逗号分隔，最多可配置10个
        /// </summary>
        /// <value></value>
        [StringLength(369)]
        public string RefDisplayFieldIds { get; set; }
        /// <summary>
        /// 显示排序编号
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string OrderNo { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        /// <value></value>
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 备注描述，50个字段
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Memo { get; set; }
        /// <summary>
        /// 所属持久化对象编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string POId { get; set; }
        [ForeignKey("POId")]
        public PersistentObject POEntity { get; set; }
    }
}


