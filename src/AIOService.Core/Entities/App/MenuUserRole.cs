using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioMenuUserRole")]
    public class MenuUserRole : Entity<long>
    {
        public string MenuId { get; set; }
        [ForeignKey("MenuId")]
        public AioMenu MenuEntity { get; set; }
        /// <summary>
        /// 可见用户
        /// </summary>
        /// <value></value>
        public long? UserId { get; set; }
        /// <summary>
        /// 可见角色
        /// </summary>
        /// <value></value>
        public int? RoleId { get; set; }
        [StringLength(36)]
        public string AppId { get; set; }
        [ForeignKey("AppId")]
        public AioApp AppEntity { get; set; }
        /// <summary>
        /// 角色类型type=1，管理员，可管理菜单，=2可见
        /// </summary>
        /// <value></value>
        public int Type { get; set; }
        /// <summary>
        /// 用户对于菜单的个细化配置，Json格式存储，前端读取转换
        /// </summary>
        public string Personalize { get; set; }
    }
}
