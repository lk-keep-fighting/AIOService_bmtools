using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using AIOService.Entities;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Abp.EntityFrameworkCore;
using Abp.Application.Services.Dto;
using System.Collections;
using AIOService.Dto;
using Abp.Notifications;
using Newtonsoft.Json;
using System.Reflection;

namespace AIOService.EntityFrameworkCore.Repositories
{
   public class NotificationRepository : AbpZeroTemplateRepositoryBase<UserNotificationInfo,Guid>,INotificationRepository
    {
        public NotificationRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 分页查询订阅消息
        /// </summary>
        /// <param name="input"></param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="TenantId">当前租户</param>
        /// <returns></returns>
        public UserNotificationPage GetNoticesPage(NotificationInputDto input,long UserId,int TenantId)
        {
            UserNotificationPage userNotification = new UserNotificationPage();
            UserNotificationState userNotificationState = input.typeInt == 0 ? UserNotificationState.Unread : UserNotificationState.Read;
            List<UserNotificationState> userNotificationStates = new List<UserNotificationState>();
            if (input.typeInt == 0 || input.typeInt==2) userNotificationStates.Add(UserNotificationState.Unread);
            if (input.typeInt == 1 || input.typeInt == 2) userNotificationStates.Add(UserNotificationState.Read);
            AIOServiceDbContext db = this.Context;
            var qry = from a in db.UserNotifications.Where(k=> userNotificationStates.Contains(k.State))
                      join b in db.TenantNotifications on a.TenantNotificationId equals b.Id
                      where a.UserId == UserId && a.TenantId == TenantId
                      orderby a.CreationTime descending
                      select new {
                          UID=a.Id,
                          a.CreationTime,
                          a.State,
                          a.TenantId,
                          a.TenantNotificationId,
                          a.UserId,
                          b.CreatorUserId,
                          b.Data,
                          b.DataTypeName,
                          b.EntityId,
                          b.EntityTypeAssemblyQualifiedName,
                          b.EntityTypeName,
                          b.Id,
                          b.NotificationName,
                          b.Severity
                      };
            input.PageNumber = input.PageNumber <= 0 ? 1 : input.PageNumber;
            userNotification.PageCount = qry.ToList().Count;
            var query= qry.ToList().Skip(input.PageSize * (input.PageNumber - 1)).Take(input.PageSize);
           if(userNotification.List ==null) userNotification.List= new List<UserNotification>();
            NotificationData notificationData = null;
            query.ToList().ForEach(item =>
            {
                notificationData= JsonConvert.DeserializeObject<NotificationData>(item.Data);
                if (notificationData == null) notificationData = new NotificationData();
                userNotification.List.Add(new UserNotification()
                {
                    Id = item.UID,
                    State = item.State,
                    TenantId = item.TenantId,
                    UserId = item.UserId,
                    Notification = new TenantNotification()
                    {
                        CreationTime = item.CreationTime,
                        Data = notificationData,
                        EntityId = item.EntityId,
                        EntityTypeName = item.EntityTypeName,
                        Id = item.Id,
                        TenantId = item.TenantId,
                        NotificationName = item.NotificationName,
                        Severity = item.Severity
                    }
                });
            });
            return userNotification;
        }
    }
}
