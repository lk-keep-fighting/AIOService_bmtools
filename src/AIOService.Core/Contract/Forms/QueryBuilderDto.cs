using System;
using System.Collections.Generic;
using System.Text;
//using AIOService.Core.Dto;
using AIOService.Entities;

namespace AIOService.Dto
{
    public class QueryBuilderDto
    {
        public QueryBuilderDto(QueryBuilderInput input)
        {
            selectBuilder = new SelectBuilder(input.Select);
            groupByBuilder = new GroupByBuilder(selectBuilder, input.GroupBy);
        }
        /// <summary>
        /// BuildSql结果,纯数据获取,不含分页
        /// </summary>
        /// <value>The origin SQL.</value>
        public string originSql { get; set; }
        /// <summary>
        /// 查询指标的sql
        /// </summary>
        /// <value></value>
        public string indexesSql { get; set; }
        public string originSqlLower
        {
            get { return originSql.ToLower(); }
        }
        /// <summary>
        /// 最终查询语句
        /// </summary>
        public StringBuilder selectSql = new StringBuilder("select ");
        public SelectBuilder selectBuilder;
        public string selectSqlLower { get { return selectSql.ToString().ToLower(); } }
        /// <summary>
        /// join 语句
        /// </summary>
        public StringBuilder joinSql = new StringBuilder();
        /// <summary>
        /// 每个主表列，对应的join sql
        /// </summary>
        /// <typeparam name="string"></typeparam>
        /// <typeparam name="string"></typeparam>
        /// <returns></returns>
        public Dictionary<string, string> joinSqlDic = new Dictionary<string, string>();
        /// <summary>
        /// QueryBuilder新增
        /// 用于结构化join语句
        /// </summary>
        /// <typeparam name="string"></typeparam>
        /// <typeparam name="string"></typeparam>
        /// <returns></returns>
        public Dictionary<string, JoinDto> JoinDtos = new Dictionary<string, JoinDto>();

        /// <summary>
        /// 所有查询条件，包含可见范围、用户输入查询条件
        /// </summary>
        // public StringBuilder whereSql = new StringBuilder(" where ");
        public string whereSql { get { return whereSqlBuilder.WhereSql; } }
        public WhereSqlBuilder whereSqlBuilder = new WhereSqlBuilder();
        /// <summary>
        /// 排序字段
        /// </summary>
        public StringBuilder orderSql = new StringBuilder();
        /// <summary>
        /// 对于查询语句解析后的统计数据行数语句
        /// </summary>
        /// <returns></returns>
        public StringBuilder countSql = new StringBuilder();

        // /// <summary>
        // /// 保存转换后的列名，key为DataIndex，value为转换后列的别名
        // /// </summary>
        // public Dictionary<string, string> displayClms = new Dictionary<string, string>();

        /// <summary>
        /// 外键关联的外表的显示列，用于进行数据筛选
        /// key为fieldId，value为关联的表字段全局唯一别名，可直接用于数据筛选
        /// </summary>
        public Dictionary<string, List<string>> foreignKeyRelaClm = new Dictionary<string, List<string>>();
        /// <summary>
        /// 保存转换后的表名,key为转换后表别名，value为fieldid
        /// </summary>
        public Dictionary<string, string> foreignTableNickNames = new Dictionary<string, string>();
        /// <summary>
        /// 保存转换后的表名,key为转换后表别名，value为formId
        /// </summary>
        public Dictionary<string, string> tableNickNames = new Dictionary<string, string>();

        //FormDto formDto;
        public FormDto form;
        /// <summary>
        /// 是否是SelectSql模式
        /// </summary>
        /// <value></value>
        public bool IsSelectSqlModel { get { return form.ViewType == "4"; } }
        /// <summary>
        /// dataindex被转换后的fields
        /// </summary>
        public List<ColumnNameMapping> ColumnNameMappings = new List<ColumnNameMapping>();
        /// <summary>
        /// 统计字段编号与对应的统计符号，如：
        /// fieldId1：sum
        /// fieldId2：count
        /// </summary>
        /// <value></value>
        // public Dictionary<string, string> eachFieldMethod { get; set; }
        public GroupByBuilder groupByBuilder;
        /// <summary>
        /// sql是否可执行
        /// </summary>
        /// <value></value>
        public bool IsOk = true;
    }

    public class SelectBuilder
    {
        public SelectBuilder(List<SelectColumnInput> _selectColumnsInput)
        {
            selectColumnsInput = _selectColumnsInput;
        }
        public List<SelectColumnInput> selectColumnsInput;
        /// <summary>
        /// 当查询的列有聚合函数时，返回所有列追加到group by中
        /// </summary>
        /// <returns></returns>
        public List<SelectColumnInput> GetAutoAddToGroupBy()
        {
            // 当存在聚合列时，则自动追加所有列为分组列
            if (selectColumnsInput.Exists(i => !string.IsNullOrEmpty(i.Fn)))
            {
                return selectColumnsInput;
            }
            else return null;
        }
        public List<ColumnBuilder> selectFields = new List<ColumnBuilder>();
        public string Result
        {
            get
            {
                StringBuilder str = new StringBuilder();
                foreach (var item in selectFields)
                {
                    str.Append(item.Result);
                }
                return str.ToString(); ;
            }
        }

    }
    public class MutiColumnBuilder : ColumnBuilder
    {
        public List<ColumnBuilder> ColumnBuilders = new List<ColumnBuilder>();
        public override string Result
        {
            get
            {
                if (ColumnBuilders.Count > 0)
                {
                    StringBuilder str = new StringBuilder("CONCAT_WS('/',");
                    foreach (var item in ColumnBuilders)
                    {
                        str.Append(item.ColumnWithFullTable + ",");
                    }
                    return str.Remove(str.Length - 1, 1).AppendFormat(") as `{0}`,", NickName).ToString();
                }
                else return null;
            }
        }
    }

    public class ColumnNameMapping
    {
        public ColumnNameMapping()
        {

        }
        public ColumnNameMapping(string fieldId, string dataIndex, string fullColumnName)
        {
            FieldId = fieldId;
            DataIndex = dataIndex;
            FullColumnName = fullColumnName;
        }
        /// <summary>
        /// 字段编号
        /// </summary>
        /// <value></value>
        public string FieldId { get; set; }
        /// <summary>
        /// 引用字段编号
        /// </summary>
        /// <value></value>
        public string RefFieldId { get; set; }
        /// <summary>
        /// 数据库列名
        /// </summary>
        /// <value></value>
        public string DataIndex { get; set; }
        /// <summary>
        /// 本表名
        /// </summary>
        /// <value></value>
        public string TableName { get; set; }
        /// <summary>
        /// 别名
        /// </summary>
        /// <value></value>
        public string NickName { get; set; }
        /// <summary>
        /// 完整的列名（含表名）
        /// </summary>
        /// <value></value>
        public string FullColumnName { get; set; }
        // {
        //     get
        //     {
        //         if (string.IsNullOrEmpty(NickName))
        //             return string.Format("`{0}`.`{1}`", TableName, DataIndex);
        //         else
        //             return string.Format("`{0}`.`{1}` as {2}", TableName, DataIndex, NickName);
        //     }
        // }
    }
    /// <summary>
    /// 查询列构建器
    /// </summary>
    public class ColumnBuilder
    {
        private SqlFormatter sqlFormatter = new SqlFormatter();
        /// <summary>
        /// 字段类型
        /// </summary>
        /// <value></value>
        public string Type { get; set; }
        /// <summary>
        /// 数据长度
        /// </summary>
        /// <value></value>
        public int DataLength { get; set; }
        public string SqlFormatString { get { return sqlFormatter.FormatString; } set { sqlFormatter.FormatString = value; } }
        public List<string> SqlFormatArgs { get { return sqlFormatter.FormatArgs; } set { sqlFormatter.FormatArgs = value; } }
        /// <summary>
        /// 聚合函数名，如sum，count
        /// </summary>
        /// <value></value>
        public string Fn { get; set; }
        public string FullTableName { get; set; }
        public string DataIndex { get; set; }
        /// <summary>
        /// 别名
        /// </summary>
        /// <value></value>
        public string NickName { get; set; }
        public string ColumnWithFullTable
        {
            get
            {
                string tmpSql = string.Empty;
                switch (Type)
                {
                    case "date":
                        tmpSql = string.Format("DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d')", FullTableName, DataIndex);
                        break;
                    case "time":
                        tmpSql = string.Format("DATE_FORMAT(`{0}`.`{1}`,'%Y-%m-%d %H:%i:%s')", FullTableName, DataIndex);
                        break;
                    case "num":
                        var dataLength = DataLength > 0 ? DataLength.ToString() : "20,2";//数据格式化
                        tmpSql = string.Format("CAST(IFNULL(`{0}`.`{1}`,'0') AS DECIMAL({2}))", FullTableName, DataIndex, dataLength);
                        break;
                    case "bool":
                        tmpSql = string.Format("if(`{0}`.`{1}`,'true','false')", FullTableName, DataIndex);
                        break;
                    default:
                        tmpSql = string.Format("CAST(IFNULL(`{0}`.`{1}`,'') AS char)", FullTableName, DataIndex);
                        break;
                }
                return tmpSql;
            }
        }

        public virtual string Result
        {
            get
            {
                if (string.IsNullOrEmpty(Fn))
                {
                    return string.Format("{0} as `{1}`,", ColumnWithFullTable, NickName);
                }
                else
                {
                    return string.Format("{0}({1}) as `{2}`,", Fn, ColumnWithFullTable, NickName == DataIndex ? DataIndex + "-" + Fn : NickName);
                }
            }
        }
    }
    /// <summary>
    /// 单个sql的格式化类
    /// </summary>
    public class SqlFormatter
    {
        public SqlFormatter()
        {

        }
        public SqlFormatter(string formatString, List<string> formatArgs)
        {
            FormatString = formatString;
            FormatArgs = formatArgs;
        }
        /// <summary>
        /// 格式化模板字符串
        /// </summary>
        /// <value></value>
        public string FormatString { get; set; }
        /// <summary>
        /// 格式化需要的参数
        /// </summary>
        /// <param name="string"></param>
        /// <returns></returns>
        public List<string> FormatArgs = new List<string>();
        /// <summary>
        /// 格式化结果
        /// </summary>
        /// <returns></returns>
        public string Result { get { return FormatArgs == null ? FormatString : string.Format(FormatString, FormatArgs.ToArray()); } }
    }
    public class FilterBuilder
    {
        public string Type = "or";
        public SqlFormatter SqlFormatter = new SqlFormatter();
        public List<FilterBuilder> SubFilterBuilder = new List<FilterBuilder>();
    }
    public class WhereSqlBuilder
    {
        public List<FilterBuilder> FilterBuilders = new List<FilterBuilder>();

        public string WhereSql
        {
            get
            {
                StringBuilder sql = new StringBuilder();
                if (FilterBuilders.Count > 0)
                {
                    sql.Append(" where ");
                }
                for (int i = 0; i < FilterBuilders.Count; i++)
                {
                    var item = FilterBuilders[i];
                    if (i != 0) sql.AppendFormat(" {0} ", item.Type);
                    GetSqlByFilterBuilder(sql, item);
                }
                return sql.ToString();
            }
        }
        public void GetSqlByFilterBuilder(StringBuilder sql, FilterBuilder filterBuilder)
        {
            if (filterBuilder.SubFilterBuilder.Count == 0)
                sql.AppendFormat(" {0} ", filterBuilder.SqlFormatter.Result);
            else
            {
                sql.Append(" (");
                for (int i = 0; i < filterBuilder.SubFilterBuilder.Count; i++)
                {
                    var item = filterBuilder.SubFilterBuilder[i];
                    if (i != 0) sql.AppendFormat(" {0} ", item.Type);
                    GetSqlByFilterBuilder(sql, item);
                }

                sql.Append(") ");
            }
        }

    }
    /// <summary>
    /// Join语句的传输对象
    /// </summary>
    public class JoinDto
    {
        public string MainTable { get; set; }
        public string MainTableColumn { get; set; }
        public string JoinTable { get; set; }
        public string JointColumn { get; set; }

        public override bool Equals(object obj)
        {
            JoinDto dto = (JoinDto)obj;
            if (this.MainTable == dto.MainTable
            && this.MainTableColumn == dto.MainTableColumn
            && this.JoinTable == dto.JoinTable
            && this.JointColumn == dto.JointColumn)
                return true;
            else return false;
        }
        public override string ToString()
        {
            return string.Format("{0}-{1}-{2}-{3}", MainTable, MainTableColumn, JoinTable, JointColumn);
        }
    }

    public class GroupByBuilder
    {
        public GroupByBuilder(SelectBuilder _selectBuilder, List<SelectColumnInput> _groupByInput)
        {
            selectBuilder = _selectBuilder;
            groupByInput = _groupByInput;
        }
        public SelectBuilder selectBuilder;
        public List<SelectColumnInput> groupByInput;
        public string Result
        {
            get
            {
                // var autoAddToGroupColumns = selectBuilder.GetAutoAddToGroupBy();
                // if (autoAddToGroupColumns == null && (groupByInput == null || groupByInput.Columns == null || groupByInput.Columns.Count == 0))
                //     return "";//即没有需要追加的分组列，也没有指定分组列
                // if (autoAddToGroupColumns != null && groupByInput.Columns.Count == 0)//追加select中需要分组的列
                // {
                //     foreach (var item in autoAddToGroupColumns)
                //     {
                //         if (!groupByInput.Columns.Exists(i => i.DataIndex == item.DataIndex))
                //             groupByInput.Columns.Add(item);
                //     }
                // }
                if (groupByInput.Count > 0)
                {
                    StringBuilder str = new StringBuilder(" group by ");
                    foreach (var item in groupByInput)
                    {
                        var clm = selectBuilder.selectFields.Find(i => i.NickName == item.NickName);
                        str.AppendFormat("`{0}`.`{1}`,", clm.FullTableName, clm.DataIndex);
                    }
                    str.Remove(str.Length - 1, 1);
                    return str.ToString();
                }
                else
                {
                    return "";
                }

            }
        }
    }

}

