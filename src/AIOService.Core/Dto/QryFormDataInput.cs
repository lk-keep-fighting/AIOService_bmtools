using Abp.Runtime.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.Dto
{
    /// <summary>
    /// 根据表单编号查询
    /// </summary>
    public class GetFormDataByFormIdInput
    {
        /// <summary>
        /// 表单编号
        /// </summary>
        [Required]
        public string FormId { get; set; }
    }
    /// <summary>
    /// 表数据模糊查询
    /// </summary>
    public class QueryFormDataInput : QueryInput
    {
        /// <summary>
        /// 表单模板编号
        /// </summary>
        [Required]
        public string FormId { get; set; }
    }
    public class QueryFormVisInput : GetFormDataByFormIdInput
    {
        public int TypeId { get; set; }   //标签类型  1：系统标签  2：用户标签
    }

    /// <summary>
    /// 自定义表单数据模糊查询参数
    /// </summary>
    public class GetFormDataInput : GetFormDataByFormIdInput
    {
        /// <summary>
        /// 模糊搜索使用的关键字
        /// </summary>
        public List<string> InputStr { get; set; }
    }

    /// <summary>
    /// 表单数据查询参数
    /// </summary>
    public class QryFormDataByIdInput : GetFormDataByFormIdInput
    {
        /// <summary>
        /// 表单数据主键
        /// </summary>
        public string _id { get; set; }
    }

    /// <summary>
    /// 表单数据批量查询参数
    /// </summary>
    public class FormDataBatchDelInput : GetFormDataByFormIdInput
    {
        /// <summary>
        /// 主键集合
        /// </summary>
        public List<string> list { get; set; }
    }

    /// <summary>
    /// FormData查询输入参数
    /// </summary>
    public class QryFormDataInput : GetFormDataByFormIdInput
    {
        public QryFormDataInput()
        {
        }
        /// <summary>
        /// 表单数据主键
        /// </summary>
        [Obsolete("逐步使用ids替换")]
        public string _id { get; set; }
        /// <summary>
        /// 指定的数据编号
        /// </summary>
        public List<string> Ids { get; set; }

        /// <summary>
        /// 模糊搜索使用的关键字
        /// </summary>
        public List<string> InputStr { get; set; }

        /// <summary>
        /// 查询类型
        /// </summary>
        public string QryType { get; set; }

        /// <summary>
        /// 表单个性化标签Id集合
        /// </summary>
        public List<long> VisIds { get; set; }
        /// <summary>
        /// 筛选条件，支持指定多列or and查询，逐渐替换属性ColumnList
        /// </summary>
        /// <value></value>
        public List<FilterDto> Filters { get; set; }
        /// <summary>
        /// 查询条件
        /// </summary>
        public List<QryColumn> ColumnList { get; set; }

        /// <summary>
        /// 页面编码
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// 页面规格
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 表单类型，传F3，表示根据_ts字段筛选数据
        /// </summary>
        public string FormTypes { get; set; }
        // /// <summary>
        // /// 数据统计类型，按sum或count
        // /// </summary>
        // public MethodType Method { get; set; }
        // /// <summary>
        // /// 统计列
        // /// </summary>
        // public List<string> YValue { get; set; }
        // /// <summary>
        // /// 分组列
        // /// </summary>
        // public List<string> XValue { get; set; }

        /// <summary>
        /// 指定显示列
        /// </summary>
        /// <value>The show field ids.</value>
        public List<string> ShowFieldIds { get; set; }
        /// <summary>
        /// 分组列
        /// </summary>
        /// <value></value>
        public List<string> GroupFieldIds { get; set; }
        /// <summary>
        /// 计算列极其对应函数
        /// </summary>
        /// <value></value>
        public Dictionary<string, string> EachFieldMethod { get; set; }
        /// <summary>
        /// 是否返回数据列，默认为true
        /// </summary>
        /// <value></value>
        public bool IsReturnFields = true;
        /// <summary>
        /// 是否返回items，默认为true
        /// </summary>
        /// <value></value>
        public bool IsReturnItems = true;
        /// <summary>
        /// 是否返回明细
        /// </summary>
        /// <value></value>
        public bool IsReturnDetail = true;
        /// <summary>
        /// 需要返回指标的数组，sum,avg,max,min
        /// </summary>
        /// <value></value>
        public List<string> ReturnIndexes = new List<string>();
    }

    /// <summary>
    /// 
    /// </summary>
    public class QryColumn
    {
        /// <summary>
        /// FormField列编号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 数据索引，通常是列名
        /// </summary>
        /// <value></value>
        public string DataIndex { get; set; }
        /// <summary>
        /// 2：根据（FormForeignKeys配置）的关联关系查找表记录信息。其它：正常业务查询
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 当Type=2时，此值必传，外关联表的FormId
        /// </summary>
        public string ForeignFormId { get; set; }
        /// <summary>
        /// 列值，当Type=2时，此值必传，外关联表主键字段对应的值
        /// </summary>
        public List<string> Value { get; set; }
        /// <summary>
        /// Sort:排序，Filter:过滤值
        /// </summary>
        public string LableType { get; set; }
        /// <summary>
        /// 是否反向取补集数据，即正向或反向筛选
        /// </summary>
        public bool IsReverse { get; set; }
        /// <summary>
        /// 查询方式
        /// </summary>
        /// <value></value>
        public FilterTypes QryType { get; set; }
        /// <summary>
        /// 日期查询类型（DT:日期,YY:年,MM:月,WW:周,DD:日）
        /// </summary>
        public DataTypes DataType { get; set; }
        /// <summary>
        /// 排序执行秩序
        /// </summary>
        /// <value></value>
        public int OrderNo { get; set; }  /*执行排序*/
        /// <summary>
        /// 时间戳，同步时用。正常表格查询此字段不用传值，QryFormDataInput类中FormTypes=F3时，检测此值
        /// </summary>
        public string timeStamp { get; set; }
        /// <summary>
        /// 关联类型
        /// </summary>
        [Obsolete("作废")]
        public string RelaType { get; set; }
    }
    /// <summary>
    /// 传入条件的类型，筛选条件还是排序条件
    /// </summary>
    public enum LableType
    {
        /// <summary>
        /// 过滤字段
        /// </summary>
        Filter,
        /// <summary>
        /// 排序字段,辅助OrderNo获取排序顺序，辅助Value获取倒序desc还是正序asc
        /// </summary>
        Sort
    }
    /// <summary>
    /// 日期查询类型
    /// </summary>
    public enum DataTypes
    {
        /// <summary>
        /// 日期
        /// </summary>
        DT = 0,
        /// <summary>
        /// 年
        /// </summary>
        YY = 1,
        /// <summary>
        /// 月
        /// </summary>
        MM = 2,
        /// <summary>
        /// 周
        /// </summary>
        WW = 3,
        /// <summary>
        /// 日
        /// </summary>
        DD = 4,
        /// <summary>
        /// 系统变量，userid-当前用户编号
        /// </summary>
        Sys = 5,
        //Txt = 6,
        //Num = 7,
        //Date = 8,
        //Time = 7,
    }

    public enum MethodType
    {
        /// <summary>
        /// 总和
        /// </summary>
        sum = 1,
        /// <summary>
        /// 总行数
        /// </summary>
        cnt = 2
    }
}
