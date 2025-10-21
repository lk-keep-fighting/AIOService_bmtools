using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单可见范围关联的用户或角色权限
    /// </summary>
    [Table("AioFormVisibilityUserRole")]
    public class FormVisibilityUserRole : FullAuditedEntity<long>
    {
        public long FormVisibilityId { get; set; }
        public long? UserId { get; set; }
        [ForeignKey("UserId")]
        public User UserEntity { get; set; }
        public int? RoleId { get; set; }
        [ForeignKey("RoleId")]
        public Role RoleEntity { get; set; }
    }
}