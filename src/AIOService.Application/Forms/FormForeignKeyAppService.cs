using Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Abp.UI;
using Abp.Application.Services.Dto;
using AIOService.IRepositories;
using AIOService.Dto;

namespace AIOService.Forms
{
   public class FormForeignKeyAppService: AIOServiceAppServiceBase,IFormForeignKeyAppService
    {
        IFormForeignKeyRepository _foreignKeyRepository;
        public FormForeignKeyAppService( IFormForeignKeyRepository foreignKeyRepository)
        {
            _foreignKeyRepository = foreignKeyRepository;
        }
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Add(Entities.FormForeignKey input)
        {
            var ff = _foreignKeyRepository.FirstOrDefault(i => i.ForeignFormId.Contains(input.ForeignFormId) && i.ForeignKey.Contains(input.ForeignKey) && i.FormId.Contains(input.FormId) && i.FieldId.Contains(input.FieldId));
            if(ff!=null) throw new UserFriendlyException("此外键关系已存在，不允许重复添加");
            Entities.FormForeignKey foreignKeys;
            input.Id = Guid.NewGuid().ToString();
            input.TenantId = AbpSession.TenantId;
            foreignKeys= _foreignKeyRepository.Insert(input);
            if (foreignKeys != null && !string.IsNullOrEmpty(foreignKeys.Id)) return true;
            else return false;
        }
        /// <summary>
        /// 更改
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public bool Modify(Entities.FormForeignKey input)
        {
            input.TenantId = AbpSession.TenantId;
            if (string.IsNullOrEmpty(input.Id)) throw new UserFriendlyException("主键不能为空");
            //var ff = _foreignKeyRepository.FirstOrDefault(i=>i.Id.Contains(input.Id));
            //if(ff==null) throw new UserFriendlyException("此外键关系不存在，不允许编辑");
            Entities.FormForeignKey foreignKeys;
            foreignKeys = _foreignKeyRepository.Update(input.Id, i => {
                i.Id = input.Id;
                i.FieldId = input.FieldId;
                i.ForeignFormId = input.ForeignFormId;
                i.ForeignKey = input.ForeignKey;
                i.FormId = input.FormId;
                i.TenantId = AbpSession.TenantId;
            });
            if (foreignKeys != null && !string.IsNullOrEmpty(foreignKeys.Id)) return true;
            else return false;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="Ids"></param>
        /// <returns></returns>
        public bool Delete(List<string> Ids)
        {
            if (!_foreignKeyRepository.Delete(Ids))
            {
                throw new UserFriendlyException("删除失败！");
            }
            else return true;
        }
        /// <summary>
        /// 查找外关联表和字段
        /// </summary>
        /// <param name="ForeignFormId"></param>
        /// <returns></returns>
        public List<FormForeignKeyDto> FormForeignKeysList(string ForeignFormId)
        {
            return _foreignKeyRepository.FormForeignKeysList(ForeignFormId);
        }
        /// <summary>
        /// 查询所有关系
        /// </summary>
        /// <returns></returns>
        public List<FormForeignKeyDto> ALLList()
        {
            return _foreignKeyRepository.ALLList(AbpSession.TenantId);
        }
    }
}
