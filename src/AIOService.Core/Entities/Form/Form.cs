using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单模板
    /// </summary>
    [Table("AioForm")]
    public class Form : Entity<string>, ISoftDelete
    {
        [StringLength(36)]
        public override string Id { get; set; }
        /// <summary>
        /// 表单名称
        /// </summary>
        [MaxLength(40)]
        public string Name { get; set; }
        public string CategoryId { get; set; }
        public Category CategoryEntity { get; set; }
        /// <summary>
        /// 数据表映射，表单数据存储的数据库表名
        /// </summary>
        [MaxLength(300)]
        public string TableName { get; set; }
        public string Memo { get; set; }
        /// <summary>
        /// f0:自定义  f1:映射表   f2:系统表   f3:网页连接   f4:存储过程
        /// </summary>
        /// <value></value>
        public string TypeId { get; set; }
        [MaxLength(50)]
        public string PrimaryKey { get; set; }
        /// <summary>
        /// 连接信息
        /// 当跨库模式为1时，保存数据库名；
        /// 模式为2时保存不同的数据库连接编号，从连接信息表中取连接信息切换数据库查询
        /// </summary>
        [MaxLength(36)]
        public string ConnectionId { get; set; }
        [ForeignKey("ConnectionId")]
        public FormConnection ConnectionEntity { get; set; }       /// <summary>
                                                                   /// 可见范围，表单用户组
                                                                   /// </summary>
        [Obsolete]
        public string VisibleGroup { get; set; }
        /// <summary>
        /// 可见范围，用户
        /// </summary>
        [Obsolete]
        public string VisibleUsers { get; set; }
        /// <summary>
        /// 表单管理用户组
        /// </summary>
        [Obsolete]
        public string ManagementGroup { get; set; }
        /// <summary>
        /// 表单管理，用户
        /// </summary>
        [Obsolete]
        public string ManagementUsers { get; set; }
        public bool IsDeleted { get; set; }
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
        /// 表单字段
        /// </summary>
        /// <value>The form fields.</value>
        [InverseProperty("FormEntity")]
        public virtual List<FormField> FormFields { get; set; }
        /// <summary>
        /// 表单操作
        /// </summary>
        /// <value></value>
        public virtual List<FormOperate> FormOperates { get; set; }
        /// <summary>
        /// 关联的可见用户、管理员用户，type=1，管理员，=2可见用户
        /// </summary>
        /// <value></value>
        public virtual List<FormUserRole> FormUserRoles { get; set; }

        /// <summary>
        /// 符合当前数据库规范的表名
        /// 若为同服务器跨库查询，会指定库名
        /// </summary>
        public virtual string SqlTableName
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
        /// <summary>
        /// 继承的表单
        /// </summary>
        /// <value></value>
        [MaxLength(36)]
        public string InheritFormId { get; set; }
    }
}
