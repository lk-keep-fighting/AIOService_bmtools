using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 业务对象关系
    /// </summary>
    [Table("AioBusinessObject_R")]
    public class BusinessObjectRelation : Entity<long>
    {
        [StringLength(36)]
        public string ParentId { get; set; }

        [StringLength(36)]
        public string ChildId { get; set; }
    }
}
