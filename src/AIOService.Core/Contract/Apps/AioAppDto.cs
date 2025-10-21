using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;

namespace AIOService.AppStore.Apps
{
    /// <summary>
    /// Class AioApp.
    /// Implements the <see cref="Abp.Domain.Entities.Entity{System.String}" />
    /// </summary>
    /// <seealso cref="Abp.Domain.Entities.Entity{System.String}" />
    [AutoMap(typeof(AioApp))]
    public class AioAppDto : EntityDto<string>
    {
        /// <summary>
        /// Unique identifier for this entity.
        /// </summary>
        /// <value>The identifier.</value>
        public string Id { get; set; }

        public string Name { get; set; }
        /// <summary>
        /// 规则编码，应用根路由，同时用于前端识别鉴权
        /// </summary>
        /// <value></value>
        public string Code { get; set; }
        /// <summary>
        /// 应用版本号
        /// </summary>
        /// <value></value>
        public string Version { get; set; }
        /// <summary>
        /// 内置图标名称，@开头为url路径则赋值给<img src={}/>
        /// </summary>
        /// <value></value>
        public string Icon { get; set; }
        /// <summary>
        /// 运行时标识
        /// 命名规范：运行时标志-版本号，
        /// 示例：lowcode-1，microApp-085
        /// </summary>
        /// <value></value>
        public string RunTime { get; set; }
        /// <summary>
        /// 应用运行时配置
        /// </summary>
        /// <value></value>
        public string RunTimeConfig { get; set; }
        public int OrderNo { get; set; }
        public string Memo { get; set; }
    }
}
