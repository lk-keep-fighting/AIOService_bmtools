using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Authorization.Users;
using Abp.AutoMapper;
using Abp.Notifications;
using Newtonsoft.Json.Linq;

namespace AIOService.Notification.Dto
{
    /// <summary>
    /// 关注表单数据变更消息对象
    /// </summary>
    public class OperateFinishedNotificationData : NotificationData
    {
        public string FormId { get; set; }
        public string FormName { get; set; }
        public List<string> DataIds { get; set; }
        public string Code { get; set; }
        public JObject Msg { get; set; }
        public string OperateName { get; set; }
        public OperateFinishedNotificationData(string formId,string formName, string operateName, List<string> dataIds, string code, JObject msg)
        {
            FormId = formId;
            FormName = formName;
            DataIds = dataIds;
            Code = code;
            Msg = msg;
            OperateName = operateName;
        }
    }
}