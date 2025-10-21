using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.UI;
using AIOService.Base;
using AIOService.Core.FormEngine;
using AIOService.DataQuery;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.Forms.Dto;
using AIOService.IRepositories;
using AIOService.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIOService.Forms
{
    /// <summary>
    /// 表单相关管理服务
    /// </summary>
    [AbpAuthorize]
    public class FormAppService : AIOServiceAppServiceBase, IFormAppService
    {
        IFormRepository _formRepo;

        IFormFieldAppService _formFieldApp;
        IRepository<FormField, string> _formFieldRepo;
        IRepository<Form, string> _form;
        IFormUserRoleRepository _userRoleRepo;
        IRepository<FormForeignKey, string> _FFKeysRepo;
        private readonly IRepository<AIOLog> _aioLogRepo;
        DataFilterAppService _dataFilterAppService;
        FormMgr _formBuilder;
        public FormAppService(IFormRepository formRepo,
            IRepository<FormField, string> formFieldRepo,
            IFormDataRepository formDataRepo,
            IFormFieldAppService formFieldAppService,
            IRepository<Form, string> form, IRepository<UserRole, long> teamUsersRepository,
            IFormUserRoleRepository teamUsers,
            FormViewAppService formAppService,
            IRepository<FormForeignKey, string> FFKeysRepo,
            IFormFieldRepository ffRepo,
            ICategoryRepository categoryRepository,
            IFormDataRepository formDataRepository,
            IRepository<FormUserRole, long> formUserRoleRepo,
            IRepository<AIOLog> aioLogRepo,
            DataFilterAppService dataFilterAppService,
            FormMgr formBuilder
            )
        {
            _formRepo = formRepo;
            _formFieldRepo = formFieldRepo;
            _formFieldApp = formFieldAppService;
            _form = form;
            _userRoleRepo = teamUsers;
            _FFKeysRepo = FFKeysRepo;
            _aioLogRepo = aioLogRepo;
            _dataFilterAppService = dataFilterAppService;
            _formBuilder = formBuilder;
        }

        /// <summary>
        /// 创建表单，会自动创建物理表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [UnitOfWork(IsDisabled = true)]
        public FormDto Create(FormDto input)
        {
            if (string.IsNullOrEmpty(input.ManagementUsers))
                input.ManagementUsers = (AbpSession.UserId ?? 0).ToString();
            if (!string.IsNullOrEmpty(input.ManagementUsers) && !input.ManagementUsers.Split(',').Contains((AbpSession.UserId ?? 0).ToString()))
                input.ManagementUsers += "," + (AbpSession.UserId ?? 0).ToString();
            if (string.IsNullOrEmpty(input.VisibleUsers))
                input.VisibleUsers = (AbpSession.UserId ?? 0).ToString();
            if (!string.IsNullOrEmpty(input.VisibleUsers) && !input.VisibleUsers.Split(',').Contains((AbpSession.UserId ?? 0).ToString()))
                input.VisibleUsers += "," + (AbpSession.UserId ?? 0).ToString();
            input.TenantId = AbpSession.TenantId;
            input.ConnectionId = input.ConnectionId;
            switch (input.TypeId.ToLower())
            {
                case FormType.f0:  //自定义
                    input.PrimaryKey = string.IsNullOrEmpty(input.PrimaryKey) ? "_id" : input.PrimaryKey;
                    input.TableName = input.TableName ?? "";
                    input.TableName = input.TableName.Trim();
                    input.TableName = input.TableName.Replace(" ", "").Replace("[", "").Replace("]", "").Replace("'", "").Replace("\"", "");   //去除空格
                    if (string.IsNullOrEmpty(input.TableName))
                    {
                        input.TableName = !string.IsNullOrEmpty(input.TableName) ? input.TableName : EcanConvertToCh.GetCodstring(input.Name).Replace("?", "");
                        RandomOperate randomOperate = new RandomOperate();
                        input.TableName = "Def_" + AbpSession.TenantId + "_" + input.TableName + "_" + randomOperate.GenerateCheckCodeNum(4);
                    }
                    else
                    {
                        if (_formRepo.IsTableExist("[" + input.TableName + "]", input.ConnectionId))
                        {
                            throw new UserFriendlyException(string.Format("此表名【{0}】,数据库已存在，请重新定义！", input.TableName));
                        }
                    }
                    break;
                case FormType.f1:   //映射表
                    if (string.IsNullOrEmpty(input.TableName))
                    {
                        throw new UserFriendlyException(string.Format("表单【{0}】,请输入映射表名！", input.Name));
                    }
                    break;
                case FormType.f2:   //系统表
                    break;
                case FormType.f3:   //网页连接
                    if (string.IsNullOrEmpty(input.TableName))
                    {
                        throw new UserFriendlyException(string.Format("表单【{0}】,请网页链接！", input.Name));
                    }
                    break;
                case FormType.f4:   //存储过程
                    if (string.IsNullOrEmpty(input.TableName))
                    {
                        throw new UserFriendlyException(string.Format("表单【{0}】,请定义查询存储过程名称！", input.Name));
                    }
                    break;
            }
            Form ret = null;
            try
            {
                input.Id = string.IsNullOrEmpty(input.Id) ? Guid.NewGuid().ToString() : input.Id.ToLower();
                var _form = ObjectMapper.Map<Form>(input);
                ret = _formRepo.Insert(_form);
                _userRoleRepo.Insert(new FormUserRole() { FormId = input.Id, UserId = CurUserId, Type = 1 });
                if (input.TypeId.ToLower() == FormType.f4)   //创建存储过程
                {
                    if (!_formRepo.IsTableExist(input.TableName.Trim(), input.ConnectionId)) //N
                    {
                        _formRepo.CreateForms(input.TableName.Trim(), _form.ConnectionId);
                    }
                }
                else
                {
                    if (input.TypeId.ToLower() == FormType.f0)//只有自定义表在创建时新建表和字段
                    {
                        if (!_formRepo.IsTableExist(input.TableName, input.ConnectionId) && !_formRepo.CreateEmptyTableWithPrimaryKey(input.TableName, input.PrimaryKey, AbpSession.TenantId, input.ConnectionId))
                        {
                            throw new UserFriendlyException(string.Format("表单【{0}】在向数据库添加表【{1}】创建失败！", input.Name, input.TableName));
                        }
                        // if (input.TypeId.ToLower() != "f0")   //映射表添加默认字段
                        // {
                        //     _formRepo.CreateMappingTableClm(input.TableName);
                        // }
                        foreach (var item in input.Fields)
                        {
                            item.FormId = ret.Id;
                            item.Id = Guid.NewGuid().ToString();
                            // var field = ObjectMapper.Map<FormFieldDto>(item);
                            _formFieldApp.Create(item);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.ToString());
            }
            return ObjectMapper.Map<FormDto>(ret);
        }

        /// <summary>
        /// 删除表单
        /// </summary>
        /// <param name="input"></param>
        public void Delete(EntityDto<string> input)
        {
            if (_formRepo.FormRelaTable(input.Id))
            {
                throw new UserFriendlyException(string.Format("已被其他表单所关联，不允许删除，请检查！"));
            }
            var ffkey = _FFKeysRepo.FirstOrDefault(i => i.ForeignFormId.Contains(input.Id) || i.FormId.Contains(input.Id));
            if (ffkey != null) throw new UserFriendlyException(string.Format("存在表之间手动关联业务，请先删除！"));
            _formRepo.Delete(input.Id);
        }

        /// <summary>
        /// 通过指定Id获取Form表单信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public FormDto Get(EntityDto<string> input)
        {
            var form = _form.FirstOrDefault(i => i.Id == input.Id);
            if (form == null)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.查询的数据不存在, string.Format("表单{0}不存在", input.Id));
            }
            var dto = ObjectMapper.Map<FormDto>(form);
            var fields = _formFieldApp.QryAll(new FormFieldsTableDto() { FormId = input.Id });
            if (fields != null)
            {
                dto.Fields = fields;
            }
            return dto;
        }


        /// <summary>
        /// 通过指定Id获取Form表单信息，会筛选不可见的列
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public FormDto FindForm(QryFormDataInput input)
        {
            var form = _formRepo.FirstOrDefault(i => i.Id == input.FormId);
            if (form == null)
            {
                throw new UserFriendlyException((int)CoreHttpStatusCode.查询的数据不存在, string.Format("表单{0}不存在", input.FormId));
            }
            var dto = ObjectMapper.Map<FormDto>(form);
            var fields = _formFieldApp.QryAll(new FormFieldsTableDto() { FormId = input.FormId, VisibilityId = input.VisIds });
            if (input.ColumnList != null && input.ColumnList.Count > 0)
                dto.Fields = fields.Where(g => !input.ColumnList.Any(i => i.Id == g.Id && i.QryType == FilterTypes.HideColumn)).ToList();
            else dto.Fields = fields;
            return dto;
        }
        /// <summary>
        /// 可见范围  IQueryable
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultDto<FormDto> GetAll(QueryInput input)
        {
            //更改后为当前登录用户所在的用户组信息，用户组格式为1,2,3,12,15
            //(string.IsNullOrEmpty(i.VisibleUsers) && i.VisibleUsers.Split(',').Contains(AbpSession.UserId.ToString()))
            var UserId = AbpSession.UserId.Value;
            var roleIds = CurUserRoleIds;
            //检索当前用户拥有的表单，可见，管理组条件未加
            //var q = _formUserRoleRepo.GetAllIncluding(i => i.FormEntity, i => i.FormEntity.CategoryEntity).Where(i => i.FormEntity != null && (i.UserId.Value == UserId || roleIds.Contains(i.RoleId ?? 0))).ToList();
            // var q = _userRoleRepo.GetAllIncluding(i => i.FormEntity, i => i.FormEntity.CategoryEntity).Where(i => (i.UserId.Value == UserId || roleIds.Contains(i.RoleId.Value))).ToList();
            var authedFormIds = _userRoleRepo.GetAll().Where(i => (i.UserId.Value == UserId || roleIds.Contains(i.RoleId.Value))).Select(i => i.FormId).ToList();
            var formQry = _form.GetAllIncluding(i => i.CategoryEntity).Where(i => authedFormIds.Contains(i.Id));
            if (!string.IsNullOrEmpty(input.CategoryId))
            {
                formQry = formQry.Where(i => i.CategoryId == input.CategoryId);
                // q = q.Where(i => i.FormEntity?.CategoryId == input.CategoryId).ToList();
            }
            var list = formQry.OrderBy(i => i.CategoryEntity.OrderNo).ThenBy(i => i.OrderNo).ToList();
            // var list = q.Where(i => i.FormEntity != null).Select(i => i.FormEntity).OrderBy(i => i.CategoryEntity.OrderNo).ThenBy(x => x.OrderNo).Distinct().ToList();
            return new PagedResultDto<FormDto>(list.Count(), ObjectMapper.Map<List<FormDto>>(list));
        }

        public PagedResultDto<FormDto> QryAuthorizedFormToManagerData(QueryInput input)
        {
            string[] types = new string[] { "F0", "F1" };
            if (!AbpSession.TenantId.HasValue)//如果为null，宿主登入，不进行权限判断
            {
                var alllist = _form.GetAllIncluding(i => i.CategoryEntity).Where(i => i.Name.Contains(input.InputStr)).ToList();
                return new PagedResultDto<FormDto>(alllist.Count, ObjectMapper.Map<List<FormDto>>(alllist));
            }
            var q = _userRoleRepo.GetAllIncluding(i => i.FormEntity, i => i.FormEntity.CategoryEntity).ToList()
                                        .Where(i => i.FormEntity != null && types.Contains(i.FormEntity.TypeId) && (i.UserId == CurUserId || CurUserRoleIds.Contains(i.RoleId ?? 0)) && i.Type == 1);//管理员可见
            if (!string.IsNullOrEmpty(input.CategoryId))
            {
                q = q.Where(i => (i.FormEntity.CategoryId == input.CategoryId));
            }
            if (!string.IsNullOrEmpty(input.InputStr))
            {
                q = q.Where(i => (i.FormEntity.Name.Contains(input.InputStr)));
            }

            var list = q.ToList().Select(i => i.FormEntity).OrderBy(i => i.CategoryEntity.OrderNo).ThenBy(x => x.OrderNo).ToList();

            return new PagedResultDto<FormDto>(list.Count, ObjectMapper.Map<List<FormDto>>(list));
        }
        /// <summary>
        /// 查询所有已授权的表单，管理员可获取所有，并根据分类、表单的orderno先后排序
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// PagedResultDto<FormDto>
        public PagedResultDto<FormDto> QryAuthorizedForms(QueryInput input)
        {
            if (!AbpSession.TenantId.HasValue)//如果为null，宿主登入，不进行权限判断
            {
                var alllist = _form.GetAllIncluding(i => i.CategoryEntity).Where(i => i.Name.Contains(input.InputStr)).ToList();
                return new PagedResultDto<FormDto>(alllist.Count, ObjectMapper.Map<List<FormDto>>(alllist));
            }
            var q = _userRoleRepo.GetAllIncluding(i => i.FormEntity, i => i.FormEntity.CategoryEntity)
                                        .Where(i => i.Type == 1 && (i.UserId == CurUserId || CurUserRoleIds.Contains(i.RoleId ?? 0)) && i.FormEntity != null);//管理员可见

            if (!string.IsNullOrEmpty(input.CategoryId))
            {
                q = q.Where(i => (i.FormEntity.CategoryId == input.CategoryId));
            }
            if (!string.IsNullOrEmpty(input.InputStr))
            {
                q = q.Where(i => (i.FormEntity.Name.Contains(input.InputStr)));
            }

            var list = q.ToList().Select(i => i.FormEntity).OrderBy(i => i?.CategoryEntity?.OrderNo).ThenBy(x => x?.OrderNo).ToList();

            return new PagedResultDto<FormDto>(list.Count, ObjectMapper.Map<List<FormDto>>(list));
        }
        [UnitOfWork]
        public FormDto Update(FormDto input)
        {
            if (string.IsNullOrEmpty(input.ManagementUsers))
                input.ManagementUsers = (AbpSession.UserId ?? 0).ToString();
            if (!string.IsNullOrEmpty(input.ManagementUsers) && !input.ManagementUsers.Split(',').Contains((AbpSession.UserId ?? 0).ToString()))
                input.ManagementUsers += "," + (AbpSession.UserId ?? 0).ToString();
            input.TenantId = AbpSession.TenantId;
            //Authorization.Users.UserManager.UserTeams = _teamUsers.GetTeamUserByTeamIds(AbpSession.TenantId, (AbpSession.UserId ?? 0));
            if (!_formRepo.FormAuthorityMethod(CurUserId, input.Id, CurUserRoleIds))
            {
                throw new UserFriendlyException(string.Format("您当前无此操作权限！"));
            }
            Form form = ObjectMapper.Map<Form>(input);
            switch (input.TypeId.ToLower())
            {
                case FormType.f0:
                    // input.TableName
                    break;
                case FormType.f4:
                    if (!_formRepo.IsProcNameExist(input.TableName.Trim(), AbpSession.TenantId)) //创建存储过程
                    {
                        _formRepo.CreateForms(input.TableName.Trim(), form.ConnectionId);
                    }
                    break;
                default:
                    break;
            }

            #region 新的表单权限控制   20200714
            //删除旧的权限
            _userRoleRepo.Delete(x => x.FormId == input.Id);
            //管理员组数据添加
            foreach (var item in input.ManagementGroup.Split(','))
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                _userRoleRepo.Insert(new FormUserRole { FormId = input.Id, RoleId = Convert.ToInt32(item), Type = 1 });
            }
            //管理员 人员数据添加
            foreach (var item in input.ManagementUsers.Split(','))
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                _userRoleRepo.Insert(new FormUserRole { FormId = input.Id, UserId = Convert.ToInt32(item), Type = 1 });
            }


            //可见组数据添加
            foreach (var item in input.VisibleGroup.Split(','))
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                _userRoleRepo.Insert(new FormUserRole { FormId = input.Id, RoleId = Convert.ToInt32(item), Type = 2 });
            }
            //可见 人员数据添加
            foreach (var item in input.VisibleUsers.Split(','))
            {
                if (string.IsNullOrEmpty(item))
                {
                    continue;
                }
                _userRoleRepo.Insert(new FormUserRole { FormId = input.Id, UserId = Convert.ToInt32(item), Type = 2 });
            }


            #endregion

            return ObjectMapper.Map<FormDto>(_formRepo.Update(form));
        }

        /// <summary>
        /// 获取数据库所有表名
        /// </summary>
        /// <returns></returns>
        public List<JObject> GetTables(string connectionId)
        {
            return _formRepo.GetTables(connectionId);
        }
        /// <summary>
        /// 根据formid获取表字段
        /// </summary>
        /// <param name="FormId"></param>
        /// <param name="TenantId"></param>
        /// <returns></returns>
        public List<JObject> GetTableFields(string FormId)
        {
            return _formRepo.GetTableFields(FormId);
        }
        /// <summary>
        /// 获取表的所有列
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="connectionId"></param>
        /// <returns></returns>
        public List<JObject> GetTableColumns(string tableName, string connectionId)
        {
            return _formRepo.GetTableColumns(tableName, connectionId);
        }

        /// <summary>
        /// 查询关联表单，手动映射优先级高于自动分析
        /// </summary>
        /// <param name="formId"></param>
        /// <returns></returns>
        public List<FormRelaTableDto> QryFormRelations(string formId)
        {
            return _formRepo.QryFormRelaTable(formId, AbpSession.TenantId, CurUserId, CurUserRoleIds);
        }

        /// <summary>
        /// 复制表单
        /// map-映射表,只是新增表单和字段，但还是指向同一个物理表；
        /// new-新建表，使用相同的表结构
        /// copy-复制表格结构以及数据
        /// </summary>
        /// <param name="input"></param>
        public void CopyForm(CopyFormInput input)
        {
            try
            {
                _formBuilder.CopyForm(input);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(ex.ToString(), ex.StackTrace);
            }
        }
        /// <summary>
        /// 删除Form表单信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public void DeleteForm(EntityDto<string> input)
        {
            _formRepo.Delete(input.Id);
        }

        ///// <summary>
        ///// 通过给定条件获取Form表单分页列表信息
        ///// </summary>
        ///// <param name="input"></param>
        ///// <returns></returns>
        //public PagedResultDto<FormDto> GetPagedForms(QueryInput input)
        //{
        //    //i.VisibleGroup.Split(',').Contains("")，i.ManagementUsers.Split(',').Contains("")更改后为当前登录用户所在的用户组信息，用户组格式为1,2,3,12,15
        //    //(string.IsNullOrEmpty(i.VisibleUsers) && i.VisibleUsers.Split(',').Contains(AbpSession.UserId.ToString()))
        //    var UserId = (AbpSession.UserId ?? 0).ToString();
        //    //var a=Authorization.Users.UserManager.UserTeams;
        //    //检索当前用户拥有的表单，可见，管理组条件未加
        //    var list = _formRepo.GetAllIncluding(i => i.CategoryEntity)
        //        .Where(i => !string.IsNullOrEmpty(i.VisibleUsers) || !string.IsNullOrEmpty(i.VisibleGroup) || !string.IsNullOrEmpty(i.ManagementUsers) || !string.IsNullOrEmpty(i.ManagementGroup)).AsEnumerable()
        //        .Where(i => (!string.IsNullOrEmpty(i.VisibleUsers) && i.VisibleUsers.Split(',').ToList().Contains(UserId)) || (!string.IsNullOrEmpty(i.ManagementUsers) && i.ManagementUsers.Split(',').ToList().Contains(UserId)) || (!string.IsNullOrEmpty(i.VisibleGroup) && i.VisibleGroup.Split(',').ToList().Intersect(Authorization.Users.UserManager.UserTeams).Count() > 0) || (!string.IsNullOrEmpty(i.ManagementGroup) && i.ManagementGroup.Split(',').ToList().Intersect(Authorization.Users.UserManager.UserTeams).Count() > 0)).OrderBy(i => i.CategoryEntity != null ? i.CategoryEntity.OrderNo : 0).ThenBy(i => i.OrderNo);

        //    List<FormDto> FormList = new List<FormDto>();
        //    list.ToList().ForEach(i =>
        //    {
        //        FormList.Add(new FormDto()
        //        {
        //            CategoryId = i.CategoryId,
        //            CategoryName = i.CategoryEntity == null ? "" : i.CategoryEntity.Name,
        //            IconFile = i.CategoryEntity == null ? "" : i.CategoryEntity.IconFile,
        //            Id = i.Id,
        //            ManagementGroup = i.ManagementGroup,
        //            ManagementUsers = i.ManagementUsers,
        //            Memo = i.Memo,
        //            Name = i.Name,
        //            PrimaryKey = i.PrimaryKey,
        //            TableName = i.TableName,
        //            TenantId = i.TenantId,
        //            TypeId = i.TypeId,
        //            VisibleGroup = i.VisibleGroup,
        //            VisibleUsers = i.VisibleUsers,
        //            IsDeleted = i.IsDeleted
        //        });
        //    });
        //    return new PagedResultDto<FormDto>(FormList.Count(), FormList);
        //}
        // /// <summary>
        // /// 表单市场下载使用
        // /// 本地已下载：1.表名不一致，提示。2.表已删除，启用。3.本地不存在字段，新增；本地字段删除，启用
        // /// 本地未下载：添加Form，FormFields表记录，创建表名，字段
        // /// 注意：同一个数据库不允许拥有两个及以上租户。下载报错，因根据FormId数值直接创建，存在租户不同，数据复用插入失败，主键冲突
        // /// 云服务表单市场下载
        // /// </summary>
        // /// <param name="input"></param>
        // /// <returns></returns>
        // public FormDto TemplateDownloadForm(AIOService.Core.Dto.FormDto input)
        // {
        //     if (string.IsNullOrEmpty(input.ManagementUsers))
        //         input.ManagementUsers = (AbpSession.UserId ?? 0).ToString();
        //     if (!string.IsNullOrEmpty(input.ManagementUsers) && !input.ManagementUsers.Split(',').Contains((AbpSession.UserId ?? 0).ToString()))
        //         input.ManagementUsers += "," + (AbpSession.UserId ?? 0).ToString();
        //     if (string.IsNullOrEmpty(input.VisibleUsers))
        //         input.VisibleUsers = (AbpSession.UserId ?? 0).ToString();
        //     if (!string.IsNullOrEmpty(input.VisibleUsers) && !input.VisibleUsers.Split(',').Contains((AbpSession.UserId ?? 0).ToString()))
        //         input.VisibleUsers += "," + (AbpSession.UserId ?? 0).ToString();
        //     input.TenantId = AbpSession.TenantId;
        //     var TF = _formRepo.GetFormIgnoreFilter(input.Id);
        //     List<FormField> ModifyfiledIds = null; bool isForm = false;
        //     List<string> deleteFieldIds = null;
        //     if (TF == null)   //新创建表,说明表不存在
        //     {
        //         //判断数据库表是否存在，存在映射处理,不对数据库表处理。不存在新创建。
        //         if (_formRepo.IsProcNameExist("[" + input.TableName + "]", AbpSession.TenantId))
        //         {
        //             input.TypeId = FormType.f1;
        //         }
        //     }
        //     else
        //     {
        //         if (!TF.TableName.Equals(input.TableName))
        //         {
        //             throw new UserFriendlyException("此表重复下载，系统检测本地已更新此表名，原名[" + input.TableName + @"]，不允许更新"); // throw new UserFriendlyException("本地已存在相同表单，无法下载！");
        //         }

        //         if (!_formRepo.IsProcNameExist("[" + input.TableName + "]", AbpSession.TenantId))//判断数据库表是否存在，不存在删除Form,FormField记录，从新创建
        //         {
        //             _formFieldRepo.Delete(i => i.FormId == input.Id);  //删除FormField表记录
        //             _formRepo.Delete(input.Id);                    //删除Form记录
        //             //创建表
        //         }
        //         else
        //         {
        //             isForm = true;
        //             ModifyfiledIds = new List<FormField>();
        //             deleteFieldIds = new List<string>();
        //             List<FormField> formFields = _ffRepo.FormFieldALLByIsDeleted(input.Id);
        //             for (var i = 0; i < input.FormFields.Count; i++)
        //             {
        //                 var ff = formFields.FirstOrDefault(f => f.Id == input.FormFields[i].Id);
        //                 if (ff != null)
        //                 {
        //                     if (ff.IsDeleted == true) { ff.IsDeleted = false; ModifyfiledIds.Add(ff); }
        //                     deleteFieldIds.Add(ff.Id);
        //                 }
        //                 else continue;
        //             }
        //             formFields = null;
        //         }
        //     }
        //     if (deleteFieldIds != null && deleteFieldIds.Count > 0)
        //     {
        //         input.FormFields.RemoveAll(k => deleteFieldIds.Contains(k.Id));    //删除元素
        //     }
        //     switch (input.TypeId.ToLower())
        //     {
        //         case FormType.f0:  //自定义
        //             input.PrimaryKey = "_id";
        //             if (string.IsNullOrEmpty(input.TableName))
        //             {
        //                 input.TableName = !string.IsNullOrEmpty(input.TableName) ? input.TableName : EcanConvertToCh.GetCodstring(input.Name).Replace("?", "");
        //                 RandomOperate randomOperate = new RandomOperate();
        //                 input.TableName = "Default_" + AbpSession.TenantId + "_" + input.TableName + "_" + randomOperate.GenerateCheckCodeNum(4);
        //             }
        //             break;
        //         case FormType.f1:   //映射表
        //             //if (string.IsNullOrEmpty(input.TableName))
        //             //{
        //             //    throw new UserFriendlyException(string.Format("表单【{0}】,请输入映射表名！", input.Name));
        //             //}
        //             break;
        //         case FormType.f2:   //系统表
        //             break;
        //         case FormType.f3:   //网页连接
        //             if (string.IsNullOrEmpty(input.TableName))
        //             {
        //                 throw new UserFriendlyException(string.Format("表单【{0}】,请网页链接！", input.Name));
        //             }
        //             break;
        //         case FormType.f4:   //存储过程
        //             if (string.IsNullOrEmpty(input.TableName))
        //             {
        //                 throw new UserFriendlyException(string.Format("表单【{0}】,请定义查询存储过程名称！", input.Name));
        //             }
        //             break;
        //     }
        //     Form ret = null;
        //     List<FormField> formFieldList = ObjectMapper.Map<List<FormField>>(input.FormFields);
        //     Form form = ObjectMapper.Map<Form>(input);
        //     try
        //     {
        //         if (isForm)  //数据库表存在，form，formfield记录存在，更新
        //         {
        //             form.IsDeleted = false;
        //             if (TF.IsDeleted == true) _formDataRepository.BatdchFormModify(form);
        //             if ((formFieldList != null && formFieldList.Count > 0) || (ModifyfiledIds != null && ModifyfiledIds.Count > 0))
        //                 _formDataRepository.BatchAddModify(formFieldList, ModifyfiledIds);
        //             ret = ObjectMapper.Map<Form>(form);
        //         }
        //         else  //添加表
        //         {
        //             var cat = _categoryRepository.GetCategory(input.CategoryId);   //检查分类
        //             if (cat == null)
        //             {//创建分类
        //                 _categoryRepository.Insert(new Category() { Id = input.CategoryId, Name = input.CategoryName, PId = "Form", IconFile = "folder", TenantId = AbpSession.TenantId });
        //             }
        //             var _form1 = ObjectMapper.Map<Form>(form);
        //             ret = _formRepo.Insert(_form1);

        //         }
        //         CurrentUnitOfWork.SaveChanges();
        //         if (input.TypeId.ToLower() == FormType.f4)   //创建存储过程
        //         {
        //             if (!_formRepo.IsProcNameExist(input.TableName.Trim(), AbpSession.TenantId)) //N
        //             {
        //                 _formRepo.CreateForms(input.TableName.Trim(), AbpSession.TenantId);
        //             }
        //         }
        //         else
        //         {
        //             if (input.TypeId.ToLower() == FormType.f0)
        //             {
        //                 if (!isForm && !_formRepo.CreateTable(input.TableName, AbpSession.TenantId, form.ConnectionId))
        //                 {
        //                     throw new UserFriendlyException(string.Format("表单【{0}】在向数据库添加表【{1}】创建失败！", input.Name, input.TableName));
        //                 }
        //                 foreach (var item in input.FormFields)
        //                 {
        //                     if ((item.RelaType ?? "").Trim() != "2")   //关联展示，数据库不添加字段
        //                     {
        //                         if (!_formRepo.IsColumnExist(input.TableName, item.DataIndex, AbpSession.TenantId,))
        //                         {
        //                             if (!_formRepo.AddColumn(input.TableName, item.DataIndex, item.DataLength, item.Type, AbpSession.TenantId, input.ConnectionId))
        //                             {
        //                                 throw new UserFriendlyException(string.Format("表【{0}】中添加【{1}】列【{2}】字段失败！", input.TableName, input.Name, item.DataIndex));
        //                             }
        //                         }
        //                     }
        //                 }
        //             }
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new UserFriendlyException(ex.ToString());
        //     }
        //     return ObjectMapper.Map<FormDto>(ret);
        // }

    }
    //public class FormT
    //{
    //    public string OperName { get; set; }
    //    public string OperMsg { get; set; }
    //}
}
