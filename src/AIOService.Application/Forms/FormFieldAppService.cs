using System;
using System.Collections.Generic;
using System.Text;
using Abp.Application.Services.Dto;
using AIOService.Forms.Dto;
using Abp.Domain.Repositories;
using AIOService.Entities;
using System.Linq;
using Abp.UI;
using AIOService.IRepositories;
using AIOService.Utilities;
using AIOService.Dto;
using AIOService.Base;
using Abp.Authorization;

namespace AIOService.Forms
{
    // [AbpAuthorize]
    public class FormFieldAppService : AIOServiceAppServiceBase, IFormFieldAppService
    {
        IRepository<FormField, string> _formFieldRepo;
        IFormVisibilityAppService _formVisibilityAppService;
        IFormRepository _formRepo;
        IFormVisibilityRepository _formVisibilityRepository;
        IFormFieldRepository _formFieldRepository;
        IFormUserRoleRepository _teamUsers;
        IRepository<Entities.FormForeignKey, string> _formForeignRepo;
        public FormFieldAppService(
            IRepository<FormField, string> formFieldRepo,
            IFormRepository formRepo,
            IFormVisibilityAppService formVisibilityApp,
            IFormVisibilityRepository formVisibilityRepository,
            IFormFieldRepository formFieldRepository,
            IFormUserRoleRepository teamUsers,
            IRepository<Entities.FormForeignKey, string> formForeignRepo
            )
        {
            _formFieldRepo = formFieldRepo;
            _formRepo = formRepo;
            _formVisibilityAppService = formVisibilityApp;
            _formVisibilityRepository = formVisibilityRepository;
            _formFieldRepository = formFieldRepository;
            _teamUsers = teamUsers;
            _formForeignRepo = formForeignRepo;
        }
        /*
         * type:固定值、时间、字段、序号
         * JSON:[
{
type:time,         //类型，（日期格式）
value:yyyyMMdd     //值
OrderNo:1            //序号
},
{
type:gd,           
value:22
OrderNo:2
},
{
type:f,
value:22
OrderNo:2
}
]
         */
        public FormFieldDto Create(FormFieldDto input)
        {
            try
            {
                var tableDetail = _formRepo.Get(input.FormId);
                string strTableName = tableDetail.TableName;
                input.Name = string.IsNullOrEmpty(input.Name) ? "未命名" : input.Name;
                input.Width = "100%";
                //RandomOperate randomOperate = new RandomOperate();
                //input.DataIndex = string.IsNullOrEmpty(input.DataIndex) ? EcanConvertToCh.ConvertCh(input.Name) : input.DataIndex;
                input.DataIndex = string.IsNullOrEmpty(input.DataIndex) ? EcanConvertToCh.GetCodstring(input.Name) : input.DataIndex;
                //自定义表
                if (tableDetail.TypeId.ToString().ToLower() == FormType.f0 && !string.IsNullOrEmpty(input.DataIndex))
                {
                    input.DataIndex = input.DataIndex.Replace(" ", "");
                    input.DataIndex = input.DataIndex.Replace("[", "").Replace("]", "").Replace("'", "").Replace("\"", "");
                }
                switch (tableDetail.TypeId.ToLower())
                {
                    case FormType.f0:
                        //if ((input.RelaType ?? "").Trim() != "2")   //关联展示，数据库不添加字段
                        if (input.IsColumn)   //关联展示，数据库不添加字段
                        {
                            if (!_formRepo.IsColumnExist(strTableName, input.DataIndex, tableDetail.ConnectionId))
                            {
                                if (!_formRepo.AddColumn(strTableName, input.DataIndex, input.DataLength, input.SqlType, input.Type, AbpSession.TenantId, tableDetail.ConnectionId))
                                {
                                    throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败！", strTableName, input.Name, input.DataIndex));
                                }
                            }//else throw new UserFriendlyException(string.Format("此字段【{0}】已存在！", input.DataIndex));
                        }
                        break;
                }
                input.Id = Guid.NewGuid().ToString();
                if (input.Type.ToLower() == "num" && string.IsNullOrEmpty(input.DefaultValue))
                {
                    input.DefaultValue = "0";
                }
                else if (input.Type.ToLower() == "num" && !string.IsNullOrEmpty(input.DefaultValue))
                {
                    if (!RegexHelper.IsMatch(input.DefaultValue, " /^[0-9]+([.]{1}[0-9]+){0,1}$/"))
                    {
                        throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败,默认值错误！", strTableName, input.Name, input.DataIndex));
                    }
                }
                else if ((input.Type.ToLower() == "time" || input.Type.ToLower() == "date") && !string.IsNullOrEmpty(input.DefaultValue))
                {
                    DateTime dt;
                    DateTime.TryParse(input.DefaultValue, out dt);
                    if (dt == null) throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败,默认值错误！", strTableName, input.Name, input.DataIndex));
                }
                // 绑定控件实际类型
                input.DataType = GetFiledDataType(input);
                var ret = _formFieldRepo.Insert(ObjectMapper.Map<FormField>(input));

                return ObjectMapper.Map<FormFieldDto>(ret);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }
        }

        /// <summary>
        /// 批量添加列
        /// </summary>
        /// <param name="inputs"></param>
        /// <returns></returns>
        public List<FormFieldDto> BatchCreate(List<FormFieldDto> inputs)
        {
            List<FormFieldDto> added = new List<FormFieldDto>();
            foreach (var item in inputs)
            {
                added.Add(Create(item));
            }
            return added;
        }
        /// <summary>
        ///   递归通过dto  获得该控件的类型
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns>System.Int32.</returns>
        public int GetFiledDataType(FormFieldDto input)
        {
            int result = 1;
            switch (input.Type.ToLower())
            {
                case "txt":
                case "txtarea":
                case "richtext": result = 10; break;
                case "score":
                case "num": result = 20; break;
                case "time": result = 30; break;
                case "date": result = 31; break;
                case "select":
                case "qryselect":
                case "singleselect":
                case "multiselect":
                case "showrelay":
                    var realFiledinfo = _formFieldRepository.FirstOrDefault(x => x.FormId == input.RelaFormId && x.Id == input.RelaNameFieldIds);
                    if (realFiledinfo == null)
                    {
                        result = 10; break;
                    }
                    result = GetFiledDataType(ObjectMapper.Map<FormFieldDto>(realFiledinfo));
                    break;
                default: result = 10; break;
            }
            return result;
        }


        // public void Create2(string tableName, AIOService.Core.Dto.FormFields input)
        // {
        //     try
        //     {
        //         if ((input.RelaType ?? "").Trim() != "2")   //关联展示，数据库不添加字段
        //         {
        //             if (!_formRepo.IsColumnExist(tableName, input.DataIndex, AbpSession.TenantId))
        //             {
        //                 if (!_formRepo.AddColumn(tableName, input.DataIndex, input.DataLength, input.Type, AbpSession.TenantId))
        //                 {
        //                     throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败！", tableName, input.Name, input.DataIndex));
        //                 }
        //             }//else throw new UserFriendlyException(string.Format("此字段【{0}】已存在！", input.DataIndex));
        //         }
        //         if (input.Type.ToLower() == "num" && string.IsNullOrEmpty(input.DefaultValue))
        //         {
        //             input.DefaultValue = "0";
        //         }
        //         else if (input.Type.ToLower() == "num" && !string.IsNullOrEmpty(input.DefaultValue))
        //         {
        //             if (!RegexHelper.IsMatch(input.DefaultValue, " /^[0-9]+([.]{1}[0-9]+){0,1}$/"))
        //             {
        //                 throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败,默认值错误！", tableName, input.Name, input.DataIndex));
        //             }
        //         }
        //         else if ((input.Type.ToLower() == "time" || input.Type.ToLower() == "date") && !string.IsNullOrEmpty(input.DefaultValue))
        //         {
        //             DateTime dt;
        //             DateTime.TryParse(input.DefaultValue, out dt);
        //             if (dt == null) throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败,默认值错误！", tableName, input.Name, input.DataIndex));
        //         }
        //         //var ret = _formFieldRepo.Insert(ObjectMapper.Map<FormField>(input));

        //     }
        //     catch (Exception ex)
        //     {
        //         throw new UserFriendlyException(ex.Message);
        //     }
        // }

        public void Delete(EntityDto<string> input)
        {
            var ffkey = _formForeignRepo.FirstOrDefault(i => i.ForeignKey.Contains(input.Id) || i.FieldId.Contains(input.Id));
            if (ffkey != null) throw new UserFriendlyException(string.Format("存在字段之间手动关联业务，请先删除！"));
            _formFieldRepo.Delete(input.Id);
        }

        public FormFieldDto Get(EntityDto<string> input)
        {
            //if(input==)

            if (input == null || input.Id == "undefined" || string.IsNullOrEmpty(input.Id))
            {
                return new FormFieldDto();
            }
            var ret = _formFieldRepo.Get(input.Id);
            //ret.DataIndex = ret.DataIndex.ToLower();
            return ObjectMapper.Map<FormFieldDto>(ret);
        }
        public List<FormFieldDto> QryAll(FormFieldsTableDto input)
        {
            var UserId = (AbpSession.UserId ?? 0).ToString();
            var list = _formFieldRepo.GetAllList(i => i.FormId == input.FormId).AsEnumerable();
            if (!input.HideClm)  //true:获取所有列  false:除去隐藏列
            {
                //Authorization.Users.UserManager.UserTeams = _teamUsers.GetTeamUserByTeamIds(AbpSession.TenantId, (AbpSession.UserId ?? 0));
                input.VisibilityId = input.VisibilityId == null ? new List<long>() : input.VisibilityId;
                List<FormVisibilityDetail> formVisibilityDetails = _formVisibilityRepository.QryVisFields(input.FormId, input.VisibilityId, AbpSession.UserId.Value, CurUserRoleIds);
                if (formVisibilityDetails != null && formVisibilityDetails.Count() > 0)
                {
                    list = list.Where(i => !formVisibilityDetails.Any(f => f.FieldId == i.Id));
                }
            }
            //list = list.Where(i => i.FormId == input.FormId).OrderBy(i => i.Row).ThenBy(i => i.OrderNo);
            list = list.Where(i => i.FormId == input.FormId).OrderBy(i => i.Y).ThenBy(i => i.X);
            var dtoList = ObjectMapper.Map<List<FormFieldDto>>(list.ToList());
            foreach (var item in dtoList)
            {
                item.DataIndex = item.DataIndex.ToLower();
            }
            return dtoList;
        }

        public FormFieldDto Update(FormFieldDto input)
        {
            try
            {
                var formFieldIsEx = _formFieldRepo.FirstOrDefault(i => i.DataIndex == input.DataIndex && !i.IsDeleted && i.FormId == input.FormId && i.Id != input.Id);
                if (formFieldIsEx != null) throw new UserFriendlyException(string.Format("此字段【{0}】已存在！", input.DataIndex));
                FormField formField = _formFieldRepo.FirstOrDefault(input.Id);
                var form = _formRepo.FirstOrDefault(i => i.Id == input.FormId);
                if (form == null) throw new UserFriendlyException(string.Format("当前表单已不存在！"));
                string strTableName = form.TableName;

                input.DataIndex = string.IsNullOrEmpty(input.DataIndex) ? EcanConvertToCh.GetCodstring(input.Name) : input.DataIndex;
                switch (form.TypeId.ToLower())
                {
                    case FormType.f0:
                        if (input.IsColumn)
                            if ((input.RelaType ?? "").Trim() != "2")
                            {
                                if (!_formRepo.IsColumnExist(strTableName, input.DataIndex, form.ConnectionId))
                                {
                                    if (!string.IsNullOrEmpty(formField.DataIndex) && _formRepo.IsColumnExist(strTableName, formField.DataIndex, form.ConnectionId))
                                    {
                                        //if (_formRepo.Get(input.FormId).TypeId.ToLower() != FormType.f1)
                                        //{
                                        _formRepo.ReNameColumn(strTableName, formField.DataIndex, input.DataIndex, form.ConnectionId);
                                        //}
                                        //else
                                        //{
                                        //    throw new UserFriendlyException(string.Format("表【{0}】中映射【{1}】列【{2}】字段失败！", strTableName, input.Name, input.DataIndex));
                                        //}
                                    }
                                    else
                                    {
                                        if (!string.IsNullOrEmpty(input.DataIndex))
                                        {
                                            input.DataIndex = input.DataIndex.Replace(" ", "");
                                            input.DataIndex = input.DataIndex.Replace("[", "").Replace("]", "").Replace("'", "").Replace("\"", "");
                                        }
                                        if (!_formRepo.AddColumn(strTableName, input.DataIndex, input.DataLength, input.SqlType, input.Type, AbpSession.TenantId, form.ConnectionId))
                                            throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败！", strTableName, input.Name, input.DataIndex));
                                    }
                                }
                            }
                        break;
                }
                if (input.Type.ToLower() == "num" && string.IsNullOrEmpty(input.DefaultValue))
                {
                    input.DefaultValue = "0";
                }

                // 绑定控件实际类型
                input.DataType = GetFiledDataType(input);
                formField = _formFieldRepo.Update(input.Id, i =>
                {
                    i.DataIndex = input.DataIndex;
                    i.DefaultValue = input.DefaultValue;
                    i.Tip = input.Tip;
                    i.Name = input.Name;
                    i.RelaNameFieldIds = input.RelaNameFieldIds;
                    i.WhereSql = input.WhereSql;
                    i.LayoutGroupName = input.LayoutGroupName;
                    i.Mapping = input.Mapping;
                    // 级联查询条件
                    i.RelaFilters = input.RelaFilters;
                    i.RelaFormId = input.RelaFormId;
                    i.Required = input.Required;
                    i.IsColumn = input.IsColumn;
                    i.RelaType = input.RelaType;
                    i.Type = input.Type;
                    i.OrderNo = input.OrderNo;
                    i.Row = input.Row;
                    i.Width = input.Width;
                    i.isUnique = input.isUnique;
                    i.IsReadOnly = input.IsReadOnly;
                    i.RelaKeys = input.RelaKeys;
                    i.Formatter = input.Formatter;
                    i.RegExp = input.RegExp;
                    i.RegExpErrorMsg = input.RegExpErrorMsg;
                    // 控件的实际类型
                    i.DataType = input.DataType;
                });

                return ObjectMapper.Map<FormFieldDto>(formField);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.Message);
            }
        }

        public void UpdateLayout(List<FormFieldLayoutDto> fields)
        {
            foreach (var item in fields)
            {
                _formFieldRepo.Update(item.Id, i => { i.H = item.H; i.W = item.W; i.X = item.X; i.Y = item.Y; });
            }
        }
        /// <summary>
        /// 获取表单的sql查询语句
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string GetQuerySql(QueryFormDataInput input)
        {
            string sql = _formFieldRepository.GetFormData(input.FormId, input.InputStr);
            if (string.IsNullOrEmpty(sql)) throw new UserFriendlyException("生成查询sql异常");
            else return sql;
        }
        /// <summary>
        /// 通过指定Id获取表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public FormFieldDto GetFormFieldById(EntityDto<string> input)
        {
            var item = _formFieldRepo.Get(input.Id);
            //item.DataIndex = item.DataIndex.ToLower();
            return ObjectMapper.Map<FormFieldDto>(item);
        }
        /// <summary>
        /// 通过指定FormId获取表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultDto<FormFieldDto> GetFormFieldByFormId(QueryFormDataInput input)
        {
            var list = _formFieldRepo.GetAll();
            if (!string.IsNullOrWhiteSpace(input.FormId))
            {
                list = list.Where(i => i.FormId == input.FormId);
            }
            list = list.Where(i => i.FormId == input.FormId).OrderBy(i => i.Row).ThenBy(i => i.OrderNo);
            var dtoList = ObjectMapper.Map<List<FormFieldDto>>(list.ToList());
            foreach (var item in dtoList)
            {
                item.DataIndex = item.DataIndex.ToLower();
            }
            return new PagedResultDto<FormFieldDto>(list.Count(), dtoList);
        }

        /// <summary>
        /// 通过给定条件获取FormField表单字段分页列表信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultDto<FormFieldDto> GetPagedFormField(QueryInput input)
        {
            throw new NotImplementedException("方法未实现");
        }


        /// <summary>
        /// 添加或更新FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void CreatOrUpdateFormField(CreatOrUpdateFormFieldInput input)
        {
            input = CheckFormFieldInput(input);

            if (!string.IsNullOrEmpty(input.FormField.Id))
                UpdateFormField(input);
            else
                CreateFormField(input);
        }

        /// <summary>
        /// 添加FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        protected void CreateFormField(CreatOrUpdateFormFieldInput input)
        {
            var _form = _formRepo.Get(input.FormField.FormId);
            string strTableName = _form.TableName;
            if (!_formRepo.IsColumnExist(strTableName, input.FormField.DataIndex, _form.ConnectionId))
            {
                if (_form.TypeId.ToLower() == "f1")
                {
                    throw new UserFriendlyException("表单字段添加失败,映射字段不存在!");
                }
                else if (!_formRepo.AddColumn(strTableName, input.FormField.DataIndex, input.FormField.DataLength, input.FormField.SqlType, input.FormField.Type, AbpSession.TenantId, _form.ConnectionId))
                {
                    throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败！", strTableName, input.FormField.Name, input.FormField.DataIndex));
                }
            }
            _formFieldRepo.Insert(ObjectMapper.Map<FormField>(input));
        }

        /// <summary>
        /// 编辑FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        protected void UpdateFormField(CreatOrUpdateFormFieldInput input)
        {
            FormField formField = _formFieldRepo.FirstOrDefault(input.FormField.Id);
            if (formField == null)
                throw new UserFriendlyException("表单中不存在" + input.FormField.Id + "列");

            var _form = _formRepo.Get(input.FormField.FormId);
            string strTableName = _form.TableName;

            if (!_formRepo.IsColumnExist(strTableName, input.FormField.DataIndex, _form.ConnectionId))
            {
                if (_form.TypeId.ToLower() == "f1")
                {
                    throw new UserFriendlyException("表单字段更新失败,映射字段不存在!");
                }
                if (_formRepo.IsColumnExist(strTableName, formField.DataIndex, _form.ConnectionId))
                {
                    // _formRepo.ReNameColumn(strTableName, formField.DataIndex, input.FormField.DataIndex, AbpSession.TenantId);
                }
                else if (!_formRepo.AddColumn(strTableName, input.FormField.DataIndex, input.FormField.DataLength, input.FormField.SqlType, input.FormField.Type, AbpSession.TenantId, _form.ConnectionId))
                {
                    throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败！", strTableName, input.FormField.Name, input.FormField.DataIndex));
                }
            }
            _formFieldRepo.Update(ObjectMapper.Map<FormField>(input));
        }

        private CreatOrUpdateFormFieldInput CheckFormFieldInput(CreatOrUpdateFormFieldInput input)
        {
            if (string.IsNullOrEmpty(input.FormField.FormId))
            {
                throw new UserFriendlyException("操作失败,缺少必要参数表单编号FormId!");
            }
            if (input.FormField.Width == null)
            {
                input.FormField.Width = "100%";
            }

            input.FormField.Name = string.IsNullOrEmpty(input.FormField.Name) ? "未命名" : input.FormField.Name;

            RandomOperate randomOperate = new RandomOperate();
            input.FormField.DataIndex = string.IsNullOrEmpty(input.FormField.DataIndex) ? EcanConvertToCh.GetCodstring(input.FormField.Name) + randomOperate.GenerateCheckCodeNum(3) : input.FormField.DataIndex;
            return input;
        }

        /// <summary>
        /// 删除FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void DeleteFormField(EntityDto<string> input)
        {
            _formFieldRepo.Delete(input.Id);
        }
        /// <summary>
        /// 批量删除FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void BatchDeleteFormField(List<string> input)
        {
            _formFieldRepo.Delete(s => input.Contains(s.Id));
        }
        /// <summary>
        /// 批量软删除FormField表单字段信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void BatchDeleteFormFieldsBySoft(List<string> input)
        {
            var formFieldList = _formFieldRepo.GetAllList(s => input.Contains(s.Id));

            foreach (var item in formFieldList)
            {
                //item.IsDeleted = true;
                _formFieldRepo.Update(item);
            }
        }
    }
    /// <summary>
    /// 数据源关联类型
    /// </summary>
    public class RelaType
    {
        /// <summary>
        /// 追踪
        /// </summary>
        public const string 追踪 = "Track";
        /// <summary>
        /// 溯源
        /// </summary>
        public const string 溯源 = "Traceability";
        /// <summary>
        /// 精准查询
        /// </summary>
        public const string 精准查询 = "AccurateQuery";
        /// <summary>
        /// 模糊查询
        /// </summary>
        public const string 模糊查询 = "FuzzyQuery";
    }

    /// <summary>
    /// 数据查询类型
    /// </summary>
    [Obsolete("使用FilterTypes代替")]
    public class QryType
    {
        /// <summary>
        /// 条件查询
        /// </summary>
        public const string 根据参数查询 = "QryByQarameter";

        /// <summary>
        /// 根据_id查询
        /// </summary>
        public const string 根据_id查询 = "QryBy_id";

        /// <summary>
        /// 根据FormId查询
        /// </summary>
        public const string 根据FormId查询 = "QryByFormId";
    }
}
