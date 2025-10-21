using Abp.Application.Services.Dto;
using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.AppStore.Apps
{
    public class QueryMenuInput : QueryInput
    {
        public string Id { get; set; }
        public string PId { get; set; }
    }
}
