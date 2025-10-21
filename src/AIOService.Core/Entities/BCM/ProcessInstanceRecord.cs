using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIOService.Entities
{
    [Table("AIO_ProcessInstanceRecord")]
    public class ProcessInstanceRecord: EntityBaseString36
    {
        public ProcessInstanceRecord()
        {
        }
        [ForeignKey("ProcessInstanceId")]
        public virtual ProcessInstance ProcessInstanceEntity { get; set; }
        [StringLength(36)]
        public string ProcessInstanceId { get; set; }
        /// <summary>
        /// 节点描述
        /// </summary>
        /// <value>The name of the node.</value>
        [StringLength(50)]
        public string NodeDescription { get; set; }
        /// <summary>
        /// 节点输出结果
        /// </summary>
        /// <value>The node result.</value>
        public string NodeOutput { get; set; }
        /// <summary>
        /// 是否执行成功
        /// </summary>
        /// <value><c>true</c> if is success; otherwise, <c>false</c>.</value>
        [DefaultValue(false)]
        public bool IsSuccess { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        /// <value>The error info.</value>
        public string ErrorInfo { get; set; }
    }
}
