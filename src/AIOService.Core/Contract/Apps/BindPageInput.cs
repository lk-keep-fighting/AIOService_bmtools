using Abp.Application.Services.Dto;
using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.AppStore.Apps
{
    public class BindPageInput
    {
        public string MenuId { get; set; }
        public string PageId { get; set; }
    }
}
