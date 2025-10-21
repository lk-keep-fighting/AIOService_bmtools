using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;

namespace AIOService.PageStore.Pages
{
    [AutoMap(typeof(PageEngine))]
    public class PageEngineDto : EntityDto<string>
    {

        public string Name { get; set; }
        /// <summary>
        /// 规则编码，用于前端识别，渲染引擎存在多版本时此code可能相同
        /// </summary>
        /// <value></value>
        public string Code { get; set; }
        /// <summary>
        /// 页面版本号，布局版本.功能版本.bugfix，前端自行控制
        /// </summary>
        /// <value></value>
        public string Version { get; set; }
        /// <summary>
        /// 运行时启动项配置
        /// </summary>
        /// <value></value>
        public string RunTimeConfig { get; set; }
        /// <summary>
        /// 设计时启动项配置
        /// </summary>
        /// <value></value>
        public string DesignTimeConfig { get; set; }
        public string Memo { get; set; }
    }
}
