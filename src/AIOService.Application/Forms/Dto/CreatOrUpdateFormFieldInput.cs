using System;
using System.Collections.Generic;
using System.Text;
using AIOService.Dto;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 添加或编辑表单字段输入参数
    /// </summary>
   public class CreatOrUpdateFormFieldInput
    {
        /// <summary>
        /// 表单字段信息
        /// </summary>
        public FormFieldDto FormField { get; set; }
    }
}
