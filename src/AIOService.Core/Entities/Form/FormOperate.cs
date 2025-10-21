using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 表单操作按钮
    /// </summary>
    [Table("AioFormOperate")]
    public class FormOperate : Entity<long>, ISoftDelete
    {
        /// <summary>
        /// 按钮名称
        /// </summary>
        [MaxLength(50)]
        public string Name { get; set; }

        [Required, MaxLength(36)]
        public string FormId { get; set; }
        //[ForeignKey("FormId")]
        //public Form FormEntity { get; set; }
        /// <summary>
        /// 操作代码，主要用作前端方便鉴权
        /// </summary>
        [MaxLength(36)]
        public string Code { get; set; }
        /// <summary>
        /// 操作类型,proc,api
        /// </summary>
        [MaxLength(20)]
        public string TypeId { get; set; }
        [MaxLength(500)]
        public string Headers { get; set; }
        [MaxLength(100)]
        public string ContentType { get; set; }
        [MaxLength(20)]
        public string Method { get; set; }
        /// <summary>
        /// 服务请求地址
        /// </summary>
         [MaxLength(500)]
        public string ApiAddress { get; set; }
        /// <summary>
        /// 是否异步执行，当异步执行时，服务通过消息通知前端执行结果
        /// </summary>
        /// <value></value>
        public bool? IsAsync { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public string Parameters { get; set; }
        /// <summary>
        /// 可见范围，表单用户组
        /// </summary>
        public string VisibleGroup { get; set; }
        /// <summary>
        /// 可见范围，用户
        /// </summary>
        public string VisibleUsers { get; set; }
        /// <summary>
        /// 
        /// 是否为删除状态
        /// </summary>
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 排序字段
        /// </summary>
        public int OrderNo { get; set; }

        /// <summary>
        /// 补充参数表单编号，通过参数表单补充业务处理的额外参数
        /// </summary>
        /// <value></value>
        [MaxLength(36)]
        public string ParsFormId { get; set; }
        /// <summary>
        /// 显示参数列，为空则默认全显示
        /// </summary>
        public string ParsFieldIds { get; set; }
        /// <summary>
        /// 数据类型   0：无参  1:单行  2:多行
        /// </summary>
        public int? DataIndex { get; set; }
        /// <summary>
        /// 可操作数据的筛选条件
        /// </summary>
        /// <value></value>
        public string DataFilter { get; set; }
        /// <summary>
        /// 工作流配置
        /// </summary>
        /// <value></value>
        public string Workflow { get; set; }

        /// <summary>
        ///  操作关联的可见用户
        /// </summary>
        /// <value></value>
        public virtual List<FormOperateUserRole> FormOperateUserRoles { get; set; }
    }
}
