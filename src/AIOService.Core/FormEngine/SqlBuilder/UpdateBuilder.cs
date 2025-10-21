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
    public class UpdateBuilder : AIOServiceCoreModule
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;
        IFormDataRepository _formDataRepo;
        FormMgr _formMgr;

        public UpdateBuilder(
             IFormDataRepository formDataRepo,
             FormMgr formMgr)
        {
            _formMgr = formMgr;
            _formDataRepo = formDataRepo;
            _formRepo = formMgr.FormRepo;
            _formFieldRepo = formMgr.FormFieldRepo;
        }

        /// <summary>
        /// 添加数据，会先生成主数据和明细数据sql，然后批量执行
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public int Update(UpdateBuilderInput input)
        {
            var mainDataDto = BuildUpdateSql(input);
            int affectRows = 0;//受影响行数
            try
            {
                //生成明细数据sql
                // BuildInsertDetailSql(mainDataDto);
                return _formDataRepo.ExecuteSqlTran(mainDataDto.SqlList, mainDataDto.Form.ConnectionId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("添加出错!" + ex.Message, string.Format("执行成功：{0}条,插入sql：{1}", affectRows, mainDataDto.Sql));
            }
        }

        public DataDto BuildUpdateSql(UpdateBuilderInput input)
        {
            DataDto dto = new DataDto();
            List<SubListDto> subList = dto.Sublist;//关联明细数据
            List<TagsDto> tagsList = new List<TagsDto>();//关联标签
            if (string.IsNullOrEmpty(input.FormId))   // _id == "0"
            {
                throw new UserFriendlyException("【formId】不能为空 ");
            }
            JProperty curNode = (JProperty)input.Pars.First;
            StringBuilder strUpdateSql = new StringBuilder();
            Dictionary<string, string> dic = new Dictionary<string, string>();
            string formId = input.FormId;
            FormDto form = _formMgr.GetFormAndFields(formId);// _formRepo.FirstOrDefault(i => i.Id == formId);
            if (form == null) throw new UserFriendlyException("未找到对应的表单，formId:" + formId);
            if ((form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));
            var formFields = form.Fields;//_formFieldRepo.GetAllList(i => i.FormId == formId);

            string _id = "";
            List<string> ids = new List<string>();
            if (input.DataIds != null && input.DataIds.Count > 0)//自定义编辑，通过DataId数组传入主键
            {
                ids.AddRange(input.DataIds);
                ids.ForEach(x => _id += "'" + x + "',");
                _id = _id.TrimEnd(',');
            }
            string id = "", key = "";
            string primaryKey = "_id";

            Dictionary<string, object> keyValuePairs = new Dictionary<string, object>();
            while (curNode != null)
            {
                //  默认编辑，通过Pars传入主键
                if (curNode.Name.ToLower() == "_dataid" || curNode.Name.ToLower() == "_id")
                {
                    if (curNode.Value.ToString().Contains('[') && curNode.Value.ToString().Contains(']'))
                    {
                        ids = JsonConvert.DeserializeObject<List<string>>(curNode.Value.ToString());
                    }
                    else
                    {
                        ids.Add(curNode.Value.ToString());
                    }
                    ids.ForEach(x => _id += "'" + x + "',");
                    _id = _id.TrimEnd(',');
                }
                else
                {
                    if (formFields != null)
                    {
                        var ff = formFields.FindByDataIndexOrMapping(curNode.Name);
                        if (ff != null) // 需要更新的字段
                        {
                            if (!ff.IsColumn) { curNode = (JProperty)curNode.Next; continue; }; //是否是数据列
                            if (ff.Type.Trim() == "tags")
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
                            else if (ff.Type.Trim() == "subList")
                            {
                                if (curNode.HasValues)
                                {
                                    subList.Add(new SubListDto()
                                    {
                                        SubFormId = ff.RelaFormId,
                                        SubDatas = (JArray)curNode.Value,
                                        RelaFieldId = ff.RelaFieldId
                                    });
                                }
                                curNode = (JProperty)curNode.Next; continue;
                            }
                            //非系统字段 追加
                            if (ff.DataType < 100)
                            {
                                curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "''") : curNode.Value;   //替换特殊字符, 'sql识别字符
                                curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("\\", "\\\\") : curNode.Value;   //替换特殊字符, 'sql识别字符
                                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                                curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                                if (ff.Type == "bool")
                                {
                                    var boolVal = 1;
                                    switch (curNode.Value.ToString().ToLower())
                                    {
                                        case "false":
                                        case "0":
                                            boolVal = 0;
                                            break;
                                        default:
                                            break;
                                    }
                                    strUpdateSql.Append(",`" + ff.DataIndex + "`=" + boolVal);
                                }
                                else
                                {
                                    strUpdateSql.Append(",`" + ff.DataIndex + "`='" + curNode.Value + "'");

                                }
                            }
                        }
                    }
                    //strUpdateSql.Append(",`" + curNode.Name + "`='" + curNode.Value + "'");
                }
                curNode = (JProperty)curNode.Next;
            }
            if (string.IsNullOrEmpty(formId) || string.IsNullOrEmpty(_id))   // _id == "0"
            {
                string err = "数据更新请求异常，缺少必要参数！";
                err += string.IsNullOrEmpty(formId) ? "" : " 【formId】不能为空 ";
                err += _id == "0" ? "" : " 【_id】不能为空 ";
                throw new UserFriendlyException(err);
            }
            if (!id.Equals(_id) && key != "" && key != null)  //映射主键，值不可随意更改，防止其它表引用
            {
                var l = _formFieldRepo.GetAllList(g => g.FormId == formId && g.DataIndex.ToLower() == key.ToLower());
                if (l != null && l.Count > 0)
                    throw new UserFriendlyException(l[0].Name + "`值]为数据唯一标识，不可更改！");
                else throw new UserFriendlyException("数据唯一标识列，[值]不可更改！");
            }
            primaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? primaryKey : form.PrimaryKey;
            if (!_formRepo.IsTableExist(form.TableName, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】不存在！", form.TableName));
            }
            if (!_formRepo.IsColumnExist(form.TableName, primaryKey, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("操作请求异常，表【{0}】中不存在主键列名【{1}】！", form.TableName, primaryKey));
            }

            List<JObject> list = _formDataRepo.syscolumnsField(form.TableName, "'update_time','update_user'", null, form.ConnectionId);
            if (list != null && list.Count > 0)
            {
                if (list.Where(i => i["name"].ToString().ToLower().Contains("update_time")).FirstOrDefault() != null) { if (strUpdateSql.Length > 0) strUpdateSql.Append(string.Format(",update_user='{0}'", "0")); }
                if (list.Where(i => i["name"].ToString().ToLower().Contains("update_user")).FirstOrDefault() != null) { if (strUpdateSql.Length > 0) strUpdateSql.Append(string.Format(",update_time='{0}'", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))); }
            }
            // 添加 系统字段的数据更新
            //if (strUpdateSql.Length > 0) strUpdateSql.Append(string.Format(",update_user={0},update_time='{1}'", _userManager.CurUserId, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")));
            bool result = false;
            var uptsql = strUpdateSql.Remove(0, 1);
            var tName = string.IsNullOrWhiteSpace(form.ConnectionId) ? form.TableName : string.Format("`{0}`.`{1}`", form.ConnectionId, form.TableName);
            var updateSql = string.Format("update {0} set {1} where `{2}` IN ({3})", tName, strUpdateSql, primaryKey, _id);

            dto.Sql = updateSql;
            dto.PrimaryKey = primaryKey;
            dto.Form = form;
            dto.SqlList.Add(dto.Sql);
            //生成明细数据sql
            BuildUpdateDetailSql(dto);
            return dto;
        }
        DataDto BuildUpdateDetailSql(DataDto mainDataDto)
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
                    // if (!item.ContainsKey(relaField.DataIndex))//不包含主外键关系，自动添加
                    // { item.Add(relaField.DataIndex, primaryValue); }
                    var subDataDto = BuildUpdateSql(new UpdateBuilderInput() { FormId = sub.SubFormId, Pars = item });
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
                                                    var relaFields = _formMgr.GetFields(RelaFieldList.ToList());
                                                    string sqlField = "";
                                                    foreach (var f in relaFields)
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
