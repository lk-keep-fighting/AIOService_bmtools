using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp;
using Abp.Extensions;
using Abp.Notifications;
using Abp.Timing;
using AIOService.Controllers;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Collections.Generic;
using System;
using System.Collections;
using System.Data.SqlClient;
using AIOService.Utilities;
using AIOService.EntityFrameworkCore;
using AIOService.IRepositories;

namespace AIOService.Web.Host.Controllers
{
    public class HomeController : AIOServiceControllerBase
    {
        private readonly INotificationPublisher _notificationPublisher;
        private readonly IHostingEnvironment hostingEnv;
        private string fileSavePath;
        public HomeController(INotificationPublisher notificationPublisher, IHostingEnvironment env)
        {
            _notificationPublisher = notificationPublisher;
            hostingEnv = env;
            fileSavePath = env.WebRootPath;
        }

        // public IActionResult Index()
        // {
        //     //fileSavePath += "\\MigrationScripts";
        //     //if (FileHelper.IsFolderExists(fileSavePath))  //判断MigrationScripts是否存在
        //     //{
        //     //    string dbname = (AIOServiceConsts.ConnectionString ?? "").ToLower();   //从config中获取SQL连接中的数据库名
        //     //    string connDbName = "";
        //     //    string[] dbNameLists = dbname.Split(";");
        //     //    if (dbNameLists != null && dbNameLists.Length > 0)
        //     //    {
        //     //        foreach (var name in dbNameLists)
        //     //        {
        //     //            if (name.Contains("database="))
        //     //            {
        //     //                connDbName = name.Split("=")[1];
        //     //                break;
        //     //            }
        //     //            continue;
        //     //        }
        //     //    }
        //     //    if ((connDbName ?? "") != "" && connDbName.Length > 0)
        //     //        ModifyDataBaseScript(fileSavePath, connDbName);    //更新数据库脚本
        //     //}
        //     return Redirect("/swagger");
        // }

        /// <summary>
        /// This is a demo code to demonstrate sending notification to default tenant admin and host admin uers.
        /// Don't use this code in production !!!
        /// </summary>
        /// 
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task<ActionResult> TestNotification(string message = "")
        {
            if (message.IsNullOrEmpty())
            {
                message = "This is a test notification, created at " + Clock.Now;
            }

            var defaultTenantAdmin = new UserIdentifier(1, 2);
            var hostAdmin = new UserIdentifier(null, 1);

            await _notificationPublisher.PublishAsync(
                "App.SimpleMessage",
                new MessageNotificationData(message),
                severity: NotificationSeverity.Info,
                userIds: new[] { defaultTenantAdmin, hostAdmin }
            );
            return Content("Sent notification: " + message);
        }
    }
}
