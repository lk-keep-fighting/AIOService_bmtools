using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Dto;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 自定义表单信息
    /// </summary>
    [AutoMap(typeof(Form))]
    public class FormDto1 : EntityDto<string>
    {
        /// <summary>
        /// 默认构造函数
        /// </summary>
        public FormDto1()
        {
            Fields = new List<FormFieldDto>();
            //ID = Guid.NewGuid().ToString();
        }

        //[StringLength(36)]
        //public  string Id { get; set; }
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
        /// 数据展示类型，0-默认，1-视图，2-api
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
                // 表名
                string resultTable = TableName;
                if (ViewType == "1")
                {
                    resultTable = ViewSource;
                }

                if (string.IsNullOrWhiteSpace(ConnectionId))
                    return string.Format("`{0}`", resultTable);
                else return string.Format("`{0}`.`{1}`", ConnectionId, resultTable);
            }
        }
    }
}
