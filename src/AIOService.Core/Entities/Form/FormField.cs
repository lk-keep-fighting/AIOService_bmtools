using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIOService.Entities
{
    [Table("AioFormField")]
    public class FormField : Entity<string>, ISoftDelete
    {
        public FormField()
        {
        }
        [MaxLength(36)]
        public override string Id { get; set; }
        [MaxLength(36)]
        public string FormId { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        [ForeignKey("FormId")]
        public virtual Form FormEntity { get; set; }
        /// <summary>
        /// 前缀名称
        /// </summary>
        [MaxLength(50)]
        public string Name { get; set; }
        /// <summary>
        /// 提示信息，显示在控件内
        /// </summary>
        [MaxLength(100)]
        public string Tip { get; set; }
        /// <summary>
        /// 原组件类型，改为字段业务类型
        /// </summary>
        [MaxLength(20)]
        public string Type { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        [MaxLength(100)]
        public string DefaultValue { get; set; }
        /// <summary>
        /// 10-文本，20-数字，30-时间，31-日期，40-bool，100-系统字段，默认追加值，不可编辑
        /// </summary>
        public int DataType { get; set; }
        /// <summary>
        /// 格式化字符串
        /// type:固定值、时间、字段、序号 JSON:[{type:time,//类型，（日期格式）value:yyyyMMdd //值OrderNo:1//序号},{type:gd,value:22,OrderNo:2},{type:f,value:22,OrderNo:2}]
        /// 按日期自增长
        /// </summary>
        public string Formatter { get; set; }
        /// <summary>
        /// 关联模式，0-关联表单输入值，1-关联外键展示联合查询列/subList类型时的数据源,2-关联显示字段，50-布局字段
        /// </summary>
        [MaxLength(20)]
        public string RelaType { get; set; }
        /// <summary>
        /// 关联的值，若关联模式为cId则从数据源筛选分类字段CategoryId为relaKeys的数据；如为id，则从数据源获取id为relaKeys的值
        /// </summary>
        public string RelaKeys { get; set; }
        /// <summary>
        /// 关联展示外键，当关联模式为关联外键展示时，存储本表的外键字段编号
        /// </summary>
        /// <value></value>
        [MaxLength(36)]
        public string RelaFieldId { get; set; }
        /// <summary>
        /// 关联展示外键实体
        /// </summary>0
        /// <value></value>
        [ForeignKey("RelaFieldId")]
        public virtual FormField RelaField { get; set; }
        /// <summary>
        /// 当关联模式为关联表单时，存储关联的表单编号
        /// </summary>
        [MaxLength(36)]
        public string RelaFormId { get; set; }
        [ForeignKey("RelaFormId")]
        public virtual Form RelaFormEntity { get; set; }
        /// <summary>
        /// 关联的数据在展示时用于显示的值，在获取数据时select id,nameSql as name,'' as categoryId from RelaTable where WhereSql
        /// </summary>
        public string RelaNameFieldIds { get; set; }
        [MaxLength(36)]
        public string SubFormId { get; set; }
        [MaxLength(36)]
        public string SubFormFieldId { get; set; }
        public string SubFormDataFilter { get; set; }
        /// <summary>
        /// 关联表的筛选列编号，与RelaFieldId匹配筛选
        /// </summary>
        /// <value></value>
        [MaxLength(36)]
        public string RelaFormFieldId { get; set; }
        /// <summary>
        /// 关联查询时的页大小
        /// </summary>
        /// <value></value>
        public int? RelaPageSize { get; set; }
        /// <summary>
        /// 关联数据源的筛选条件
        /// </summary>
        public string WhereSql { get; set; }
        /// <summary>
        /// 级联的查询条件  其中values中值为对应本form的fildid
        /// </summary>
        public string RelaFilters { get; set; }
        /// <summary>
        /// 数据映射
        /// </summary>
        [MaxLength(100)]
        public string DataIndex { get; set; }
        /// <summary>
        /// 是否必须
        /// </summary>
        [DefaultValue(false)]
        public bool Required { get; set; }
        /// <summary>
        /// 正则表达式，用于前端提交时校验
        /// </summary>
        /// <value></value>
        [MaxLength(100)]
        public string RegExp { get; set; }
        /// <summary>
        /// 正则表达式匹配错误时报错信息
        /// </summary>
        /// <value></value>
        [MaxLength(50)]
        public string RegExpErrorMsg { get; set; }

        /// <summary>
        /// 是否只读，默认为false
        /// </summary>
        /// <value></value>
        [DefaultValue(false)]
        public bool? IsReadOnly { get; set; }
        /// <summary>
        /// 排序字段
        /// </summary>
        public int? OrderNo { get; set; }
        /// <summary>
        /// 组件所在行数
        /// </summary>
        public int? Row { get; set; }
        /// <summary>
        /// 组件宽度
        /// </summary>
        [MaxLength(10)]
        public string Width { get; set; }
        /// <summary>
        /// 组件高度
        /// </summary>
        /// <value></value>
        [MaxLength(10)]
        public string Height { get; set; }
        /// <summary>
        /// 布局分组名称
        /// </summary>
        /// <value></value>
        [MaxLength(20)]
        public string LayoutGroupName { get; set; }
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 是否是数据列
        /// </summary>
        /// <value><c>true</c> if this instance is column; otherwise, <c>false</c>.</value>
        public bool IsColumn { get; set; }
        /// <summary>
        /// 是否唯一值，默认（false）
        /// </summary>
        public bool? isUnique { get; set; }
        /// <summary>
        /// 字段类型长度，默认100
        /// </summary>
        public int? DataLength { get; set; }
        public int? X { get; set; }
        public int? Y { get; set; }
        public int? W { get; set; }
        public int? H { get; set; }
        /// <summary>
        /// 继承的字段编号
        /// </summary>
        /// <value></value>
        [MaxLength(36)]
        public string InheritFieldId { get; set; }
        /// <summary>
        /// 是否重载继承的字段配置
        /// </summary>
        /// <value></value>
        public bool? IsOverride { get; set; }
        /// <summary>
        /// 小数点位数
        /// </summary>
        /// <value></value>
        public int? Decimal { get; set; }
        /// <summary>
        /// 字段映射
        /// </summary>
        /// <value></value>
        [MaxLength(50)]
        public string Mapping { get; set; }
        /// <summary>
        /// 存储数据类型
        /// </summary>
        /// <value></value>
        [MaxLength(20)]
        public string StoreDataType { get; set; }
        /// <summary>
        /// UI补充配置
        /// </summary>
        /// <value></value>
        public string UIConfig { get; set; }

    }
}
