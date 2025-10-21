using Abp.EntityFrameworkCore;
using AIOService.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Collections;
using Abp.Application.Services.Dto;
using AIOService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class CategoryRepository : AbpZeroTemplateRepositoryBase<Category, string>, ICategoryRepository
    {
        public CategoryRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider) : base(dbContextProvider)
        {
        }
        List<Category> tmpList = null;
        
        /// <summary>
        /// 删除(删除父级同时，删除子级)
        /// </summary>
        /// <param name="input">传Id</param>
        /// <returns></returns>
        public bool Delete(EntityDto<string> input,int? TenantId,out string Msg)
        {
            Msg = "删除失败！";
            AIOServiceDbContext db = this.Context;
            try
            {
                if (!string.IsNullOrEmpty(input.Id) && input.Id!="0")
                {
                    tmpList = new List<Category>();
                    db.Categorys.RemoveRange(findallchildren(db, input.Id,TenantId));
                }
                db.Categorys.RemoveRange(db.Categorys.Where(i=>i.Id.Contains(input.Id)));
                if (db.SaveChanges() > 0)
                {
                    return true;
                }
                else return false;
            }
            catch(Exception ex)
            {
                //条件满足，外键约束
                if (ex.Message!=null && ex.Message.Contains("REFERENCE 约束") && ex.Message.Contains("冲突") && ex.Message.Contains("column"))
                {
                    Msg = "此信息已在其他表中应用，请先删除应用表";
                }
                else Msg = (ex.Message ?? Msg);
                return false;
            }
        }
        /// <summary>
        /// 获取子级ID
        /// </summary>
        /// <param name="input">传Id</param>
        /// <returns></returns>
        public List<string> GetChildrenByIds(EntityDto<string> input, int? TenantId)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
              return   findallchildrenByIds(db, input.Id, TenantId);
            }
            catch
            {
                return new List<string>();
            }
        }
        List<string> tmpIdLists=null;
        //递归查询Id
        private List<string> findallchildrenByIds(AIOServiceDbContext db, string ParentId, int? TenantId)
        {
            try
            {
                var list = (from c in db.Categorys
                            where c.PId == ParentId && c.TenantId == TenantId
                            select c.Id).ToList();
                foreach (string single in list)
                {
                    tmpIdLists.Add(single);
                    List<string> tmpChildren = findallchildrenByIds(db, single, TenantId);
                    //if (tmpChildren.Count != 0)
                    //{
                    //    tmpList.AddRange(tmpChildren);
                    //}
                }
                return tmpIdLists;
            }
            catch (Exception ex)
            {
                return new List<string>();
            }
        }

        //递归查询实体
        public  List<Category> findallchildren(AIOServiceDbContext db, string ParentId,int? TenantId)
        {
            try
            {
                var list = (from c in db.Categorys
                            where c.PId == ParentId && c.TenantId==TenantId
                            select c).ToList();
                foreach (Category single in list)
                {
                    tmpList.Add(single);
                    List<Category> tmpChildren = findallchildren(db, single.Id,TenantId);
                    //if (tmpChildren.Count != 0)
                    //{
                    //    tmpList.AddRange(tmpChildren);
                    //}
                }
                return tmpList;
            }
            catch(Exception ex)
            {
                return new List<Category>();
            }
        }
     /// <summary>
     /// 根据Id查询实体，不根据状态和租户查询
     /// </summary>
     /// <param name="Id">分类Id</param>
     /// <returns></returns>
        public Category GetCategory(string Id)
        {
            AIOServiceDbContext db = this.Context;
            return db.Categorys.IgnoreQueryFilters().FirstOrDefault(i => i.Id == Id);
        }        
    }
}
