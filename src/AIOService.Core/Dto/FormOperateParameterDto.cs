using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Dto
{
    /// <summary>
    /// operat的  入参表
    /// 
    /// </summary>
    /// 
    public class FormOperateParameterDto : Entity<long>
    {
        //public string Id { get; set; }

        /// <summary>
        /// operate编号
        /// </summary>
        /// <value>The operate identifier.</value>
        public string OperateId { get; set; }

        /// <summary>
        /// 参数类型:10-常量 20-占位符(全配置) 从其它服务中返回的共享数据源中取值  取值的key 来自出参表  21 占位符(部分匹配)
        /// </summary>
        /// <value>The type of the parameter.</value>
        public string ParameterType { get; set; }

        /// <summary>
        /// 调用第三方api 参数名称
        /// </summary>
        /// <value>The API parameter.</value>
        public string ApiParameter { get; set; }

        /// <summary>
        /// 保存的值
        /// </summary>
        /// <value>The value.</value>
        public string Value { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        /// <value>The order number.</value>
        public int OrderNum { get; set; }

    }
}
