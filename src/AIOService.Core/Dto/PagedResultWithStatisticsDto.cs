using Abp.Application.Services.Dto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class PagedResultWithStatisticsDto<T> : PagedResultDto<T>
    {
        public PagedResultWithStatisticsDto()
        {
        }
        public PagedResultWithStatisticsDto(QueryDebugDto debugDto)
        {
            DebugInfo = debugDto;
        }
        public PagedResultWithStatisticsDto(int totalCount, IReadOnlyList<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
        public List<FormFieldDto> Fields { get; set; }
        public QueryDebugDto DebugInfo { get; set; }
        public JObject Indexes { get; set; }
        public JObject Sum { get; set; }
        public JObject Max { get; set; }
        public JObject Min { get; set; }
        public JObject Avg { get; set; }
    }
    public class QueryDebugDto
    {
        public QueryDebugDto(string sql)
        {
            QuerySql = sql;
        }
        public string QuerySql { get; set; }
        public string IndexesSql { get; set; }
    }
}
