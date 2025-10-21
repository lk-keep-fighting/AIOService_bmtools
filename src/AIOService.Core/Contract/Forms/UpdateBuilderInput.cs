using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace AIOService.Dto
{
    /// <summary>
    /// 更新数据输入值
    /// </summary>
    public class UpdateBuilderInput
    {
        public string FormId { get; set; }
        /// <summary>
        /// 数据主键
        /// </summary>
        /// <value></value>
        public List<string> DataIds { get; set; }
        public JObject Pars { get; set; }      //参数对象
    }
}
