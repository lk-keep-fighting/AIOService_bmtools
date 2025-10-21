using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Authorization.Users;
using AIOService.Base;
using AIOService.Core.Dto;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.IRepositories;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using AIOService.Core.FormEngine.Extension;

namespace AIOService.Core.FormEngine
{
    /// <summary>
    /// 表单数据的增删改查
    /// </summary>
    public class InsertBuilder : AIOServiceCoreModule
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;
        IFormDataRepository _formDataRepo;
        FormMgr _formMgr;

        public InsertBuilder(
             IFormDataRepository formDataRepo,
             FormMgr formMgr)
        {
            _formRepo = formMgr.FormRepo;
            _formFieldRepo = formMgr.FormFieldRepo;
            _formDataRepo = formDataRepo;
            _formMgr = formMgr;
        }

        /// <summary>
        /// 添加数据，会先生成主数据和明细数据sql，然后批量执行
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string Insert(InsertBuilderInput input)
        {
            // List<string> sqlList = new List<string>();//批量执行sql列表，本次插入的所有sql，包含明细数据
            // var mainDataDto = BuildInsertSql(input);
            // var mainForm = mainDataDto.Form;
            var mainDataDto = BuildInsertSql(input);
            var primaryValue = mainDataDto.PrimaryValue;
            int affectRows = 0;//受影响行数
            try
            {
                //生成明细数据sql
                // BuildInsertDetailSql(mainDataDto);
                _formDataRepo.ExecuteSqlTran(mainDataDto.SqlList, mainDataDto.Form.ConnectionId);
                return primaryValue;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("添加出错!" + ex.Message, string.Format("执行成功：{0}条,插入sql：{1}", affectRows, mainDataDto.Sql));
            }
        }
        /// <summary>
        /// 批量创建数据，内部循环调用Create4，公用FormId
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public List<string> BatchInsert(BatchCreateInput input)
        {
            List<string> sqlList = new List<string>();
            List<string> primaryValueList = new List<string>();
            string connId = string.Empty;
            foreach (var item in input.Datas)
            {
                var dto = BuildInsertSql(new InsertBuilderInput() { FormId = input.FormId, Pars = (JObject)item });
                sqlList.AddRange(dto.SqlList);
                connId = dto.Form.ConnectionId;//临时使用，对于跨库查询，需要特殊处理
                primaryValueList.Add(dto.PrimaryValue);
            }
            _formDataRepo.ExecuteSqlTran(sqlList, connId);
            return primaryValueList;
        }
        /// <summary>
        /// 批量为多个表单同时创建数据
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        // public List<string> BatchInsertorMultiForm(List<InsertBuilderInput> inputs)
        // {
        //     List<string> sqlList = new List<string>();
        //     List<string> primaryValueList = new List<string>();
        //     foreach (var item in inputs)
        //     {
        //         var dto = BuildInsertSql(item);
        //         sqlList.AddRange(dto.SqlList);
        //         primaryValueList.Add(dto.PrimaryValue);
        //     }
        //     _formDataRepo.ExecuteSqlTran(sqlList, null);
        //     return primaryValueList;
        // }

        DataDto BuildInsertSql(InsertBuilderInput input)
        {
            DataDto dto = new DataDto();
            List<SubListDto> sublist = dto.Sublist;//关联明细数据
            List<TagsDto> tagsList = dto.TagsList;//关联明细数据

            // 执行的sql 语句
            string sqlStr = string.Empty;
            JProperty curNode = (JProperty)input.Pars.First;
            StringBuilder sqlColumns = new StringBuilder();
            StringBuilder sqlValues = new StringBuilder();
            string primaryValue = "";
            string formId = input.FormId;
            var form = _formMgr.GetFormAndFields(formId);
            var formFields = form.Fields;
            // Form form = _formRepo.FirstOrDefault(formId);
            // List<FormField> formFields = _formFieldRepo.GetAllList(i => i.FormId == formId);
            string primaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey;
            if (form != null && (form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
            bool IsHavePrimaryKey = false;
            bool IsOnly = false;
            string strWhere = string.Empty;
            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
            while (curNode != null)
            {
                if (curNode.Name == null || curNode.Name.ToLower() == "_formid") { curNode = (JProperty)curNode.Next; continue; }

                if ((form.TypeId ?? "").ToLower() == FormType.f0)   //定义表，固定的字段从前端中已传入并且值为空，则重复赋值
                {
                    // if (fixedField.Contains(curNode.Name.ToLower()))
                    // {
                    //     if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) { curNode = (JProperty)curNode.Next; continue; }
                    // }
                }
                if (formFields != null)
                {
                    //获取配置的值
                    var ff = formFields.FindByDataIndexOrMapping(curNode.Name);
                    if (ff == null) { curNode = (JProperty)curNode.Next; continue; }
                    if (ff != null && !ff.IsColumn) { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加
                                                                                                        //if (ff != null && ff.RelaType.Trim() == "2") { curNode = (JProperty)curNode.Next; continue; }    //关联显示字段不添加

                    if (ff.Type.Trim() == "sublist")
                    {
                        if (curNode.HasValues)
                        {
                            if (!string.IsNullOrEmpty(curNode.Value.ToString()))
                            {
                                sublist.Add(new SubListDto() { SubFormId = ff.RelaFormId, SubDatas = (JArray)curNode.Value, RelaFieldId = ff.RelaFieldId });
                            }
                            else
                            {
                                sublist.Add(new SubListDto() { SubFormId = ff.RelaFormId, SubDatas = new JArray() { }, RelaFieldId = ff.RelaFieldId });
                            }
                        }

                        curNode = (JProperty)curNode.Next; continue;
                    }    //关联显示字段不添加
                    else if (ff.Type.Trim() == "tags")
                    {
                        if (curNode.HasValues)
                        {
                            tagsList.Add(new TagsDto()
                            {
                                TagFormId = ff.RelaFormId,
                                TagIds = JsonConvert.DeserializeObject<List<string>>(curNode.Value.ToString()),
                                DataFieldId = ff.RelaFieldId,
                                TagFieldId = ff.RelaKeys
                            });
                        }
                        curNode = (JProperty)curNode.Next; continue;
                    }


                    if (!string.IsNullOrEmpty(ff.Formatter) && string.IsNullOrEmpty((curNode.Value ?? "").ToString()))
                    {
                        string PartValue = FieldPartStr(ff, formFields, input.Pars, null);
                        //if(string.IsNullOrEmpty(PartValue)) throw new UserFriendlyException(string.Format("获取自增长值失败，请检查配置以及服务是否最新版本！"));
                        keyValuePairs.Add(ff.DataIndex.ToLower(), PartValue);
                        sqlColumns.Append(",`" + ff.DataIndex + "`");
                        sqlValues.Append(",'" + PartValue + "'");
                        if (ff.DataIndex.ToLower() == primaryKey.ToLower())
                        {
                            IsHavePrimaryKey = true;
                            primaryValue = PartValue;
                            IsOnly = true;
                        }
                        curNode = (JProperty)curNode.Next;
                        continue;
                    }

                    keyValuePairs.Add(ff.DataIndex.ToLower(), curNode.Value);
                    sqlColumns.Append(",`" + ff.DataIndex + "`");
                    if (ff.DataIndex.ToLower() == primaryKey.ToLower())
                    {
                        IsHavePrimaryKey = true;
                        IsOnly = true;
                        curNode.Value = string.IsNullOrEmpty(curNode.Value.ToString()) ? Guid.NewGuid().ToString() : curNode.Value;
                        primaryValue = (curNode.Value ?? "").ToString();
                    }
                    curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("\\", "\\\\") : curNode.Value;   //替换特殊字符, 'sql识别字符
                    curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "''") : curNode.Value;   //替换特殊字符, 'sql识别字符
                    curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                    curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                    if (ff.Type == "num" || ff.Type == "bool")
                        sqlValues.Append("," + curNode.Value);
                    else
                        sqlValues.Append(",'" + curNode.Value + "'");
                    curNode = (JProperty)curNode.Next;
                }
            }

            //检测是否存在字段值唯一
            // var FieldUniques = _formFieldRepo.GetAllList(k => k.isUnique != null && k.isUnique && k.FormId == formId).ToList();   //查找字段是否唯一值
            var FieldUniques = formFields.Where(k => (k.isUnique ?? false) == true && k.FormId == formId).ToList();   //查找字段是否唯一值
            if (FieldUniques != null && FieldUniques.Count > 0)
            {
                foreach (var fu in FieldUniques)
                {
                    strWhere = fu.DataIndex + "='" + keyValuePairs[fu.DataIndex.ToLower()];// + "' AND IsDeleted<>1";
                    List<JObject> jObjects = _formDataRepo.GetPermissionData(form.TableName, strWhere, null);
                    if (jObjects != null && jObjects.Count > 0)
                    {
                        throw new UserFriendlyException(string.Format(fu.Name + "`" + keyValuePairs[fu.DataIndex.ToLower()] + "]已存在，请检查重新输入！", form.TableName));
                    }
                    else continue;
                }
            }
            if (!IsHavePrimaryKey)
            {
                if ((form.TypeId ?? "").ToLower() == FormType.f1)   //说明是映射表
                {
                    var jObject = _formDataRepo.syscolumns(form.TableName, primaryKey, null, form.ConnectionId);
                    if (jObject != null)
                    {
                        //说明不是自增长和计算列
                        if (!jObject.IsAid)
                        {
                            if ((jObject.SqlType == AIOService.Dto.SqlDto.SqlColumnDtoSqlType.sqlInt))
                            {
                                primaryValue = DateTime.Now.ToString("yyMMddHHmmssfff");
                                sqlColumns.Append(",`" + primaryKey + "`");
                                sqlValues.Append(",'" + primaryValue + "'");
                            }
                            else
                            {
                                IsOnly = true;
                                primaryValue = Guid.NewGuid().ToString();
                                sqlColumns.Append(",`" + primaryKey + "`");
                                sqlValues.Append(",'" + primaryValue + "'");
                            }
                        }
                    }
                    else
                    {
                        throw new UserFriendlyException(string.Format("获取表【{0}】主键失败！", form.TableName));
                    }
                }
                else
                {
                    primaryValue = Guid.NewGuid().ToString();
                    IsOnly = true;
                    sqlColumns.Append(",`" + primaryKey + "`");
                    sqlValues.Append(",'" + primaryValue + "'");
                }
            }
            if (IsOnly && !string.IsNullOrEmpty(primaryValue))
            {
                var OnlyKey = _formRepo.IsTableFieldValue(form.TableName, " " + primaryKey + "='" + primaryValue + "'", null, form.ConnectionId);
                if (OnlyKey)
                {
                    var Primary = _formFieldRepo.FirstOrDefault(i => i.DataIndex == primaryKey && !i.IsDeleted && i.FormId == formId);
                    if (Primary != null) throw new UserFriendlyException(string.Format(Primary.Name + "：[" + primaryValue + "]已存在，请重新录入信息！"));
                    else throw new UserFriendlyException(string.Format("主键值[" + primaryValue + "]重复，请重新录入信息！"));
                }
            }
            string[] DataIndexList = sqlColumns.ToString().Split(',');
            //获取默认字段，赋默认值
            var DefaultValue = _formFieldRepo.GetAllList(i => i.FormId == formId && i.DefaultValue != null && i.DefaultValue != "" && !DataIndexList.Contains("`" + i.DataIndex + "`"));
            DefaultValue.ForEach(i =>
            {
                if (i.Type == "date" || i.Type == "time")///日期时间默认值特殊处理，0为空，1为当前时间
                {
                    if (i.DefaultValue == "1")
                    {
                        sqlColumns.Append(",`" + i.DataIndex + "`");
                        sqlValues.Append(",'" + (i.Type == "date" ? DateTime.Now.ToString("yy-MM-dd") : DateTime.Now.ToString("yy-MM-dd HH:mm:ss")) + "'");
                    }
                }
                else if (i.Type == "bool" || i.Type == "num")
                {
                    sqlColumns.Append(",`" + i.DataIndex + "`");
                    sqlValues.Append("," + i.DefaultValue);
                }
                else
                {
                    if (!i.DefaultValue.StartsWith("#") && !i.DefaultValue.StartsWith("@") && !i.DefaultValue.StartsWith("$") && !i.DefaultValue.StartsWith("{"))
                    {
                        sqlColumns.Append(",`" + i.DataIndex + "`");
                        sqlValues.Append(",'" + i.DefaultValue + "'");
                    }
                    if (i.DefaultValue.StartsWith("{"))
                    {
                        var defConfig = JsonConvert.DeserializeObject<DefaultValueConfig>(i.DefaultValue);
                        if (defConfig.Type == 0)
                        {
                            sqlColumns.Append(",`" + i.DataIndex + "`");
                            sqlValues.Append(",'" + i.DefaultValue + "'");
                        }
                    }

                }
            });

            if ((form.TypeId ?? "").ToLower() == FormType.f0 || (form.TypeId ?? "").ToLower() == FormType.f1)//只有自定义表才有如下默认字段
            {
                //防止自定义表映射
                List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'create_time', 'update_time', 'create_user', 'update_user', 'is_deleted', 'is_active'", null, form.ConnectionId);
                if (list != null && list.Count > 0)
                {
                    if (!sqlColumns.ToString().ToLower().Contains("create_user") && list.Where(i => i["name"].ToString().ToLower().Contains("create_user")).FirstOrDefault() != null) { sqlColumns.Append(",`create_user`"); sqlValues.Append("," + "0"); }
                    if (!sqlColumns.ToString().ToLower().Contains("update_user") && list.Where(i => i["name"].ToString().ToLower().Contains("update_user")).FirstOrDefault() != null) { sqlColumns.Append(",`update_user`"); sqlValues.Append("," + "9"); }
                    if (!sqlColumns.ToString().ToLower().Contains("create_time") && list.Where(i => i["name"].ToString().ToLower().Contains("create_time")).FirstOrDefault() != null) { sqlColumns.Append(",`create_time`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
                    if (!sqlColumns.ToString().ToLower().Contains("update_time") && list.Where(i => i["name"].ToString().ToLower().Contains("update_time")).FirstOrDefault() != null) { sqlColumns.Append(",`update_time`"); sqlValues.Append(",'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "'"); }
                    if (!sqlColumns.ToString().ToLower().Contains("is_deleted") && list.Where(i => i["name"].ToString().ToLower().Contains("is_deleted")).FirstOrDefault() != null) { sqlColumns.Append(",`is_deleted`"); sqlValues.Append(",0"); }
                    if (!sqlColumns.ToString().ToLower().Contains("is_active") && list.Where(i => i["name"].ToString().ToLower().Contains("is_active")).FirstOrDefault() != null) { sqlColumns.Append(",`is_active`"); sqlValues.Append(",1"); }
                }
            }

            dto.Sql = _formDataRepo.BuildInsertSql(form.TableName, sqlColumns.Remove(0, 1), sqlValues.Remove(0, 1), form.ConnectionId);
            dto.PrimaryKey = primaryKey;
            dto.PrimaryValue = primaryValue;
            dto.Form = form;
            dto.SqlList.Add(dto.Sql);
            //生成明细数据sql
            BuildInsertDetailSql(dto);
            return dto;
        }

        DataDto BuildInsertDetailSql(DataDto mainDataDto)
        {
            List<string> sqlList = mainDataDto.SqlList;
            List<SubListDto> sublist = mainDataDto.Sublist;//关联明细数据
            List<TagsDto> tagsList = mainDataDto.TagsList;//关联明细数据
            var primaryValue = mainDataDto.PrimaryValue;//主数据主键，是子表的外键数据

            foreach (var sub in sublist)
            {
                var relaField = _formMgr.GetField(sub.RelaFieldId);
                foreach (JObject item in sub.SubDatas)
                {
                    if (!item.ContainsKey(relaField.DataIndex))//不包含主外键关系，自动添加
                    { item.Add(relaField.DataIndex, primaryValue); }
                    var subDataDto = BuildInsertSql(new InsertBuilderInput() { FormId = sub.SubFormId, Pars = item });
                    sqlList.Add(subDataDto.Sql);
                }

            }
            //添加标签数据
            // foreach (var tags in tagsList)
            // {
            //     var dataField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.DataFieldId);
            //     var tagField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.TagFieldId);
            //     var tagForm = _formRepo.Get(tags.TagFormId);
            //     //先删除数据，再添加标签
            //     _formDataRepo.ApiDeleteForm(tagForm.TableName, string.Format("{0}='{1}'", dataField.DataIndex, primaryValue), _userManager.CurTenantId);
            //     foreach (var item in tags.TagIds)
            //     {
            //         _formDataRepo.ApiCreateData(tagForm.TableName,
            //             string.Format("_Id,{0},{1}", dataField.DataIndex, tagField.DataIndex),
            //             string.Format("'" + Guid.NewGuid().ToString() + "','{0}','{1}'", primaryValue, item), _userManager.CurTenantId);
            //     }
            // }
            return mainDataDto;
        }


        /// <summary>
        /// 获取配置后的字段值
        /// JSON格式：[{"PartType":"dt","OrderNo":"1","FieldId":"","PartValue":"yyMMdd"},{"PartType":"SerNo","OrderNo":"3","FieldId":"","PartValue":"5"},{"PartType":"ff","OrderNo":"2","FieldId":"ab58f013-26cd-4803-b7d3-9985eafbb77e","PartValue":""}]
        /// </summary>
        /// <param name="formField">字段属性</param>
        /// <param name="formFieldList">字段属性</param>
        /// <param name="obj">传入的值</param>
        /// <returns></returns>
        string FieldPartStr(FormFieldDto formField, List<FormFieldDto> formFieldList, JObject obj, int? TenantId)
        {
            string PartValue = string.Empty;
            int index = 0;
            bool IsSerNo = false;
            try
            {
                List<FieldRulePart> fieldRules = JsonConvert.DeserializeObject<List<FieldRulePart>>(formField.Formatter);
                if (fieldRules != null && fieldRules.Count > 0)
                {
                    var frList = fieldRules.OrderBy(i => i.OrderNo).ToList();
                    if (frList != null && frList.Count > 0)
                    {
                        foreach (FieldRulePart frp in frList)
                        {
                            switch (frp.PartType)
                            {
                                case PartType.dt:  //日期
                                    if (string.IsNullOrEmpty(frp.PartValue)) PartValue += DateTime.Now.ToString("yyyyMMdd");
                                    else
                                        PartValue += DateTime.Now.ToString(frp.PartValue);
                                    break;
                                case PartType.dv:  //固定值
                                    PartValue += frp.PartValue ?? "";
                                    break;
                                case PartType.serNo://查询数据库，不足补0
                                    int.TryParse(frp.PartValue, out index);
                                    if (index > 0)
                                        IsSerNo = true;
                                    PartValue += "▲▼";
                                    break;
                                case PartType.ff: //字段拼接值
                                    if (!string.IsNullOrEmpty(frp.FieldId))
                                    {
                                        var ff = formFieldList.FirstOrDefault(i => i.Id == frp.FieldId);
                                        if (ff == null)
                                        {
                                            throw new UserFriendlyException(LogType.lt901, "`" + formField.Name + "]字段，默认值配置系统无法识别，请检查！", ("字段ID:" + formField.Id));
                                        }
                                        var curNode = obj.Property(ff.DataIndex.ToLower());
                                        // JProperty curNode = (JProperty)obj.First;
                                        if (curNode != null)
                                        {
                                            if (ff.RelaType == "0" || ff.RelaType == "1")   //不是关联字段
                                            {
                                                if ((ff.Type == "time" || ff.Type == "date"))
                                                {
                                                    if (string.IsNullOrEmpty(frp.PartValue)) PartValue += (curNode.Value ?? "").ToString();
                                                    else
                                                    {
                                                        if (string.IsNullOrEmpty((curNode.Value ?? "").ToString())) PartValue += DateTime.Now.ToString(frp.PartValue);
                                                        else PartValue += DateTime.Parse((curNode.Value ?? "").ToString()).ToString(frp.PartValue);
                                                    }
                                                }
                                                else PartValue += (curNode.Value ?? "").ToString();
                                            }
                                            //else if (ff.RelaType == "1")   //关联字段
                                            //{
                                            //    if (string.IsNullOrEmpty(ff.NameSql)) continue;
                                            //    var relaTable = _formRepo.FirstOrDefault(ff.RelaTable);
                                            //    if (relaTable == null) continue;
                                            //    string[] RelaFieldList = ff.NameSql.Split(',');
                                            //    var relaFields = _formFieldRepo.GetAllList(i => RelaFieldList.Contains(i.Id));
                                            //    string sqlField = "";
                                            //    foreach (FormField f in relaFields)
                                            //    {
                                            //        if (string.IsNullOrEmpty(f.DataIndex)) continue;
                                            //        sqlField += f.DataIndex + ",";
                                            //    }
                                            //    if (!string.IsNullOrEmpty(sqlField))
                                            //    {
                                            //        sqlField = sqlField.Substring(0, sqlField.Length - 1);
                                            //    }
                                            //    List<JObject> jObjects = _formDataRepo.GetPermissionData(relaTable.TableName, sqlField, " " + ((relaTable.PrimaryKey ?? "")==""?"_id": relaTable.PrimaryKey) + "='" + curNode.Value + "'  ",TenantId);   //AND ISNULL(IsDeleted,'0')<>'1'
                                            //    if (jObjects != null && jObjects.Count > 0)
                                            //    {
                                            //        JObject jObject = jObjects[0];
                                            //        foreach (string f in RelaFieldList)
                                            //        {
                                            //            var r = relaFields.FirstOrDefault(i => i.Id == f);
                                            //            if (r != null && !string.IsNullOrEmpty(r.Id))
                                            //            {
                                            //                JProperty p = jObject.Property(r.DataIndex);
                                            //                if (p != null && !string.IsNullOrEmpty((p.Value ?? "").ToString()))
                                            //                {
                                            //                    if ((r.Type == "time" || r.Type == "date"))
                                            //                    {
                                            //                        if (string.IsNullOrEmpty((p.Value ?? "").ToString())) continue;
                                            //                        else
                                            //                        {
                                            //                            PartValue += DateTime.Parse((p.Value ?? "").ToString()).ToString(frp.PartValue);
                                            //                        }
                                            //                    }
                                            //                    else PartValue += (p.Value ?? "").ToString();
                                            //                }
                                            //            }
                                            //        }
                                            //    }
                                            //}
                                            else if (ff.RelaType == "2")  //关联显示字段
                                            {
                                                var RelaFieldId = formFieldList.FirstOrDefault(i => i.Id == ff.RelaFieldId);
                                                if (RelaFieldId != null && !string.IsNullOrEmpty(RelaFieldId.Id))
                                                {
                                                    if (string.IsNullOrEmpty(ff.RelaNameFieldIds)) continue;
                                                    var relaTable = _formMgr.GetForm(RelaFieldId.RelaFormId);
                                                    if (relaTable == null) continue;
                                                    string[] RelaFieldList = ff.RelaNameFieldIds.Split(',');
                                                    var relaFields = _formFieldRepo.GetAllList(i => RelaFieldList.Contains(i.Id));
                                                    string sqlField = "";
                                                    foreach (FormField f in relaFields)
                                                    {
                                                        if (string.IsNullOrEmpty(f.DataIndex)) continue;
                                                        sqlField += f.DataIndex + ",";
                                                    }
                                                    if (!string.IsNullOrEmpty(sqlField))
                                                    {
                                                        sqlField = sqlField.Substring(0, sqlField.Length - 1);
                                                    }
                                                    var PrimaryKeyValue = obj.Property(RelaFieldId.DataIndex.ToLower()).Value;
                                                    List<JObject> jObjects = _formDataRepo.GetPermissionData(relaTable.TableName, sqlField, " " + relaTable.PrimaryKey + "='" + (PrimaryKeyValue ?? "").ToString() + "'  ", TenantId);  //AND ISNULL(IsDeleted,'')<>'1'
                                                    if (jObjects != null && jObjects.Count > 0)
                                                    {
                                                        JObject jObject = jObjects[0];
                                                        foreach (string f in RelaFieldList)
                                                        {
                                                            var r = relaFields.FirstOrDefault(i => i.Id == f);
                                                            if (r != null && !string.IsNullOrEmpty(r.Id))
                                                            {
                                                                JProperty p = jObject.Property(r.DataIndex);
                                                                if (p != null && !string.IsNullOrEmpty((p.Value ?? "").ToString()))
                                                                {
                                                                    if ((r.Type == "time" || r.Type == "date"))
                                                                    {
                                                                        if (string.IsNullOrEmpty((p.Value ?? "").ToString())) continue;
                                                                        else
                                                                        {
                                                                            PartValue += DateTime.Parse((p.Value ?? "").ToString()).ToString(frp.PartValue);
                                                                        }
                                                                    }
                                                                    else PartValue += (p.Value ?? "").ToString();
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                //curNode = (JProperty)curNode.Next;
                                                break;
                                            }
                                            // else { curNode = (JProperty)curNode.Next; continue; }
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(PartValue) && IsSerNo)    //有递增序号的时候才与数据库交互
                {
                    string strPartValue = PartValue.Replace("▲▼", "");
                    if (!string.IsNullOrEmpty(strPartValue))
                    {
                        object jObject = _formRepo.GetFormFieldRulePart(formField.FormId, formField.Id, strPartValue, null, index);
                        if (jObject != null)
                        {

                            int PartIndex = 0;
                            int.TryParse((jObject ?? "").ToString(), out PartIndex);
                            // if (index > 0 && PartIndex.ToString().Length > index)
                            if (PartIndex == -1)
                            {
                                throw new UserFriendlyException(LogType.lt901, "`" + formField.Name + "]序号递增已达最大值，已超[" + index + "]位数值！", ("字段ID:" + formField.Id));
                            }
                            if (index > 0)
                            {
                                string str = "";
                                for (int i = 0; i < (index - PartIndex.ToString().Length); i++)
                                {
                                    str += "0";
                                }
                                str = str + PartIndex.ToString();
                                return PartValue.Replace("▲▼", str);
                            }
                            else return PartValue.Replace("▲▼", PartIndex.ToString());
                        }
                        else return "";
                    }
                }
                else return PartValue;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(LogType.lt901, "自增序号配置异常：" + ex.Message);
            }
            return "";
        }

    }
}
