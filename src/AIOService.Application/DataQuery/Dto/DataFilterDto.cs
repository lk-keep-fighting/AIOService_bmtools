using System;
using System.Collections.Generic;
using AIOService.Forms.Dto;

namespace AIOService.DataQuery.Dto
{
    public class DataFilterDto
    {
        /// <summary>
        /// 需要筛选的数据
        /// </summary>
        public List<string> Ids { get; set; }
        /// <summary>
        /// 数据所在表单编号
        /// </summary>
        public string FormId { get; set; }
        /// <summary>
        /// 筛选条件
        /// </summary>
        public List<AIOService.Dto.QryColumn> ColumnList { get; set; }
    }
}
