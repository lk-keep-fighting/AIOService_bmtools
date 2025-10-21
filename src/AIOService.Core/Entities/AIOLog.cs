using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioException")]
    public class AIOLog : CreationAuditedEntity, ISoftDelete
    {
        public string Msg { get; set; }
        public int LogType { get; set; }
        public string Detail { get; set; }
        public bool IsDeleted { get; set; }
    }
}
