using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.ChartStore.Charts;

namespace AIOService.PageStore.Pages
{
    [AutoMap(typeof(AioPageArea))]
    public class PageAreaDto : FullAuditedEntityDto<string>
    {
        public PageAreaDto()
        {
        }
        [StringLength(50)]
        public string Name { get; set; }
        [StringLength(36)]
        public string PageId { get; set; }
        /// <summary>
        /// 渲染引擎标识
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string Render { get; set; }
        /// <summary>
        /// 当render为chart时有值
        /// </summary>
        /// <value></value>
        public ChartDto ChartDto { get; set; }
        /// <summary>
        /// 渲染配置，存储在本地的json配置，或者可以获取配置的唯一ID
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string RenderConfig { get; set; }
        /// <summary>
        /// 本地化配置，对于通用组件的个性化设置，会覆盖RenderConfig的部分配置
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string LocalRenderConfig { get; set; }
        [StringLength(20)]
        public string X { get; set; }
        [StringLength(20)]
        public string Y { get; set; }
        [StringLength(20)]
        public string W { get; set; }
        [StringLength(20)]
        public string H { get; set; }
        [StringLength(1000)]
        public string Memo { get; set; }
    }
}
