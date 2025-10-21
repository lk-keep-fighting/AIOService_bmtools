using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;

namespace AIOService.PageStore.Pages
{
    [AutoMap(typeof(AioPage))]
    public class PageDto : EntityDto<string>
    {

        public string Name { get; set; }
        /// <summary>
        /// 规则编码，用于前端识别鉴权
        /// </summary>
        /// <value></value>
        public string Code { get; set; }
        /// <summary>
        /// 页面版本号，布局版本.功能版本.bugfix，前端自行控制
        /// </summary>
        /// <value></value>
        public string Version { get; set; }
        /// <summary>
        /// 页面预览图
        /// </summary>
        /// <value></value>
        public string ImgUrl { get; set; }
        /// <summary>
        /// 页面类型
        /// </summary>
        /// <value></value>
        public AioPageTypeEnum Type { get; set; }
        /// <summary>
        /// 渲染引擎，
        /// </summary>
        /// <value></value>
        public string Render { get; set; }
        /// <summary>
        /// 渲染配置，存储在本地的json配置，或者可以获取配置的唯一ID
        /// </summary>
        /// <value></value>
        public string RenderConfig { get; set; }
        public string Memo { get; set; }
        /// <summary>
        /// 页面区域配置
        /// </summary>
        public List<PageAreaDto> PageAreaDtos { get; set; }
    }
}
