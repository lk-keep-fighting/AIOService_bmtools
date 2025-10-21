using System.ComponentModel.DataAnnotations;
using Abp.Authorization.Users;
using Abp.AutoMapper;
using Abp.Notifications;

namespace AIOService.Notification.Dto
{
    /// <summary>
    /// 关注表单数据变更消息对象
    /// </summary>
    public class FollowDataChangedNotificationData : NotificationData
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="formId">关注的表单编号</param>
        /// <param name="formName">关注的表单名称</param>
        /// <param name="operateName">操作按钮名称</param>
        /// <param name="changedFieldName">改变的字段名</param>
        /// <param name="newDisplayValue">数据变更后的显示值，用于通知用户数据变更的最终值</param>
        /// <param name="dataId">关注的表单数据表单，默认为null，为null则代表关注所有数据变更</param>
        public FollowDataChangedNotificationData(string formId, string formName, string operateName, string changedFieldName, string newDisplayValue, string dataId = null)
        {
            FormId = formId;
            FormName = formName;
            ChangedFieldName = changedFieldName;
            NewDisplayValue = newDisplayValue;
            DataId = dataId;
            OperateName = operateName;
        }
        public string FormId { get; set; }
        public string FormName { get; set; }
        public string DataId { get; set; }
        public string OperateName { get; set; }
        /// <summary>
        /// 修改后的显示值
        /// </summary>
        /// <value></value>
        public string NewDisplayValue { get; set; }
        /// <summary>
        /// 改变的列
        /// </summary>
        /// <value></value>
        public string ChangedFieldName { get; set; }
    }
}