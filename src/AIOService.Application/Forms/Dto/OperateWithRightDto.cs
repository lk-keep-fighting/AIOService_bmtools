using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
    public class OperateWithRightDto
    {
        public bool Status { get; set; }    //存储过程返回的类型识别
        public string msgId { get; set; }   //消息表示GUID，由前台提供
        public JObject Msg { get; set; }     //存储过程返回的消息描述  
    }
}
