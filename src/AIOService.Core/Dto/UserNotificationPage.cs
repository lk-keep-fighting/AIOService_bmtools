using Abp.Notifications;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
   public class UserNotificationPage
    {
        public UserNotificationPage() { List = new List<UserNotification>(); }
        public int PageCount { get; set; }   //总记录数
        public List<UserNotification> List { get; set; }
    }
}
