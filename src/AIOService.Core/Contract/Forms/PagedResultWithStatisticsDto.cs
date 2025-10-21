using Abp.Application.Services.Dto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class QueryResultDto<T> : PagedResultDto<T>
    {
        public QueryResultDto()
        {
        }

        public QueryResultDto(int totalCount, IReadOnlyList<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
        public JObject Indexes { get; set; }
        public QueryDebugDto Debug { get; set; }
    }
}
