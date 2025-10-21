using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System.ComponentModel.DataAnnotations;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 自定义表单信息
    /// </summary>
    [AutoMap(typeof(FormOperate))]
    public class FormOperateDto : EntityDto<long>
    {
        /// <summary>
        /// 表单编号
        /// </summary>
        [Required]
        public string FormId { get; set; }
        /// <summary>
        /// 前缀名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 操作代码，主要用作前端方便鉴权
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 操作类型,proc,api
        /// </summary>
        public string TypeId { get; set; }
        /// <summary>
        /// 服务请求地址
        /// </summary>
        public string ApiAddress { get; set; }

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
        /// 补充参数表单编号，通过参数表单补充业务处理的额外参数
        /// </summary>
        /// <value></value>
        public string ParsFormId { get; set; }
        /// <summary>
        /// 显示参数列，为空则全部
        /// </summary>
        public string ParsFieldIds { get; set; }

        public bool IsAsync { get; set; }
        /// <summary>
        /// 数据类型0：无参  1:单行  2:多行
        /// </summary>
        public int? DataIndex { get; set; }
        public int OrderNo { get; set; }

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
    }
}
