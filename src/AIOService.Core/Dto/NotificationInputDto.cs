using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
   public class NotificationInputDto
    {
        public int typeInt { get; set; }      //获取订阅消息状态  0:未读 1:已读 2:全部
        public int PageNumber { get; set; }  //当前页索引
        public int PageSize { get; set; }   //当前页总数
    }
}
