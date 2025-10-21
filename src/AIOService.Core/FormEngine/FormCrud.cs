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

namespace AIOService.Core.FormEngine
{
    /// <summary>
    /// 表单数据的增删改查
    /// </summary>
    public class FormCrud : AIOServiceCoreModule
    {
        IFormDataRepository _formDataRepo;
        FormMgr _formMgr;
        public FormCrud(
                 IFormDataRepository formDataRepo,
                FormMgr formMgr)
        {
            _formDataRepo = formDataRepo;
            _formMgr = formMgr;
        }
        /// <summary>
        /// 插入，返回主键
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public string Create(InsertBuilderInput input)
        {
            InsertBuilder _insertBuilder = new InsertBuilder(_formDataRepo, _formMgr);
            return _insertBuilder.Insert(input);
        }
        public List<string> BatchCreate(BatchCreateInput input)
        {
            InsertBuilder _insertBuilder = new InsertBuilder(_formDataRepo, _formMgr);
            return _insertBuilder.BatchInsert(input);
        }
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input"></param>
        /// <returns>受影响行数</returns>
        public int Update(UpdateBuilderInput input)
        {
            UpdateBuilder _updateBuilder = new UpdateBuilder(_formDataRepo, _formMgr);
            return _updateBuilder.Update(input);
        }
    }
}
