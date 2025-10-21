using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;

namespace AIOService.Entities
{
    public class AioApp : FullAuditedEntity<string>
    {
        public AioApp()
        {
        }
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }

        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 规则编码，应用根路由，同时用于前端识别鉴权
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Code { get; set; }
        /// <summary>
        /// 应用版本号
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Version { get; set; }
        /// <summary>
        /// 内置图标名称，@开头为url路径则赋值给<img src={}/>
        /// </summary>
        /// <value></value>
        [StringLength(500)]
        public string Icon { get; set; }
        /// <summary>
        /// 运行时标识
        /// 命名规范：运行时标志-版本号，
        /// 示例：lowcode-1，microApp-085，url
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string RunTime { get; set; }
        /// <summary>
        /// 应用运行时配置
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string RunTimeConfig { get; set; }
        public int OrderNo { get; set; }
        [StringLength(1000)]
        public string Memo { get; set; }
    }
}
