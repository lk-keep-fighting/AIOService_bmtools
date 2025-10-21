using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 业务行为定义
    /// </summary>
    [Table("AioBusinessAction")]
    public class BusinessAction : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        /// <summary>
        /// 业务对象名称
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 路由路径
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string RoutePath { get; set; }
        /// <summary>
        /// 完整路由生成模板
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string RouteTpl { get; set; }
        /// <summary>
        /// 行为类型
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string Type { get; set; }

    }
}
