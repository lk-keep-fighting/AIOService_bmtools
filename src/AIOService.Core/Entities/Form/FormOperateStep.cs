using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单操作按钮
    /// </summary>
    [Table("aioformoperatestep")]
    public class FormOperateStep : Entity<long>
    {
        ///// <summary>
        ///// 按钮名称
        ///// </summary>
        //[MaxLength(50)]
        //public string Id { get; set; }

        public long OperateId { get; set; }

        //[ForeignKey("FormId")]
        //public Form FormEntity { get; set; }
        /// <summary>
        /// 操作代码，主要用作前端方便鉴权
        /// </summary>
        public long PId { get; set; }
        /// <summary>
        /// 操作类型,proc,api
        /// </summary>
        public int OrderNo { get; set; }


        [Column("Is_deleted")]
        /// <summary>
        /// Gets or sets the is deleted.
        /// </summary>
        /// <value>The is deleted.</value>
                public bool IsDeleted { get; set; }

    }
}
