using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    /// <summary>
    /// 自定义界面主表,之所以叫view不是page，是view可以任意组装，可以是page，也可以是一个区域
    /// 用户可自定义实现查询界面、数据维护界面、报表展示界面的任意拼接，实现系统界面的高度自定义。
    /// 1、界面布局
    /// 布局分为流式布局与表格布局两种；
    /// 表格布局：使用组件Row，Col，对于需要自适应屏幕全屏显示的采用此布局，表格首先会占满全屏，然后根据分配的行和列进行展示；
    /// 流式布局：使用行号+Div占百分比，流式布局默认不占满全屏，适合内容显示较多，单屏显示不下的布局，可以通过往下滚动展示；
    /// </summary>
    [Table("AioView")]
    public class AioView : FullAuditedEntity<string>
    {
        public AioView()
        {
            AioViewParts = new List<AioViewPart>();
        }
        /// <summary>
        /// 布局编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public override string Id { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        /// <value></value>
        [StringLength(300)]
        public string Name { get; set; }
        /// <summary>
        /// 1-表格布局、2-流式布局，amis-百度amis，alile-阿里lowcode-engine
        /// </summary>
        /// <value></value>
        public int LayoutType { get; set; }
        /// <summary>
        /// 补充的布局配置，或使用第三方布局时的配置
        /// </summary>
        /// <value></value>
        public string Schema { get; set; }
        /// <summary>
        /// 环境变量配置,用于配置不同环境的请求地址等
        /// </summary>
        /// <value></value>
        public string EnvironmentVariables { get; set; }
        /// <summary>
        /// 应用封面地址
        /// </summary>
        /// <value></value>
        [StringLength(3000)]
        public string ImgPath { get; set; }
        [ForeignKey("VId")]
        public List<AioViewPart> AioViewParts { get; set; }   //布局明细
    }
}
