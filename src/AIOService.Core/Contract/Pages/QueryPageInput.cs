using System;
using Abp.Application.Services.Dto;

namespace AIOService.PageStore.Pages
{
    public class QueryPageInput : PagedAndSortedResultRequestDto
    {
        /// <summary>
        /// 运行时
        /// </summary>
        /// <value></value>
        public string Render { get; set; }
    }
}
