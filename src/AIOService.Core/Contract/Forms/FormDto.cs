using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{

    [AutoMap(typeof(Form))]
    public class FormDto : EntityDto<string>
    {
        public FormDto()
        {
            Fields = new List<AIOService.Dto.FormFieldDto>();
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
        public List<FormFieldDto> Fields { get; set; }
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
        /// 符合当前数据库规范的表名
        /// 若为同服务器跨库查询，会指定库名
        /// </summary>
        public string SqlTableName
        {
            get
            {
                // 默认为表名
                string resultTable = TableName;
                switch (ViewType)
                {
                    case "1":// 视图名
                        resultTable = ViewSource;
                        break;
                    case "3":// sql查询,返回的是子表
                        return string.Format("({0})", ViewSource);
                    case "4":// sql查询,返回的是完整的数据，需要映射所有字段
                        return string.Format("({0})", ViewSource);
                        break;
                    default:
                        break;
                }
                if (string.IsNullOrWhiteSpace(ConnectionId))// 当前比较简单，若连接信息为空则为同库，不需要追加库命查询，未来跨服务器查询也通过此字段；
                {
                    return string.Format("`{0}`", resultTable);
                }
                else return string.Format("`{0}`.`{1}`", ConnectionId, resultTable);
            }
        }
        public string InheritFormId { get; set; }
    }
}
