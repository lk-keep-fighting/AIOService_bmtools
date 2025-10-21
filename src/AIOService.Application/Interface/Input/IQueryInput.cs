using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Interface.Input
{
    public interface IQueryInput : IPagedAndSortedResultRequest, IPagedResultRequest, ILimitedResultRequest, ISortedResultRequest
    {
        /// <summary>
        /// 输入的查询字符串，用于模糊查询
        /// </summary>
        string InputStr { get; set; }
    }
}
