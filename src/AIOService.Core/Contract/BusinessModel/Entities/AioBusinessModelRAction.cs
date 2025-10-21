using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 业务对象关系
    /// </summary>
    [Table("AioBusinessModel_R_Action")]
    public class BusinessModelRAction : Entity<long>
    {
        [StringLength(36)]
        public string ModelId { get; set; }

        [StringLength(36)]
        public string ActionId { get; set; }
    }
}
