using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioViewPart")]
    public class AioViewPart : Entity
    {
        /// <summary>
        /// 自定义页面编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string VId { get; set; }
        /// <summary>
        /// 组件编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string ComponentId { get; set; }
        /// <summary>
        /// 组件标题
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Title { get; set; }
        /// <summary>
        /// 暴露扩展点
        /// </summary>
        /// <value></value>
        public string ExtensionPoint { get; set; }
        /// <summary>
        /// 扩展点配置
        /// </summary>
        /// <value></value>
        public string ExtensionPointSetting { get; set; }
        /// <summary>
        /// 数据源类型，0-业务模型，1-字典
        /// </summary>
        /// <value></value>
        public int DataSourceType { get; set; }
        /// <summary>
        /// 数据源编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string DataSourceId { get; set; }
        /// <summary>
        /// 行
        /// </summary>
        /// <value></value>
        public int Row { get; set; }
        /// <summary>
        /// 列
        /// </summary>
        /// <value></value>
        public int Col { get; set; }
        [StringLength(32)]
        public string Height { get; set; }
        [StringLength(32)]
        public string Width { get; set; }
    }
}
