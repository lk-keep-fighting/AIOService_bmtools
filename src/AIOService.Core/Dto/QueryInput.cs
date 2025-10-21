using Abp.Application.Services.Dto;
//using AIOService.Interface.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class QueryInput : PagedAndSortedResultRequestDto//, IQueryInput
    {
        public QueryInput()
        {
            Dlcs = new List<string>();
        }
        /// <summary>
        /// 查询的信息所属项目。框架所有基础资料、任务、资源是基于项目管理的，默认为0
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// 模糊查询输入的字符串
        /// </summary>
        public string InputStr { get; set; }
        /// <summary>
        /// 快速查询关键字，如未完成、已完成等
        /// </summary>
        public string QueryKey { get; set; }
        /// <summary>
        /// 类型标签
        /// </summary>
        public string TypeId { get; set; }
        /// <summary>
        /// 状态列表
        /// </summary>
        public List<string> Dlcs { get; set; }

    }
}
