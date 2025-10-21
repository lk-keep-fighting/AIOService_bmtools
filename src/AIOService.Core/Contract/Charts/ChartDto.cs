using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;

namespace AIOService.ChartStore.Charts
{
    [AutoMap(typeof(AioChart))]
    public class ChartDto : EntityDto<string>
    {
        public string Name { get; set; }
        /// <summary>
        /// x轴配置信息
        /// </summary>
        /// <value></value>
        public string XValue { get; set; }
        /// <summary>
        /// y轴配置信息
        /// </summary>
        /// <value></value>
        public string YValue { get; set; }
        /// <summary>
        /// 统计方法
        /// </summary>
        /// <value></value>
        public string Method { get; set; }
        /// <summary>
        /// 分组列的id，用逗号分隔
        /// </summary>
        /// <value></value>
        public string GroupFieldIds { get; set; }
        /// <summary>
        /// 显示列的id，用逗号分隔
        /// </summary>
        /// <value></value>
        public string ShowFieldIds { get; set; }
        /// <summary>
        /// 每个列使用的统计方法，此为字典对象
        /// {'5ad4c39e-79fe-40ad-a52a-7359585abebc':'count'}
        /// </summary>
        /// <value></value>
        public string EachFieldMethod { get; set; }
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
        public string DataSrcId { get; set; }
        /// <summary>
        /// 对数据进行筛选
        /// </summary>
        /// <value></value>
        public string Filters { get; set; }
        /// <summary>
        /// 获取数据行数
        /// </summary>
        /// <value></value>
        public int TopRow { get; set; }
        /// <summary>
        /// 个性化配置
        /// </summary>
        /// <value></value>
        public string Option { get; set; }
        /// <summary>
        /// 配置项模板（含默认配置），在配置界面默认加载，根据Option的指定字段覆盖
        /// </summary>
        /// <value></value>
        public string OptionTpl { get; set; }
        /// <summary>
        /// 联动刷新配置
        /// </summary>
        /// <value></value>
        public string TriggerRenderSetting { get; set; }
    }
}
