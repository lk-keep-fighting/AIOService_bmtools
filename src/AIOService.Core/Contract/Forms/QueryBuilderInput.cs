using System.Collections.Generic;
namespace AIOService.Dto
{
    public enum QueryDebugModel
    {
        Close = 0,
        /// <summary>
        /// 返回已分页sql
        /// 在调试时如果sql本身有问题可能会获取不到，因为获取分页之前会先执行获取数据行数的语句，此时可以用模式11
        /// </summary>
        PagedSql = 10,
        /// <summary>
        /// 基本sql，未分页
        /// </summary>
        BaseSql = 11,
        /// <summary>
        /// 执行并返回sql
        /// </summary>
        QueryAndReturnSql = 20,

    }
    public class QueryBuilderInput
    {
        public QueryBuilderInput()
        {
            PageNumber = 1;
            PageSize = 10;
        }
        public string Debug { get; set; }
        public string FormId { get; set; }
        public List<string> Ids = new List<string>();
        public List<FilterInput> Filters = new List<FilterInput>();
        /// <summary>
        /// 获取的展示列，默认为空，代表所有
        /// </summary>
        /// <typeparam name="SelectInput"></typeparam>
        /// <returns></returns>
        public List<SelectColumnInput> Select = new List<SelectColumnInput>();
        /// <summary>
        /// 查询的列中是否存在聚合列，存在则不追加主键_id，且不分页，不自动排序
        /// </summary>
        /// <returns></returns>
        public bool IsFnColumnExist { get { return Select.Exists(i => !string.IsNullOrWhiteSpace(i.Fn)); } }
        /// <summary>
        /// 查询的指标
        /// </summary>
        /// <typeparam name="SelectColumnsInput"></typeparam>
        /// <returns></returns>
        public List<SelectColumnInput> Indexes = new List<SelectColumnInput>();
        public List<SelectColumnInput> GroupBy = new List<SelectColumnInput>();
        public List<OrderByInput> OrderBy = new List<OrderByInput>();
        /// <summary>
        /// 默认1
        /// </summary>
        /// <value></value>
        public int PageNumber { get; set; }
        /// <summary>
        /// 默认10
        /// </summary>
        /// <value></value>
        public int PageSize { get; set; }
    }

    public class FilterInput
    {
        public FilterInput()
        {
            Method = "like";
            Type = "or";
            IsKey = false;
        }
        public string DataIndex { get; set; }
        /// <summary>
        /// like-模糊查询所有values
        /// btw区间查询value[0]~value[1]
        /// =等于匹配所有values，
        /// <=、<小于等于value[0]，>，>=大于等于value[0]
        /// </summary>
        /// <value></value>
        public string Method { get; set; }
        /// <summary>
        /// or-多条件或查询，无此参数默认and与查询
        /// </summary>
        /// <value></value>
        public string Type { get; set; }
        /// <summary>
        /// 是否按key值查询
        /// </summary>
        /// <value></value>
        public bool IsKey { get; set; }
        public List<string> Values { get; set; }

        public List<FilterInput> SubFilters;
    }
    public class SelectColumnInput
    {
        public string DataIndex { get; set; }
        string _nickName;
        /// <summary>
        /// 指定别名
        /// </summary>
        /// <value></value>
        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_nickName))
                {
                    if (string.IsNullOrEmpty(Fn))
                    {
                        return DataIndex;
                    }
                    else
                    {
                        return string.Format("{0}-{1}", DataIndex, Fn);
                    }
                }
                else
                {
                    return _nickName;
                }
            }
            set { _nickName = value; }
        }
        /// <summary>
        /// Sql自带计算函数，sum、count、avg、min、max
        /// 后期可考虑扩展
        /// </summary>
        /// <value></value>
        public string Fn { get; set; }
    }
    // public class GroupByInput
    // {
    //     public List<SelectColumnInput> Columns = new List<SelectColumnInput>();
    //     public List<FilterInput> Having = new List<FilterInput>();
    // }
    /// <summary>
    /// //排序条件，desc默认false正序排列，多个排序条件按数组下标先后
    /// </summary>
    public class OrderByInput
    {
        public OrderByInput()
        {
            Desc = false;
        }
        public string DataIndex { get; set; }
        public bool Desc { get; set; }
    }
}