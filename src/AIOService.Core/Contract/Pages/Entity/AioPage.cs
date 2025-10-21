using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using AIOService.PageStore.Pages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AIOService.PageStore.Pages
{
    /// <summary>
    /// 页面配置
    /// </summary>
    public class AioPage : FullAuditedEntity<string>
    {
        public AioPage()
        {
        }
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }

        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 规则编码，用于前端识别鉴权
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Code { get; set; }
        /// <summary>
        /// 页面版本号，布局版本.功能版本.bugfix，前端自行控制
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Version { get; set; }
        /// <summary>
        /// 页面预览图
        /// </summary>
        /// <value></value>
        [StringLength(500)]
        public string ImgUrl { get; set; }
        /// <summary>
        /// 渲染引擎，
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Render { get; set; }
        /// <summary>
        /// 渲染配置，存储在本地的json配置，或者可以获取配置的唯一ID
        /// </summary>
        /// <value></value>
        public string RenderConfig { get; set; }
        [StringLength(1000)]
        public string Memo { get; set; }

    }
}
