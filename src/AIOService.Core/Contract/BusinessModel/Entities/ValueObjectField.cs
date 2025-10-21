using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    [Table("AioValueObjectField")]
    public class ValueObjectField : Entity<string>, ISoftDelete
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
        /// 业务指定的默认值
        /// 可通过自动生成函数生成满足业务规则的值
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string DefaultValue { get; set; }
        /// <summary>
        /// 数据标识，对应英文代码
        /// </summary>
        /// <value></value>
        [StringLength(30)]
        public string DataIndex { get; set; }
        [StringLength(30)]
        public string Version { get; set; }
        /// <summary>
        /// 业务定义的是否必须，类似于是否为null，但是否为null无法覆盖undefined、空值
        /// 如果是必须，则必须存储值，未传入可通过默认值赋值，若默认值Null，则报错
        /// </summary>
        /// <value></value>
        public bool IsRequired { get; set; }
        /// <summary>
        /// 业务定义的是否为唯一值，与poField的定义可以不一致
        /// 可用于值自动生成函数、唯一判断函数来处理业务
        /// </summary>
        /// <value></value>
        public bool IsUnique { get; set; }
        /// <summary>
        /// 映射类型
        /// object-类型为对象，RefVOId为引用的VOId
        /// field-类型为字段
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string FieldType { get; set; }
        /// <summary>
        /// 映射的voId
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string RefVOId { get; set; }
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
        /// 所属值对象
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string VOId { get; set; }
    }
}


