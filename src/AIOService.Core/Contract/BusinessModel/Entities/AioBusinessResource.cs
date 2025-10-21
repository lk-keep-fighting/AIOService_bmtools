using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 业务行为定义
    /// </summary>
    [Table("AioBusinessResource")]
    public class BusinessResource : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        /// <summary>
        /// 资源名称
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 业务对象名称
        /// </summary>
        /// <value></value>
        [StringLength(200)]
        public string Url { get; set; }
        /// <summary>
        /// 资源描述
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string Describe { get; set; }
        /// <summary>
        /// 资源对应的swagger描述json
        /// </summary>
        /// <value></value>
        [StringLength(500)]
        public string SwaggerInfo { get; set; }
        /// <summary>
        /// 资源类型
        /// </summary>
        /// <value></value>
        [StringLength(10)]
        public string Type { get; set; }

    }
}
