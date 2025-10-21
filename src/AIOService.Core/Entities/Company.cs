using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 公司信息
    /// </summary>
    [Table("AioCompany")]
    public class Company : Entity<string>
    {
        [StringLength(36)]
        [Column("_id")]
        public override string Id { get; set; }
        public string Name { get; set; }
        public string TypeId { get; set; }
        /// <summary>
        /// 管理员
        /// </summary>
        /// <value></value>
        public long UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual Authorization.Users.User UserEntity { get; set; }
    }
}
