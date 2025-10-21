namespace AIOService.Notification
{
    /// <summary>
    /// 通知类型枚举
    /// </summary>
    public class NotificationNames
    {
        /// <summary>
        /// 关注数据变更
        /// 当关注某个表单时将在其后拼接formId
        /// 当关注表单某一条数据时在其后拼接数据formId_数据编号
        /// </summary>
        public const string Follow = "Fllow";
        /// <summary>
        /// 表单数据添加
        /// </summary>
        public const string FormDataAdded = "FormDataAdded";
        /// <summary>
        /// 表单数据修改
        /// </summary>
        public const string FormDataEdited = "FormDataEdited";
        /// <summary>
        /// 表单数据删除
        /// </summary>
        public const string FormDataDeleted = "FormDataDeleted";
        /// <summary>
        /// 表单数据被业务处理
        /// </summary>
        public const string FormDataOperated = "FormDataOperated";

    }
}