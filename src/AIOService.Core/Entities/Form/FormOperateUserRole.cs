using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using AIOService.Authorization.Roles;
using AIOService.Authorization.Users;
using Newtonsoft.Json;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单关联的用户或角色权限
    /// </summary>
    [Table("AioFormOperateUserRole")]
    public class FormOperateUserRole : FullAuditedEntity<long>
    {
        [MaxLength(36)]
        public long OperateId { get; set; }
        [JsonIgnore]
        [ForeignKey("OperateId")]
        public Entities.FormOperate OperateEntity { get; set; }
        [MaxLength(36)]
        public string FormId { get; set; }
        [JsonIgnore]
        [ForeignKey("FormId")]
        public Entities.Form FormEntity { get; set; }
        public long? UserId { get; set; }
        [ForeignKey("UserId")]
        public User UserEntity { get; set; }
        public int? RoleId { get; set; }
        [ForeignKey("RoleId")]
        public Role RoleEntity { get; set; }
    }
}