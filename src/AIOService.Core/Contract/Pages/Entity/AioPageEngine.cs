using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using AIOService.PageStore.Pages;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIOService.PageStore.Pages
{
    /// <summary>
    /// 页面配置
    /// </summary>
    [Table("AioPageEngine")]
    public class PageEngine : Entity<string>
    {
        public PageEngine()
        {
        }
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }

        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 规则编码，用于前端识别，渲染引擎存在多版本时此code可能相同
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
        /// 运行时启动项配置
        /// </summary>
        /// <value></value>
         [StringLength(1000)]
        public string RunTimeConfig { get; set; }
        /// <summary>
        /// 设计时启动项配置
        /// </summary>
        /// <value></value>
         [StringLength(1000)]
        public string DesignTimeConfig { get; set; }
        [StringLength(1000)]
        public string Memo { get; set; }

    }
}
