using System;
using Newtonsoft.Json.Linq;

namespace AIOService.Core.Dto
{
    public class OperateResultDto
    {
        public OperateResultDto()
        {
            Code = "1";
            Msg = new JObject();
        }
        public string Code { get; set; }    //存储过程返回的类型识别
        public string msgId { get; set; }   //消息表示GUID，由前台提供
        public JObject Msg { get; set; }     //存储过程返回的消息描述  
    }
}
