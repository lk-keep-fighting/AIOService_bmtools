using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using AIOService.Dto;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 编辑或添加表单输入
    /// </summary>
   public class CreatOrUpdateFormInput
    {
        /// <summary>
        /// 表单信息
        /// </summary>
        [Required]
        public FormDto Form { get; set; }
    }
}
