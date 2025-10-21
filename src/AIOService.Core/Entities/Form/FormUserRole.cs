using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单关联的用户或角色权限
    /// </summary>
    [Table("AioFormUserRole")]
    public class FormUserRole : FullAuditedEntity<long>
    {
        [MaxLength(36)]
        public string FormId { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        [ForeignKey("FormId")]
        public Entities.Form FormEntity { get; set; }
        public long? UserId { get; set; }
         [ForeignKey("UserId")]
        public User UserEntity { get; set; }
        public int? RoleId { get; set; }
         [ForeignKey("RoleId")]
        public Role RoleEntity { get; set; }
        /// <summary>
        /// 权限分类，1-管理员，2-可见
        /// </summary>
        /// <value></value>
        public int Type { get; set; }
    }
}