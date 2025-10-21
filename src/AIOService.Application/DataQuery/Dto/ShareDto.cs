using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.DataQuery
{
    /// <summary>
    /// 分享
    /// </summary>
   public class ShareDto
    {
        public ShareDto() {
        }
        /// <summary>
        /// 表单Id
        /// </summary>
        public string FormId { get; set; }
        /// <summary>
        /// 关联外键
        /// </summary>
        public string[] RelaFormIds{ get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string[] DataIds { get; set; }
        public long UsesId { get; set; }
        public int? TenantId { get; set; }
        /// <summary>
        /// 筛选
        /// </summary>
        public string Filters { get; set; }
        /// <summary>
        /// 查询top多少行记录
        /// </summary>
        public int TopRow { get; set; }    //10000
    }
}
