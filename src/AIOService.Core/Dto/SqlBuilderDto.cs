using System;
using System.Collections.Generic;
using System.Text;
//using AIOService.Core.Dto;
using AIOService.Entities;

namespace AIOService.Dto
{
    public class SqlBuilderDto
    {
        /// <summary>
        /// BuildSql结果,纯数据获取,不含分页
        /// </summary>
        /// <value>The origin SQL.</value>
        public string originSql { get; set; }
        public string originSqlLower
        {
            get { return originSql.ToLower(); }
        }
        /// <summary>
        /// 最终查询语句
        /// </summary>
        public StringBuilder selectSql = new StringBuilder("select ");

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
        /// 所有查询条件，包含可见范围、用户输入查询条件
        /// </summary>
        public StringBuilder whereSql = new StringBuilder(" where 1=1 ");
        /// <summary>
        /// 排序字段
        /// </summary>
        public StringBuilder orderSql = new StringBuilder();
        /// <summary>
        /// 分组字段
        /// </summary>
        /// <returns></returns>
        public StringBuilder groupSql = new StringBuilder();
        /// <summary>
        /// 对于查询语句解析后的统计数据行数语句
        /// </summary>
        /// <returns></returns>
        public StringBuilder countSql = new StringBuilder();

        /// <summary>
        /// 保存转换后的列名，key为DataIndex，value为转换后列的别名
        /// </summary>
        public Dictionary<string, string> displayClms = new Dictionary<string, string>();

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
        /// 是否是selectView模式
        /// sql作为视图查询，仍然会解析字段，但不应该追加默认排序
        /// </summary>
        /// <value></value>
        public bool IsSelectViewModel { get { return form.ViewType == "3"; } }
        /// <summary>
        /// dataindex被转换后的fields
        /// </summary>
        public List<FormFieldDto> newFields = new List<FormFieldDto>();
        /// <summary>
        /// 显示的列编号
        /// </summary>
        /// <value></value>
        public List<string> showFieldIds { get; set; }
        /// <summary>
        /// 统计字段编号与对应的统计符号，如：
        /// fieldId1：sum
        /// fieldId2：count
        /// </summary>
        /// <value></value>
        public Dictionary<string, string> eachFieldMethod { get; set; }

        public List<FormFieldDto> groupFields = new List<FormFieldDto>();
        /// <summary>
        /// sql是否可执行
        /// </summary>
        /// <value></value>
        public bool IsOk = true;
    }


}
