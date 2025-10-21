using Abp.Notifications;
using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.IRepositories
{
   public interface INotificationRepository
    {
        /// <summary>
        /// 分页查询订阅消息
        /// </summary>
        /// <param name="input"></param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="TenantId">当前租户</param>
        /// <returns></returns>
        UserNotificationPage GetNoticesPage(NotificationInputDto input, long UserId, int TenantId);
    }
}
