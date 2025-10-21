using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace AIOService.Dto
{
    /// <summary>
    /// 操作接收对象，是整合操作后的新对象
    /// </summary>
    public class OperateInput4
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
