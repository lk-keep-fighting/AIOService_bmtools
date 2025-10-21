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
    /// 表单数据的增删改查,逐步通过FormCrud重构
    /// </summary>
    [Obsolete("通过FormCrud重构，剥离CRUD-Builder")]
    public class DataCrud : AIOServiceCoreModule
    {
        IFormRepository _formRepo;
        IRepository<FormField, string> _formFieldRepo;
        IFormDataRepository _formDataRepo;
        FormMgr _formMgr;
        public DataCrud(
            IFormRepository formRepo,
            IRepository<FormField, string> formFieldRepo,
             IFormDataRepository formDataRepo,
             FormMgr formMgr
             )
        {
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
            _formDataRepo = formDataRepo;
            _formMgr = formMgr;

        }
        #region 已通过FormCrud重构
        /// <summary>
        /// 添加数据，会先生成主数据和明细数据sql，然后批量执行
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        // public string Create4(OperateInput4 input)
        // {
        //     // List<string> sqlList = new List<string>();//批量执行sql列表，本次插入的所有sql，包含明细数据
        //     // var mainDataDto = BuildInsertSql(input);
        //     // var mainForm = mainDataDto.Form;
        //     var mainDataDto = BuildInsertSql(input);
        //     var primaryValue = mainDataDto.PrimaryValue;
        //     int affectRows = 0;//受影响行数
        //     try
        //     {
        //         //生成明细数据sql
        //         // BuildInsertDetailSql(mainDataDto);
        //         _formDataRepo.ExecuteSqlTran(mainDataDto.SqlList);
        //         return primaryValue;
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new UserFriendlyException("添加出错!" + ex.Message, string.Format("执行成功：{0}条,插入sql：{1}", affectRows, mainDataDto.Sql));
        //     }
        // }
        // /// <summary>
        /// 批量创建数据，内部循环调用Create4，公用FormId
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        // public List<string> BatchCreate(BatchCreateInput input)
        // {
        //     List<string> sqlList = new List<string>();
        //     List<string> primaryValueList = new List<string>();
        //     foreach (var item in input.Datas)
        //     {
        //         var dto = BuildInsertSql(new OperateInput4() { FormId = input.FormId, Pars = (JObject)item });
        //         sqlList.AddRange(dto.SqlList);
        //         primaryValueList.Add(dto.PrimaryValue);
        //     }
        //     _formDataRepo.ExecuteSqlTran(sqlList, null);
        //     return primaryValueList;
        // }
        /// <summary>
        /// 批量为多个表单同时创建数据
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        // public List<string> BatchCreateForMultiForm(List<OperateInput4> inputs)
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

        /// <summary>
        /// 更新自定义表单的数据
        /// </summary>
        /// <param name="input">必要参数：formid、_id 以及需要更新的列</param>
        /// <returns></returns>
        public bool Update4(OperateInput4 input)
        {
            List<TagsDto> tagsList = new List<TagsDto>();//关联标签
            // if (_userManager.CurUserId == 0)
            // {
            //     throw new UserFriendlyException(string.Format("登录信息失效，请重新登录！"));
            // }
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
                if (curNode.Name.ToLower() == "_dataid")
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
                            //非系统字段 追加
                            if (ff.DataType < 100)
                            {
                                curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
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
                    //curNode.Value = curNode.Value != null ? curNode.Value.ToString().Replace("'", "\"") : curNode.Value;   //替换特殊字符, 'sql识别字符
                    //curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("{", "{{") : curNode.Value;   //替换特殊字符,{ Format识别字符
                    //curNode.Value = curNode.Value != null && (!curNode.Value.ToString().Trim().Contains("{") || !curNode.Value.ToString().Trim().Contains("}")) ? curNode.Value.ToString().Replace("}", "}}") : curNode.Value;   //替换特殊字符,} Format识别字符
                    //strUpdateSql.Append(",`" + curNode.Name + "`='" + curNode.Value + "'");
                }
                //if (curNode.Name.ToLower() == key) id = (string)curNode.Value;  //获取最原先ID值，确保ID值不可更改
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
                var l = _formFieldRepo.GetAll().Where(g => g.FormId == formId && g.DataIndex.ToLower() == key.ToLower()).ToList();
                if (l != null && l.Count > 0)
                    throw new UserFriendlyException(l[0].Name + "`值]为数据唯一标识，不可更改！");
                else throw new UserFriendlyException("数据唯一标识列，[值]不可更改！");
            }
            //if (form.TypeId.ToLower() == FormType.f1) 
            //{
            primaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? primaryKey : form.PrimaryKey;
            //}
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
            try
            {
                //result = _formDataRepo.UpdatgeForm(form.TableName, uptsql, primaryKey, _id, _userManager.CurTenantId, form.ConnectionId);
                result = _formDataRepo.ApiUpdatgeForm(form.TableName, uptsql, primaryKey, _id, null, form.ConnectionId) > 0;
                if (!result) throw new Exception("更新失败");
                foreach (var tags in tagsList)
                {
                    var dataField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.DataFieldId);
                    var tagField = _formFieldRepo.FirstOrDefault(i => i.Id == tags.TagFieldId);
                    var tagForm = _formRepo.Get(tags.TagFormId);
                    //先删除数据，再添加标签
                    _formDataRepo.ApiDeleteForm(tagForm.TableName, string.Format("{0}='{1}'", dataField.DataIndex, _id), null);
                    foreach (var item in tags.TagIds)
                    {
                        _formDataRepo.ApiCreateData(tagForm.TableName,
                            string.Format("_Id,{0},{1}", dataField.DataIndex, tagField.DataIndex),
                            string.Format("'" + Guid.NewGuid().ToString() + "','{0}','{1}'", _id, item), null);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("编辑出错！" + ex.Message, string.Format("拼接语句如下：" + " update `{0}` set {1} where `{2}`= '{3}'", form.TableName, uptsql, primaryKey, _id));
            }
            if (result)
            {
                return true;
            }
            else return false;
        }

        #endregion

        /// <summary>
        /// 删除自定义表单的数据
        /// </summary>
        /// <param name="input">至少包含【_formid】及【_dataid】两个参数</param>
        /// <returns></returns>
        public bool BatchDelete4(OperateInput4 input)
        {
            Form form = null;
            string formId = input.FormId;
            List<string> deleteIds = input.DataIds;

            form = _formRepo.Get(formId);
            if (form != null && (form.TypeId.ToLower() == FormType.f3 || form.TypeId.ToLower() == FormType.f4))
                throw new UserFriendlyException(string.Format("当前表单类型不支持此操作，请检查此表单设计功能！"));

            if (deleteIds.Count == 0)
            {
                throw new UserFriendlyException("数据主键为空，未删除任何数据！");
            }
            // !!!临时关闭编辑、删除操作权限判断，后期要根据是否分配操作权限来判断，虽然前端做了判断，但不安全
            // if (!_formAuthManager.IsFormManager(formId))
            //     throw new UserFriendlyException("非管理员无法进行批量删除操作");

            if (!_formRepo.IsTableExist(form.TableName, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("数据删除失败，表【{0}】不存在！", form.TableName));
            }

            var primaryKey = string.IsNullOrEmpty(form.PrimaryKey) ? "_id" : form.PrimaryKey;

            if (!_formRepo.IsColumnExist(form.TableName, primaryKey, form.ConnectionId))
            {
                throw new UserFriendlyException(string.Format("数据删除失败，表【{0}】中不存在主键列名【{1}】！", form.TableName, primaryKey));
            }
            string strIdList = Utilities.Tools.listToSqlString(deleteIds, ",");

            bool result = false;
            try
            {
                result = _formRepo.DeleteRow(form.TableName, primaryKey, strIdList, form.ConnectionId);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("删除语句出错,详细请查看AIOLog日志！" + ex.Message);
                //throw new UserFriendlyException("删除语句出错,详细请查看AIOLog日志！", string.Format("拼接语句如下：" + " delete {0} where {1} in ({2})", form.TableName, primaryKay, strIdList));
            }
            if (result)
            {
                return true;
            }
            else return false;
        }

    }
    /// <summary>
    /// 主数据插入、更新的传输对象
    /// </summary>
    public class DataDto
    {
        /// <summary>
        /// 执行的sql
        /// </summary>
        /// <value></value>
        public string Sql { get; set; }
        public FormDto Form { get; set; }
        /// <summary>
        /// 主键列
        /// </summary>
        /// <value></value>
        public string PrimaryKey { get; set; }
        /// <summary>
        /// 主键值
        /// </summary>
        /// <value></value>
        public string PrimaryValue { get; set; }
        /// <summary>
        /// 批量执行的sql
        /// </summary>
        /// <typeparam name="SubListDto"></typeparam>
        /// <returns></returns>
        public List<string> SqlList = new List<string>();

        /// <summary>
        /// 关联明细数据
        /// </summary>
        /// <typeparam name="SubListDto"></typeparam>
        /// <returns></returns>
        public List<SubListDto> Sublist = new List<SubListDto>();
        /// <summary>
        /// 关联标签数据
        /// </summary>
        /// <typeparam name="TagsDto"></typeparam>
        /// <returns></returns>
        public List<TagsDto> TagsList = new List<TagsDto>();
    }

    public class SubListDto
    {
        public string SubFormId { get; set; }
        public JArray SubDatas { get; set; }
        /// <summary>
        /// 与主表关联的外键字段编号
        /// </summary>
        /// <value></value>
        public string RelaFieldId { get; set; }
    }

    /// <summary>
    /// 记录数据标签关联表的数据，用于新增和修改
    /// </summary>
    public class TagsDto
    {
        public string TagFormId { get; set; }
        public List<string> TagIds { get; set; }
        /// <summary>
        /// 与主表数据关联的外键字段编号
        /// </summary>
        /// <value></value>
        public string DataFieldId { get; set; }
        /// <summary>
        /// 与标签表关联的外键字段编号
        /// </summary>
        public string TagFieldId { get; set; }
    }

    public class FieldRulePart
    {
        public PartType PartType { get; set; }  //配置类型
        public string PartValue { get; set; }    //配置的值
        public string FieldId { get; set; }      //字段ID
        public int OrderNo { get; set; }        //执行序号
    }

    /// <summary>
    /// 配置的类型
    /// </summary>
    public enum PartType
    {
        /// <summary>
        /// 固定值
        /// </summary>
        dv,   //固定值
        /// <summary>
        /// 时间，支持yyyyMMdd,yyMMdd
        /// </summary>
        dt,   //时间，支持yyyyMMdd,yyMMdd
        /// <summary>
        /// 字段
        /// </summary>
        ff,   //字段
        /// <summary>
        /// 序号
        /// </summary>
        serNo //序号
    }
}
