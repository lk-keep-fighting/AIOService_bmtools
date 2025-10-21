using Abp.EntityFrameworkCore;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Collections;
using Abp.Application.Services.Dto;
using Newtonsoft.Json.Linq;
using AIOService.Dto;
using Microsoft.EntityFrameworkCore;

namespace AIOService.EntityFrameworkCore.Repositories
{
   public class FormFieldRepository : AbpZeroTemplateRepositoryBase<Entities.FormField,string>, IFormFieldRepository
    {
        IFormRepository _formRepository;
        public FormFieldRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider, IFormRepository formRepository) : base(dbContextProvider)
        {
            _formRepository = formRepository;
        }
        /// <summary>
        /// 获取FormField实体
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Entities.FormField GetFormField(string Id)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                var qry = from a in db.FormField
                          where a.Id == Id
                          select a;
                if (qry != null && qry.ToList().Count > 0) return qry.ToList()[0];
                return new Entities.FormField();
            }
            catch
            {
                return new Entities.FormField();
            }
        }
        /// <summary>
        /// 获取FormField集合
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public List<Entities.FormField> GetFormFieldALL(string FormId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                var qry = from a in db.FormField
                          where a.FormId == FormId
                          select a;
                if (qry != null && qry.ToList().Count > 0) return qry.ToList();
                return new List<Entities.FormField>();
            }
            catch
            {
                return new List<Entities.FormField>();
            }
        }
        /// <summary>
        /// 获取FormField集合，查询所有的包括软删除
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public List<Entities.FormField> FormFieldALLByIsDeleted (string FormId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                return db.FormField.IgnoreQueryFilters().Where(i => i.FormId == FormId && (i.IsDeleted == true || i.IsDeleted==false)).ToList();           //   var qry = from a in db.FormField
            }
            catch
            {
                return new List<Entities.FormField>();
            }
        }
        /// <summary>
        /// 获取表单的sql查询语句
        /// </summary>
        /// <param name="FormId"></param>
        /// <returns></returns>
        public string GetFormData(string FormId,string InputStr)
        {
            var list = GetFormFieldALL(FormId);
            StringBuilder selectSql = new StringBuilder();
            StringBuilder joinSql = new StringBuilder();
            StringBuilder whereSql = new StringBuilder();
            foreach (var item in list)
            {
                switch (item.Type.ToLower())
                {
                    case "select":
                    case "qryselect":
                    case "singleselect":
                    case "multiselect":
                        if (!string.IsNullOrEmpty(item.RelaFormId))
                        {
                            var tableDetail = _formRepository.Get(item.RelaFormId);
                            string strTableName = tableDetail.TableName;
                            string primaryKey = tableDetail.PrimaryKey;
                            var colunmIndexs = item.RelaNameFieldIds.Split(',').ToList();
                            int count = colunmIndexs.Count();
                            string strColumn = "";
                            for (int i = 0; i < count; i++)
                            {
                                var entity = Get(colunmIndexs[i]);
                                if (i == 0)
                                {
                                    strColumn = string.Format("relaD{0}.{1}", item.DataIndex, entity.DataIndex);
                                }
                                else
                                {
                                    strColumn += string.Format(" +'-'+ relaD{0}.{1}", item.DataIndex, entity.DataIndex);
                                }
                            }
                            selectSql.Append(string.Format("{0} as {1},", strColumn, item.DataIndex));
                            joinSql.AppendLine(string.Format(" left Join {0} relaD{1} on relaD{1}.{2}=d.{1} ", strTableName, item.DataIndex, primaryKey));
                            whereSql.AppendLine(string.Format(" OR {0} like '%{1}%'", strColumn, InputStr));
                        }
                        break;
                    default:
                        selectSql.Append(string.Format("d.{0}, ", item.DataIndex));
                        whereSql.AppendLine(string.Format(" OR d.{0} like '%{1}%'", item.DataIndex, InputStr));
                        break;
                }
            }
            if (selectSql.Length <= 0)
            {
                //throw new UserFriendlyException("生成查询sql异常");
                return "";
            }
            else
            {
                StringBuilder sql = new StringBuilder();
                var form = _formRepository.Get(FormId);
                if (form.TypeId.ToLower() == "f1")
                {
                    string key = form.PrimaryKey;
                    sql = new StringBuilder("select d." + key + " as _id ,");
                }
                else
                {
                    sql = new StringBuilder("select d._id ,");
                }
                string selSql = selectSql.ToString();
                sql.Append(selSql.Substring(0, selSql.Trim().Length - 1));
                sql.Append(" from [" + form.TableName + "] d ");
                if (joinSql.Length > 0)
                {
                    sql.Append(joinSql.Remove(joinSql.Length - 2, 2).ToString());
                }
                sql.Append(" where (1=0 " + whereSql.ToString() + ")");

                if (form.TableName.ToLower() == "formdatas")
                {
                    sql.Append(" and d.formId='" + FormId + "'");
                }
                return sql.ToString();
            }
        }
   
    }
}
