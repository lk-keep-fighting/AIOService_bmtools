using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 分类表
    /// </summary>
    [Table("AioCategories")]
    public class Category : Entity<string>, IMayHaveTenant, ISoftDelete
    {
        [MaxLength(36)]
        public override string Id { get; set; }
        [MaxLength(50)]
        public string Name { get; set; }
        [MaxLength(20)]
        public string PId { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public int? TenantId { get; set; }
        public bool IsDeleted { get; set; }
        public int OrderNo { get; set; }   //排序
        [MaxLength(150)]
        public string IconFile { get; set; }   //图标

    }
}
