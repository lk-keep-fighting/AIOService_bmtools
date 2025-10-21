using Abp;
using Abp.Domain.Entities;
using Abp.Notifications;
using Abp.UI;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AIOService.Notification.Dto;
using AIOService.IRepositories;
using AIOService.Dto;

namespace AIOService.Notification
{

    /// <summary>
    /// 通知管理
    /// </summary>
    public class NotificationAppService : AIOServiceAppServiceBase, INotificationAppService
    {
        INotificationSubscriptionManager _notificationSubscriptionManager;
        INotificationPublisher _notificationPublisher;
        IUserNotificationManager _userNotificationManager;
        INotificationRepository _notificationRepository;
        public NotificationAppService(INotificationSubscriptionManager notificationSubscriptionManager,
        INotificationPublisher notificationPublisher,
        IUserNotificationManager userNotificationManager,
        INotificationRepository notificationRepository
           )
        {
            _notificationSubscriptionManager = notificationSubscriptionManager;
            _notificationPublisher = notificationPublisher;
            _userNotificationManager = userNotificationManager;
            _notificationRepository = notificationRepository;
        }
        /// <summary>
        /// 订阅表单变更消息
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public async Task FollowForm(string formId)
        {
            await _notificationSubscriptionManager.SubscribeAsync(GetUserIdentifier(), GetFollowNotificationName(formId));
        }
        /// <summary>
        /// 取消订阅消息
        /// </summary>
        /// <param name="formId">表单Id</param>
        /// <returns></returns>
        public async Task UnsubscribeFollowForm(string formId)
        {
            if (!_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), GetFollowNotificationName(formId)))
            {
                throw new UserFriendlyException("未获取此订阅消息，不允许此操作！");
            }
            await _notificationSubscriptionManager.UnsubscribeAsync(GetUserIdentifier(), GetFollowNotificationName(formId));
        }
        /// <summary>
        /// 订阅数据变更消息
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public Task FollowData(string formId, string dataId)
        {
            try
            {
                return _notificationSubscriptionManager.SubscribeAsync(GetUserIdentifier(), GetFollowNotificationName(formId, dataId));
            }
            catch
            {
                return null;
            }
        }
        /// <summary>
        /// 取消订阅消息
        /// </summary>
        /// <param name="formId">表单Id</param>
        /// <param name="dataId">数据Id</param>
        /// <returns></returns>
        public async Task UnsubscribeFollowData(string formId, string dataId)
        {
            if (!_notificationSubscriptionManager.IsSubscribed(GetUserIdentifier(), GetFollowNotificationName(formId, dataId)))
            {
                throw new UserFriendlyException("未获取此订阅消息，不允许此操作！");
            }
            await _notificationSubscriptionManager.UnsubscribeAsync(GetUserIdentifier(), GetFollowNotificationName(formId, dataId));
        }
        /// <summary>
        /// 获取用户级别未读的通知
        /// </summary>
        /// <param name="typeInt">0:未读 1:已读 2:全部</param>
        /// <returns></returns>
        public async Task<List<UserNotification>> GetNotices(int typeInt)
        {
            try
            {
                switch (typeInt)
                {
                    case 1:   //已读
                        return await _userNotificationManager.GetUserNotificationsAsync(GetUserIdentifier(), UserNotificationState.Read);
                    //   break;
                    case 2:   //全部
                        return await _userNotificationManager.GetUserNotificationsAsync(GetUserIdentifier());
                    //   break;
                    default:  //未读
                        return await _userNotificationManager.GetUserNotificationsAsync(GetUserIdentifier(), UserNotificationState.Unread);
                        //    break;
                }
            }
            catch (Exception ex)
            {
                return new List<UserNotification>();
            }
        }

        /// <summary>
        /// 获取用户级别未读的通知
        /// </summary>
        /// <param name="typeInt">0:未读 1:已读 2:全部</param>
        /// <returns></returns>
        public UserNotificationPage QryNoticesPage(AIOService.Dto.NotificationInputDto input)
        {
            return _notificationRepository.GetNoticesPage(input, (long)(AbpSession.UserId ?? 0), (int)(AbpSession.TenantId ?? 0));
        }

        /// <summary>
        /// 根据表单和数据编号生成订阅消息标识
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="dataId"></param>
        /// <returns></returns>
        public string GetFollowNotificationName(string formId, string dataId = null)
        {
            return NotificationNames.Follow + '_' + formId + '_' + (dataId == null ? "" : dataId);
            // return  formId + '_' + (dataId == null ? "" : dataId);
        }

        /// <summary>
        /// 设置通知为已读状态
        /// </summary>
        /// <param name="flag">1-全部已读，2，单个设置</param>
        /// <param name="nid">消息GUID</param>
        /// <returns></returns>
        public async Task SetReaded(int flag, string nid)
        {
            if (flag == 1)
            {
                await _userNotificationManager.UpdateAllUserNotificationStatesAsync(GetUserIdentifier(), UserNotificationState.Read);
            }
            else
            {
                await _userNotificationManager.UpdateUserNotificationStateAsync(AbpSession.TenantId, Guid.Parse(nid), UserNotificationState.Read);
            }
        }

        /// <summary>
        /// 发布表单或表单数据变更消息，通知订阅用户，根据dataId是否为null区分表单消息与数据消息
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task Publish_DataChanged(FollowDataChangedNotificationData data)
        {
            var user = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
            //var notice = new MessageNotificationData(string.Format("{0}对【{1}】进行了【{2}】操作，{3}的值变更【{4}】", user.Name, data.FormName, data.OperateName, data.ChangedFieldName, data.NewDisplayValue));
            var notice = new MessageNotificationData(string.Format("{0}对【{1}】进行了【{2}】操作{3}", user.Name, data.FormName, data.OperateName, data.NewDisplayValue));
            try
            {
                await _notificationPublisher.PublishAsync(GetFollowNotificationName(data.FormId, data.DataId), notice, null, NotificationSeverity.Info, null, null, null);
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// 发布表单或表单数据变更消息，通知订阅用户，根据dataId是否为null区分表单消息与数据消息
        /// </summary>
        /// <param name="data"></param>
        /// <param name="UserId">操作用户</param>
        /// <returns></returns>
        public async Task Publish_FollowDataChanged(FollowDataChangedNotificationData data,long UserId)
        {
            //var user = await UserManager.GetUserByIdAsync(UserId);
            //var notice = new MessageNotificationData(string.Format("{0}对【{1}】进行了【{2}】操作，{3}的值变更【{4}】", user.Name, data.FormName, data.OperateName, data.ChangedFieldName, data.NewDisplayValue));
            var notice = new MessageNotificationData(string.Format("{0}对【{1}】进行了【{2}】操作{3}","张三", data.FormName, data.OperateName, data.NewDisplayValue));
            try
            {
                await _notificationPublisher.PublishAsync(GetFollowNotificationName(data.FormId, data.DataId), notice, null, NotificationSeverity.Info, null, null, null);
            }
            catch (Exception ex) { }
        }

        /// <summary>
        /// 发布操作完成消息
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task Publish_OperateFinished(OperateFinishedNotificationData data, UserIdentifier[] userIdentifiers,string UserName)
        {
            try
            {
                if (userIdentifiers == null) throw new UserFriendlyException("用户未登录！");
                string Message = "";
                Message += "；返回时间:" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss")+"；返回结果：{Code:" + data.Code + ",Msg:" + data.Msg.ToString() + "}";
                var notice = new MessageNotificationData(string.Format("{0}对【{1}】进行了【{2}】操作{3}", UserName, data.FormName, data.OperateName, Message));
                await _notificationPublisher.PublishAsync("sys", notice, null, NotificationSeverity.Info, userIdentifiers, null, null);
               // await _notificationPublisher.PublishAsync("sys", data, null, NotificationSeverity.Info, userIdentifiers, null, null);
            }
            catch (Exception ex) { }
        }
    }
}