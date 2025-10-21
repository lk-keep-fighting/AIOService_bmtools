using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.Dto
{
    public class OperateInput
    {
        /// <summary>
        /// 表单Id
        /// </summary>
        public string _formId { get; set; }
        /// <summary>
        /// 操作名
        /// </summary>
        public string _operateName { get; set; }
        /// <summary>
        /// 操作Id
        /// </summary>
        public long _operateId { get; set; }
        /// <summary>
        /// 主键集合
        /// </summary>
        public List<string> _dataId { get; set; }
        /// <summary>
        /// 补充参数，使用Json存储
        /// </summary>
        /// <value></value>
        public JObject _pars { get; set; }
        /// <summary>
        /// 前端传递的唯一值
        /// </summary>
        public string _msgId { get; set; }
    }
}
