using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{  /// <summary>
   /// 可见范围表
   /// </summary>
    [Table("AioFormVisibility")]
    public class FormVisibility: Entity<long>
    {
        public FormVisibility() {
            FormVisibilityDetails = new List<FormVisibilityDetail>();
        }
        [MaxLength(40)]
        public string Name { get; set; }
        [Required]
        public string FormId { get; set; }

        //[ForeignKey("FormId")]
        //public Form FormEntity { get; set; }

        public string VisibleUsers { get; set; }

        public string VisibleGroup { get; set; }

        public bool? IsDefault { get; set; }   //是否加载项

        public int? TypeId { get; set; }  //1:系统标签,2:用户标签

        public int? OrderNo { get; set; }  //排序

        public long? CreatorUserId { get; set; }   //创建人

        public DateTime? CreationTime { get; set; }  //创建时间

        public List<FormVisibilityDetail> FormVisibilityDetails { get; set; }
        /// <summary>
        /// 可见范围关联的用户
        /// </summary>
        /// <value></value>
        public virtual List<FormVisibilityUserRole> FormVisibilityUserRoles { get; set; }
    }
}
