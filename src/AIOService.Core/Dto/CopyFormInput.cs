using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class CopyFormInput
    {
        /// <summary>
        /// 复制表单编号
        /// </summary>
        /// <value></value>
        public string FormId { get; set; }
        /// <summary>
        /// 表单的新名称
        /// </summary>
        public string NewName { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// map-映射表,只是新增表单和字段，但还是指向同一个物理表；
        /// new-新建表，使用相同的表结构
        /// copy-复制表格结构以及数据
        /// </summary>
        /// <value></value>
        public string Type { get; set; }
    }
}
