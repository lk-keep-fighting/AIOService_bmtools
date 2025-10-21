using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.AIOComponent.Dto
{
    public class GetSrcInput
    {
        /// <summary>
        /// 表单字段编号
        /// </summary>
        public int FieldId { get; set; }
        /// <summary>
        /// 查询字符串
        /// </summary>
        public string QryStr { get; set; }
    }
}
