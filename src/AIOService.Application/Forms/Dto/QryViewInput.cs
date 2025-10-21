using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Forms.Dto
{
    public class QryViewInput : QueryInput
    {
        /// <summary>
        /// 表单编号
        /// </summary>
        /// <returns></returns>
        [Required]        
        public string FormId { get; set; }
       /// <summary>
        /// 表单数据主键
        /// </summary>
        public string _id { get; set; }

        /// <summary>
        /// 模糊搜索使用的关键字
        /// </summary>
        public List<string> InputStr { get; set; }

        /// <summary>
        /// 查询类型
        /// </summary>
        public string QryType { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public List<AIOService.Dto.QryColumn> ColumnList { get; set; }

        /// <summary>
        /// 页面编码
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// 页面大小
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 报表编号
        /// </summary>
        /// <returns></returns>
        public string DRId { get; set; }
    }
}
