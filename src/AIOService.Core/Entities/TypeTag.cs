using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioTypeTag")]
    /// <summary>
    /// 类型标签
    /// </summary>
    public class TypeTag : Entity<string>, IPassivable
    {
        [Key]
        [MaxLength(20)]
        public override string Id { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// 上级编号
        /// </summary>
        [MaxLength(20)]
        public string PId { get; set; }
        [MaxLength(20)]
        public string Memo { get; set; }
        public bool IsActive { get; set; }
    }
}
