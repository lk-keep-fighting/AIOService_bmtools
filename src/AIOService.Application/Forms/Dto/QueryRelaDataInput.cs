using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 关联查询参数
    /// </summary>
    public class QueryRelaDataInput 
    {
        /// <summary>
        /// 表单编号
        /// </summary>
        public string FormId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string _id { get; set; }

        /// <summary>
        /// 查询类型
        /// </summary>
        public string QryType { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public Column[] ColumnList { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class Column
    {
        /// <summary>
        /// 
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DataIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RelaType { get; set; }
    }
}
