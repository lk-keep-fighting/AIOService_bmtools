using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIOService.Entities
{
    [Table("AIO_ProcessInstance")]
    public class ProcessInstance: EntityBaseString36
    {
        public ProcessInstance()
        {
        }
        [ForeignKey("ProcessId")]
        public virtual Process ProcessEntity { get; set; }
        /// <summary>
        /// 业务规则编号
        /// </summary>
        /// <value>The process identifier.</value>
        [StringLength(36)]
        public string ProcessId { get; set; }
        /// <summary>
        /// 当前节点实体
        /// </summary>
        /// <value>The process node entity.</value>
        public virtual ProcessNode ProcessNodeEntity { get; set; }
        /// <summary>
        /// 当前节点编号
        /// </summary>
        /// <value>The current node identifier.</value>
        [StringLength(36)]
        public string CurrentNodeId { get; set; }
        /// <summary>
        /// 是否执行完成
        /// </summary>
        /// <value><c>true</c> if is over; otherwise, <c>false</c>.</value>
        [DefaultValue(false)]
        public bool IsOver { get; set; }
        /// <summary>
        /// 是否执行成功
        /// </summary>
        /// <value><c>true</c> if is success; otherwise, <c>false</c>.</value>
        [DefaultValue(false)]
        public bool IsSuccess { get; set; }

        public virtual List<ProcessInstanceRecord> ProcessInstanceRecords { get; set; }
    }
}
