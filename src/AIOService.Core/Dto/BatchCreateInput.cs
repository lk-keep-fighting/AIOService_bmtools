using System;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.Dto
{
    public class BatchCreateInput
    {
        public string FormId { get; set; }
        /// <summary>
        /// 批量添加的数据
        /// </summary>
        /// <value></value>
        public JArray Datas { get; set; }
    }
}
