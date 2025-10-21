using Abp.Domain.Repositories;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using AIOService.Dto;
using AIOService.Forms.Dto;
using Newtonsoft.Json.Linq;
using Abp.UI;
using System.Linq;
using AIOService.IRepositories;
using System.Collections;
using AIOService.Base;

namespace AIOService.Forms
{
    /// <summary>
    /// 表单视图管理
    /// </summary>
    public class FormViewAppService : AIOServiceAppServiceBase, IFormViewAppService
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;
        IFormDataRepository _formDataRepo;
        IFormVisibilityAppService _formVisibilityAppService;
        IFormVisibilityRepository _formVisibilityRepository;
        IFormUserRoleRepository _teamUsers;
        IFormForeignKeyRepository _foreignKeyRepository;
        public FormViewAppService(IFormRepository formRepo,
           IRepository<FormField, string> formFieldRepo,
            IFormDataRepository formDataRepo,
               IFormVisibilityAppService formVisibilityAppService,
               IFormVisibilityRepository formVisibilityRepository,
               IFormUserRoleRepository teamUsers,
               IFormForeignKeyRepository foreignKeyRepository
               )
        {
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
            _formDataRepo = formDataRepo;
            _formVisibilityAppService = formVisibilityAppService;
            _formVisibilityRepository = formVisibilityRepository;
            _teamUsers = teamUsers;
            _foreignKeyRepository = foreignKeyRepository;
        }


        /// <summary>
        /// 获取数据可见数据sql，类似于返回视图，对于表的筛选条件，封装在视图中
        /// </summary>
        /// <returns></returns>
        private string GetTableVisbleDataSql(string tableName, string formId, List<FormField> fields, bool IsTrue, List<string> FieldIdList, string YFormId, string YType, string FormType, string relaSql)
        {
            var formVisiblitys = _formVisibilityAppService.QryALL(new QueryFormVisInput() { FormId = formId, TypeId = 1 });   //获得系统标签
            if (IsTrue) fields = _formFieldRepo.GetAllList(i => i.FormId == formId && !i.IsDeleted);   //表示不是主表
            StringBuilder whereSql = new StringBuilder();
            ArrayList formVisIds = new ArrayList();
            string ColumsName = ""; string strSQl = ""; int Index = 0;
            string LeftSql = "";
            ArrayList arrayList = new ArrayList();
            foreach (var item in formVisiblitys)
            {
                foreach (var detail in item.FormVisibilityDetails)
                {
                    if (detail.TypeId == "90" || detail.TypeId == "80") continue;   //90：隐藏列,80：排序
                    if (detail.Filter == null) continue;
                    var field = fields.FirstOrDefault(i => i.Id == detail.FieldId);
                    if (field == null) throw new UserFriendlyException("未检测系统标签相关字段信息，详细请查看日志！", "表单[" + formId + "]，标签字段[" + detail.FieldId + "]不存在！");
                    var SqlValue = item.FormVisibilityDetails.Where(i => i.FormVisibilityId == detail.FormVisibilityId && i.FieldId == detail.FieldId && i.Id != detail.Id && i.TypeId == detail.TypeId);
                    switch (detail.TypeId)
                    {
                        case "0":  //模糊查询
                            if (field.RelaType == "1")   //关联外表
                            {
                                //检测是否存在外关联，如果有，则条件根据外关联查询，如果没有则根据主键查询
                                if (formVisIds.IndexOf(detail.FormVisibilityId + "_" + detail.FieldId) > -1) continue;  //模糊和精准查询：同一个主表，字段，查询条件用”OR“。其他用“and”。
                                //var reldTable = _formRepo.Get(field.RelaTable);
                                var reldTable = _formRepo.FirstOrDefault(i => i.Id == field.RelaFormId);
                                if (reldTable == null) throw new UserFriendlyException("未检测系统标签相关字段信息，详细请查看日志！", "字段[" + field.Id + "]所关联表单[" + field.RelaFormId + "]不存在！");
                                string[] clmReldId = field.RelaNameFieldIds.Split(',');
                                var reldFormFields = _formFieldRepo.GetAllList().Where(i => i.FormId == field.RelaFormId && clmReldId.Contains(i.Id) && !i.IsDeleted);
                                foreach (var FieldId in clmReldId)
                                {
                                    if (!string.IsNullOrEmpty(ColumsName)) ColumsName += "+'/'+";
                                    var rfield = reldFormFields.FirstOrDefault(i => i.Id == FieldId);
                                    if (rfield == null) continue;
                                    if (field.Type.ToLower() == "multiselect")
                                    {
                                        if (rfield.Type == "date")
                                            ColumsName += "CONVERT(VARCHAR(10),[" + rfield.DataIndex + "],120)";
                                        else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + rfield.DataIndex + "],120)";
                                        else if (rfield.Type == "num") ColumsName += "CAST(ISNULL([" + rfield.DataIndex + "],'0') AS VARCHAR)";
                                        else ColumsName += "CAST(ISNULL([" + rfield.DataIndex + "],'') AS VARCHAR)";
                                    }
                                    else
                                    {
                                        if (rfield.Type == "date")
                                            ColumsName += "CONVERT(VARCHAR(10),[" + reldTable.TableName + "_" + field.DataIndex + "].[" + rfield.DataIndex + "],120)";
                                        else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + reldTable.TableName + "_" + field.DataIndex + "].[" + rfield.DataIndex + "],120)";
                                        else if (rfield.Type == "num") ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + field.DataIndex + "].[" + rfield.DataIndex + "],'0') AS VARCHAR)";
                                        else ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + field.DataIndex + "].[" + rfield.DataIndex + "],'') AS VARCHAR)";
                                    }
                                }
                                if (clmReldId.Length > 1) ColumsName = string.Format(" CASE WHEN ({0})='/' THEN '' ELSE {0} END ", ColumsName);

                                if (field.Type.ToLower() == "multiselect")  //复选框，多项选择
                                {
                                    strSQl = "";
                                    ColumsName = string.Format(@"(select  '【'+{0}+'】'  from {1} where 1=1  AND {2} IN ( SELECT 
                            SqlValue
                         FROM dbo.Func_SplitStrToTable(d.{3}, ',') ) FOR XML PATH(''))", ColumsName, reldTable.TableName, reldTable.PrimaryKey, field.DataIndex);
                                    if (detail.IsReverse ?? false)  //是否反向
                                    {
                                        //  strSQl += string.Format(" {0} <> '{1}' ", "(" + ColumsName + ")", detail.Filter);
                                        if (string.IsNullOrEmpty(detail.Filter)) strSQl += string.Format(" {0} not like '{1}' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                        else
                                            strSQl += string.Format(" {0} not like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                    }
                                    else
                                    {
                                        // strSQl += string.Format(" {0} <> '{1}' ", "(" + ColumsName + ")", detail.Filter);
                                        if (string.IsNullOrEmpty(detail.Filter)) strSQl += string.Format(" {0} like '{1}' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                        else
                                            strSQl += string.Format(" {0} like '%{1}%' ", "(" + ColumsName + ")", detail.Filter);
                                    }
                                    foreach (var FormVis in SqlValue)
                                    {
                                        if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                        if (FormVis.IsReverse ?? false)  //是否反向
                                        {
                                            if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} not like '{1}' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                            else
                                                strSQl += string.Format(" {0} not like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                        }
                                        else
                                        {
                                            if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} like '{1}' ", "(" + ColumsName + ")", FormVis.Filter);
                                            else
                                                strSQl += string.Format(" {0} like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                        }
                                    }
                                    whereSql.Append(string.Format(" ({0}) and ", strSQl));
                                    formVisIds.Add(detail.FormVisibilityId + "_" + detail.FieldId);
                                    continue;
                                }  //复选，多选框
                                strSQl = "";
                                if (detail.IsReverse ?? false)   //是否反向操作
                                {
                                    if (string.IsNullOrEmpty(detail.Filter)) strSQl += string.Format(" {0}  not like '{1}' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                    else
                                        strSQl += string.Format(" {0}  not like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                }
                                else  //是否反向操作
                                {
                                    if (string.IsNullOrEmpty(detail.Filter)) strSQl += string.Format(" {0}  like '{1}' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                    else
                                        strSQl += string.Format(" {0}  like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", detail.Filter);
                                }
                                foreach (var FormVis in SqlValue)
                                {
                                    if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (FormVis.IsReverse ?? false)  //是否反向
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} not like '{1}' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} not like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} like '{1}' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} like '%{1}%' ", "ISNULL((" + ColumsName + "),'')", FormVis.Filter);
                                    }
                                }
                                whereSql.Append(string.Format(" ({0}) and ", strSQl, "'"));
                                if (arrayList.IndexOf(reldTable.TableName + "_" + field.DataIndex) == -1)
                                {
                                    arrayList.IndexOf(reldTable.TableName + "_" + field.DataIndex);
                                    LeftSql += " LEFT JOIN [" + reldTable.TableName + "]  [" + reldTable.TableName + "_" + field.DataIndex + "] ON [" + reldTable.TableName + "_" + field.DataIndex + "].[" + ((reldTable.PrimaryKey ?? "") == "" ? "_id" : reldTable.PrimaryKey) + "]=d.[" + field.DataIndex + "]";
                                }
                            }
                            else if (field.RelaType == "2")
                            {
                                //       var f= fields.Where(i=>i.Id==field.RelaFieldId).ToList();
                                //       if (f == null || f.Count == 0) continue;
                                //       var reldTable = _formRepo.FirstOrDefault(i => i.Id == f[0].RelaTable);
                                //       if (reldTable == null) throw new UserFriendlyException("未检测系统标签相关字段信息，详细请查看日志！", "字段[" + field.Id + "]所关联表单[" + field.RelaTable + "]不存在！");
                                //       string[] clmReldId = f[0].NameSql.Split(',');
                                //       var reldFormFields = _formFieldRepo.GetAllList().Where(i => i.FormId == f[0].RelaTable && clmReldId.Contains(i.Id) && !i.IsDeleted);
                                //       foreach (var FieldId in clmReldId)
                                //       {
                                //           if (!string.IsNullOrEmpty(ColumsName)) ColumsName += "+'/'+";
                                //           var rfield = reldFormFields.FirstOrDefault(i => i.Id == FieldId);
                                //           if (rfield == null) continue;
                                //           if (field.Type.ToLower() == "multiselect")
                                //           {
                                //               if (rfield.Type == "date")
                                //                   ColumsName += "CONVERT(VARCHAR(10),[" + rfield.DataIndex + "],120)";
                                //               else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + rfield.DataIndex + "],120)";
                                //               else if (rfield.Type == "num") ColumsName += "CAST(ISNULL([" + rfield.DataIndex + "],'0') AS VARCHAR)";
                                //               else ColumsName += "CAST(ISNULL([" + rfield.DataIndex + "],'') AS VARCHAR)";
                                //           }
                                //           else
                                //           {
                                //               if (rfield.Type == "date")
                                //                   ColumsName += "CONVERT(VARCHAR(10),[" + reldTable.TableName + "_" + f[0].DataIndex + "].[" + rfield.DataIndex + "],120)";
                                //               else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + reldTable.TableName + "_" + f[0].DataIndex + "].[" + rfield.DataIndex + "],120)";
                                //               else if (rfield.Type == "num") ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + f[0].DataIndex + "].[" + rfield.DataIndex + "],'0') AS VARCHAR)";
                                //               else ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + f[0].DataIndex + "].[" + rfield.DataIndex + "],'') AS VARCHAR)";
                                //           }
                                //       }
                                //       if (field.Type.ToLower() == "multiselect")  //复选框，多项选择
                                //       {
                                //           strSQl = "";
                                //           ColumsName = string.Format(@"(select  '【'+{0}+'】'  from {1} where 1=1  AND {2} IN ( SELECT 
                                //   SqlValue
                                //FROM dbo.Func_SplitStrToTable(d.{3}, ',') ) FOR XML PATH(''))", ColumsName, reldTable.TableName, reldTable.PrimaryKey, f[0].DataIndex);
                                //           if (detail.IsReverse ?? false)  //是否反向
                                //               strSQl += string.Format(" {0} not like '%{1}%' ", "(" + ColumsName + ")", detail.Filter);
                                //           else
                                //               strSQl += string.Format(" {0} like '%{1}%' ", "(" + ColumsName + ")", detail.Filter);
                                //           foreach (var FormVis in SqlValue)
                                //           {
                                //               if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                //               if (FormVis.IsReverse ?? false)  //是否反向
                                //                   strSQl += string.Format(" {0} not like '%{1}%' ", "(" + ColumsName + ")", FormVis.Filter);
                                //               else
                                //                   strSQl += string.Format(" {0} like '%{1}%' ", "(" + ColumsName + ")", FormVis.Filter);
                                //           }
                                //           whereSql.Append(string.Format(" ({0}) and ", strSQl));
                                //           formVisIds.Add(detail.FormVisibilityId + "_" + detail.FieldId);
                                //           continue;
                                //       }  //复选，多选框
                                //       strSQl = "";
                                //       if (detail.IsReverse ?? false)   //是否反向操作
                                //       {
                                //           strSQl += string.Format(" {0}  not like '%{1}%' ", "(" + ColumsName + ")", detail.Filter);
                                //       }
                                //       else  //是否反向操作
                                //       {
                                //           strSQl += string.Format(" {0}  like '%{1}%' ", "(" + ColumsName + ")", detail.Filter);
                                //       }
                                //       foreach (var FormVis in SqlValue)
                                //       {
                                //           if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                //           if (FormVis.IsReverse ?? false)  //是否反向
                                //               strSQl += string.Format(" {0} not like '%{1}%' ", "(" + ColumsName + ")", FormVis.Filter);
                                //           else
                                //               strSQl += string.Format(" {0} like '%{1}%' ", "(" + ColumsName + ")", FormVis.Filter);
                                //       }
                                //       whereSql.Append(string.Format(" ({0}) and ", strSQl, "'"));
                                //       if (arrayList.IndexOf(reldTable.TableName+"_"+ f[0].DataIndex) == -1)
                                //       {
                                //           arrayList.IndexOf(reldTable.TableName+"_"+ f[0].DataIndex);
                                //           LeftSql += " LEFT JOIN [" + reldTable.TableName + "]  [" + reldTable.TableName + "_" + f[0].DataIndex + "] ON [" + reldTable.TableName + "_" + f[0].DataIndex + "].[" + ((reldTable.PrimaryKey ?? "") == "" ? "_id" : reldTable.PrimaryKey) + "]=d.[" + f[0].DataIndex + "]";
                                //       }
                            }
                            else
                            {
                                strSQl = "";
                                if (detail.IsReverse ?? false)  //是否反向操作
                                {
                                    if (string.IsNullOrEmpty(detail.Filter)) strSQl += string.Format(" d.{0}  not  like '{1}' ", field.DataIndex, detail.Filter);
                                    else
                                        strSQl += string.Format(" d.{0}  not  like '%{1}%' ", field.DataIndex, detail.Filter);
                                }
                                else   //是否反向操作
                                {
                                    if (string.IsNullOrEmpty(detail.Filter)) strSQl += string.Format(" d.{0}  like '{1}' ", field.DataIndex, detail.Filter);
                                    else
                                        strSQl += string.Format(" d.{0}  like '%{1}%' ", field.DataIndex, detail.Filter);
                                }
                                foreach (var FormVis in SqlValue)
                                {
                                    //if (FormVis.TypeId != detail.TypeId) continue;
                                    if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (FormVis.IsReverse ?? false)  //是否反向
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} not like '{1}' ", field.DataIndex, FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} not like '%{1}%' ", field.DataIndex, FormVis.Filter);
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" {0} like '{1}' ", field.DataIndex, FormVis.Filter);
                                        else
                                            strSQl += string.Format(" {0} like '%{1}%' ", field.DataIndex, FormVis.Filter);
                                    }
                                }
                                whereSql.Append(string.Format(" ({0}) and ", strSQl));
                            }
                            formVisIds.Add(detail.FormVisibilityId + "_" + detail.FieldId);
                            break;
                        case "10":   //精准查询
                            if (formVisIds.IndexOf(detail.FormVisibilityId + "_" + detail.FieldId) > -1) continue;
                            strSQl = "";
                            if (detail.IsReverse ?? false)
                                strSQl += string.Format(" d.{0}  not in ({1})  ", field.DataIndex, "'" + detail.Filter + "'");
                            else
                                strSQl += string.Format(" d.{0}  in ({1})  ", field.DataIndex, "'" + detail.Filter + "'");
                            foreach (var FormVis in SqlValue)
                            {
                                // if (FormVis.TypeId != detail.TypeId) continue;
                                if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (FormVis.IsReverse ?? false)
                                    strSQl += string.Format(" d.{0}  not in ({1})  ", field.DataIndex, "'" + FormVis.Filter + "'");
                                else
                                    strSQl += string.Format(" d.{0} in ({1})  ", field.DataIndex, "'" + FormVis.Filter + "'");
                            }
                            whereSql.Append(string.Format(" ({0}) and ", strSQl));
                            formVisIds.Add(detail.FormVisibilityId + "_" + detail.FieldId);
                            break;
                        case "21":  //大于begin值的num条数据。dt:日期,yy:年,mm:月,ww:周,dd:日
                            if ((string.IsNullOrEmpty(detail.DataType) || detail.DataType.ToLower() == DataTypes.DT.ToString().ToLower()) && (field.Type == "date" || field.Type == "time"))  //按日期
                                whereSql.Append(string.Format(" CONVERT(VARCHAR(10),d.[{0}],120) >= '{1}' and ", field.DataIndex, detail.Filter));
                            else if (detail.DataType.ToLower() == DataTypes.YY.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))   //按年，大于等于N年
                            { int.TryParse(detail.Filter, out Index); Index = 0 - Index; whereSql.Append(string.Format(" (DATEDIFF(YY,d.[{0}],GETDATE())）>='{1}' and ", field.DataIndex, Index)); }
                            else if (detail.DataType.ToLower() == DataTypes.MM.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按月，大于等于N月
                            { int.TryParse(detail.Filter, out Index); Index = 0 - Index; whereSql.Append(string.Format(" (DATEDIFF(MM,d.[{0}],GETDATE()))>='{1}' and ", field.DataIndex, Index)); }
                            else if (detail.DataType.ToLower() == DataTypes.WW.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按周，大于等于N周
                            { int.TryParse(detail.Filter, out Index); Index = 0 - Index; whereSql.Append(string.Format(" (DATEDIFF(WW,d.[{0}],GETDATE()))>='{1}' and ", field.DataIndex, Index)); }
                            else if (detail.DataType.ToLower() == DataTypes.DD.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按日，大于等于N日
                            { int.TryParse(detail.Filter, out Index); Index = 0 - Index; whereSql.Append(string.Format(" (DATEDIFF(DD,d.[{0}],GETDATE()))>='{1}' and ", field.DataIndex, Index)); }
                            else whereSql.Append(string.Format(" d.[{0}] >='{1}' and ", field.DataIndex, detail.Filter));
                            break;
                        case "22":  //小于end值的num条数据。dt:日期,yy:年,mm:月,ww:周,dd:日
                            if ((string.IsNullOrEmpty(detail.DataType) || detail.DataType.ToLower() == DataTypes.DT.ToString().ToLower()) && (field.Type == "date" || field.Type == "time"))   //按日期
                                whereSql.Append(string.Format(" CONVERT(VARCHAR(10),d.[{0}],120) <= '{1}' and ", field.DataIndex, detail.Filter));
                            else if (detail.DataType.ToLower() == DataTypes.YY.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按年，小于等于N年
                            { int.TryParse(detail.Filter, out Index); whereSql.Append(string.Format(" (DATEDIFF(YY,d.[{0}],GETDATE()))<='{1}' and ", field.DataIndex, detail.Filter)); }
                            else if (detail.DataType.ToLower() == DataTypes.MM.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按月，小于等于N月
                            { int.TryParse(detail.Filter, out Index); whereSql.Append(string.Format(" (DATEDIFF(MM,d.[{0}],GETDATE()))<='{1}' and ", field.DataIndex, detail.Filter)); }
                            else if (detail.DataType.ToLower() == DataTypes.WW.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按周，小于等于N周
                            { int.TryParse(detail.Filter, out Index); whereSql.Append(string.Format(" (DATEDIFF(WW,d.[{0}],GETDATE()))<='{1}' and ", field.DataIndex, detail.Filter)); }
                            else if (detail.DataType.ToLower() == DataTypes.DD.ToString().ToLower() && (field.Type == "date" || field.Type == "time"))  //按日，小于等于N日
                            { int.TryParse(detail.Filter, out Index); whereSql.Append(string.Format(" (DATEDIFF(DD,d.[{0}],GETDATE()))<='{1}' and ", field.DataIndex, detail.Filter)); }
                            else
                                whereSql.Append(string.Format(" d.[{0}] <= '{1}' and ", field.DataIndex, detail.Filter));
                            break;
                    }
                }
            }
            if (IsTrue)
            {
                StringBuilder sql = new StringBuilder(GetSelectSql(formId, null, null, FieldIdList, YFormId, YType, "", relaSql));
                if (whereSql.Length > 0)
                {
                    whereSql.Remove(whereSql.Length - 4, 4);
                    if (!string.IsNullOrEmpty(LeftSql)) sql.Append(LeftSql);
                    sql.Append("  where ");
                    sql.Append(whereSql.Remove(whereSql.Length - 1, 1));
                }
                return sql.ToString();
            }
            else
            {
                return whereSql.Length > 0 ? whereSql.Remove(whereSql.Length - 1, 1).ToString() : "";
            }
        }

        public PagedResultDto<JObject> QryPagedFormDatas(QryFormDataInput input)
        {
            var form = _formRepo.FirstOrDefault(i => i.Id == input.FormId && !i.IsDeleted);
            if (form == null) throw new UserFriendlyException("未检测到此表单相关信息，请检查！");
            string strPrimaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey;    //获取主键
            if (form.TypeId.ToLower() == FormType.f4)  //存储过程返回查询
            {
                if (!_formRepo.IsProcNameExist(form.TableName.Trim(), AbpSession.TenantId)) //N
                {
                    throw new UserFriendlyException(LogType.lt901, "未检查到此表单[" + form.Name + "]查询存储过程！");
                }
                string UserVisIds = string.Empty;
                string InputStr = string.Empty;
                if (input.VisIds != null)
                {
                    foreach (int vId in input.VisIds)
                        UserVisIds += vId + ",";
                    if (!string.IsNullOrEmpty(UserVisIds)) UserVisIds = UserVisIds.Substring(0, UserVisIds.Length - 1);
                }
                if (input.InputStr != null)
                {
                    foreach (string str in input.InputStr)
                        InputStr += str + "§";
                    if (!string.IsNullOrEmpty(InputStr)) InputStr = InputStr.Substring(0, InputStr.Length - 1);
                }
                int DataSum = 0;
                var list = _formRepo.FormProcSelect(form.TableName.Trim(), input.FormId, (input._id ?? ""), UserVisIds, InputStr, input.PageNumber, input.PageSize, 0, "查询", (AbpSession.UserId ?? 0), (AbpSession.TenantId ?? 0), out DataSum);
                return new PagedResultDto<JObject>(DataSum, ObjectMapper.Map<List<JObject>>(list));
            }
            else   //字段拼接查询
            {
                var fields = _formFieldRepo.GetAllList(i => i.FormId == input.FormId && !i.IsDeleted);
                var RelaTableRepeat = fields.FirstOrDefault(i => !string.IsNullOrEmpty(i.RelaFormId) && i.RelaFormId.Contains(input.FormId));  //检测下表单自己是否引用自己，如果有提示报错，不然存在死循环。
                if (RelaTableRepeat != null) throw new UserFriendlyException("请检查当前表单字段是否存在引用当前表单，系统不允许同表单相互引用！");
                var sql = GetSelectSql(input.FormId, input.ColumnList, input.InputStr, null, input.FormId, null, input.FormTypes, "");
                sql += ConvertOrderbySqlToWhereSql(sql, input, fields, strPrimaryKey, CurUserRoleIds);
                var orderBySql = ConvertSelectSqlToOrderbySql(sql, input, fields, CurUserRoleIds);
                var pagedSql = ConvertOrderBySqlToPagedSql(orderBySql, input, CurUserRoleIds);
                try
                {
                    int count = GetDataCount(sql, AbpSession.TenantId);
                    var list = _formDataRepo.GetDatasFromSql(pagedSql, AbpSession.TenantId);
                    return new PagedResultDto<JObject>(count, ObjectMapper.Map<List<JObject>>(list));
                }
                catch (Exception ex)
                {
                    throw new UserFriendlyException(LogType.lt901, "获取查询语句出错！" + ex.Message, string.Format("拼接语句如下：" + sql));
                }
            }
        }
        /// <summary>
        /// 1、以下存在主表（同一个FormId）多次关联同一张表，采用循环方式存在多次关联表并且生成的语句也重复
        /// 2、循环检索并显示所有关联表字段：
        ///         弊端1、关联表的字段也是外键并不是主表所显示字段，这样增加 2 检索和减少查询效率 （已解决）  
        ///         弊端2、关联表显示字段多少影响查询效率，字段显示越少查询效率越快。 （已解决）
        /// </summary>
        /// <param name="formId"></param>
        /// <param name="inputColumns"></param>
        /// <param name="qryStrings"></param>
        /// <param name="FieldIdList">需要查询的字段</param>
        /// <param name="YFormId">初始FormId</param>
        /// <returns></returns>
        private string GetSelectSql(string formId, List<AIOService.Dto.QryColumn> inputColumns, List<string> qryStrings, List<string> FieldIdList, string YFormId, string YType, string FormType, string relaTypeSql)
        {
            var fields = new List<FormField>() { };
            var form = _formRepo.Get(formId);

            StringBuilder selectSql = new StringBuilder("select ");
            StringBuilder joinSql = new StringBuilder();
            //初始查询全部字段
            if (formId.Equals(YFormId))
            {
                fields = _formFieldRepo.GetAllList(i => i.FormId == formId && !i.IsDeleted);
                #region 同步使用，时间戳  Base.FormType.f3
                if (FormType == Base.FormType.f3)   //同步表单
                {
                    selectSql.Append(" CONVERT(BIGINT,_ts) as [timestamp],");  //时间戳，前提表中存在此_ts (timestamp)字段
                }
                #endregion
            }
            else
            {  //关联表只查询需要显示的字段，因为采用循环方式，防止关联的表也存在多级关联查询，并且关联的字段并非是主表所显示字段，增加了信息检索，减少查询效率
                fields = _formFieldRepo.GetAllList(i => i.FormId == formId && FieldIdList.Contains(i.Id));
            }
            if (!string.IsNullOrEmpty(relaTypeSql)) selectSql.Append(" " + relaTypeSql);
            List<string> FieldIds = new List<string>(); string multiselectClm = string.Empty;
            foreach (var field in fields)
            {
                if (string.IsNullOrEmpty(field.DataIndex)) continue;    //DataIndex不允许为空
                switch (field.RelaType)
                {
                    case "0"://正常显示列
                        if (!string.IsNullOrEmpty(YType) && YType.ToLower() == "multiselect")    //外联的是多选框
                        {
                            //selectSql.Append(" '【'+");   //符号"[" LIKE 查询有问题,"{" 运行报错
                            //if (field.Type == "date")   //短日期类型
                            //    selectSql.Append(string.Format("CONVERT(VARCHAR(10),[{0}],120) ", field.DataIndex));
                            //else if (field.Type == "time")
                            //    selectSql.Append(string.Format("CONVERT(VARCHAR(19),[{0}],120) ", field.DataIndex));
                            //else if (field.Type == "num")
                            //    selectSql.Append(string.Format("CAST(ISNULL([{0}],'0') AS NVARCHAR(max)) ", field.DataIndex));
                            //else selectSql.Append(string.Format("CAST(ISNULL([{0}],'') AS NVARCHAR(max)) ", field.DataIndex));
                            //selectSql.Append(string.Format(" +'】',"));
                            if (field.Type == "date")   //短日期类型
                                multiselectClm += string.Format("CONVERT(VARCHAR(10),[{0}],120)+'/'+", field.DataIndex);
                            else if (field.Type == "time")
                                multiselectClm += string.Format("CONVERT(VARCHAR(19),[{0}],120)+'/'+", field.DataIndex);
                            else if (field.Type == "num")
                                multiselectClm += string.Format("CAST(ISNULL([{0}],'0') AS NVARCHAR(max))+'/'+", field.DataIndex);
                            else multiselectClm += string.Format("CAST(ISNULL([{0}],'') AS NVARCHAR(max))+'/'+", field.DataIndex);
                            if (fields[fields.Count - 1].Id.Equals(field.Id))
                            {
                                multiselectClm = multiselectClm.Remove(multiselectClm.Length - 5, 5);
                                selectSql.Append("  '【'+");
                                //多字段以/分隔。当多字段拼接出的值为/的话说明此字段为空值
                                if (fields.Count > 1) selectSql.Append(string.Format(" CASE WHEN ({0})='/' THEN '' ELSE ({0}) END ", multiselectClm));
                                else
                                    selectSql.Append(string.Format("({0})", multiselectClm));
                                selectSql.Append(string.Format("+'】' ,"));
                            }
                        }
                        else
                        {
                            if (field.Type == "date")   //短日期类型
                                selectSql.Append(string.Format("CONVERT(VARCHAR(10),d.[{0}],120) [{0}],", field.DataIndex));
                            else if (field.Type == "time")
                                selectSql.Append(string.Format("CONVERT(VARCHAR(19),d.[{0}],120) [{0}],", field.DataIndex));
                            else if (field.Type == "num")
                                selectSql.Append(string.Format("CAST(ISNULL(d.[{0}],'0') AS NVARCHAR(max)) [{0}],", field.DataIndex));
                            else selectSql.Append(string.Format("CAST(ISNULL(d.[{0}],'') AS NVARCHAR(max)) [{0}],", field.DataIndex));
                        }
                        break;
                    case "1"://关联外键，需联合查询显示，并可能存在多列
                        var relaClmIds = field.RelaNameFieldIds.Split(',');
                        FieldIds.AddRange(relaClmIds);
                        string displayClm = "";
                        string relaSql = "", relaFields = "";
                        // var relaForm = _formRepo.Get(field.RelaTable);
                        var relaForm = _formRepo.FirstOrDefault(field.RelaFormId);
                        if (relaForm == null) throw new UserFriendlyException("关联表被删除或不存在，请检查！");
                        var relaFormNickName = "[" + relaForm.TableName + "_" + field.DataIndex + "]";
                        if (field.Type.ToLower() != "multiselect")
                        {
                            var relaFieldsList = _formFieldRepo.GetAllList(i => i.FormId == field.RelaFormId && relaClmIds.Contains(i.Id));  //一次性查询数据
                            foreach (var clmId in relaClmIds)
                            {
                                //var clm = _formFieldRepo.Get(clmId);   //过多与数据库交互
                                var rfield = relaFieldsList.FirstOrDefault(i => i.Id == clmId);  //一次性查询数据，本地检索判断
                                if (rfield == null) continue;
                                if ((YType ?? "").ToLower() == "multiselect")
                                {
                                    if (rfield.Type == "date")   //短日期类型
                                        displayClm += string.Format("CONVERT(VARCHAR(10),[{0}],120)+'/'+", rfield.DataIndex);
                                    else if (rfield.Type == "time") displayClm += string.Format("CONVERT(VARCHAR(19),[{0}],120)+'/'+", rfield.DataIndex);
                                    else
                                        displayClm += string.Format("CAST(ISNULL([{0}],'') AS NVARCHAR(max))+'/'+", rfield.DataIndex);
                                }
                                else
                                {
                                    if (rfield.Type == "date")   //短日期类型
                                        displayClm += string.Format("CONVERT(VARCHAR(10),{0}.[{1}],120)+'/'+", relaFormNickName, rfield.DataIndex);
                                    else if (rfield.Type == "time") displayClm += string.Format("CONVERT(VARCHAR(19),{0}.[{1}],120)+'/'+", relaFormNickName, rfield.DataIndex);
                                    else if (rfield.Type == "num")
                                        displayClm += string.Format("CAST(ISNULL({0}.[{1}],'0') AS NVARCHAR(max))+'/'+", relaFormNickName, rfield.DataIndex);
                                    else
                                        displayClm += string.Format("CAST(ISNULL({0}.[{1}],'') AS NVARCHAR(max))+'/'+", relaFormNickName, rfield.DataIndex);
                                }
                            }
                            if (string.IsNullOrEmpty(displayClm))
                            {
                                throw new UserFriendlyException("通过关联字段【" + field.Name + "】未检索到相关信息，请检查表单设计是否正确！");
                            }

                            displayClm = displayClm.Remove(displayClm.Length - 5, 5);
                            if (!string.IsNullOrEmpty(YType) && YType.ToLower() == "multiselect")   //多选框
                            {
                                selectSql.Append("  '【'+");
                                //多字段以/分隔。当多字段拼接出的值为/的话说明此字段为空值
                                if (relaClmIds.Length > 1) selectSql.Append(string.Format(" CASE WHEN ({0})='/' THEN '' ELSE {0} END ", displayClm));
                                else
                                    selectSql.Append(string.Format("{0}", displayClm));
                                selectSql.Append(string.Format("+'】'  as  [{0}],", field.DataIndex));
                            }
                            else
                            {
                                //多字段以/分隔。当多字段拼接出的值为/的话说明此字段为空值
                                if (relaClmIds.Length > 1) selectSql.Append(string.Format(" CASE WHEN ({0})='/' THEN '' ELSE {0} END  as [{1}],", displayClm, field.DataIndex));
                                else
                                    selectSql.Append(string.Format("{0} as [{1}],", displayClm, field.DataIndex));
                            }
                            //处理了此列的关联显示字段
                            var relaDisplayFields = fields.FindAll((i) => i.RelaFieldId == field.Id).ToList();

                            foreach (var relaFiled in relaDisplayFields)
                            {
                                relaClmIds = relaFiled.RelaNameFieldIds.Split(',');
                                // FieldIds.AddRange(relaClmIds);
                                displayClm = ""; relaFields = "";
                                relaFieldsList = _formFieldRepo.GetAllList(i => i.FormId == field.RelaFormId && relaClmIds.Contains(i.Id));   // && !i.IsDeleted 条件去掉，不然很多问题
                                foreach (var clmId in relaClmIds)
                                {
                                    // var clm = _formFieldRepo.Get(clmId);
                                    var rfield = relaFieldsList.FirstOrDefault(i => i.Id == clmId);
                                    if (rfield == null) continue;
                                    if (rfield.Type == "date")   //短日期类型
                                    {
                                        // displayClm += string.Format("CONVERT(VARCHAR(10),{0}.[{1}],120)+'/'+", relaFormNickName, rfield.DataIndex);
                                        relaFields += string.Format("CONVERT(VARCHAR(10),{0}.[{1}],120)+'/'+", "d", rfield.DataIndex);
                                    }
                                    else if (rfield.Type == "time")   //短日期类型
                                    {
                                        // displayClm += string.Format("CONVERT(VARCHAR(19),{0}.[{1}],120)+'/'+", relaFormNickName, rfield.DataIndex);
                                        relaFields += string.Format("CONVERT(VARCHAR(19),{0}.[{1}],120)+'/'+", "d", rfield.DataIndex);
                                    }
                                    else if (rfield.Type == "num")
                                    {
                                        //displayClm += string.Format("CAST(ISNULL({0}.[{1}],'0') AS NVARCHAR(max))+'/'+", relaFormNickName, rfield.DataIndex);
                                        relaFields += string.Format("CAST(ISNULL({0}.[{1}],'0') AS NVARCHAR(max))+'/'+", "d", rfield.DataIndex);
                                    }
                                    else
                                    {
                                        //displayClm += string.Format("CAST(ISNULL({0}.[{1}],'') AS NVARCHAR(max))+'/'+", relaFormNickName, rfield.DataIndex);
                                        relaFields += string.Format("CAST(ISNULL({0}.[{1}],'') AS NVARCHAR(max))+'/'+", "d", rfield.DataIndex);
                                    }
                                }
                                if (!string.IsNullOrEmpty(relaFields))
                                {
                                    relaFields = relaFields.Remove(relaFields.Length - 5, 5); relaSql += string.Format("{0} as [{1}],", (relaFields), relaFiled.DataIndex);
                                    selectSql.Append(string.Format("{0} as [{1}],", ("[" + relaForm.TableName + "_" + field.DataIndex + "].[" + relaFiled.DataIndex + "]"), relaFiled.DataIndex));
                                };
                                //displayClm = displayClm.Remove(displayClm.Length - 5, 5);
                                //selectSql.Append(string.Format("{0} as [{1}],", displayClm, relaFiled.DataIndex));
                                //selectSql.Append(string.Format("{0} as [{1}],", ("[" + relaForm.TableName + "_" + field.DataIndex + "].[" + relaFiled.DataIndex + "]"), relaFiled.DataIndex));
                                //不需要再追加left join，因为通过外键列获取的值，外键列已经追加了left join
                            }
                        }
                        #region 表单配置外键关系查询
                        //List<FormForeignKeyDto> fForeignKeyList = _foreignKeyRepository.QryFormForeignList(field.FormId,field.RelaTable);
                        #endregion 
                        if (field.Type.ToLower() == "multiselect")
                        {

                            selectSql.Append(string.Format(@" ({0} AND {1} IN ( SELECT 
               SqlValue
            FROM dbo.Func_SplitStrToTable(d.{2}, ',') ) FOR XML PATH('')   ) as [{2}], ", GetTableVisbleDataSql(relaForm.TableName, field.RelaFormId, fields, true, FieldIds, YFormId, field.Type, "", relaSql), "_id", field.DataIndex));
                        }
                        else
                        {
                            #region  表单配置外键关系查询
                            //string LeftWhere = string.Empty;
                            //if (fForeignKeyList != null && fForeignKeyList.Count > 0)
                            //{
                            //    foreach (FormForeignKeyDto ffk in fForeignKeyList)
                            //    {
                            //        if (!string.IsNullOrEmpty(LeftWhere)) LeftWhere += " AND ";
                            //        if (ffk.DataIndex.Equals((string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey)))
                            //        {
                            //            LeftWhere += relaFormNickName + ".[_id]=d.[" + ffk.ForeignFieldDataIndex + "]";
                            //        }
                            //        else
                            //            LeftWhere += relaFormNickName + ".[" + relaForm.TableName + "_" + ffk.DataIndex + "]=d.[" + ffk.ForeignFieldDataIndex + "]";

                            //        relaSql += string.Format("{0} as [{1}],", ffk.DataIndex, relaForm.TableName+"_"+ffk.DataIndex);
                            //    }
                            //}
                            //else LeftWhere = relaFormNickName + ".[_id]=d.[" + field.DataIndex+ "]";
                            #endregion
                            joinSql.Append(string.Format(" left join ({0}) {1} on {1}.[{2}]=d.[{3}]", GetTableVisbleDataSql(relaForm.TableName, field.RelaFormId, fields, true, FieldIds, YFormId, field.Type, "", relaSql), relaFormNickName, "_id", field.DataIndex));
                            // joinSql.Append(string.Format(" left join ({0}) {1} on ({2})", GetTableVisbleDataSql(relaForm.TableName, field.RelaTable, fields, true, FieldIds, YFormId, field.Type, "", relaSql, fForeignKeyList), relaFormNickName, LeftWhere));
                        }
                        break;
                }
            }
            if ((YType ?? "").ToLower() != "multiselect")
            {
                var isExistence = fields.FirstOrDefault(i => i.DataIndex.ToLower() == "modificationtime");
                if (isExistence == null)   //判断modificationtime是否存在
                {
                    if (_formRepo.IsColumnExist(form.TableName, "ModificationTime", form.ConnectionId)) selectSql.Append("d.ModificationTime,");
                }
                selectSql.Remove(selectSql.Length - 1, 1);
                if (fields.FirstOrDefault(i => i.DataIndex == "_id") == null) selectSql.Append(string.Format(",d.{0} as _id ", (string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey)));
                selectSql.Append(" from [" + form.TableName + "] d");

            }
            else
            {
                selectSql.Remove(selectSql.Length - 1, 1);
                selectSql.Append(" from [" + form.TableName + "]");
            }
            selectSql.Append(joinSql.ToString());
            StringBuilder idWhereSql = new StringBuilder();

            if (idWhereSql.Length > 0)
            {
                idWhereSql.Remove(idWhereSql.Length - 4, 4);
                selectSql.Append(" where " + idWhereSql.ToString());
            }
            if (!string.IsNullOrEmpty(YType) && YType.ToLower() == "multiselect")   //多选框
            {
                if (idWhereSql.Length == 0) selectSql.Append(" where 1=1 ");
            }
            return selectSql.ToString();
        }

        /// <summary>
        /// 将简单查询转换为带排序和行号的sql，默认按修改时间排序
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="input"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        private string ConvertSelectSqlToOrderbySql(string sql, QryFormDataInput input, List<FormField> fields, List<int> roleIds)
        {
            StringBuilder selectSql = new StringBuilder(sql.Remove(0, 6));
            StringBuilder orderBySql = new StringBuilder("order by ");
            #region 同步,必须按时间戳排序
            if (input.FormTypes == FormType.f3)   //同步表单
            {
                orderBySql.Append(" d._ts ASC ");
                if (input.PageSize > 0) selectSql.Insert(0, string.Format(" select top " + input.PageSize + " row_number()over({0})RowNumber,", orderBySql.ToString()));
                else selectSql.Insert(0, string.Format(" select row_number()over({0})RowNumber,", orderBySql.ToString()));
                return selectSql.ToString();
            }
            #endregion
            List<string> listType = new List<string>();
            List<int?> TypeId = new List<int?>();
            string OrderStr = "";
            listType.Add("80");    //排序
            TypeId.Add(1);
            TypeId.Add(2);
            //排序标签
            var visDetail = _formVisibilityRepository.QryFormVisDetailList(input.VisIds, input.FormId, TypeId, listType, (AbpSession.UserId ?? 0), roleIds);
            if (visDetail != null && visDetail.Count > 0)
            {
                for (var i = 0; i < visDetail.Count; i++)
                {
                    var entity = fields.FirstOrDefault(k => k.Id == visDetail[i].FieldId);
                    if (entity != null && visDetail[i].Filter != SortTypes.ASC.ToString() || visDetail[i].Filter != SortTypes.DESC.ToString())
                    {
                        switch (entity.Type.ToLower())
                        {
                            case "num":  //数值
                                OrderStr += ", CAST(d.[" + entity.DataIndex + "] AS DECIMAL)  " + visDetail[i].Filter;
                                break;
                            case "date":  //短日期
                                OrderStr += ", CONVERT(VARCHAR(10),d.[" + entity.DataIndex + "],120)  " + visDetail[i].Filter;
                                break;
                            case "time":  //长日期
                                OrderStr += ", CONVERT(VARCHAR(19),d.[" + entity.DataIndex + "],120)  " + visDetail[i].Filter;
                                break;
                            default:      //其他
                                OrderStr += ", d.[" + entity.DataIndex + "] " + visDetail[i].Filter;
                                break;
                        }
                    }
                }
                // if (OrderStr.Length > 0) orderBySql.Append(OrderStr.Substring(1));
            }
            //点击表格标题传入的排序参数
            if (input.ColumnList != null && input.ColumnList.Count > 0)//有筛选字段，判断是否需要根据字段排序
            {
                //增加排序
                List<AIOService.Dto.QryColumn> Sort = input.ColumnList.Where(k => k.LableType != null && k.LableType.ToLower() == "sort").OrderBy(k => k.OrderNo).ToList();
                if (Sort.Count > 0)
                {
                    foreach (AIOService.Dto.QryColumn f in Sort)
                    {
                        if (f.Value.Count != null && f.Value.Count > 0 && f.Value[0].ToUpper() != "ASC" && f.Value[0].ToUpper() != "DESC") continue;
                        var entity = fields.FirstOrDefault(k => k.Id == f.Id);
                        if (entity != null)
                        {
                            switch (entity.Type.ToLower())
                            {
                                case "num":  //数值
                                    OrderStr += ", CAST(d.[" + entity.DataIndex + "] AS DECIMAL)  " + f.Value[0];
                                    break;
                                case "date":  //短日期
                                    OrderStr += ", CONVERT(VARCHAR(10),d.[" + entity.DataIndex + "],120)  " + f.Value[0];
                                    break;
                                case "time":  //长日期
                                    OrderStr += ", CONVERT(VARCHAR(19),d.[" + entity.DataIndex + "],120)  " + f.Value[0];
                                    break;
                                default:      //其他
                                    OrderStr += ", d.[" + entity.DataIndex + "] " + f.Value[0];
                                    break;
                            }
                        }
                    }

                }
            }
            // if (OrderStr.Length > 0) orderBySql.Append(OrderStr.Substring(1));
            if (string.IsNullOrEmpty(OrderStr))
            {
                var form = _formRepo.Get(fields[0].FormId);
                if (_formRepo.IsColumnExist(form.TableName, "ModificationTime", form.ConnectionId))
                    orderBySql.Append(" d.ModificationTime DESC ");//无筛选条件，默认按修改时间排序
                else
                    orderBySql.Append(" d." + form.PrimaryKey);
            }
            else
            {
                orderBySql.Append(OrderStr.Substring(1));
            }

            selectSql.Insert(0, string.Format(" select row_number()over({0})RowNumber,", orderBySql.ToString()));
            return selectSql.ToString();
        }

        /// <summary>
        /// 追加筛选条件
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="input"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        private string ConvertOrderbySqlToWhereSql(string sql, QryFormDataInput input, List<FormField> fields, string PrimaryKey, List<int> roleIds)
        {
            StringBuilder valueWhereSql = new StringBuilder();
            StringBuilder strWhere = new StringBuilder();
            string ColumsName = ""; string strSQl = ""; int Index = 0;
            List<string> formVisValues = new List<string>();
            ArrayList formVisIds = new ArrayList();
            if (input.VisIds != null && input.VisIds.Count > 0)
            {
                var formVisDetails = _formVisibilityRepository.QryFormVisDetailList(input.VisIds, input.FormId, (AbpSession.UserId ?? 0), roleIds);
                for (var i = 0; i < formVisDetails.Count; i++)
                {
                    if (formVisDetails[i].Filter == null) continue;
                    var SqlValue = formVisDetails.Where(k => k.FieldId == formVisDetails[i].FieldId && k.FormVisibilityId == formVisDetails[i].FormVisibilityId && k.Id != formVisDetails[i].Id);
                    switch (formVisDetails[i].TypeId)
                    {
                        case "0":    //模糊查询
                            if (formVisIds.IndexOf(formVisDetails[i].FormVisibilityId + "_" + formVisDetails[i].FieldId) > -1) continue;
                            var ff = fields.FirstOrDefault(g => g.Id == formVisDetails[i].FieldId);
                            if (ff == null) throw new UserFriendlyException(LogType.lt901, "未检测用户标签相关字段信息，详细请查看日志！", "表单[" + input.FormId + "]，标签字段[" + formVisDetails[i].FieldId + "]不存在！");
                            if (ff.RelaType == "1")
                            {
                                //var reldTable = _formRepo.Get(ff.RelaTable);
                                var reldTable = _formRepo.FirstOrDefault(k => k.Id == ff.RelaFormId);
                                if (reldTable == null)
                                {
                                    throw new UserFriendlyException(LogType.lt901, "字段[" + ff.Name + "]所关联的表不存在！", "字段[" + ff.Name + "]所关联的表不存在！");
                                }
                                string[] clmReldId = ff.RelaNameFieldIds.Split(',');
                                var reldFormFields = _formFieldRepo.GetAllList().Where(k => k.FormId == ff.RelaFormId && clmReldId.Contains(k.Id) && !k.IsDeleted);
                                foreach (var FieldId in clmReldId)
                                {
                                    if (!string.IsNullOrEmpty(ColumsName)) ColumsName += "+'/'+";
                                    var rfield = reldFormFields.FirstOrDefault(k => k.Id == FieldId);
                                    if (rfield == null) continue;
                                    if (ff.Type.ToLower() == "multiselect")  //复选框，多项选择
                                    {
                                        if (rfield.Type == "date")
                                            ColumsName += "CONVERT(VARCHAR(10),[" + rfield.DataIndex + "],120)";
                                        else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + rfield.DataIndex + "],120)";
                                        else ColumsName += "CAST(ISNULL([" + rfield.DataIndex + "],'') AS NVARCHAR(max))";
                                    }
                                    else
                                    {
                                        if (rfield.Type == "date")
                                            ColumsName += "CONVERT(VARCHAR(10),[" + reldTable.TableName + "_" + ff.DataIndex + "].[" + rfield.DataIndex + "],120)";
                                        else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + reldTable.TableName + "_" + ff.DataIndex + "].[" + rfield.DataIndex + "],120)";
                                        else ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + ff.DataIndex + "].[" + rfield.DataIndex + "],'') AS NVARCHAR(max))";
                                    }
                                }
                                if (ff.Type.ToLower() == "multiselect")  //复选框，多项选择
                                {
                                    strSQl = "";
                                    ColumsName = string.Format(@"(select  '【'+{0}+'】'  from {1} where 1=1  AND {2} IN ( SELECT 
                            SqlValue
                         FROM dbo.Func_SplitStrToTable(d.[{3}], ',') ) FOR XML PATH(''))", ColumsName, reldTable.TableName, reldTable.PrimaryKey, ff.DataIndex);

                                    //foreach (var item in formVisDetails[i].Filter.Split(','))
                                    //{
                                    if (!string.IsNullOrEmpty(strSQl)) { if (formVisDetails[i].IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (formVisDetails[i].IsReverse ?? false)  //是否反向
                                    {
                                        if (string.IsNullOrEmpty(formVisDetails[i].Filter)) strSQl += string.Format(" ISNULL(({0},'') not like '{1}' ", ColumsName, formVisDetails[i].Filter);
                                        else
                                            strSQl += string.Format(" ISNULL(({0}),'') not like '%{1}%' ", ColumsName, formVisDetails[i].Filter);
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(formVisDetails[i].Filter)) strSQl += string.Format(" ISNULL(({0}),'') like '{1}' ", ColumsName, formVisDetails[i].Filter);
                                        else
                                            strSQl += string.Format(" ISNULL(({0}),'') like '%{1}%' ", ColumsName, formVisDetails[i].Filter);
                                    }
                                    //}

                                    foreach (var FormVis in SqlValue)
                                    {
                                        //foreach (var item in FormVis.Filter.Split(','))
                                        //{
                                        if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                        if (FormVis.IsReverse ?? false)  //是否反向
                                        {
                                            if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" ISNULL(({0}),'') not like '{1}' ", ColumsName, FormVis.Filter);
                                            else
                                                strSQl += string.Format(" ISNULL(({0}),'') not like '%{1}%' ", ColumsName, FormVis.Filter);
                                        }
                                        else
                                        {
                                            if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" ISNULL(({0}),'') like '{1}' ", ColumsName, FormVis.Filter);
                                            else
                                                strSQl += string.Format(" ISNULL(({0}),'') like '%{1}%' ", ColumsName, FormVis.Filter);
                                        }
                                        //}
                                    }
                                    valueWhereSql.Append(string.Format(" ({0}) and ", strSQl));
                                    formVisIds.Add(formVisDetails[i].FormVisibilityId + "_" + formVisDetails[i].FieldId);
                                    continue;
                                }
                            }
                            else if (ff.RelaType == "0")
                                ColumsName = "d.[" + ff.DataIndex + "]";
                            else if (ff.RelaType == "2")
                            {
                                var Field = _formFieldRepo.FirstOrDefault(k => k.Id == ff.RelaFieldId && k.FormId == ff.FormId && k.RelaType == "1");
                                if (Field != null)
                                {
                                    //var reldTable = _formRepo.Get(Field.RelaTable);
                                    var reldTable = _formRepo.FirstOrDefault(Field.RelaFormId);
                                    if (reldTable == null) throw new UserFriendlyException(LogType.lt901, "字段[" + ff.Name + "]所关联的表不存在！", "关联表单[" + Field.RelaFormId + "]！");
                                    string[] clmReldId = ff.RelaNameFieldIds.Split(',');
                                    var reldFormFields = _formFieldRepo.GetAllList().Where(k => k.FormId == Field.RelaFormId && clmReldId.Contains(k.Id) && !k.IsDeleted);
                                    foreach (var FieldId in clmReldId)
                                    {
                                        if (!string.IsNullOrEmpty(ColumsName)) ColumsName += "+'/'+";
                                        var rfield = reldFormFields.FirstOrDefault(k => k.Id == FieldId);
                                        if (rfield == null) continue;
                                        if (rfield.Type == "date")
                                            ColumsName += "CONVERT(VARCHAR(10),[" + reldTable.TableName + "_" + Field.DataIndex + "].[" + ff.DataIndex + "],120)";
                                        else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + reldTable.TableName + "_" + Field.DataIndex + "].[" + ff.DataIndex + "],120)";
                                        else ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + Field.DataIndex + "].[" + ff.DataIndex + "],'') AS NVARCHAR(max))";
                                    }
                                }
                            }    //关联外表，显示字段
                            if (formVisDetails[i].IsReverse ?? false)   //是否反向
                            {
                                strSQl = "";
                                //foreach (var str in formVisDetails[i].Filter.Split(','))
                                //{
                                //if (!string.IsNullOrEmpty(strSQl)) strSQl += " or ";
                                if (string.IsNullOrEmpty(formVisDetails[i].Filter)) strSQl += string.Format(" ISNULL(({0}),'')  not like '{1}'  ", ColumsName, formVisDetails[i].Filter);
                                else
                                    strSQl += string.Format(" ISNULL(({0}),'')  not like '%{1}%'  ", ColumsName, formVisDetails[i].Filter);
                                //}
                                //strWhere.Append(string.Format(" ({0})  and ", strSQl));
                            }
                            else
                            {
                                strSQl = "";
                                //foreach (var str in formVisDetails[i].Filter.Split(','))
                                //{
                                //if (!string.IsNullOrEmpty(strSQl)) strSQl += " or ";
                                if (string.IsNullOrEmpty(formVisDetails[i].Filter)) strSQl += string.Format(" ISNULL(({0}),'') like '{1}'  ", ColumsName, formVisDetails[i].Filter);
                                else
                                    strSQl += string.Format(" ISNULL(({0}),'') like '%{1}%'  ", ColumsName, formVisDetails[i].Filter);
                                //}
                            }
                            foreach (var FormVis in SqlValue)
                            {
                                if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (FormVis.IsReverse ?? false)
                                {
                                    if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" ISNULL(({0}),'') not like '{1}'  ", ColumsName, FormVis.Filter);
                                    else
                                        strSQl += string.Format(" ISNULL(({0}),'') not like '%{1}%'  ", ColumsName, FormVis.Filter);
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(FormVis.Filter)) strSQl += string.Format(" ISNULL(({0}),'')   like '{1}'  ", ColumsName, FormVis.Filter);
                                    else
                                        strSQl += string.Format(" ISNULL(({0}),'')   like '%{1}%'  ", ColumsName, FormVis.Filter);
                                }
                            }
                            strWhere.Append(string.Format(" ({0})  and ", strSQl));
                            formVisIds.Add(formVisDetails[i].FormVisibilityId + "_" + formVisDetails[i].FieldId);
                            break;
                        case "10":   //精准查询
                            if (formVisIds.IndexOf(formVisDetails[i].FormVisibilityId + "_" + formVisDetails[i].FieldId) > -1) continue;
                            ff = fields.FirstOrDefault(g => g.Id == formVisDetails[i].FieldId);
                            if (ff == null) throw new UserFriendlyException(LogType.lt901, "未检测用户标签相关字段信息，详细请查看日志！", "表单[" + input.FormId + "]，标签字段[" + formVisDetails[i].FieldId + "]不存在！");
                            strSQl = "";
                            if (formVisDetails[i].IsReverse ?? false)   //是否反向
                            {
                                strSQl += string.Format("   ISNULL((d.[{0}]),'') not in ({1})  ", ff.DataIndex, "'" + formVisDetails[i].Filter + "'");
                            }
                            else
                            {
                                strSQl += string.Format("   ISNULL((d.[{0}],'')  in  ({1})  ", ff.DataIndex, "'" + formVisDetails[i].Filter + "'");
                            }
                            foreach (var FormVis in SqlValue)
                            {
                                if (!string.IsNullOrEmpty(strSQl)) { if (FormVis.IsReverse ?? false) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (FormVis.IsReverse ?? false)
                                    strSQl += string.Format(" ISNULL(({0}),'')  not in ({1})  ", ColumsName, "'" + FormVis.Filter + "'");
                                else
                                    strSQl += string.Format(" ISNULL(({0}),'')  in  ({1})  ", ColumsName, "'" + FormVis.Filter + "'");
                            }
                            strWhere.Append(string.Format(" ({0})  and ", strSQl));
                            formVisIds.Add(formVisDetails[i].FormVisibilityId + "_" + formVisDetails[i].FieldId);
                            break;
                        case "21":   //大于begin值的num条数据
                            ff = fields.FirstOrDefault(g => g.Id == formVisDetails[i].FieldId);
                            if (ff == null) throw new UserFriendlyException(LogType.lt901, "未检测用户标签相关字段信息，详细请查看日志！", "表单[" + input.FormId + "]，标签字段[" + formVisDetails[i].FieldId + "]不存在！");
                            if ((string.IsNullOrEmpty(formVisDetails[i].DataType) || formVisDetails[i].DataType.ToLower() == DataTypes.DT.ToString().ToLower()) && (ff.Type == "date" || ff.Type == "time"))   //按日期
                                strWhere.Append(string.Format(" CONVERT(VARCHAR(10),d.[{0}],120) >= '{1}' and ", ff.DataIndex, formVisDetails[i].Filter));
                            else if (formVisDetails[i].DataType == DataTypes.YY.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按年，小于等于N年
                            { int.TryParse(formVisDetails[i].Filter, out Index); Index = 0 - Index; strWhere.Append(string.Format(" (DATEDIFF(YY,[{0}],GETDATE()))>='{1}' and ", ff.DataIndex, Index)); }
                            else if (formVisDetails[i].DataType == DataTypes.MM.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按月，小于等于N月
                            { int.TryParse(formVisDetails[i].Filter, out Index); Index = 0 - Index; strWhere.Append(string.Format(" (DATEDIFF(MM,[{0}],GETDATE()))>='{1}'  and ", ff.DataIndex, Index)); }
                            else if (formVisDetails[i].DataType == DataTypes.WW.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按周，小于等于N周
                            { int.TryParse(formVisDetails[i].Filter, out Index); Index = 0 - Index; strWhere.Append(string.Format(" (DATEDIFF(WW,[{0}],GETDATE()))>='{1}'  and ", ff.DataIndex, Index)); }
                            else if (formVisDetails[i].DataType == DataTypes.DD.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按日，小于等于N日
                            { int.TryParse(formVisDetails[i].Filter, out Index); Index = 0 - Index; strWhere.Append(string.Format(" (DATEDIFF(DD,[{0}],GETDATE()))>='{1}'  and ", ff.DataIndex, Index)); }
                            else if (ff.Type == "num")
                                strWhere.Append(string.Format(" CAST(d.[{0}] AS DECIMAL) >= '{1}' and ", ff.DataIndex, formVisDetails[i].Filter));
                            else
                                strWhere.Append(string.Format(" d.[{0}] >= '{1}'  and ", ff.DataIndex, formVisDetails[i].Filter));
                            break;
                        case "22":   //小于end值的num条数据
                            ff = fields.FirstOrDefault(g => g.Id == formVisDetails[i].FieldId);
                            if (ff == null) throw new UserFriendlyException(LogType.lt901, "未检测用户标签相关字段信息，详细请查看日志！", "表单[" + input.FormId + "]，标签字段[" + formVisDetails[i].FieldId + "]不存在！");
                            if ((string.IsNullOrEmpty(formVisDetails[i].DataType) || formVisDetails[i].DataType.ToLower() == DataTypes.DT.ToString().ToLower()) && (ff.Type == "date" || ff.Type == "time"))   //按日期
                                strWhere.Append(string.Format(" CONVERT(VARCHAR(10),d.[{0}],120) <= '{1}' and ", ff.DataIndex, formVisDetails[i].Filter));
                            else if (formVisDetails[i].DataType == DataTypes.YY.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按年，小于等于N年
                            { int.TryParse(formVisDetails[i].Filter, out Index); strWhere.Append(string.Format(" (DATEDIFF(YY,[{0}],GETDATE()))<='{1}' and ", ff.DataIndex, Index)); }
                            else if (formVisDetails[i].DataType == DataTypes.MM.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按月，小于等于N月
                            { int.TryParse(formVisDetails[i].Filter, out Index); strWhere.Append(string.Format(" (DATEDIFF(MM,[{0}],GETDATE()))<='{1}' and ", ff.DataIndex, Index)); }
                            else if (formVisDetails[i].DataType == DataTypes.WW.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按周，小于等于N周
                            { int.TryParse(formVisDetails[i].Filter, out Index); strWhere.Append(string.Format(" (DATEDIFF(WW,[{0}],GETDATE()))<='{1}' and ", ff.DataIndex, Index)); }
                            else if (formVisDetails[i].DataType == DataTypes.DD.ToString().ToLower() && (ff.Type == "date" || ff.Type == "time"))  //按日，小于等于N日
                            { int.TryParse(formVisDetails[i].Filter, out Index); strWhere.Append(string.Format(" (DATEDIFF(DD,[{0}],GETDATE()))<='{1}' and ", ff.DataIndex, Index)); }
                            else if (ff.Type == "num")
                                strWhere.Append(string.Format(" CAST(d.[{0}] AS DECIMAL) <= '{1}' and ", ff.DataIndex, formVisDetails[i].Filter));
                            else
                                strWhere.Append(string.Format(" d.[{0}] <= '{1}' and ", ff.DataIndex, formVisDetails[i].Filter));
                            break;
                    }
                }
            }
            if (strWhere.Length > 0)
                valueWhereSql.Append(string.Format("({0}) AND ", strWhere.Remove(strWhere.Length - 4, 4)));
            if (input.ColumnList != null && input.ColumnList.Count > 0)
            {
                #region 同步使用，时间戳
                if (input.FormTypes != null && input.FormTypes == Base.FormType.f3 && input.ColumnList[0].timeStamp != null && input.ColumnList[0].timeStamp.Length > 0)
                {
                    valueWhereSql.Append(string.Format(" ( CONVERT(BIGINT,_ts) >'" + input.ColumnList[0].timeStamp + "') and ", strSQl));
                }
                #endregion
                var Qry = input.ColumnList.Where(k => k.LableType != null && k.LableType.ToLower() != "sort" && k.QryType != null && k.QryType != FilterTypes.HideColumn);
                foreach (var clm in Qry)
                {
                    if (clm.Value == null || clm.Value.Count <= 0) continue;
                    if (clm.Type == 2)   //通过配置(FormForeignKeys)外关联查询
                    {
                        if (string.IsNullOrEmpty(clm.ForeignFormId) || clm.Value == null || clm.Value.Count == 0) continue;
                        //获取外键关联关系
                        List<FormForeignKeyDto> ffkList = _foreignKeyRepository.QryFormForeignList(input.FormId, clm.ForeignFormId);
                        if (ffkList == null || ffkList.Count == 0) continue;   //说明没找到外键关联
                        //获取外键关联Form表
                        var ForeignForm = _formRepo.FirstOrDefault(i => i.Id == clm.ForeignFormId);
                        if (ForeignForm == null) continue;    //未检测到关联表
                        //获取表名，主键，查找上级外键关联表的唯一数据，根据此数据查找where条件
                        List<JObject> dataList = _formDataRepo.GetPermissionData(ForeignForm.TableName, ((string.IsNullOrEmpty(ForeignForm.PrimaryKey) ? "_id" : ForeignForm.PrimaryKey) + "='" + clm.Value[0]) + "'", AbpSession.TenantId);
                        string ForeignValue = string.Empty;
                        foreach (FormForeignKeyDto ffk in ffkList)
                        {
                            ForeignValue = "";
                            if (dataList != null)
                            {
                                JObject j = dataList.FirstOrDefault(i => i.ContainsKey(ffk.DataIndex.ToLower()));
                                if (j != null) ForeignValue = j[ffk.DataIndex].ToString();
                            }
                            switch (ffk.ForeignType)
                            {
                                case "num":  //数值
                                    valueWhereSql.Append(" CAST(ISNULL([" + ffk.ForeignFieldDataIndex + "],'') AS DECIMAL)='" + (string.IsNullOrEmpty(ForeignValue) ? "0" : ForeignValue) + "' AND ");
                                    //valueWhereSql.Append(" [" + ffk.ForeignFieldDataIndex + "]='" + ForeignValue + "' AND ");
                                    break;
                                case "date":  //短日期 yyyy-MM-dd
                                    valueWhereSql.Append(" REPLACE(CONVERT(VARCHAR(10),[" + ffk.ForeignFieldDataIndex + "],120),'/','-')='" + (string.IsNullOrEmpty(ForeignValue) ? "" : Convert.ToDateTime(ForeignValue).ToString("yyyy-MM-dd")) + "' AND ");
                                    break;
                                case "time":  //长日期 yyyy-MM-dd hh:mm:ss
                                    valueWhereSql.Append(" REPLACE(CONVERT(VARCHAR(19),[" + ffk.ForeignFieldDataIndex + "],120),'/','-')='" + (string.IsNullOrEmpty(ForeignValue) ? "" : Convert.ToDateTime(ForeignValue).ToString("yyyy-MM-dd hh:mm:ss")) + "' AND ");
                                    break;
                                default:      //其他
                                    valueWhereSql.Append(" LTRIM(RTRIM(ISNULL([" + ffk.ForeignFieldDataIndex + "],'')))='" + (ForeignValue ?? "").Trim() + "' AND ");   //ltrim(rtrim()) 去掉字符串两边空格
                                    break;
                            }
                        }
                        //查找关联关系
                        /*
                         * 此省略，待完善
                         */
                    }
                    else    //正常查询
                    {
                        if (string.IsNullOrEmpty(clm.Id)) continue;
                        var f = fields.FirstOrDefault(i => i.Id == clm.Id);
                        if (f == null) throw new UserFriendlyException(LogType.lt901, "查询的列不存在，id:" + clm.Id);
                        ColumsName = "";
                        if (f.RelaType == "1" && clm.QryType != FilterTypes.Id)
                        {
                            var reldTable = _formRepo.Get(f.RelaFormId);
                            string[] clmReldId = f.RelaNameFieldIds.Split(',');
                            var reldFormFields = _formFieldRepo.GetAllList().Where(i => i.FormId == f.RelaFormId && clmReldId.Contains(i.Id) && !i.IsDeleted);

                            foreach (var FieldId in clmReldId)
                            {
                                if (!string.IsNullOrEmpty(ColumsName)) ColumsName += "+'/'+";
                                var rfield = reldFormFields.FirstOrDefault(i => i.Id == FieldId);
                                if (rfield == null) continue;
                                if (f.Type.ToLower() == "multiselect")  //复选框，多项选择
                                {
                                    if (rfield.Type == "date")
                                        ColumsName += "CONVERT(VARCHAR(10),[" + rfield.DataIndex + "],120)";
                                    else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + rfield.DataIndex + "],120)";
                                    else ColumsName += "CAST(ISNULL([" + rfield.DataIndex + "],'') AS NVARCHAR(max))";
                                }
                                else
                                {
                                    if (rfield.Type == "date")
                                        ColumsName += "CONVERT(VARCHAR(10),[" + reldTable.TableName + "_" + f.DataIndex + "].[" + rfield.DataIndex + "],120)";
                                    else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + reldTable.TableName + "_" + f.DataIndex + "].[" + rfield.DataIndex + "],120)";
                                    else ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + f.DataIndex + "].[" + rfield.DataIndex + "],'') AS NVARCHAR(max))";
                                }
                            }
                            if (f.Type.ToLower() == "multiselect")  //复选框，多项选择
                            {
                                strSQl = "";
                                ColumsName = string.Format(@"(select  '【'+{0}+'】'  from {1} where 1=1  AND {2} IN ( SELECT 
                            SqlValue
                         FROM dbo.Func_SplitStrToTable(d.{3}, ',') ) FOR XML PATH(''))", ColumsName, reldTable.TableName, reldTable.PrimaryKey, f.DataIndex);
                                foreach (var item in clm.Value)
                                {
                                    //截取多个值；值格式：[ddd][bbb][aaa]
                                    if (!string.IsNullOrEmpty(strSQl)) { if (clm.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                    if (clmReldId.Length > 1) ColumsName = string.Format(" CASE WHEN ({0})='/' THEN '' ELSE {0} END ", ColumsName);
                                    if (clm.IsReverse)  //是否反向
                                    {
                                        if (string.IsNullOrEmpty(item)) strSQl += string.Format(" ISNULL(({0}),'') not like '{1}' ", ColumsName, item);
                                        else
                                            strSQl += string.Format(" ISNULL(({0}),'') not like '%{1}%' ", ColumsName, item);
                                    }
                                    else
                                    {
                                        if (string.IsNullOrEmpty(item)) strSQl += string.Format(" ISNULL(({0}),'') like '{1}' ", ColumsName, item);
                                        else
                                            strSQl += string.Format(" ISNULL(({0}),'') like '%{1}%' ", ColumsName, item);
                                    }
                                }
                                valueWhereSql.Append(string.Format(" ({0}) and ", strSQl));
                                continue;
                            }
                        }
                        else if (f.RelaType == "2")
                        {
                            var Field = _formFieldRepo.FirstOrDefault(k => k.Id == f.RelaFieldId && k.FormId == f.FormId && k.RelaType == "1");
                            if (Field != null)
                            {
                                var reldTable = _formRepo.Get(Field.RelaFormId);
                                string[] clmReldId = f.RelaNameFieldIds.Split(',');
                                var reldFormFields = _formFieldRepo.GetAllList().Where(k => k.FormId == Field.RelaFormId && clmReldId.Contains(k.Id) && !k.IsDeleted);
                                foreach (var FieldId in clmReldId)
                                {
                                    if (!string.IsNullOrEmpty(ColumsName)) ColumsName += "+'/'+";
                                    var rfield = reldFormFields.FirstOrDefault(k => k.Id == FieldId);
                                    if (rfield == null) continue;
                                    if (rfield.Type == "date")
                                        ColumsName += "CONVERT(VARCHAR(10),[" + reldTable.TableName + "_" + Field.DataIndex + "].[" + f.DataIndex + "],120)";
                                    else if (rfield.Type == "time") ColumsName += "CONVERT(VARCHAR(19),[" + reldTable.TableName + "_" + Field.DataIndex + "].[" + f.DataIndex + "],120)";
                                    else ColumsName += "CAST(ISNULL([" + reldTable.TableName + "_" + Field.DataIndex + "].[" + f.DataIndex + "],'') AS NVARCHAR(max))";
                                }
                                if (clmReldId.Length > 0) ColumsName = string.Format(" CASE WHEN ({0})='/' THEN '' ELSE {0} END ", ColumsName);
                            }
                        }
                        else
                        {
                            if (f.Type == "date" && (clm.DataType == DataTypes.DT)) ColumsName = "CONVERT(VARCHAR(10),d.[" + f.DataIndex + "],120)";       //日期
                            else if (f.Type == "time" && (clm.DataType == DataTypes.DT)) ColumsName = "CONVERT(VARCHAR(19),d." + f.DataIndex + ",120)";  //时间
                            else if ((f.Type == "time" || f.Type == "date") && clm.DataType == DataTypes.YY) ColumsName = "(DATEDIFF(YY,d.[" + f.DataIndex + "],GETDATE()))";   //年
                            else if ((f.Type == "time" || f.Type == "date") && clm.DataType == DataTypes.MM) ColumsName = "(DATEDIFF(MM,d.[" + f.DataIndex + "],GETDATE()))";   //月
                            else if ((f.Type == "time" || f.Type == "date") && clm.DataType == DataTypes.WW) ColumsName = "(DATEDIFF(WW,d.[" + f.DataIndex + "],GETDATE()))";   //周
                            else if ((f.Type == "time" || f.Type == "date") && clm.DataType == DataTypes.DD) ColumsName = "(DATEDIFF(DD,d.[" + f.DataIndex + "],GETDATE()))";   //日
                            else if (f.Type == "num") ColumsName = "CAST(d.[" + f.DataIndex + "] AS DECIMAL)";
                            else
                                ColumsName = "d.[" + f.DataIndex + "]";
                        }
                        if (clm.QryType == FilterTypes.ValueLike)//模糊查询
                        {
                            strSQl = "";
                            foreach (var item in clm.Value)
                            {
                                if (!string.IsNullOrEmpty(strSQl)) { if (clm.IsReverse) { strSQl += " and "; } else { strSQl += " or "; } };
                                if (clm.IsReverse)  //是否反向
                                {
                                    if (string.IsNullOrEmpty(item)) strSQl += string.Format(" ISNULL(({0}),'') not like '{1}' ", ColumsName, item);
                                    else
                                        strSQl += string.Format(" ISNULL(({0}),'') not like '%{1}%' ", ColumsName, item);
                                }
                                else
                                {
                                    if (string.IsNullOrEmpty(item)) strSQl += string.Format(" ISNULL(({0}),'') like '{1}' ", ColumsName, item);
                                    else
                                        strSQl += string.Format(" ISNULL(({0}),'') like '%{1}%' ", ColumsName, item);
                                }
                            }
                            valueWhereSql.Append(string.Format(" ({0}) and ", strSQl));
                        }
                        else if (clm.QryType == FilterTypes.ValueLarge)
                        {
                            string strValue = "";
                            switch (clm.DataType)
                            {
                                case DataTypes.YY:
                                    int.TryParse(clm.Value[0], out Index);
                                    Index = 0 - Index;
                                    strValue = Index.ToString();
                                    break;
                                case DataTypes.WW:
                                    int.TryParse(clm.Value[0], out Index);
                                    Index = 0 - Index;
                                    strValue = Index.ToString();
                                    break;
                                case DataTypes.MM:
                                    int.TryParse(clm.Value[0], out Index);
                                    Index = 0 - Index;
                                    strValue = Index.ToString();
                                    break;
                                case DataTypes.DD:
                                    int.TryParse(clm.Value[0], out Index);
                                    Index = 0 - Index;
                                    strValue = Index.ToString();
                                    break;
                                default:
                                    strValue = clm.Value[0];
                                    break;
                            }
                            valueWhereSql.Append(string.Format(" {0}>='{1}' and ", ColumsName, strValue));
                        }
                        else if (clm.QryType == FilterTypes.ValueSmall)
                        {
                            string strValue = "";
                            switch (clm.DataType)
                            {
                                case DataTypes.YY:
                                    int.TryParse(clm.Value[0], out Index);
                                    strValue = Index.ToString();
                                    break;
                                case DataTypes.WW:
                                    int.TryParse(clm.Value[0], out Index);
                                    strValue = Index.ToString();
                                    break;
                                case DataTypes.MM:
                                    int.TryParse(clm.Value[0], out Index);
                                    strValue = Index.ToString();
                                    break;
                                case DataTypes.DD:
                                    int.TryParse(clm.Value[0], out Index);
                                    strValue = Index.ToString();
                                    break;
                                default:
                                    strValue = clm.Value[0];
                                    break;
                            }
                            valueWhereSql.Append(string.Format(" {0}<='{1}' and ", ColumsName, strValue));
                        }
                        else//根据Id精准查询
                        {
                            strSQl = "";
                            foreach (var item in clm.Value)
                            {
                                if (!string.IsNullOrEmpty(strSQl)) strSQl += " , ";
                                strSQl += string.Format("'{0}'", item);
                            }
                            if (clm.IsReverse)   //是否反向
                                valueWhereSql.Append(string.Format(" {0} not in ({1}) and ", ColumsName, strSQl));
                            else valueWhereSql.Append(string.Format(" {0} in ({1}) and ", ColumsName, strSQl));
                        }
                    }
                }
            }
            if (input.InputStr != null && input.InputStr.Count > 0)//查询字符串不为空，全列模糊查询
            {
                //StringBuilder strWhere = new StringBuilder();
                strSQl = "";
                foreach (var item in fields)
                {
                    if (item.RelaType != "1" && item.RelaType != "2")   //关联查询
                    {
                        foreach (var str in input.InputStr)
                        {
                            if (!string.IsNullOrEmpty(strSQl)) strSQl += " or ";
                            strSQl += string.Format(" d.[{0}] like '%{1}%'  ", item.DataIndex, str);
                        }
                    }
                }
                if (!string.IsNullOrEmpty(strSQl))
                    valueWhereSql.Append(string.Format(" ({0}) and ", strSQl));
            }
            if (valueWhereSql.Length > 0)
            {
                valueWhereSql.Remove(valueWhereSql.Length - 4, 4);
                var sqlWhere = GetTableVisbleDataSql("", input.FormId, fields, false, null, input.FormId, null, "", "");
                if (sqlWhere != null && sqlWhere.Trim() != "")
                {
                    if (sqlWhere.EndsWith("and") || sqlWhere.EndsWith("AND"))
                        sqlWhere = sqlWhere.Remove(sqlWhere.Length - 4, 4);
                    valueWhereSql.Append(" AND " + sqlWhere);
                }
            }
            else
            {
                var sqlWhere = GetTableVisbleDataSql("", input.FormId, fields, false, null, input.FormId, null, "", "");
                if (sqlWhere != null && sqlWhere.Trim() != "")
                {
                    if (sqlWhere.EndsWith("and") || sqlWhere.EndsWith("AND"))
                        sqlWhere = sqlWhere.Remove(sqlWhere.Length - 4, 4);
                    valueWhereSql.Append(sqlWhere);
                }
            }

            if (valueWhereSql.Length > 0)
            {
                if (!string.IsNullOrEmpty(input._id))
                    return "  WHERE " + valueWhereSql.ToString() + " AND d.[" + PrimaryKey + "]='" + input._id + "'";
                else
                    return "  WHERE " + valueWhereSql.ToString();
            }
            else
            {
                if (!string.IsNullOrEmpty(input._id))
                    return " WHERE  d.[" + PrimaryKey + "]='" + input._id + "'";
                else
                    return "";
            }
        }

        /// <summary>
        /// 分页
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        private string ConvertOrderBySqlToPagedSql(string sql, QryFormDataInput input, List<int> roleIds)
        {
            var fields = GetVisibleFields(input.FormId);
            StringBuilder selectSql = new StringBuilder("select _id,");
            #region 同步使用，FormTypes.F3
            if (input.FormTypes != null && input.FormTypes == Base.FormType.f3) selectSql.Append("[timestamp],");   //时间戳，同步时使用
            #endregion
            List<string> listType = new List<string>();
            List<int?> Type = new List<int?>();
            listType.Add("90");  //隐藏列
            //已保存的用户标签
            Type.Add(1);
            Type.Add(2);
            var visDetail = _formVisibilityRepository.QryFormVisDetailList(input.VisIds, input.FormId, Type, listType, (AbpSession.UserId ?? 0), roleIds);
            //前端传入参数
            var HidClm = input.ColumnList == null ? null : input.ColumnList.Where(k => k.QryType == FilterTypes.HideColumn);   //检索隐藏列
            foreach (var item in fields)
            {
                if (item.DataIndex == "_id") continue;
                if (visDetail != null) { var f = visDetail.FirstOrDefault(g => g.FieldId == item.Id); if (f != null) continue; }   //标签,判断是否隐藏列
                if (HidClm != null) { var f = HidClm.FirstOrDefault(g => g.Id == item.Id); if (f != null) continue; }  //表格自定义,判断是否隐藏列
                selectSql.Append(string.Format("[{0}],", item.DataIndex));
            }
            selectSql.Remove(selectSql.Length - 1, 1);
            selectSql.Append(string.Format(" from ({0}) as page ", sql));
            if (input.PageNumber > 0)
            {
                int RownumberStart = input.PageSize * (input.PageNumber - 1) + 1;
                int RowNumberEnd = input.PageSize * input.PageNumber;
                selectSql.Append(string.Format(" where RowNumber between {0} and {1} ", RownumberStart, RowNumberEnd));
            }
            return selectSql.ToString();
        }
        /// <summary>
        /// 获取可见列
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        private List<FormField> GetVisibleFields(string formId)
        {
            return _formFieldRepo.GetAllList(i => i.FormId == formId);
        }


        /// <summary>
        /// 获取数据总量
        /// </summary>
        /// <param name="selectSql"></param>
        /// <returns></returns>
        private int GetDataCount(string selectSql, int? TenantId)
        {
            //未增加 multiselect 之前
            //selectSql = selectSql.ToLower();
            //int index = selectSql.IndexOf("from");
            //StringBuilder countSql = new StringBuilder("select count(*) as cnt ");
            //countSql.Append(selectSql.Substring(index));
            //var result = _formRepo.JGet(countSql.ToString());
            //int count = Int32.Parse(result["cnt"].ToString());

            //增加 multiselect 之后
            selectSql = selectSql.ToLower();
            int index = selectSql.IndexOf("from");
            StringBuilder countSql = new StringBuilder(string.Format("select count(*) as cnt from ({0}) as a ", selectSql));
            var result = _formRepo.JGet(countSql.ToString(), TenantId);
            int count = Int32.Parse(result["cnt"].ToString());
            return count;
        }
    }
}
