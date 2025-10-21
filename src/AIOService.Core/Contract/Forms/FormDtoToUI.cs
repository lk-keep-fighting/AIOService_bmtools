using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{

    [AutoMap(typeof(FormDto))]
    public class FormDtoToUI : EntityDto<string>
    {
        public FormDtoToUI()
        {
            Fields = new List<AIOService.Dto.FormFieldDtoToUI>();
        }
        /// <summary>
        /// 表单名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }
        public string IconFile { get; set; }
        /// <summary>
        /// 表单标识（数据库表名）
        /// </summary>
        public string TableName { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string TypeId { get; set; }   //f0:自定义 f1:映射表 f2:系统表 f3:连接网页 f4:存储过程
        /// <summary>
        /// 状态
        /// </summary>
        public string DlcId { get; set; }
        /// <summary>
        /// 主键
        /// </summary>
        public string PrimaryKey { get; set; }
        /// <summary>
        /// 可见范围，表单用户组
        /// </summary>
        public string VisibleGroup { get; set; }
        /// <summary>
        /// 可见范围，用户
        /// </summary>
        public string VisibleUsers { get; set; }
        /// <summary>
        /// 表单管理用户组
        /// </summary>
        public string ManagementGroup { get; set; }
        /// <summary>
        /// 表单管理，用户
        /// </summary>
        public string ManagementUsers { get; set; }
        /// <summary>
        /// 租户Id
        /// </summary>
        public int? TenantId { get; set; }
        /// <summary>
        /// 是否软删除
        /// </summary>
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 表字段数组
        /// </summary>
        public List<FormFieldDtoToUI> Fields { get; set; }
        /// <summary>
        /// 排序字段
        /// </summary>
        public int OrderNo { get; set; }
        /// <summary>
        /// 数据展示类型，0-默认，1-视图，2-api,
        /// 3-select视图，执行时被作为嵌套表
        /// 4-selectsql，虽然作为嵌套表，但需要返回所有表单字段，包括关联展示字段
        /// </summary>
        public string ViewType { get; set; }
        /// <summary>
        /// 数据展示源，对应展示类型，0-表名，1-视图名，2-api配置
        /// </summary>
        public string ViewSource { get; set; }
        /// <summary>
        /// 数据库名
        /// </summary>
        /// <value>The connection identifier.</value>
        public string ConnectionId { get; set; }
        /// <summary>
        /// 继承表单编号
        /// </summary>
        /// <value></value>
        public string InheritFormId { get; set; }
    }
}