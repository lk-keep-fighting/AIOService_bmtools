using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using AIOService.PageStore.Pages;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIOService.Entities
{
    [Table("AioMenu")]
    public class AioMenu : FullAuditedEntity<string>
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [StringLength(20)]
        public string Name { get; set; }

        /// <summary>
        /// 内置图标名称，@开头为url路径则赋值给<img src={}/>
        /// </summary>
        /// <value></value>
        [StringLength(500)]
        public string Icon { get; set; }
        /// <summary>
        /// 链接的界面类型，0-默认的表单数据管理页（含权限），1-自定义页面，2-打开网址
        /// </summary>
        /// <value></value>
        public AioMenuType Type { get; set; }

        [Obsolete("原先用于保存表单对应标准页面的字段，已变更，菜单指向PageId")]
        [StringLength(36)]
        public string ViewId { get; set; }
        [Obsolete("原先用于保存对应表单的实体，未来均通过Page跳转解耦")]
        [ForeignKey("ViewId")]
        public Form FormEntity { get; set; }
        [StringLength(36)]
        public string PageId { get; set; }
        /// <summary>
        /// 页面实体，当type=1时通过viewId加载
        /// </summary>
        /// <value></value>
        // [ForeignKey("PageId")]
        // public AioPage PageEntity { get; set; }
        // /// <summary>
        // /// 内容，type=1时为pageId，=2时为url
        // /// </summary>
        // /// <value></value>
        // [StringLength(100)]
        // public string Content { get; set; }
        /// <summary>
        /// type=1时为pageId，=2时为ur
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string Path { get; set; }
        [StringLength(36)]
        public string PId { get; set; }
        [ForeignKey("PId")]
        public AioMenu ParentMenu { get; set; }
        [StringLength(36)]
        public string AppId { get; set; }
        [ForeignKey("AppId")]
        public AioApp AioApp { get; set; }
        /// <summary>
        /// 排序编号
        /// </summary>
        public int OrderNo { get; set; }
        /// <summary>
        /// 打开模式，是否在新窗口打开，0-本页面，1-新页面_blank，3指定容器
        /// </summary>
        public int Target { get; set; }
        /// <summary>
        /// 容器id，指定容器打开
        /// </summary>
        /// <value></value>
        [StringLength(200)]
        public string TargetContainer { get; set; }
        /// <summary>
        /// 菜单规则编码，用于前端识别鉴权
        /// </summary>
        [StringLength(36)]
        public string Code { get; set; }
    }
    public enum AioMenuType
    {
        form = 0,
        page = 1,

        url = 2
    }
}
