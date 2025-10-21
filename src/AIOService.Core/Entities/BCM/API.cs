using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIOService.Entities
{
    [Table("AIO_API")]
    public class API: EntityBaseString36
    {
        public API()
        {
        }
        /// <summary>
        /// API显示名称
        /// </summary>
        /// <value>The name.</value>
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// API类型：s-系统API，c-自定数
        /// </summary>
        /// <value>The type identifier.</value>
        [StringLength(36)]
        public string TypeId { get; set; }
        /// <summary>
        /// 定义输入参数内容
        /// </summary>
        /// <value>The input.</value>
        public string Input { get; set; }
        /// <summary>
        /// 定义输出参数内容
        /// </summary>
        /// <value>The output.</value>
        [StringLength(1000)]
        public string Output { get; set; }
        /// <summary>
        /// api名称，如存储过程名称、webapi地址
        /// </summary>
        /// <value>The name of the func.</value>
        public string ApiAddress{ get; set; }
        /// <summary>
        /// 是否异步，默认false
        /// </summary>
        /// <value><c>true</c> if is async; otherwise, <c>false</c>.</value>
        [DefaultValue(false)]
        public bool IsAsync { get; set; }
        /// <summary>
        /// 异步回掉地址
        /// </summary>
        /// <value>The call back API address.</value>
        [StringLength(1000)]
        public string CallBackApiAddress { get; set; }
    }
}
