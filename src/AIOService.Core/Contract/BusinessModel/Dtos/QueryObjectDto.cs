using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.AutoMapper;
using Abp.Domain.Entities;
using AIOService.Dto;

namespace AIOService.BusinessModelStore.BusinessModels
{
    /// <summary>
    /// 业务基础对象
    /// </summary>
    public class QueryObject
    {
        /// <summary>
        /// 查询方式
        /// 0：默认
        /// sql-view：sql视图，会作为嵌套表查询，同时还会解析字段的join关系追加
        /// sql：直接执行sql
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string QueryType { get; set; }
        /// <summary>
        /// 查询配置
        /// </summary>
        /// <value></value>
        public string QueryConfig { get; set; }
    }
}
