using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using AIOService.Dto;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 业务基础对象
    /// </summary>
    public class BaseObjectDto<T>
    {
        [StringLength(36)]
        public string Id { get; set; }
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(50)]
        public string Code { get; set; }
        /// <summary>
        /// 对象类型，base、baseInput、baseOutput、store、form、table、query
        /// 无论哪种对象，这里只是对对象进行描述，对象的相应扩展能力，通过勾选项扩展
        /// 如，对于store对象，勾选动态创建表，会实时在数据库创建表
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string TypeId { get; set; }
        /// <summary>
        /// 查询方式
        /// 0：默认
        /// sql-view：sql视图，会作为嵌套表查询，同时还会解析字段的join关系追加
        /// sql：直接执行sql
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string QueryType { get; set; }
        /// <summary>
        /// 查询配置
        /// </summary>
        /// <value></value>
        public string QueryConfig { get; set; }
        /// <summary>
        /// 继承对象编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string InheritObjectId { get; set; }
        [StringLength(30)]
        public string Version { get; set; }
        /// <summary>
        /// 是否需要存储
        /// </summary>
        /// <value></value>
        public bool IsStore { get; set; }
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 是否已发布
        /// </summary>
        /// <value></value>
        public bool IsPublished { get; set; }
        /// <summary>
        /// 备注描述，50个字段
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Memo { get; set; }
        public T Props { get; set; }
        public virtual List<BaseObjectFieldDto<T>> Fields { get; set; }
    }
}
