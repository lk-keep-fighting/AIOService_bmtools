using System;
using System.Collections.Generic;

namespace AIOService.Core.Dto
{
    /// <summary>
    /// 工作流操作配置类，保存格式为yaml，此为转换类
    /// </summary>
    public class WorkflowConfig
    {
        public WorkflowConfig()
        {
        }
        public List<WorkflowShareData> shareDatas = new List<WorkflowShareData>();
        public List<WorkflowStep> steps = new List<WorkflowStep>();
    }
    /// <summary>
    /// 工作流中共享数据，可以是输入的参数，也可以是某个步骤返回的结果数据
    /// </summary>
    public class WorkflowShareData
    {
        public WorkflowShareData()
        {
            type = ValueTypeEnum.String;
        }
        public string name { get; set; }
        public ValueTypeEnum type { get; set; }
        public ValueFromEnum from { get; set; }
        public string fromStepId { get; set; }
        public string fromStepShareName { get; set; }
        public string fromJsonPath { get; set; }
        public string value { get; set; }
    }
    /// <summary>
    /// 工作流的一个步骤
    /// </summary>
    public class WorkflowStep
    {
        public string id { get; set; }
        public WorkflowStepEnum type { get; set; }
        /// <summary>
        /// 调用外部api的地址
        /// </summary>
        /// <value></value>
        public string url { get; set; }
        /// <summary>
        /// 步骤描述，用于管理人员做备注
        /// </summary>
        /// <value></value>
        public string describe { get; set; }
        public string headers { get; set; }
        public string contentType { get; set; }
        public string method { get; set; }
        /// <summary>
        /// 步骤的入参定义，json格式
        /// 若值中包含@表示引用共享参数的值，replace替换
        /// </summary>
        /// <value></value>
        public string parameter { get; set; }
        public WorkflowStepNotify notify { get; set; }

        public List<WorkflowStepShare> shares { get; set; }

    }
    public class WorkflowStepNotify
    {
        /// <summary>
        /// 通知消息，支持从共享数据取值
        /// </summary>
        /// <value></value>
        public string msg { get; set; }
    }
    /// <summary>
    /// 一个步骤的返回结果共享设置
    /// </summary>
    public class WorkflowStepShare
    {
        public WorkflowStepShare()
        {
            type = ValueTypeEnum.String;
        }
        public string name { get; set; }
        public ValueTypeEnum type { get; set; }
        /// <summary>
        /// Json取值路径，从返回的Json结果中取值用于共享
        /// 返回的值必须为Type定义的类型，否则可能会转换错误
        /// </summary>
        /// <value></value>
        public string jsonPath { get; set; }
    }
    public enum WorkflowStepEnum
    {
        /// <summary>
        /// 内置添加
        /// </summary>
        Add,
        /// <summary>
        /// 内置编辑
        /// </summary>
        Edit,
        /// <summary>
        /// 内置删除
        /// </summary>
        Delete,
        /// <summary>
        /// 内置根据条件批量删除
        /// </summary>
        BatchDelete,
        /// <summary>
        /// 内置查询
        /// </summary>
        Query,
        /// <summary>
        /// 存储过程
        /// </summary>
        Proc,
        /// <summary>
        /// 第三方api
        /// </summary>
        Api
    }
    public enum ValueFromEnum
    {
        /// <summary>
        /// 输入参数
        /// </summary>
        Input,
        /// <summary>
        /// 系统内置参数
        /// </summary>
        System,
        /// <summary>
        /// 步骤共享
        /// </summary>
        StepShare
    }
    /// <summary>
    /// 系统变量枚举
    /// </summary>
    public enum SystemValueEnum
    {
        /// <summary>
        /// 选中数据数组
        /// </summary>
        DataIds,
        /// <summary>
        /// 当前用户
        /// </summary>
        UserId,
        /// <summary>
        /// 当前时间
        /// </summary>
        CurrentTime
    }
    public enum ValueTypeEnum
    {
        String,
        StringList,
        Bool,
        Int,
        Decimal
    }
}
