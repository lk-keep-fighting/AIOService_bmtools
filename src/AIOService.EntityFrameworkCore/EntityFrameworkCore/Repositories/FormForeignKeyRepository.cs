using Abp.EntityFrameworkCore;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Newtonsoft.Json.Linq;
using AIOService.Dto;

namespace AIOService.EntityFrameworkCore.Repositories
{
   public class FormForeignKeyRepository : AbpZeroTemplateRepositoryBase<Entities.FormForeignKey, string>, IFormForeignKeyRepository
    {
        public FormForeignKeyRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }

        /// <summary>
        /// 删除（关系表未删除）
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public bool Delete(List<string> list)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                db.FormForeignKey.RemoveRange(db.FormForeignKey.Where(i => list.Contains(i.Id)));
                if (db.SaveChanges() > 0) return true;
                else return false;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 查找外关联表和字段
        /// </summary>
        /// <param name="ForeignFormId"></param>
        /// <returns></returns>
        public List<FormForeignKeyDto> FormForeignKeysList(string ForeignFormId)
        {
            AIOServiceDbContext db = this.Context;
            var qry = from a in db.FormForeignKey.Where(i=>i.ForeignFormId==ForeignFormId)
                      join b in db.Form on a.ForeignFormId equals b.Id into bf
                      from ff in bf.DefaultIfEmpty()
                      join c in db.Form on a.FormId equals c.Id into cf
                      from f in cf.DefaultIfEmpty()
                      join bff in db.FormField on new { FKey = a.ForeignKey, FFormId = a.ForeignFormId } equals new { FKey = bff.Id, FFormId = bff.FormId }
                      into bfbff
                      from bfj in bfbff.DefaultIfEmpty()
                      join cff in db.FormField on new { FKey = a.FieldId, FFormId = a.FormId } equals new { FKey = cff.Id, FFormId = cff.FormId }
                      into cfcff
                      from cfj in cfcff.DefaultIfEmpty()
                      select new
                      {
                          a.ForeignFormId,
                          ForeignFormName = ff == null ? "" : ff.Name,
                          ForeignTableName = ff == null ? "" : ff.TableName,
                          ForeignFieldId = a.ForeignKey,
                          ForeignFieldDataIndex = bfj == null ? "" : bfj.DataIndex,
                          ForeignFieldName = bfj == null ? "" : bfj.Name,
                          ForeignFieldType = bfj == null ? "" : bfj.Type,
                          a.FormId,
                          FormName = f == null ? "" : f.Name,
                          FormTableName = f == null ? "" : f.TableName,
                          a.FieldId,
                          DataIndex = cfj == null ? "" : cfj.DataIndex,
                          FieldName = cfj == null ? "" : cfj.Name,
                          FieldType = cfj == null ? "" : cfj.Type
                      };
            List<FormForeignKeyDto> list = new List<FormForeignKeyDto>();
            qry.ToList().ForEach(i => {
                list.Add(new FormForeignKeyDto() {
                    ForeignFormId = i.ForeignFormId,
                    ForeignFormName = i.ForeignFormName,
                    ForeignFormTableName = i.ForeignTableName,
                    ForeignFieldId = i.ForeignFieldId,
                    ForeignFieldDataIndex = i.ForeignFieldDataIndex,
                    ForeignFieldName = i.ForeignFieldName,
                    ForeignType = i.ForeignFieldType,
                    FormId = i.FormId,
                    FormName = i.FormName,
                    FormTableName = i.FormTableName,
                    FieldId = i.FieldId,
                    DataIndex =i.DataIndex,
                    FieldName=i.FieldName,
                    Type=i.FieldType
                });
            });
            return list;
        }
        /// <summary>
        /// 查询所有关系
        /// </summary>
        /// <param name="TenantId"></param>
        /// <returns></returns>
        public List<FormForeignKeyDto> ALLList(int? TenantId)
        {
            AIOServiceDbContext db = this.Context;
            var qry = from a in db.FormForeignKey.Where(i => i.TenantId == TenantId)
                      join b in db.Form on a.ForeignFormId equals b.Id into bf
                      from ff in bf.DefaultIfEmpty()
                      join c in db.Form on a.FormId equals c.Id into cf
                      from f in cf.DefaultIfEmpty()
                      join bff in db.FormField on new { FKey = a.ForeignKey, FFormId = a.ForeignFormId } equals new { FKey = bff.Id, FFormId = bff.FormId }
                      into bfbff
                      from bfj in bfbff.DefaultIfEmpty()
                      join cff in db.FormField on new { FKey = a.FieldId, FFormId = a.FormId } equals new { FKey = cff.Id, FFormId = cff.FormId }
                      into cfcff
                      from cfj in cfcff.DefaultIfEmpty()
                      select new
                      {
                          a.ForeignFormId,
                          ForeignFormName = ff == null ? "" : ff.Name,
                          ForeignTableName = ff == null ? "" : ff.TableName,
                          ForeignFieldId = a.ForeignKey,
                          ForeignFieldDataIndex = bfj == null ? "" : bfj.DataIndex,
                          ForeignFieldName = bfj == null ? "" : bfj.Name,
                          ForeignFieldType = bfj == null ? "" : bfj.Type,
                          a.FormId,
                          FormName = f == null ? "" : f.Name,
                          FormTableName = f == null ? "" : f.TableName,
                          a.FieldId,
                          DataIndex = cfj == null ? "" : cfj.DataIndex,
                          FieldName = cfj == null ? "" : cfj.Name,
                          FieldType = cfj == null ? "" : cfj.Type
                      };
            List<FormForeignKeyDto> list = new List<FormForeignKeyDto>();
            qry.ToList().ForEach(i => {
                list.Add(new FormForeignKeyDto()
                {
                    ForeignFormId = i.ForeignFormId,
                    ForeignFormName = i.ForeignFormName,
                    ForeignFormTableName = i.ForeignTableName,
                    ForeignFieldId = i.ForeignFieldId,
                    ForeignFieldDataIndex = i.ForeignFieldDataIndex,
                    ForeignFieldName = i.ForeignFieldName,
                    ForeignType = i.ForeignFieldType,
                    FormId = i.FormId,
                    FormName = i.FormName,
                    FormTableName = i.FormTableName,
                    FieldId = i.FieldId,
                    DataIndex = i.DataIndex,
                    FieldName = i.FieldName,
                    Type = i.FieldType
                });
            });
            return list;
        }
        /// <summary>
        /// 查询表单关联关系
        /// </summary>
        /// <param name="ForeignFormId">外键表单</param>
        /// <param name="FormId">表单</param>
        /// <returns></returns>
        public List<FormForeignKeyDto> QryFormForeignList(string ForeignFormId,string FormId)
        {
            AIOServiceDbContext db = this.Context;
            var qry = from a in db.FormForeignKey.Where(i=>i.ForeignFormId==ForeignFormId && i.FormId==FormId)
                      join ffields in db.FormField on new { FFormId = a.ForeignFormId, ffId = a.ForeignKey } equals new { FFormId=ffields.FormId,ffId=ffields.Id }
                      join fields in db.FormField on new { FId = a.FormId, FFId = a.FieldId } equals new { FId=fields.FormId,FFId=fields.Id}
                      where  !ffields.IsDeleted && !fields.IsDeleted
                      select new {
                         ForeignFieldId = ffields.Id,
                         ForeignFieldDataIndex =  ffields.DataIndex,
                         ForeignFormId= ffields.FormId,
                         ForeignType=ffields.Type,
                         FieldId= fields.Id,
                         fields.DataIndex,
                         fields.FormId,
                         fields.Type
                      };
          var j=   qry.ToList().Count;
            List<FormForeignKeyDto> list = new List<FormForeignKeyDto>();
            qry.ToList().ForEach(i =>
            {
                list.Add(new FormForeignKeyDto() {
                    ForeignFieldDataIndex=i.ForeignFieldDataIndex,
                    ForeignFieldId=i.ForeignFieldId,
                    ForeignFormId=i.ForeignFormId,
                    ForeignType=i.ForeignType,
                    FieldId=i.FieldId,
                    FormId=i.FormId,
                    DataIndex=i.DataIndex,
                    Type=i.Type
                });
            });

            return list;
        }
    }
}
