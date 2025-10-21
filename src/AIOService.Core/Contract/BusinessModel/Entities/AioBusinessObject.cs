using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    [Table("AioBusinessObject")]
    public class BusinessObject : Entity<string>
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
        /// 对象类型
        /// bm-业务模型
        /// vo-视图对象
        /// dto-传输对象
        /// action-业务行为、操作
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string Type { get; set; }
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
    }
}
