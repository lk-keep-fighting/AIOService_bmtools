using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// Class FormOperateDataShare.
    /// Implements the <see cref="Abp.Domain.Entities.Entity{System.Int64}" />
    /// </summary>
    /// <seealso cref="Abp.Domain.Entities.Entity{System.Int64}" />
    [Table("aioformoperatedatashare")]
    public class FormOperateDataShare : Entity<long>
    {
        //public string Id { get; set; }

        /// <summary>
        /// operate编号
        /// </summary>
        /// <value>The operate identifier.</value>
        public long OperateId { get; set; }

        /// <summary>
        /// 出参名称,用.表示嵌套解析路径 jsonPath格式
        /// </summary>
        /// <value>The type of the parameter.</value>
        public string ValuePath { get; set; }

        /// <summary>
        /// 共享参数名称
        /// </summary>
        /// <value>The API parameter.</value>
        public string Parameter { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        /// <value>The value.</value>
        public string DataType { get; set; }

        /// <summary>
        /// 出参类型:1 共享数据源(出参标记@) 2-共享参数表单(出参标记#)
        /// </summary>
        /// <value>The order number.</value>
        public string Type { get; set; }

    }
}
