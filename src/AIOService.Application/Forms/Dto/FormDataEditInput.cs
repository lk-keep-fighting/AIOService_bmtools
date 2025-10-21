using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 自定义表单数据实体
    /// </summary>
   public class FormDataEditInput
    {
        /// <summary>
        /// 表单模板Id
        /// </summary>
        [Required]
        public string FormId { get; set; }

        /// <summary>
        /// 表单数据id
        /// </summary>
        public string _id { get; set; }

        /// <summary>
        /// 表单数据
        /// </summary>
        [Required]
        public JObject FormData { get; set; }
    }
}
