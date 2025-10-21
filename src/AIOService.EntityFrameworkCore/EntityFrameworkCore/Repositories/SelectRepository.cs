using AIOService.Entities;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using Abp.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using System.Linq;
using Abp.UI;
using Newtonsoft.Json.Linq;
using AIOService.Dto;
using System.Collections;
using AIOService.Authorization;
using System.IO;
using MySql.Data.MySqlClient;
using AIOService.Core.FormEngine;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class SelectRepository : AbpZeroTemplateRepositoryBase<Form, string>, ISelectRepository
    {
        IProcedureHelper _procHelper;
        IFormRepository _FormRep;
        IFormFieldRepository _formFieldRep;
        IFormVisibilityRepository _formVisibility;
        SqlBuilder _sqlBuilder;
        public SelectRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider,
            IProcedureHelper procHelper,
            IFormRepository FormRep,
            IFormFieldRepository formFieldRep,
            IFormVisibilityRepository formVisibility) : base(dbContextProvider)
        {
            _procHelper = procHelper;
            _FormRep = FormRep;
            _formFieldRep = formFieldRep;
            _formVisibility = formVisibility;
        }

        //  数据库中常用的函数 获得当前时间
        const string mySqlStr_currentTime = " now() ";

        public List<JObject> GetSrc(string formFieldId, string qryStr, int? TenantId, long? UserId, List<int> roleIds)
        {
            if (!string.IsNullOrEmpty(qryStr))
                qryStr = qryStr.Replace("'", "\"");
            else qryStr = "";
            var field = _formFieldRep.GetAllIncluding(i => i.RelaFormEntity).FirstOrDefault(i => i.Id == formFieldId);
            if (field == null)
            {
                throw new UserFriendlyException("获取数据源失败，未找到field，id:" + formFieldId);
            }
            var dataSrcForm = field.RelaFormEntity;
            var typeId = field.RelaFormEntity.TypeId;// 表单类型，F4为存储过程，直接查询返回结果，存储过程默认为查询存储过程加后缀_src
            // var tableName = field.RelaTableFormEntity.TableName;
            var primaryKey = field.RelaFormEntity.PrimaryKey;
            var nameSql = field.RelaNameFieldIds;
            var formId = field.FormId;
            var whereSql = field.WhereSql;
            int DataSum = 0;
            if (typeId.ToString() == "F4") return _FormRep.FormProcSelect(dataSrcForm.TableName.ToString().Trim() + "_src", formId.ToString(), "", "", qryStr, 0, 0, 0, "查询", (int)UserId, (int)TenantId, out DataSum);
            // 要显示的formId
            string[] namesqls = nameSql.ToString().Split(',');
            var strSql = "";

            if (string.IsNullOrEmpty((primaryKey ?? "").ToString())) primaryKey = "_id";
            // 要显示列的 详细信息
            List<FormField> selectFields = _formFieldRep.GetAllList(i => namesqls.Contains(i.Id));
            List<FormField> subFields = null;
            string selectName = ""; string SqlName = ""; string SfilterValue = "", FfilterValue = ""; string strWhere = ""; string NameSql = "", TableName = "";
            ArrayList arrayList = new ArrayList();
            string[] relaD = new string[] { };
            for (int i = 0; i < namesqls.Length; i++)  ////防止多个字段，select查询语句返回的结果是经过排序的，与主表一致，以用户选择的顺序为准
            {
                var item = selectFields.FirstOrDefault(k => k.Id == namesqls[i]);
                if (item == null) continue;
                arrayList.Add(item.Id);
                //考虑下拉框关联显示字段 1、显示的字段中只存在一个关联显示  2、存在外键和关联显示
                if (!string.IsNullOrEmpty(item.RelaFormId))  //找下级
                {
                    subFields = new List<FormField>();
                    var subNameSqls = item.RelaNameFieldIds.Split(",");
                    if (subNameSqls == null || subNameSqls.Count() == 0) continue;
                    subFields = _formFieldRep.GetAllIncluding(f => f.RelaFormEntity).Where(f => subNameSqls.Contains(f.Id)).ToList();
                    if (subFields == null || subFields.Count == 0) continue;
                    SqlName = ""; relaD = item.RelaNameFieldIds.Split(',');
                    for (int j = 0; j < relaD.Length; j++)  //防止多个字段，select查询语句返回的结果是经过排序的，与主表一致，以用户选择的顺序为准
                    {
                        var obj = subFields.FirstOrDefault(k => k.Id == relaD[j]);
                        if (obj == null) continue;
                        TableName = obj.RelaFormEntity.TableName;
                        if (obj.Type == "date")
                        {
                            //if (item.RelaType == "2")
                            //    selectName += "+'/'+IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                            //else
                            //    selectName += "+'/'+IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                            selectName += " , IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                        }
                        else
                        {
                            //selectName += "+'/'+ISNULL(cast(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + " AS char),'')";
                            selectName += " , ISNULL(cast(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + " AS char),'')";
                        }
                    }
                    strSql += string.Format(" left Join `{0}` `relaD{1}` on `relaD{1}`.[{2}]=d.`{1}` ", TableName, item.DataIndex, subFields[0].FormEntity.PrimaryKey);
                }
                else
                {
                    if (item.Type == "date")
                        //selectName += "+'/'+IFNULL(DATE_FORMAT(d.`" + item.DataIndex + "` ,'%Y-%m-%d'),'')";
                        selectName += " , IFNULL(DATE_FORMAT(d.`" + item.DataIndex + "` ,'%Y-%m-%d'),'')";
                    else
                        //selectName += "+'/'+IFNULL(cast(d.`" + item.DataIndex + "` AS Char),'')";
                        selectName += " , IFNULL(cast(d.`" + item.DataIndex + "` AS Char),'')";
                }
                if (string.IsNullOrEmpty(selectName))
                {
                    throw new UserFriendlyException("获取数据源失败，未找到DataIndex对应值，id:" + formFieldId);
                }
            }
            //检查加载项筛选
            List<FormFilterDto> FormDetails = _formVisibility.QryFilterList(field.RelaFormId, UserId.ToString(), roleIds);
            ArrayList array = new ArrayList();
            bool IsHide = false; string strSQl = ""; int Index = 0;
            ArrayList formVisIds = new ArrayList();
            foreach (FormFilterDto f in FormDetails)
            {
                if (array.IndexOf(f.FieldId) > -1) continue;
                array.Add(f.FieldId);

                if (!string.IsNullOrEmpty(f.RelaTable))  //找下级
                {
                    subFields = new List<FormField>();
                    var subNameSqls = f.NameSql.Split(',');
                    subFields = _formFieldRep.GetAllIncluding(i => i.FormEntity).Where(i => subNameSqls.Contains(i.Id)).ToList();
                    if (subFields == null || subFields.Count == 0) continue;
                    SqlName = "";
                    foreach (string str in subNameSqls)
                    {
                        var obj = subFields.FirstOrDefault(g => g.Id == str);
                        if (obj == null) continue;
                        TableName = obj.FormEntity.SqlTableName;
                        if (string.IsNullOrEmpty(SqlName))
                        {
                            if (obj.Type == "date") SqlName = string.Format("IFNULL(DATE_FORMAT(`relaD{0}`.`{1}`,'%Y-%m-%d'),'')", f.DataIndex, obj.DataIndex);
                            else
                                SqlName = string.Format("IFNULL(CAST(`relaD{0}`.`{1}` AS CHAR),'')", f.DataIndex, obj.DataIndex);
                        }
                        else
                        {
                            if (obj.Type == "date") SqlName += "+'/'+IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", f.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                            else
                                SqlName += "+'/'+IFNULL(cast(" + string.Format("`relaD{0}`.`{1}`", f.DataIndex, obj.DataIndex) + " AS CHAR),'')";
                        }
                    }
                    if (arrayList.IndexOf(f.FieldId) == -1)  //此说明之前没被left
                        strSql += string.Format(" left Join {0} as `relaD{1}` on `relaD{1}`.`{2}`=d.`{1}` ", TableName, f.DataIndex, primaryKey);
                    SfilterValue = ""; FfilterValue = "";
                    var ff = FormDetails.Where(k => k.FieldId == (f.FieldId ?? "").ToString());
                    foreach (FormFilterDto v in ff)
                    {
                        switch (v.TypeId)
                        {
                            case "0":    //模糊查询
                                if (formVisIds.IndexOf(f.FormVisId + "_" + f.FieldId) > -1) continue;
                                // if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                //strWhere += string.Format(" AND ({0}) IN ({1})", SqlName, SfilterValue);
                                if (v.IsReverse)
                                {
                                    if (string.IsNullOrEmpty(v.Filter)) strSQl += string.Format(" IFNULL(({0}),'') not like '{1}'  ", SqlName, v.Filter);
                                    else
                                        strSQl += string.Format(" IFNULL(({0}),'') not like '%{1}%'  ", SqlName, v.Filter);
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(v.Filter)) strSQl += string.Format(" IFNULL(({0}),'')   like '{1}'  ", SqlName, v.Filter);
                                    else
                                        strSQl += string.Format(" IFNULL(({0}),'')   like '%{1}%'  ", SqlName, v.Filter);
                                }
                                foreach (var FormVis in ff.Where(k => k.FormVisId == v.FormVisId && k.FieldId == v.FieldId && k.FormDetailId != v.FormDetailId && k.TypeId == v.TypeId))
                                {
                                    if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (FormVis.IsReverse)  //是否反向
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} not like '{1}' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} not like '%{1}%' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} like '{1}' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} like '%{1}%' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                    }
                                }
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                formVisIds.Add(f.FormVisId + "_" + f.FieldId);
                                break;
                            case "10":   //精准查询
                                if (formVisIds.IndexOf(f.FormVisId + "_" + f.FieldId) > -1) continue;
                                //if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (v.IsReverse)
                                    strSQl += string.Format(" IFNULL(({0}),'')  not in ({1})  ", SqlName, "'" + v.Filter + "'");
                                else
                                    strSQl += string.Format(" IFNULL(({0}),'')  in  ({1})  ", SqlName, "'" + v.Filter + "'");
                                foreach (var FormVis in ff.Where(k => k.FormVisId == v.FormVisId && k.FieldId == v.FieldId && k.FormDetailId != v.FormDetailId && k.TypeId == v.TypeId))
                                {
                                    if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (FormVis.IsReverse)
                                        strSQl += string.Format(" IFNULL(d.{0},'')  not in ({1})  ", SqlName, "'" + FormVis.Filter + "'");
                                    else
                                        strSQl += string.Format("IFNULL(d.{0},'') in ({1})  ", SqlName, "'" + FormVis.Filter + "'");
                                }
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                formVisIds.Add(f.FormVisId + "_" + f.FieldId);
                                break;
                            case "21":   //大于begin值的num条数据
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT(`{0}`,'%Y-%m-%d') >= '{1}' and ", SqlName, v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,`{0}`,GETDATE()))>='{1}' and ", SqlName, Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,`{0}`,GETDATE()))>='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,`{0}`,GETDATE()))>='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,`{0}`,GETDATE()))>='{1}'  and ", SqlName, Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST(`{0}` AS DECIMAL) >= '{1}' and ", SqlName, v.Filter));
                                else
                                    strWhere += (string.Format(" `{0}` >= '{1}'  and ", SqlName, v.Filter));
                                break;
                            case "22":
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT(`{0}`,'%Y-%m-%d') <= '{1}' and ", SqlName, v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,`{0}`,GETDATE()))<='{1}' and ", SqlName, Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,`{0}`,GETDATE()))<='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,`{0}`,GETDATE()))<='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,`{0}`,GETDATE()))<='{1}'  and ", SqlName, Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST(`{0}` AS DECIMAL) >= '{1}' and ", SqlName, v.Filter));
                                else
                                    strWhere += (string.Format(" ({0}) >= '{1}'  and ", SqlName, v.Filter));
                                break;
                        }
                    }
                }
                else
                {
                    SfilterValue = ""; FfilterValue = "";
                    foreach (FormFilterDto v in FormDetails.Where(i => i.FieldId == f.FieldId))
                    {
                        switch (v.TypeId)
                        {
                            case "0":    //模糊查询
                                if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                // strWhere += string.Format(" AND ({0}) IN ({1})", "ISNULL(cast(d.[" + f.DataIndex + "] AS char),'')", SfilterValue);
                                if (v.IsReverse)
                                    strSQl += string.Format(" {0} not like '%{1}%'  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter);
                                else
                                    strSQl += string.Format(" {0}   like '%{1}%'  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter);
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                break;
                            case "10":   //精准查询
                                if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (v.IsReverse)
                                    strSQl += string.Format(" {0}  not in ({1})  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", "'" + v.Filter + "'");
                                else
                                    strSQl += string.Format(" {0}  in  ({1})  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", "'" + v.Filter + "'");
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                break;
                            case "21":   //大于begin值的num条数据
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT({0},'%Y-%m-%d') >= '{1}' and ", "IFNULL(cast(d.[" + f.DataIndex + "] AS char),'')", v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,{0},GETDATE()))>='{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,{0},GETDATE()))>='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,{0},GETDATE()))>='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,{0},GETDATE()))>='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST({0} AS DECIMAL) >= '{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter));
                                else
                                    strWhere += (string.Format(" {0} >= '{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter));
                                break;
                            case "22":
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT({0},'%Y-%m-%d') <= '{1}' and ", "IFNULL(cast(d.[" + f.DataIndex + "] AS char),'')", v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,{0},GETDATE()))<='{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,{0},GETDATE()))<='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,{0},GETDATE()))<='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,{0},GETDATE()))<='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST({0} AS DECIMAL) >= '{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", v.Filter));
                                else
                                    strWhere += (string.Format(" {0} >= '{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", v.Filter));
                                break;
                        }
                    }
                    //if (!string.IsNullOrEmpty(SfilterValue))    //正向筛选
                    //    strWhere += string.Format(" AND ({0}) IN ({1})", "IFNULL(cast(d." + f.DataIndex + " AS char),'')", SfilterValue);
                    //if (!string.IsNullOrEmpty(FfilterValue))
                    //    strWhere += string.Format(" AND ({0}) NOT IN ({1})", "IFNULL(cast(d." + f.DataIndex + " AS char),'')", FfilterValue);
                }
            }
            if (!string.IsNullOrEmpty(strWhere)) strWhere = " AND " + strWhere.Remove(strWhere.Length - 4, 4);
            //检测表中是否存在TenantId字段，存在；根据TenantId查询数据
            if (TenantId.HasValue && _FormRep.IsColumnExist(dataSrcForm.TableName, "TenantId", dataSrcForm.ConnectionId)) strWhere = " WHERE d.TenantId=" + TenantId + " " + strWhere;
            else { strWhere = " WHERE 1=1 " + strWhere; }

            // 要显示的列名
            string selectCols = " CONCAT_WS('/'" + selectName + ")";
            if (!string.IsNullOrEmpty(qryStr))
            {
                //string queryName = selectName.Substring(5);
                strWhere += string.Format(" AND ({1} like '%" + qryStr + "%')", primaryKey, selectCols);
            }
            var sql = string.Format(@"SELECT  d.{0} as id,{1} as `name`,'' as categoryId
                        FROM   {2} as d {3} {4} {5}", primaryKey, selectCols, dataSrcForm.SqlTableName, strSql, strWhere, string.IsNullOrWhiteSpace(whereSql) ? "" : " and " + whereSql);
            try
            {
                return JGetAll(sql, (int?)TenantId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("获取下拉框语句出错！", string.Format("拼接语句如下：" + sql));
            }
            //return _procHelper.GetComponentSrc("src_select", formFieldId, qryStr);
        }

        public List<JObject> GetSrc2(string formFieldId, string qryStr, int? TenantId, long? UserId, List<int> roleIds)
        {
            if (!string.IsNullOrEmpty(qryStr))
                qryStr = qryStr.Replace("'", "\"");
            else qryStr = "";
            var field = _formFieldRep.GetAllIncluding(i => i.RelaFormEntity).FirstOrDefault(i => i.Id == formFieldId);
            if (field == null)
            {
                throw new UserFriendlyException("获取数据源失败，未找到field，id:" + formFieldId);
            }
            var typeId = field.RelaFormEntity.TypeId;// 表单类型，F4为存储过程，直接查询返回结果，存储过程默认为查询存储过程加后缀_src
            var tableName = field.RelaFormEntity.TableName;
            var primaryKey = field.RelaFormEntity.PrimaryKey;
            var nameSql = field.RelaNameFieldIds;
            var formId = field.FormId;
            var whereSql = field.WhereSql;
            int DataSum = 0;
            if (typeId.ToString() == "F4") return _FormRep.FormProcSelect(tableName.ToString().Trim() + "_src", formId.ToString(), "", "", qryStr, 0, 0, 0, "查询", (int)UserId, (int)TenantId, out DataSum);

            string[] namesqls = nameSql.ToString().Split(',');
            var strSql = "";

            if (string.IsNullOrEmpty((primaryKey ?? "").ToString())) primaryKey = "_id";
            List<FormField> selectFields = _formFieldRep.GetAllList(i => namesqls.Contains(i.Id));
            List<FormField> subFields = null;
            string selectName = ""; string SqlName = ""; string SfilterValue = "", FfilterValue = ""; string strWhere = ""; string NameSql = "", TableName = "";
            ArrayList arrayList = new ArrayList();
            string[] relaD = new string[] { };
            for (int i = 0; i < namesqls.Length; i++)  ////防止多个字段，select查询语句返回的结果是经过排序的，与主表一致，以用户选择的顺序为准
            {
                var item = selectFields.FirstOrDefault(k => k.Id == namesqls[i]);
                if (item == null) continue;
                arrayList.Add(item.Id);
                //考虑下拉框关联显示字段 1、显示的字段中只存在一个关联显示  2、存在外键和关联显示
                if (!string.IsNullOrEmpty(item.RelaFormId))  //找下级
                {
                    subFields = new List<FormField>();
                    var subNameSqls = item.RelaNameFieldIds.Split(",");
                    if (subNameSqls == null || subNameSqls.Count() == 0) continue;
                    subFields = _formFieldRep.GetAllIncluding(f => f.RelaFormEntity).Where(f => subNameSqls.Contains(f.Id)).ToList();
                    if (subFields == null || subFields.Count == 0) continue;
                    SqlName = ""; relaD = item.RelaNameFieldIds.Split(',');
                    for (int j = 0; j < relaD.Length; j++)  //防止多个字段，select查询语句返回的结果是经过排序的，与主表一致，以用户选择的顺序为准
                    {
                        var obj = subFields.FirstOrDefault(k => k.Id == relaD[j]);
                        if (obj == null) continue;
                        TableName = obj.RelaFormEntity.TableName;
                        if (obj.Type == "date")
                        {
                            if (item.RelaType == "2")
                                selectName += "+'/'+IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                            else
                                selectName += "+'/'+IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                        }
                        else
                        {
                            selectName += "+'/'+ISNULL(cast(" + string.Format("`relaD{0}`.`{1}`", item.DataIndex, obj.DataIndex) + " AS char),'')";
                        }
                    }
                    strSql += string.Format(" left Join `{0}` `relaD{1}` on `relaD{1}`.[{2}]=d.`{1}` ", TableName, item.DataIndex, subFields[0].FormEntity.PrimaryKey);
                }
                else
                {
                    if (item.Type == "date") selectName += "+'/'+IFNULL(DATE_FORMAT(d.`" + item.DataIndex + "` ,'%Y-%m-%d'),'')";
                    else
                        selectName += "+'/'+IFNULL(cast(d.`" + item.DataIndex + "` AS Char),'')";
                }
                if (string.IsNullOrEmpty(selectName))
                {
                    throw new UserFriendlyException("获取数据源失败，未找到DataIndex对应值，id:" + formFieldId);
                }
            }
            //检查加载项筛选
            List<FormFilterDto> FormDetails = _formVisibility.QryFilterList(field.FormId, UserId.ToString(), roleIds);
            ArrayList array = new ArrayList();
            bool IsHide = false; string strSQl = ""; int Index = 0;
            ArrayList formVisIds = new ArrayList();
            foreach (FormFilterDto f in FormDetails)
            {
                if (array.IndexOf(f.FieldId) > -1) continue;
                array.Add(f.FieldId);

                if (!string.IsNullOrEmpty(f.RelaTable))  //找下级
                {
                    subFields = new List<FormField>();
                    var subNameSqls = f.NameSql.Split(',');
                    subFields = _formFieldRep.GetAllIncluding(i => i.RelaFormEntity).Where(i => subNameSqls.Contains(i.Id)).ToList();
                    if (subFields == null || subFields.Count == 0) continue;
                    SqlName = "";
                    foreach (string str in subNameSqls)
                    {
                        var obj = subFields.FirstOrDefault(g => g.Id == str);
                        if (obj == null) continue;
                        TableName = obj.RelaFormEntity.TableName;
                        if (string.IsNullOrEmpty(SqlName))
                        {
                            if (obj.Type == "date") SqlName = string.Format("IFNULL(DATE_FORMAT(`relaD{0}`.`{1}`,'%Y-%m-%d'),'')", f.DataIndex, obj.DataIndex);
                            else
                                SqlName = string.Format("IFNULL(CAST(`relaD{0}`.`{1}` AS CHAR),'')", f.DataIndex, obj.DataIndex);
                        }
                        else
                        {
                            if (obj.Type == "date") SqlName += "+'/'+IFNULL(DATE_FORMAT(" + string.Format("`relaD{0}`.`{1}`", f.DataIndex, obj.DataIndex) + ",'%Y-%m-%d'),'')";
                            else
                                SqlName += "+'/'+IFNULL(cast(" + string.Format("`relaD{0}`.`{1}`", f.DataIndex, obj.DataIndex) + " AS CHAR),'')";
                        }
                    }
                    if (arrayList.IndexOf(f.FieldId) == -1)  //此说明之前没被left
                        strSql += string.Format(" left Join `{0}` `relaD{1}` on `relaD{1}`.`{2}`=d.`{1}` ", TableName, f.DataIndex, primaryKey);
                    SfilterValue = ""; FfilterValue = "";
                    var ff = FormDetails.Where(k => k.FieldId == (f.FieldId ?? "").ToString());
                    foreach (FormFilterDto v in ff)
                    {
                        switch (v.TypeId)
                        {
                            case "0":    //模糊查询
                                if (formVisIds.IndexOf(f.FormVisId + "_" + f.FieldId) > -1) continue;
                                // if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                //strWhere += string.Format(" AND ({0}) IN ({1})", SqlName, SfilterValue);
                                if (v.IsReverse)
                                {
                                    if (string.IsNullOrEmpty(v.Filter)) strSQl += string.Format(" IFNULL(({0}),'') not like '{1}'  ", SqlName, v.Filter);
                                    else
                                        strSQl += string.Format(" IFNULL(({0}),'') not like '%{1}%'  ", SqlName, v.Filter);
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(v.Filter)) strSQl += string.Format(" IFNULL(({0}),'')   like '{1}'  ", SqlName, v.Filter);
                                    else
                                        strSQl += string.Format(" IFNULL(({0}),'')   like '%{1}%'  ", SqlName, v.Filter);
                                }
                                foreach (var FormVis in ff.Where(k => k.FormVisId == v.FormVisId && k.FieldId == v.FieldId && k.FormDetailId != v.FormDetailId && k.TypeId == v.TypeId))
                                {
                                    if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (FormVis.IsReverse)  //是否反向
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} not like '{1}' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} not like '%{1}%' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} like '{1}' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} like '%{1}%' ", "IFNULL((" + SqlName + "),'')", FormVis.Filter);
                                    }
                                }
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                formVisIds.Add(f.FormVisId + "_" + f.FieldId);
                                break;
                            case "10":   //精准查询
                                if (formVisIds.IndexOf(f.FormVisId + "_" + f.FieldId) > -1) continue;
                                //if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (v.IsReverse)
                                    strSQl += string.Format(" IFNULL(({0}),'')  not in ({1})  ", SqlName, "'" + v.Filter + "'");
                                else
                                    strSQl += string.Format(" IFNULL(({0}),'')  in  ({1})  ", SqlName, "'" + v.Filter + "'");
                                foreach (var FormVis in ff.Where(k => k.FormVisId == v.FormVisId && k.FieldId == v.FieldId && k.FormDetailId != v.FormDetailId && k.TypeId == v.TypeId))
                                {
                                    if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (FormVis.IsReverse)
                                        strSQl += string.Format(" IFNULL(d.{0},'')  not in ({1})  ", SqlName, "'" + FormVis.Filter + "'");
                                    else
                                        strSQl += string.Format("IFNULL(d.{0},'') in ({1})  ", SqlName, "'" + FormVis.Filter + "'");
                                }
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                formVisIds.Add(f.FormVisId + "_" + f.FieldId);
                                break;
                            case "21":   //大于begin值的num条数据
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT(`{0}`,'%Y-%m-%d') >= '{1}' and ", SqlName, v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,`{0}`,GETDATE()))>='{1}' and ", SqlName, Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,`{0}`,GETDATE()))>='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,`{0}`,GETDATE()))>='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,`{0}`,GETDATE()))>='{1}'  and ", SqlName, Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST(`{0}` AS DECIMAL) >= '{1}' and ", SqlName, v.Filter));
                                else
                                    strWhere += (string.Format(" `{0}` >= '{1}'  and ", SqlName, v.Filter));
                                break;
                            case "22":
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT(`{0}`,'%Y-%m-%d') <= '{1}' and ", SqlName, v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,`{0}`,GETDATE()))<='{1}' and ", SqlName, Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,`{0}`,GETDATE()))<='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,`{0}`,GETDATE()))<='{1}'  and ", SqlName, Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,`{0}`,GETDATE()))<='{1}'  and ", SqlName, Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST(`{0}` AS DECIMAL) >= '{1}' and ", SqlName, v.Filter));
                                else
                                    strWhere += (string.Format(" ({0}) >= '{1}'  and ", SqlName, v.Filter));
                                break;
                        }
                    }
                }
                else
                {
                    SfilterValue = ""; FfilterValue = "";
                    foreach (FormFilterDto v in FormDetails.Where(i => i.FieldId == f.FieldId))
                    {
                        switch (v.TypeId)
                        {
                            case "0":    //模糊查询
                                if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                // strWhere += string.Format(" AND ({0}) IN ({1})", "ISNULL(cast(d.[" + f.DataIndex + "] AS char),'')", SfilterValue);
                                if (v.IsReverse)
                                    strSQl += string.Format(" {0} not like '%{1}%'  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter);
                                else
                                    strSQl += string.Format(" {0}   like '%{1}%'  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter);
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                break;
                            case "10":   //精准查询
                                if (!string.IsNullOrEmpty(strSQl)) { if (v.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (v.IsReverse)
                                    strSQl += string.Format(" {0}  not in ({1})  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", "'" + v.Filter + "'");
                                else
                                    strSQl += string.Format(" {0}  in  ({1})  ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", "'" + v.Filter + "'");
                                strWhere += (string.Format(" ({0})  and ", strSQl));
                                break;
                            case "21":   //大于begin值的num条数据
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT({0},'%Y-%m-%d') >= '{1}' and ", "IFNULL(cast(d.[" + f.DataIndex + "] AS char),'')", v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,{0},GETDATE()))>='{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,{0},GETDATE()))>='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,{0},GETDATE()))>='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,{0},GETDATE()))>='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST({0} AS DECIMAL) >= '{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter));
                                else
                                    strWhere += (string.Format(" {0} >= '{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS char),'')", v.Filter));
                                break;
                            case "22":
                                if ((string.IsNullOrEmpty(v.DataType) || v.DataType.ToLower() == "dt") && (v.Type == "date" || v.Type == "time"))   //按日期
                                    strWhere += (string.Format(" DATE_FORMAT({0},'%Y-%m-%d') <= '{1}' and ", "IFNULL(cast(d.[" + f.DataIndex + "] AS char),'')", v.Filter));
                                else if (v.DataType == "yy" && (v.Type == "date" || v.Type == "time"))  //按年，小于等于N年
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(YY,{0},GETDATE()))<='{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.DataType == "mm" && (v.Type == "date" || v.Type == "time"))  //按月，小于等于N月
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(MM,{0},GETDATE()))<='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.DataType == "ww" && (v.Type == "date" || v.Type == "time"))  //按周，小于等于N周
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(WW,{0},GETDATE()))<='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.DataType == "dd" && (v.Type == "date" || v.Type == "time"))  //按日，小于等于N日
                                { int.TryParse(v.Filter, out Index); Index = 0 - Index; strWhere += (string.Format(" (DATEDIFF(DD,{0},GETDATE()))<='{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", Index)); }
                                else if (v.Type == "num")
                                    strWhere += (string.Format(" CAST({0} AS DECIMAL) >= '{1}' and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", v.Filter));
                                else
                                    strWhere += (string.Format(" {0} >= '{1}'  and ", "IFNULL(cast(d.`" + f.DataIndex + "` AS CHAR),'')", v.Filter));
                                break;
                        }
                    }
                    //if (!string.IsNullOrEmpty(SfilterValue))    //正向筛选
                    //    strWhere += string.Format(" AND ({0}) IN ({1})", "IFNULL(cast(d." + f.DataIndex + " AS char),'')", SfilterValue);
                    //if (!string.IsNullOrEmpty(FfilterValue))
                    //    strWhere += string.Format(" AND ({0}) NOT IN ({1})", "IFNULL(cast(d." + f.DataIndex + " AS char),'')", FfilterValue);
                }
            }
            if (!string.IsNullOrEmpty(strWhere)) strWhere = " AND " + strWhere.Remove(strWhere.Length - 4, 4);
            //检测表中是否存在TenantId字段，存在；根据TenantId查询数据
            if (TenantId.HasValue && _FormRep.IsColumnExist(tableName.ToString(), "TenantId", null)) strWhere = " WHERE d.TenantId=" + TenantId + " " + strWhere;
            else { strWhere = " WHERE 1=1 " + strWhere; }
            if (!string.IsNullOrEmpty(qryStr))
            {
                strWhere += string.Format(" AND ({1} like '%" + qryStr + "%')", primaryKey, selectName.Substring(5));
            }
            var sql = string.Format(@"SELECT  d.{0} as id,{1} as name,'' as categoryId
                        FROM   `{2}` d {3} {4} {5}", primaryKey, selectName.Substring(5), tableName, strSql, strWhere, string.IsNullOrWhiteSpace(whereSql) ? "" : " and " + whereSql);
            try
            {
                return JGetAll(sql, (int?)TenantId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("获取下拉框语句出错！", string.Format("拼接语句如下：" + sql));
            }
            //return _procHelper.GetComponentSrc("src_select", formFieldId, qryStr);
        }

        /// <summary>
        /// 模板体验，获取列表数据
        /// </summary>
        /// <param name="formFieldId">字段ID</param>
        /// <param name="qryStr"></param>
        /// <param name="TenantId"></param>
        /// <returns></returns>
        public List<JObject> GetAIOSrc(string formFieldId, string qryStr, int? TenantId, long? UserId)
        {

            JObject field = JGet(string.Format(@"SELECT top 20  NameSql,f.TableName,f.PrimaryKey
                                                FROM    dbo.TemplateFormFields fd
                                                LEFT JOIN dbo.TemplateForms f ON f.Id=fd.RelaTable
                                                WHERE   fd.Id = '{0}' ", formFieldId), (int?)TenantId);
            if (field == null)
            {
                throw new UserFriendlyException("获取数据源失败，未找到field，id:" + formFieldId);
            }
            var nameSql = field.Property("NameSql").Value;
            string strWhere = "";
            if (!string.IsNullOrEmpty((nameSql ?? "").ToString()))
            {
                foreach (var value in nameSql.ToString().Split(','))
                {
                    strWhere += "'" + value + "',";
                }
                if (!string.IsNullOrEmpty(strWhere)) strWhere = strWhere.Substring(0, strWhere.Length - 1);
            }
            else
            {
                return new List<JObject>();
            }
            var tableName = field.Property("TableName").Value;
            var primaryKey = field.Property("PrimaryKey").Value;
            if (string.IsNullOrEmpty((primaryKey ?? "").ToString())) primaryKey = "_id";
            var sql = string.Format(@"SELECT  DataIndex
                        FROM    dbo.TemplateFormFields
                        WHERE   Id IN ( {0} )", strWhere);
            List<JObject> dataIndexs = JGetAll(sql, (int?)TenantId);
            string selectName = "";
            foreach (var item in dataIndexs)
            {
                selectName += "+'/'+IFNULL(cast(`" + item.Property("dataindex").Value + "` AS char),'')";
            }
            if (string.IsNullOrEmpty(selectName))
            {
                throw new UserFriendlyException("获取数据源失败，未找到DataIndex对应值，id:" + formFieldId);
            }
            //检测表中是否存在TenantId字段，存在；根据TenantId查询数据
            if (_FormRep.IsColumnExist(tableName.ToString(), "TenantId", null)) strWhere = " WHERE TenantId='" + TenantId + "' AND CreatorUserId=" + UserId + " AND IsDeleted='0' ";
            else strWhere = " WHERE 1=1 " + strWhere;
            if (!string.IsNullOrEmpty(qryStr))
            {
                strWhere += string.Format(" AND ({1} like '%" + qryStr + "%')", primaryKey, selectName.Substring(5));
            }
            sql = string.Format(@"SELECT  top 20  {0} as id,{1} as name,'' as categoryId
                        FROM  {2}{3}", primaryKey, selectName.Substring(5), tableName, strWhere);

            return JGetAll(sql, (int?)TenantId);
        }

        //public List<Data> GetSrcByLabel(string label, string qryStr, long uid)
        //{
        //    try
        //    {
        //        MySqlParameter[] pars = new MySqlParameter[3]
        //          {
        //        new MySqlParameter("@label",label),
        //        new MySqlParameter("@qryStr",string.IsNullOrEmpty(qryStr)?"":qryStr),
        //        new MySqlParameter("@uid",uid)
        //          };
        //        return Context.Set<Data>().FromSql("src_select_byLabel" + " @label,@qryStr,@uid", pars).ToListAsync().Result;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (ex.ToString().Contains("不存在"))
        //        {
        //            string sql = @"CREATE PROC src_select_byLabel
        //                            @label varchar(50) ,
        //                            @qryStr varchar(50) ,
        //                            @uid INT
        //                        AS
        //                            SELECT id,name,categoryId";
        //            Context.Database.ExecuteSqlCommand(sql);
        //            return new List<Data>() { new Data() { Id = "0", Name = "未设置数据源", CategoryId = "0" } };
        //        }
        //        else
        //        {
        //            throw new UserFriendlyException(ex.ToString());
        //        }
        //    }
        //}
        /// <summary>
        /// 更改用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool UpdateUser(EditUserInputDto input, int? TenantId)
        {
            string SQL = " UPDATE AbpUsers SET name='" + input.Name + @"',Surname='" + input.Surname + @"',UserName='" + input.UserName + @"',NormalizedEmailAddress='" + input.NormalizedEmailAddress + "' ";
            if (!string.IsNullOrEmpty(input.Password))
                SQL += ",Password='" + input.Password + "'";
            SQL += " ,EmailAddress='" + input.EmailAddress + @"',LastLoginTime=" + mySqlStr_currentTime + ",LastModificationTime=" + mySqlStr_currentTime + ",LastModifierUserId='" + input.UserId + "' ";
            SQL += "  WHERE id='" + input.Id + "'";
            return ExecuteSql(SQL) > 0 ? true : false;
        }

        public List<JObject> GetFormDataSrc(string formFieldId, string qryStr, int? TenantId, long? UserId, List<int> roleIds)
        {
            JObject field = JGet(string.Format(@"SELECT top 20  NameSql,f.TableName,f.PrimaryKey,f.Id
                                                FROM    FormField fd
                                                LEFT JOIN Form f ON f.Id=fd.RelaTable
                                                WHERE   fd.Id = '{0}' and f.IsDeleted=0 AND fd.IsDeleted=0 ", formFieldId), (int?)TenantId);
            if (field == null)
            {
                throw new UserFriendlyException("获取数据源失败，未找到field，id:" + formFieldId);
            }
            var nameSql = field.Property("NameSql").Value;
            string strWhere = "";
            string[] l = new string[] { };   //防止多个字段，查询时自动排序，显示位置错乱，严格按照界面所选的先后显示值
            if (!string.IsNullOrEmpty((nameSql ?? "").ToString()))
            {
                foreach (var value in nameSql.ToString().Split(','))
                {
                    strWhere += "'" + value + "',";
                }
                if (!string.IsNullOrEmpty(strWhere)) strWhere = strWhere.Substring(0, strWhere.Length - 1);
                l = nameSql.ToString().Split(',');
            }
            else
            {
                return new List<JObject>();
            }
            var strSql = "";
            var tableName = field.Property("TableName").Value;
            var primaryKey = field.Property("PrimaryKey").Value;
            if (string.IsNullOrEmpty((primaryKey ?? "").ToString())) primaryKey = "_id";
            var sql = string.Format(@"SELECT  DataIndex,RelaTable,NameSql,Id
                        FROM    FormField
                        WHERE   Id IN ( {0} )", strWhere);
            List<JObject> dataIndexs = JGetAll(sql, (int?)TenantId);
            List<JObject> jObjects = null;
            string selectName = ""; string SqlName = ""; string SfilterValue = "", FfilterValue = ""; strWhere = ""; string NameSql = "", TableName = "";
            ArrayList arrayList = new ArrayList();
            string[] relaD = new string[] { };
            for (int i = 0; i < l.Length; i++)  ////防止多个字段，select查询语句返回的结果是经过排序的，与主表一致，以用户选择的顺序为准
            {
                var item = dataIndexs.FirstOrDefault(k => (k.Property("id").Value ?? "").ToString() == (l[i] ?? "").ToString());
                if (item == null) continue;
                arrayList.Add(item.Property("id").Value.ToString());
                if (!string.IsNullOrEmpty(item.Property("relatable").Value.ToString()))  //找下级
                {
                    jObjects = new List<JObject>();
                    NameSql = "'" + (item.Property("namesql").Value ?? "").ToString().Replace(",", "','") + "'";
                    if (NameSql == null || NameSql.Count() == 0) continue;
                    jObjects = JGetAll(string.Format(@"SELECT f.TableName,f.PrimaryKey,fd.DataIndex,fd.Id
                                                FROM    FormField fd
                                                LEFT JOIN Form f ON f.Id=fd.formid
                                                WHERE f.Id='{0}' and  fd.Id  IN  ({1}) and  f.IsDeleted=0 AND fd.IsDeleted=0   ", item.Property("relatable").Value.ToString(), NameSql), (int?)TenantId);
                    if (jObjects == null || jObjects.Count == 0) continue;
                    SqlName = ""; relaD = (item.Property("namesql").Value ?? "").ToString().Split(',');
                    for (int j = 0; j < relaD.Length; j++)  //防止多个字段，select查询语句返回的结果是经过排序的，与主表一致，以用户选择的顺序为准
                    {
                        var obj = jObjects.FirstOrDefault(k => (k.Property("id").Value ?? "").ToString() == (relaD[j] ?? "").ToString());
                        if (obj == null) continue;
                        TableName = (obj.Property("tablename").Value ?? "").ToString();
                        selectName += "+'/'+IFNULL(cast(" + string.Format("[relaD{0}].{1}", item.Property("dataindex").Value, obj.Property("dataindex").Value.ToString()) + " AS char),'')";
                    }
                    strSql += string.Format(" left Join [{0}] [relaD{1}] on [relaD{1}].[{2}]=d.[{1}] ", TableName, item.Property("dataindex").Value, primaryKey);
                }
                else
                {
                    selectName += "+'/'+IFNULL(cast(d." + item.Property("dataindex").Value + " AS char),'')";
                }
                if (string.IsNullOrEmpty(selectName))
                {
                    throw new UserFriendlyException("获取数据源失败，未找到DataIndex对应值，id:" + formFieldId);
                }
            }
            //检查加载项筛选
            List<FormFilterDto> FormDetails = _formVisibility.QryFilterList(field.Property("Id").Value.ToString(), UserId.ToString(), roleIds);
            ArrayList array = new ArrayList();
            bool IsHide = false;
            foreach (FormFilterDto f in FormDetails)
            {
                if (array.IndexOf(f.FieldId) > -1) continue;
                array.Add(f.FieldId);
                if (!string.IsNullOrEmpty(f.RelaTable))  //找下级
                {
                    jObjects = new List<JObject>();
                    NameSql = "'" + (f.NameSql ?? "").ToString().Replace(",", "','") + "'";
                    jObjects = JGetAll(string.Format(@"SELECT f.TableName,f.PrimaryKey,fd.DataIndex
                                                FROM  FormField fd
                                                LEFT JOIN Form f ON f.Id=fd.formid
                                                WHERE f.Id='{0}' and  fd.Id  IN  ({1}) and  f.IsDeleted=0 AND fd.IsDeleted=0   ", f.RelaTable, NameSql), (int?)TenantId);
                    if (jObjects == null || jObjects.Count == 0) continue;
                    SqlName = "";
                    foreach (var obj in jObjects)
                    {
                        TableName = (obj.Property("tablename").Value ?? "").ToString();
                        if (string.IsNullOrEmpty(SqlName)) SqlName = string.Format("IFNULL(cAST(`relaD{0}`.`{1}` AS CHAR),'')", f.DataIndex, obj.Property("dataindex").Value.ToString());
                        else SqlName += "+'/'+ISNULL(cast(" + string.Format("`relaD{0}`.{1}", f.DataIndex, obj.Property("dataindex").Value.ToString()) + " AS char),'')";
                    }
                    if (arrayList.IndexOf(f.FieldId) == -1)  //此说明之前已被left
                        strSql += string.Format(" left Join `{0}` `relaD{1}` on `relaD{1}`.`{2}`=d.`{1}` ", TableName, f.DataIndex, primaryKey);
                    SfilterValue = ""; FfilterValue = "";
                    var ff = FormDetails.Where(k => k.FieldId == (f.FieldId ?? "").ToString());
                    foreach (FormFilterDto v in ff)
                    {
                        if (v.TypeId == "正向筛选")
                        {
                            if (string.IsNullOrEmpty(SfilterValue)) SfilterValue = "'" + v.Filter.Replace(",", "','") + "'";
                            else SfilterValue += ",'" + v.Filter.Replace(",", "','") + "'";
                        }
                        else if (v.TypeId == "反向筛选")
                        {
                            if (string.IsNullOrEmpty(FfilterValue)) FfilterValue = "'" + v.Filter.Replace(",", "','") + "'";
                            else FfilterValue += ",'" + v.Filter.Replace(",", "','") + "'";
                        }
                    }
                    if (!string.IsNullOrEmpty(SfilterValue))    //正向筛选
                        strWhere += string.Format(" AND ({0}) IN ({1})", SqlName, SfilterValue);
                    if (!string.IsNullOrEmpty(FfilterValue))
                        strWhere += string.Format(" AND ({0}) NOT IN ({1})", SqlName, FfilterValue);
                }
                else
                {
                    if (f.TypeId != "隐藏列")
                        selectName += "+'/'+ISNULL(cast(d." + f.DataIndex + " AS char),'')";
                    SfilterValue = ""; FfilterValue = "";
                    foreach (FormFilterDto v in FormDetails.Where(i => i.FieldId == f.FieldId))
                    {
                        if (v.TypeId == "正向筛选")
                        {
                            if (string.IsNullOrEmpty(SfilterValue)) SfilterValue = "'" + v.Filter.Replace(",", "','") + "'";
                            else SfilterValue += ",'" + v.Filter.Replace(",", "','") + "'";
                        }
                        else if (v.TypeId == "反向筛选")
                        {
                            if (string.IsNullOrEmpty(FfilterValue)) FfilterValue = "'" + v.Filter.Replace(",", "','") + "'";
                            else FfilterValue += ",'" + v.Filter.Replace(",", "','") + "'";
                        }
                    }
                    if (!string.IsNullOrEmpty(SfilterValue))    //正向筛选
                        strWhere += string.Format(" AND ({0}) IN ({1})", "ISNULL(cast(d." + f.DataIndex + " AS char),'')", SfilterValue);
                    if (!string.IsNullOrEmpty(FfilterValue))
                        strWhere += string.Format(" AND ({0}) NOT IN ({1})", "ISNULL(cast(d." + f.DataIndex + " AS char),'')", FfilterValue);
                }
            }
            //检测表中是否存在TenantId字段，存在；根据TenantId查询数据
            if (TenantId.HasValue && _FormRep.IsColumnExist(tableName.ToString(), "TenantId", null)) strWhere = " WHERE d.TenantId='" + TenantId + "' AND d.IsDeleted='0' " + strWhere;
            else strWhere = " WHERE 1=1 " + strWhere;
            if (!string.IsNullOrEmpty(qryStr)) strWhere += "  " + primaryKey + " IN (" + qryStr + ")";   //根据字段检索
            sql = string.Format(@"SELECT  top 20  d.{0} as id,{1} as name,'' as categoryId
                        FROM  {2} d {3} {4}", primaryKey, selectName.Substring(5), tableName, strSql, strWhere);
            return JGetAll(sql, (int?)TenantId);
            //return _procHelper.GetComponentSrc("src_select", formFieldId, qryStr);
        }
    }
}
