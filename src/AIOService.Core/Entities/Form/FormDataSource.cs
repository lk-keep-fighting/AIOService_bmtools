using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioFormDataSource")]
    public class FormDataSource : AuditedEntity
    {
        [MaxLength(30)]
        public string Name { get; set; }
        public int FieldId { get; set; }
        /// <summary>
        /// 共享范围，[{id:'1',type:'person',},{id:'g1',type:'org']
        /// </summary>
        public string ShareTo { get; set; }
    }
}
