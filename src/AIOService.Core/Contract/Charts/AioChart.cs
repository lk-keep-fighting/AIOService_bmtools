using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace AIOService.ChartStore.Charts
{
    [Table("AioChart")]
    public class AioChart : Entity<string>
    {
        [StringLength(36)]
        public override string Id { get => base.Id; set => base.Id = value; }
        [StringLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// x轴配置信息
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string XValue { get; set; }
        /// <summary>
        /// y轴配置信息
        /// </summary>
        /// <value></value>
        [StringLength(100)]
        public string YValue { get; set; }
        /// <summary>
        /// 统计方法
        /// </summary>
        /// <value></value>
        [StringLength(50)]
        public string Method { get; set; }
        /// <summary>
        /// 是否反转X、Y轴
        /// </summary>
        /// <value></value>
        public bool IsXYReverse { get; set; }
        /// <summary>
        /// chart类型配置
        /// </summary>
        /// <value></value>
        [StringLength(20)]
        public string Chart { get; set; }
        /// <summary>
        /// 数据源编号
        /// </summary>
        /// <value></value>
        [StringLength(36)]
        public string DataSrcId { get; set; }
        /// <summary>
        /// 对数据进行筛选
        /// </summary>
        /// <value></value>
        [StringLength(2000)]
        public string Filters { get; set; }
        /// <summary>
        /// 分组列的id，用逗号分隔
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string GroupFieldIds { get; set; }
        /// <summary>
        /// 显示列的id，用逗号分隔
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string ShowFieldIds { get; set; }
        /// <summary>
        /// 每个列使用的统计方法，此为字典对象
        /// {'5ad4c39e-79fe-40ad-a52a-7359585abebc':'count'}
        /// </summary>
        /// <value></value>
        [StringLength(1000)]
        public string EachFieldMethod { get; set; }
        /// <summary>
        /// 获取数据行数
        /// </summary>
        /// <value></value>
        public int TopRow { get; set; }
        /// <summary>
        /// 个性化配置
        /// </summary>
        /// <value></value>
        [StringLength(2000)]
        public string Option { get; set; }
        /// <summary>
        /// 配置项模板（含默认配置），在配置界面默认加载，根据Option的指定字段覆盖
        /// </summary>
        /// <value></value>
        [StringLength(2000)]
        public string OptionTpl { get; set; }
        /// <summary>
        /// 联动刷新配置
        /// </summary>
        /// <value></value>
        [StringLength(2000)]
        public string TriggerRenderSetting { get; set; }
    }
}
