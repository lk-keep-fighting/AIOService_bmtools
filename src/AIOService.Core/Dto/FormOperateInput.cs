using System;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.Dto
{
    public class FormOperateInput
    {
        public string FormId { get; set; }
        public JObject Para { get; set; }      //增加，修改保存的值
        public JObject Inform { get; set; }   //订阅的消息
    }
}
