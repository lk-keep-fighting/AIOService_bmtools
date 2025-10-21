using Abp;
using Abp.Application.Services;
using Abp.Notifications;
using AIOService.Dto;
using AIOService.Notification.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AIOService.Notification
{
    public interface INotificationAppService : IApplicationService
    {
        /// <summary>
        /// 根据表单和数据编号生成订阅消息标识
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        string GetFollowNotificationName(string formId, string dataId = null);
        /// <summary>
        /// 发布表单或表单数据变更消息，通知订阅用户，根据dataId是否为null区分表单消息与数据消息
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task Publish_DataChanged(FollowDataChangedNotificationData data);
        /// <summary>
        /// 发布表单或表单数据变更消息，通知订阅用户，根据dataId是否为null区分表单消息与数据消息
        /// </summary>
        /// <param name="data"></param>
        /// <param name="UserId">操作用户</param>
        /// <returns></returns>
        Task Publish_FollowDataChanged(FollowDataChangedNotificationData data, long UserId);
        /// <summary>
        /// 获取用户级别未读的通知
        /// </summary>
        /// <param name="typeInt">0:未读 1:已读 2:全部</param>
        /// <returns></returns>
        UserNotificationPage QryNoticesPage(AIOService.Dto.NotificationInputDto input);
        /// <summary>
        /// 发布操作完成消息
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        Task Publish_OperateFinished(OperateFinishedNotificationData data, UserIdentifier[] userIdentifiers,string UserName);
    }
}
