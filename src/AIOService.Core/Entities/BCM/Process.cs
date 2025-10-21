using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace AIOService.Entities
{
    [Table("AIO_Process")]
    public class Process : FullAuditedEntity<string>
    {
        public Process()
        {
        }
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [ForeignKey("NextProcessId")]
        public virtual Process NextProcessEntity { get; set; }
        [StringLength(36)]
        public string NextProcessId { get; set; }
        /// <summary>
        /// 事务级别
        /// </summary>
        /// <value>The transaction level.</value>
        public int TransactionLevel { get; set; }

        public virtual List<ProcessNode> ProcessNodes { get; set; }
    }
}
