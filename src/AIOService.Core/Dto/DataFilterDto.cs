using System;
using System.Collections.Generic;

namespace AIOService.Dto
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
        public List<QryColumn> ColumnList { get; set; }
        /// <summary>
        /// 限定的数据标签，如当前正在显示的通过标签筛选过的数据界面，如需在此基础上继续查询，则需携带标签编号共同形成筛选条件
        /// </summary>
        public List<long> VisIds { get; set; }
        public List<FilterDto> Filters { get; set; }

    }
    /// <summary>
    /// 筛选条件
    /// </summary>
    public class FilterDto
    {
        public FilterDto()
        {
            Type = "and";
        }
        /// <summary>
        /// 筛选方式，or、and，默认and
        /// </summary>
        /// <value></value>
        public string Type { get; set; }
        public List<QryColumn> ColumnList { get; set; }
    }
}
