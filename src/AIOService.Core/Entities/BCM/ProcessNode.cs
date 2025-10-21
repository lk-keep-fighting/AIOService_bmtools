using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.Entities
{
    [Table("AIO_ProcessNode")]
    public class ProcessNode: EntityBaseString36
    {
        public ProcessNode()
        {
        }
        [ForeignKey("ProcessId")]
        public virtual Process ProcessEntity { get; set; }
        public string ProcessId { get; set; }
        [ForeignKey("ApiId")]
        public virtual API ApiEntity { get; set; }
        [StringLength(36)]
        public string ApiId { get; set; }
        /// <summary>
        /// api输入参数配置，含参数默认值
        /// </summary>
        /// <value>The API input.</value>
        public string ApiInput { get; set; }
        /// <summary>
        /// api输入参数配置，含参数默认值
        /// </summary>
        /// <value>The API output.</value>
        public string ApiOutput { get; set; }
        /// <summary>
        /// 对于参数名不同的映射转换
        /// </summary>
        /// <value>The API input convert.</value>
        public string ApiInputMap { get; set; }
        /// <summary>
        /// 下一个节点编号
        /// </summary>
        /// <value>The order no.</value>
        [StringLength(36)]
        public string NextId { get; set; }
    }
}
