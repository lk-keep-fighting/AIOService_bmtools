using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;

namespace AIOService.Dto
{
    /// <summary>
    /// 自定义表单字段信息
    /// </summary>
    [AutoMap(typeof(FormField))]
    public class FormFieldDto : EntityDto<string>
    {
        /// <summary>
        /// 默认构造函数
        /// </summary>
        public FormFieldDto()
        {
            //ID = Guid.NewGuid().ToString();
        }
        [Key]
        [StringLength(36)]
        public string Id { get; set; }
        /// <summary>
        /// 表单编号
        /// </summary>
        [Required]
        public string FormId { get; set; }
        /// <summary>
        /// 前缀名称
        /// </summary>
        /// <value></value>
        public string Name { get; set; }
        /// <summary>
        /// 提示信息，显示在控件内
        /// </summary>
        public string Tip { get; set; }
        /// <summary>
        /// 组件类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public string DefaultValue { get; set; }
        /// <summary>
        /// 10-文本，20-数字，30-时间，31-日期，100-系统字段，默认追加值，不可编辑
        /// </summary>
        public int DataType { get; set; }
        /// <summary>
        ///数据库中数据类型
        /// </summary>
        /// <value>The type of the SQL.</value>
        public string SqlType { get; set; }

        /// <summary>
        /// 格式化字符串
        /// type:固定值、时间、字段、序号 JSON:[{type:time,//类型，（日期格式）value:yyyyMMdd //值OrderNo:1//序号},{type:gd,value:22,OrderNo:2},{type:f,value:22,OrderNo:2}]
        /// 按日期自增长
        /// </summary>
        public string Formatter { get; set; }
        /// <summary>
        /// 关联模式，0-无关联，1-关联表单输入值，并根据RelaKeys筛选关联表主键，2-关联外键展示联合查询列，
        /// </summary>
        public string RelaType { get; set; }
        /// <summary>
        /// 关联的值，若关联模式为cId则从数据源筛选分类字段CategoryId为relaKeys的数据；如为id，则从数据源获取id为relaKeys的值
        /// </summary>
        public string RelaKeys { get; set; }
        /// <summary>
        /// 关联展示外键，当关联模式为关联外键展示时，存储本表的外键字段编号
        /// </summary>
        /// <value></value>
        public string RelaFieldId { get; set; }
        /// <summary>
        /// 当关联模式为关联表单时，存储关联的表单编号
        /// </summary>
        public string RelaFormId { get; set; }
        /// <summary>
        /// 关联查询时的页大小
        /// </summary>
        /// <value></value>
        public int? RelaPageSize { get; set; }
        /// <summary>
        /// 关联的数据在展示时用于显示的值，在获取数据时select id,nameSql as name,'' as categoryId from RelaTable where WhereSql
        /// </summary>
        public string RelaNameFieldIds { get; set; }
        /// <summary>
        /// 子表单编号
        /// </summary>
        /// <value></value>
        public string SubFormId { get; set; }
        /// <summary>
        /// 子表单关联列
        /// </summary>
        /// <value></value>
        public string SubFormFieldId { get; set; }
        /// <summary>
        /// 子表单数据筛选器
        /// </summary>
        /// <value></value>
        public string SubFormDataFilter { get; set; }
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
        public string DataIndex { get; set; }



        public string DataIndexWithLanguage
        {
            get
            {
                //if (Id == "fa21607f-78f9-4383-95b8-edd6dec5771b")
                if (false)
                    return DataIndex + "_en";
                return DataIndex;
            }
        }

        /// <summary>
        /// 转换后的数据映射名
        /// </summary>
        public string DataIndex2 { get; set; }
        /// <summary>
        /// 是否必须
        /// </summary>
        public bool Required { get; set; }
        /// <summary>
        /// 正则表达式，用于前端提交时校验
        /// </summary>
        /// <value></value>
        public string RegExp { get; set; }
        /// <summary>
        /// 正则表达式匹配错误时报错信息
        /// </summary>
        /// <value></value>
        public string RegExpErrorMsg { get; set; }
        /// <summary>
        /// 是否只读，默认为false
        /// </summary>
        /// <value></value>
        public bool IsReadOnly { get; set; }
        /// <summary>
        /// 是否是数据列
        /// </summary>
        /// <value><c>true</c> if this instance is column; otherwise, <c>false</c>.</value>
        public bool IsColumn { get; set; }
        /// <summary>
        /// 排序字段
        /// </summary>
        public int OrderNo { get; set; }
        /// <summary>
        /// 组件所在行数
        /// </summary>
        public int Row { get; set; }
        /// <summary>
        /// 组件宽度
        /// </summary>
        public string Width { get; set; }
        /// <summary>
        /// 组件高度
        /// </summary>
        /// <value></value>
        public string Height { get; set; }
        /// <summary>
        /// 布局分组名称
        /// </summary>
        /// <value></value>
        public string LayoutGroupName { get; set; }
        public bool IsDeleted { get; set; }
        /// <summary>
        /// 是否唯一值，默认（false）
        /// 字段值是否表中唯一
        /// </summary>
        public bool? isUnique { get; set; }
        /// <summary>
        /// 是否为外键列
        /// </summary>
        public bool IsForeignKey { get; set; }
        /// <summary>
        /// 字段类型长度，默认100
        /// </summary>
        public int? DataLength { get; set; }


        public string X { get; set; }
        public string Y { get; set; }
        public string H { get; set; }
        public string W { get; set; }
        public MutiColumnBuilder MutiColumnBuilder = new MutiColumnBuilder();
        /// <summary>
        /// 用于拼接语句
        /// </summary>
        /// <value></value>
        public string contract_ws_filds { get; set; }
        public string InheritFieldId { get; set; }
        /// <summary>
        /// 小数点位数
        /// </summary>
        /// <value></value>
        public int Decimal { get; set; }
        string _mapping;
        /// <summary>
        /// 字段映射,若未配置，则自动返回DataIndex
        /// </summary>
        /// <value></value>
        public string Mapping
        {
            get;
            set;
        }
        /// <summary>
        /// 存储数据类型
        /// </summary>
        /// <value></value>
        public string StoreDataType { get; set; }
        /// <summary>
        /// UI补充配置
        /// </summary>
        /// <value></value>
        public string UIConfig { get; set; }
    }
}
