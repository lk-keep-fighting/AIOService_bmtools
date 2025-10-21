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
using AIOService.Entities;
using Abp.Domain.Repositories;
using AIOService.VisibilityStore.Visibility;

namespace AIOService.EntityFrameworkCore.Repositories
{
    public class FormVisibilityRepository : AbpZeroTemplateRepositoryBase<Entities.FormVisibility, long>, IFormVisibilityRepository
    {
        IRepository<FormVisibilityUserRole, long> _formVisUserRoleRepo;
        IRepository<FormVisibilityDetail, long> _formVisDetailRepo;
        public FormVisibilityRepository(IDbContextProvider<AIOServiceDbContext> dbContextProvider,
            IRepository<FormVisibilityUserRole, long> formVisUserRoleRepo,
            IRepository<FormVisibilityDetail, long> formVisDetailRepo
            ) : base(dbContextProvider)
        {
            _formVisUserRoleRepo = formVisUserRoleRepo;
            _formVisDetailRepo = formVisDetailRepo;
        }


        public void Create(FormVisibility formVisibility, List<long> userIds, List<int> roleIds)
        {
            long visId = InsertAndGetId(formVisibility);
            if (userIds != null && userIds.Count() > 0)
                foreach (var item in userIds)
                {
                    _formVisUserRoleRepo.Insert(new FormVisibilityUserRole() { FormVisibilityId = visId, UserId = item });
                }
            if (roleIds != null && roleIds.Count() > 0)
                foreach (var item in roleIds)
                {
                    _formVisUserRoleRepo.Insert(new FormVisibilityUserRole() { FormVisibilityId = visId, RoleId = item });
                }
        }

        /// <summary>
        /// 表单列，行可见范围；添加
        /// </summary>
        /// <param name="formVisibility">主表</param>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        //         public bool Create(Entities.FormVisibility formVisibility, int? TenantId)
        //         {
        //             string SQL = "";
        //             if (formVisibility != null)    //添加主表
        //             {
        //                 SQL = @"INSERT INTO `FormVisibility`
        //            (`FormId`
        //            ,`Name`
        //            ,`VisibleGroup`
        //            ,`VisibleUsers`
        //            ,`CreationTime`
        //            ,`CreatorUserId`
        //            ,`IsDefault`
        //            ,`OrderNo`
        //            ,`TypeId`
        //            )
        //      VALUES
        //            ('" + formVisibility.FormId + @"'
        //            ,'" + formVisibility.Name + @"'
        //            ,'" + formVisibility.VisibleGroup + @"'
        //            ,'" + formVisibility.VisibleUsers + @"'
        //            ,'" + DateTime.Now.ToString("yyMMdd HH:mm:ss") + @"'
        //            ,'" + formVisibility.CreatorUserId + @"'
        //            ,'" + formVisibility.IsDefault + @"'
        //            ,'" + formVisibility.OrderNo + @"'
        //            ,'" + formVisibility.TypeId + @"'
        //            )
        // ";
        //             }
        //             else return false;
        //             SQL += @"     DECLARE @Id INT
        //                           SELECT @Id =@@IDENTITY; ";
        //             if (formVisibility.FormVisibilityDetails != null && formVisibility.FormVisibilityDetails.Count > 0)  //添加明细
        //             {
        //                 foreach (Entities.FormVisibilityDetail detail in formVisibility.FormVisibilityDetails)
        //                 {
        //                     SQL += @"   INSERT INTO FormVisibilityDetail
        //            (`FieldId`
        //            ,`Filter`
        //            ,`TypeId`
        //            ,`FormVisibilityId`
        //            ,`DataType`
        //            ,`IsReverse`
        //            ,`GridRowColor`
        //            )
        //      VALUES
        //            ('" + detail.FieldId + @"'
        //            ,'" + detail.Filter + @"'
        //            ,'" + detail.TypeId + @"'
        //            ,@Id
        //            ,'" + detail.DataType + @"'
        //            ,'" + detail.IsReverse + @"'
        //            ,'" + detail.GridRowColor + @"'
        //            )";
        //                 }
        //             }
        //             return ExecuteSql(SQL, TenantId) > 0 ? true : false;
        //         }
        //         
        /// <summary>
        /// 表单列，行可见范围；明细主键大于0,，修改明细；等于0，添加明细
        /// </summary>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        //     public bool CreateDetalist(List<Entities.FormVisibilityDetail> formVisibilityDetailList, int? TenantId)
        //     {
        //         string SQL = "";
        //         if (formVisibilityDetailList != null && formVisibilityDetailList.Count > 0)  //添加明细
        //         {
        //             foreach (Entities.FormVisibilityDetail detail in formVisibilityDetailList)
        //             {
        //                 if (detail.Id != null && detail.Id > 0)
        //                 {
        //                     SQL += @"  UPDATE dbo.FormVisibilityDetail SET Filter='" + detail.Filter + @"',FieldId='" + detail.FieldId + @"',TypeId='" + detail.TypeId + @"',DataType='" + detail.DataType + @"',IsReverse='" + detail.IsReverse + @"',GridRowColor='" + detail.GridRowColor + @"'
        //                          WHERE id = '" + detail.Id + "' ";
        //                 }
        //                 else
        //                 {
        //                     SQL += @"   INSERT INTO [dbo].[FormVisibilityDetail]
        //        ([FieldId]
        //        ,[Filter]
        //        ,[TypeId]
        //        ,[FormVisibilityId]
        //        ,[DataType]
        //        ,[IsReverse]
        //        ,[GridRowColor]
        //        )
        //  VALUES
        //        ('" + detail.FieldId + @"'
        //        ,'" + detail.Filter + @"'
        //        ,'" + detail.TypeId + @"'
        //        ,'" + detail.FormVisibilityId + @"'
        //        ,'" + detail.DataType + @"'
        //        ,'" + detail.IsReverse + @"'
        //        ,'" + detail.GridRowColor + @"'
        //        )";

        //                 }
        //             }
        //         }
        //         return ExecuteSql(SQL, TenantId) > 0 ? true : false;
        //     }
        //    
        /// <summary>
        /// 表单列，行可见范围；更新
        /// </summary>
        /// <param name="formVisibility">主表</param>
        /// <param name="formVisibilityDetailList">明细</param>
        /// <returns></returns>
        public bool ModifyList(Entities.FormVisibility formVisibility, int? TenantId)
        {
            if (formVisibility != null)    //添加主表
            {
                Update(formVisibility.Id, x =>
                {
                    x.Name = formVisibility.Name;
                    x.FormId = formVisibility.FormId;
                    x.VisibleGroup = formVisibility.VisibleGroup;
                    x.VisibleUsers = formVisibility.VisibleUsers;
                    x.IsDefault = formVisibility.IsDefault;
                });
            }
            else
            {
                return false;
            }
            if (formVisibility.FormVisibilityDetails != null && formVisibility.FormVisibilityDetails.Count > 0)  //添加明细
            {
                foreach (Entities.FormVisibilityDetail detail in formVisibility.FormVisibilityDetails)
                {
                    if (detail == null || detail.FieldId == null || string.IsNullOrEmpty(detail.FieldId) || detail.FormVisibilityId == 0) continue;
                    if (detail.Id == 0)   //增加
                    {
                        _formVisDetailRepo.Insert(detail);
                    }
                    else
                    {
                        _formVisDetailRepo.Update(detail.Id, x =>
                        {
                            x.Filter = detail.Filter;
                            x.FieldId = detail.FieldId;
                            x.TypeId = detail.TypeId;
                            x.DataType = detail.DataType;
                            x.IsReverse = detail.IsReverse;
                            x.GridRowColor = detail.GridRowColor;
                        });
                    };
                }
            }
            return true;


            #region Name
            //         string SQL = "";
            //         if (formVisibility != null)    //添加主表
            //         {
            //             SQL = @" UPDATE AioFormVisibility SET Name='" + formVisibility.Name + @"',FormId='" + formVisibility.FormId + @"'
            //                       ,VisibleGroup='" + formVisibility.VisibleGroup + @"',VisibleUsers='" + formVisibility.VisibleUsers + @"',IsDefault=" + (formVisibility.IsDefault.Value ? "1" : "0") + ",OrderNo='" + formVisibility.OrderNo + "',TypeId='" + formVisibility.TypeId + "' WHERE Id='" + formVisibility.Id + @"';";
            //         }
            //         else return false;
            //         if (formVisibility.FormVisibilityDetails != null && formVisibility.FormVisibilityDetails.Count > 0)  //添加明细
            //         {
            //             // SQL += @"  DELETE FROM  [dbo].[FormVisibilityDetail] WHERE FormVisibilityId='" + formVisibility.Id+@"'    ";
            //             foreach (Entities.FormVisibilityDetail detail in formVisibility.FormVisibilityDetails)
            //             {
            //                 if (detail == null || detail.FieldId == null || string.IsNullOrEmpty(detail.FieldId) || detail.FormVisibilityId == 0) continue;
            //                 if (detail.Id == 0)   //增加
            //                 {
            //                     SQL += @"   INSERT INTO AioFormVisibilityDetail
            //        (FieldId
            //        ,Filter
            //        ,TypeId
            //        ,FormVisibilityId
            //        ,DataType
            //        ,IsReverse
            //        ,GridRowColor
            //        )
            //  VALUES
            //        ('" + detail.FieldId + @"'
            //        ,'" + detail.Filter + @"'
            //        ,'" + detail.TypeId + @"'
            //        ,'" + formVisibility.Id + @"'
            //        ,'" + detail.DataType + @"'
            //        ," + (detail.IsReverse.Value ? "1" : "0") + @"
            //        ,'" + detail.GridRowColor + @"'
            //        );";
            //                 }
            //                 else   //更新
            //                 {
            //                     SQL += @"  UPDATE AioFormVisibilityDetail SET Filter='" + detail.Filter + @"',FieldId='" + detail.FieldId + @"',TypeId='" + detail.TypeId + @"',DataType='" + detail.DataType + @"',IsReverse=" + (detail.IsReverse.Value ? "1" : "0") + @",GridRowColor='" + detail.GridRowColor + @"'
            //                          WHERE id = '" + detail.Id + "' ";
            //                 }
            //             }
            //         }
            //         return ExecuteSql(SQL, TenantId) > 0 ? true : false;


            #endregion
        }
        /// <summary>
        /// 更新单个明细
        /// </summary>
        /// <param name="formVisibilityDetail">明细实体</param>
        /// <returns>true,false</returns>
        public bool ModifyDetail(Entities.FormVisibilityDetail formVisibilityDetail)
        {
            try
            {
                AIOServiceDbContext db = this.Context;
                var qry = from a in db.FormVisibilityDetail
                          where a.Id == formVisibilityDetail.Id
                          select a;
                foreach (Entities.FormVisibilityDetail f in qry)
                {
                    f.FieldId = formVisibilityDetail.FieldId;
                    f.Filter = formVisibilityDetail.Filter;
                    f.TypeId = formVisibilityDetail.TypeId;
                    f.DataType = formVisibilityDetail.DataType;
                    f.IsReverse = formVisibilityDetail.IsReverse;
                    f.GridRowColor = formVisibilityDetail.GridRowColor;
                }
                if (db.SaveChanges() > 0)
                    return true;
                else return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 删除主表+明细（业务删除）
        /// </summary>
        /// <param name="ID">主键</param>
        /// <returns></returns>
        public bool Delete(List<long> IdLists)
        {
            _formVisDetailRepo.Delete(i => IdLists.Contains(i.FormVisibilityId));
            _formVisUserRoleRepo.Delete(i => IdLists.Contains(i.FormVisibilityId));
            Delete(i => IdLists.Contains(i.Id));
            return true;
        }
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns></returns>
        public bool DeleteDetails(List<long> IdLists)
        {
            _formVisDetailRepo.Delete(i => IdLists.Contains(i.Id));
            return true;
        }
        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<Entities.FormVisibilityDetail> QryList(string FormId, string UserId, List<int> roleIds)
        {
            //
            long UID = 0;
            long.TryParse(UserId, out UID);
            List<Entities.FormVisibilityDetail> list = new List<Entities.FormVisibilityDetail>();
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibility
                    join b in db.FormVisibilityDetail on a.Id equals b.FormVisibilityId into d
                    join c in db.FormVisibilityUserRole on a.Id equals c.FormVisibilityId
                    from g in d.DefaultIfEmpty()
                    where a.FormId == FormId && (c.UserId == UID || roleIds.Contains(c.RoleId.Value))
                    orderby a.Id
                    select new
                    {
                        a.Id,
                        a.FormId,
                        a.Name,
                        a.VisibleGroup,
                        a.VisibleUsers,
                        a.CreatorUserId,
                        VisTypeId = a.TypeId ?? 0,
                        FID = g == null ? 0 : g.Id,
                        FieldId = g == null ? "" : g.FieldId,
                        Filter = g == null ? "" : g.Filter,
                        TypeId = g == null ? "" : g.TypeId,
                        FormVisibilityId = g == null ? 0 : g.FormVisibilityId,
                        GridRowColor = g == null ? "" : g.GridRowColor
                    };

            Entities.FormVisibilityDetail formVisibilityDetail = null;
            if (q != null)
            {
                // ArrayList arrayList = new ArrayList();
                //var qry = q.Distinct().ToList().AsEnumerable().Where(a => (a.VisTypeId == 1 && ((!string.IsNullOrEmpty(a.VisibleUsers) && a.VisibleUsers.Split(',').ToList().Contains(UserId)) || (!string.IsNullOrEmpty(a.VisibleGroup) && a.VisibleGroup.Split(',').ToList().Intersect(roleIds).Count() > 0))) || (a.VisTypeId == 2 && (a.CreatorUserId != null && a.CreatorUserId == UID)));   //用户标签根据当前登录用户筛选，系统标签根据指派的用户或组
                //var result = qry.GroupBy(i => new { i.FieldId, i.Filter, i.TypeId }).Select(i => new { i.Key.FieldId, i.Key.Filter, i.Key.TypeId });
                q.Distinct().ToList().ForEach(i =>
                {
                    formVisibilityDetail = new Entities.FormVisibilityDetail();
                    formVisibilityDetail.Filter = i.Filter;
                    formVisibilityDetail.FieldId = i.FieldId;
                    formVisibilityDetail.TypeId = i.TypeId;
                    list.Add(formVisibilityDetail);
                });
            }
            return list;
        }

        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<FormFilterDto> QryFilterList(string FormId, string UserId, List<int> roleIds)
        {
            long UID = 0;
            long.TryParse(UserId, out UID);
            List<FormFilterDto> list = new List<FormFilterDto>();
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibility//.Where(a => !string.IsNullOrEmpty(a.VisibleGroup) || !string.IsNullOrEmpty(a.VisibleUsers))
                    join b in db.FormVisibilityDetail on a.Id equals b.FormVisibilityId
                    join ur in db.FormVisibilityUserRole on a.Id equals ur.FormVisibilityId
                    join c in db.FormField on new { a.FormId, b.FieldId } equals new { c.FormId, FieldId = c.Id }
                    where a.FormId == FormId && c.IsDeleted == false && a.TypeId == 1
                    && (ur.UserId == long.Parse(UserId) || roleIds.Contains(ur.RoleId.Value))
                    orderby a.OrderNo
                    select new
                    {
                        a.FormId,
                        b.Filter,
                        b.TypeId,
                        b.FieldId,
                        a.CreatorUserId,
                        c.Name,
                        c.RelaNameFieldIds,
                        c.DataIndex,
                        c.RelaFormId,
                        c.RelaFieldId,
                        a.VisibleUsers,
                        a.VisibleGroup,
                        c.Type,
                        a.IsDefault,
                        a.OrderNo,
                        b.IsReverse,
                        b.DataType,
                        c.RelaType,
                        VisTypeId = a.TypeId ?? 0,
                        b.Id,
                        b.FormVisibilityId
                    };

            FormFilterDto Filter = null;
            if (q != null)
            {
                // ArrayList arrayList = new ArrayList();
                //var qry = q.Distinct().ToList().AsEnumerable().Where(a => (a.VisTypeId == 1 && ((!string.IsNullOrEmpty(a.VisibleUsers) && a.VisibleUsers.Split(',').ToList().Contains(UserId)) || (!string.IsNullOrEmpty(a.VisibleGroup) && a.VisibleGroup.Split(',').ToList().Intersect(roleIds).Count() > 0))) || (a.VisTypeId == 2 && (a.CreatorUserId != null && a.CreatorUserId == UID)));  //用户标签根据当前登录用户筛选，系统标签根据指派的用户或组
                //var result = qry.GroupBy(i => new { i.FieldId, i.Filter, i.TypeId }).Select(i => new { i.Key.FieldId, i.Key.Filter, i.Key.TypeId });
                q.Distinct().ToList().ForEach(i =>
                {
                    Filter = new FormFilterDto();
                    Filter.Filter = i.Filter;
                    Filter.FieldId = i.FieldId;
                    Filter.TypeId = i.TypeId;
                    Filter.FormId = i.FormId;
                    Filter.DataIndex = i.DataIndex;
                    Filter.Name = i.Name;
                    Filter.NameSql = i.RelaNameFieldIds;
                    Filter.RelaTable = i.RelaFormId;
                    Filter.Type = i.Type;
                    Filter.IsReverse = i.IsReverse ?? false;
                    Filter.DataType = i.DataType;
                    Filter.RelaType = i.RelaType;
                    Filter.RelaFieldId = i.RelaFieldId;
                    Filter.FormDetailId = i.Id;
                    Filter.FormVisId = i.FormVisibilityId;
                    list.Add(Filter);
                });
            }
            return list;
        }

        /// <summary>
        /// 根据FormId获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<Entities.FormVisibility> QryALLByFormIdList(string FormId, string UserId, List<int> roleIds)
        {
            List<Entities.FormVisibility> list = new List<Entities.FormVisibility>();
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibility
                        //.Where(a => !string.IsNullOrEmpty(a.VisibleGroup) || !string.IsNullOrEmpty(a.VisibleUsers))
                    join b in db.FormVisibilityDetail on a.Id equals b.FormVisibilityId into d
                    from g in d.DefaultIfEmpty()
                    where a.FormId == FormId
                    orderby a.Id
                    select new
                    {
                        a.Id,
                        a.FormId,
                        a.Name,
                        a.VisibleGroup,
                        a.VisibleUsers,
                        a.IsDefault,
                        a.OrderNo,
                        FID = g == null ? 0 : g.Id,
                        FieldId = g == null ? "" : g.FieldId,
                        Filter = g == null ? "" : g.Filter,
                        TypeId = g == null ? "" : g.TypeId,
                        FormVisibilityId = g == null ? 0 : g.FormVisibilityId,
                        DataType = g == null ? "" : g.DataType,
                        IsReverse = g == null ? false : g.IsReverse,
                        GridRowColor = g == null ? "" : g.GridRowColor
                    };

            Entities.FormVisibility formVisibility = null;
            if (q != null)
            {
                ArrayList arrayList = new ArrayList();
                //var qry = q.Distinct().ToList().AsEnumerable().Where(a => (!string.IsNullOrEmpty(a.VisibleUsers) && a.VisibleUsers.Split(',').ToList().Contains(UserId)) || (!string.IsNullOrEmpty(a.VisibleGroup) && a.VisibleGroup.Split(',').ToList().Intersect(roleIds).Count() > 0));
                q.Distinct().ToList().ForEach(i =>
                {
                    if (arrayList.IndexOf(i.Id) < 0)
                    {
                        formVisibility = new Entities.FormVisibility();
                        formVisibility.FormId = i.FormId;
                        formVisibility.Id = i.Id;
                        formVisibility.Name = i.Name;
                        formVisibility.VisibleGroup = i.VisibleGroup;
                        formVisibility.VisibleUsers = i.VisibleUsers;
                        formVisibility.IsDefault = i.IsDefault;
                        formVisibility.OrderNo = i.OrderNo;
                        var b = q.ToList().Where(a => a.FormVisibilityId == i.Id);
                        if (b != null)
                        {
                            b.ToList().ForEach(d =>
                            {
                                if (formVisibility.FormVisibilityDetails == null) formVisibility.FormVisibilityDetails = new List<Entities.FormVisibilityDetail>();
                                formVisibility.FormVisibilityDetails.Add(new Entities.FormVisibilityDetail()
                                {
                                    FormVisibilityId = d.FormVisibilityId,
                                    TypeId = d.TypeId,
                                    FieldId = d.FieldId,
                                    Filter = d.Filter,
                                    Id = d.FID,
                                    IsReverse = d.IsReverse,
                                    DataType = d.DataType,
                                    GridRowColor = d.GridRowColor
                                });
                            });
                        }
                        arrayList.Add(i.Id);
                        list.Add(formVisibility);
                    }
                });
            }
            return list;
        }
        /// <summary>
        /// 根据Id获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public string QryALLByIdToJson(long Id, string UserId, List<int> roleIds)
        {
            string Str = "", DetailStr = "";
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibility
                        //.Where(a => !string.IsNullOrEmpty(a.VisibleGroup) || !string.IsNullOrEmpty(a.VisibleUsers))
                    join b in db.FormVisibilityDetail on a.Id equals b.FormVisibilityId
                    into d
                    from g in d.DefaultIfEmpty()
                    join k in db.FormField on g.FieldId equals k.Id into c
                    from e in c.DefaultIfEmpty()
                    where a.Id == Id
                    select new
                    {
                        a.Id,
                        a.FormId,
                        a.Name,
                        a.VisibleGroup,
                        a.VisibleUsers,
                        FID = g == null ? 0 : g.Id,
                        FieldId = g == null ? "" : g.FieldId,
                        Filter = g == null ? "" : g.Filter,
                        TypeId = g == null ? "" : g.TypeId,
                        FormVisibilityId = g == null ? 0 : g.FormVisibilityId,
                        FieldName = e == null ? "" : e.Name
                    };

            if (q != null)
            {
                ArrayList arrayList = new ArrayList();
                q.Distinct().ToList().ForEach(i =>
                {
                    if (arrayList.IndexOf(i.Id) < 0)
                    {
                        var b = q.ToList().Where(a => a.FormVisibilityId == i.Id);
                        Str += ",{ \"FormId\":\"" + i.FormId + "\",";
                        Str += " \"Id\":\"" + i.Id + "\",";
                        Str += " \"Name\":\"" + i.Name + "\",";
                        Str += " \"VisibleGroup\":\"" + i.VisibleGroup + "\",";
                        Str += " \"VisibleUsers\":\"" + i.VisibleUsers + "\",";

                        DetailStr = "";
                        if (b != null)
                        {
                            b.ToList().ForEach(d =>
                            {
                                DetailStr += ",{ \"FormVisibilityId\":\"" + d.FormVisibilityId + "\",";
                                DetailStr += "\"TypeId\":\"" + d.TypeId + "\",";
                                DetailStr += "\"FieldId\":\"" + d.FieldId + "\",";
                                DetailStr += "\"Filter\":\"" + d.Filter + "\",";
                                DetailStr += "\"Id\":\"" + d.FID + "\",";
                                DetailStr += "\"FieldName\":\"" + d.FieldName + "\"}";
                            });
                            if (!string.IsNullOrEmpty(DetailStr)) DetailStr = DetailStr.Substring(1, DetailStr.Length - 1);
                        }
                        Str += " \"FormVisibilityDetailDto\":[" + DetailStr + "]";
                        Str += "}";
                        arrayList.Add(i.Id);
                    }
                });
            }
            if (!string.IsNullOrEmpty(Str)) Str = Str.Substring(1, Str.Length - 1);
            Str = "[" + Str + "]";
            return Str;
        }

        /// <summary>
        /// 根据Id获取表单相关行，列数据权限
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<Entities.FormVisibility> QryALLByIdList(long Id, long UserId, List<int> roleIds)
        {
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibility
                    join b in db.FormVisibilityDetail on a.Id equals b.FormVisibilityId
                    join ur in db.FormVisibilityUserRole on a.Id equals ur.FormVisibilityId
                    where a.Id == Id && (ur.UserId == UserId || roleIds.Contains(ur.RoleId.Value))
                    select a;

            // q.Distinct().ToList().ForEach(i =>
            // {
            //     if (arrayList.IndexOf(i.Id) < 0)
            //     {
            //         formVisibility = new Entities.FormVisibility();
            //         formVisibility.FormId = i.FormId;
            //         formVisibility.Id = i.Id;
            //         formVisibility.Name = i.Name;
            //         formVisibility.VisibleGroup = i.VisibleGroup;
            //         formVisibility.VisibleUsers = i.VisibleUsers;
            //         var b = q.ToList().Where(a => a.FormVisibilityId == i.Id);
            //         if (b != null)
            //         {
            //             b.ToList().ForEach(d =>
            //             {
            //                 if (formVisibility.FormVisibilityDetails == null) formVisibility.FormVisibilityDetails = new List<Entities.FormVisibilityDetail>();
            //                 formVisibility.FormVisibilityDetails.Add(new Entities.FormVisibilityDetail()
            //                 {
            //                     FormVisibilityId = d.FormVisibilityId,
            //                     TypeId = d.TypeId,
            //                     FieldId = d.FieldId,
            //                     Filter = d.Filter,
            //                     Id = d.FID,
            //                     GridRowColor = d.GridRowColor
            //                 });
            //             });
            //         }
            //         arrayList.Add(i.Id);
            //         list.Add(formVisibility);
            //     }
            // });
            return q.Distinct().ToList();
        }



        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        /// <param name="FormId">表单Id</param>
        /// <returns></returns>
        public List<Entities.FormVisibilityDetail> QryFormVisDetailList(List<long> VisIds, string FormId, long UserId, List<int> roleIds)
        {
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibilityDetail
                    join b in db.FormVisibility on a.FormVisibilityId equals b.Id
                    join c in db.FormVisibilityUserRole on b.Id equals c.FormVisibilityId
                    where VisIds.Contains(b.Id) && b.FormId == FormId && (c.UserId == UserId || roleIds.Contains(c.RoleId.Value))
                    select a;


            return q.ToList();
        }

        /// <summary>
        /// 根据FormVisibility表Id获取明细
        /// </summary>
        ///<param name="VisIds">可见范围主键集合</param>
        ///<param name="FormId">表单Id</param>
        ///<param name="TypeId">1：系统标签  2：用户标签</param>
        ///<param name="listType">90:隐藏列  81:升序 82:降序</param>
        /// <returns></returns>
        public List<Entities.FormVisibilityDetail> QryFormVisDetailList(List<long> VisIds, string FormId, List<int?> TypeId, List<string> listType, long UserId, List<int> roleIds)
        {
            if (VisIds == null) VisIds = new List<long>();
            if (roleIds == null) roleIds = new List<int>();
            AIOServiceDbContext db = this.Context;
            var q = from a in db.FormVisibilityDetail
                    join b in db.FormVisibility on a.FormVisibilityId equals b.Id
                    join c in db.FormVisibilityUserRole on b.Id equals c.FormVisibilityId
                    where ((b.FormId == FormId) && listType.Contains(a.TypeId) && (c.UserId == UserId || roleIds.Contains(c.RoleId.Value)) && (VisIds.Contains(b.Id) || TypeId.Contains(b.TypeId)))
                    select a;
            //string UID = UserId.ToString();
            //var qry = q.Distinct().ToList().AsEnumerable().Where(g => (g.b.TypeId == 1 && ((!string.IsNullOrEmpty(g.b.VisibleUsers) && g.b.VisibleUsers.Split(',').ToList().Contains(UID)) || (!string.IsNullOrEmpty(g.b.VisibleGroup))) && g.b.VisibleGroup.Split(',').ToList().Intersect(roleIds).Count() > 0) || (g.b.TypeId == 2 && (g.b.CreatorUserId != null && g.b.CreatorUserId == UserId)));//用户标签根据当前登录用户筛选，系统标签根据指派的用户或组
            // q.Distinct().ToList().ForEach(item =>
            // {
            //     formVisibilityDetail.Add(new Entities.FormVisibilityDetail()
            //     {
            //         Id = item.a.Id,
            //         FieldId = item.a.FieldId,
            //         Filter = item.a.Filter,
            //         FormVisibilityId = item.a.FormVisibilityId,
            //         TypeId = item.a.TypeId,
            //         DataType = item.a.DataType,
            //         IsReverse = item.a.IsReverse,
            //         GridRowColor = item.a.GridRowColor
            //     }
            //     );
            // });

            return q.ToList();
        }


        /// <summary>
        /// 根据TypeId获取表单相关行，列数据权限,（系统标签对创建人显示）
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="TypeId">标签类型  1:系统标签 2:用户标签</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<Entities.FormVisibility> QryALLList(string FormId, int TypeId, long UserId, List<int> roleIds)
        {
            // List<Entities.FormVisibility> list = new List<Entities.FormVisibility>();
            // AIOServiceDbContext db = this.Context;
            // var q = from a in db.FormVisibility
            //         join b in db.FormVisibilityDetail on a.Id equals b.FormVisibilityId
            //         join ur in db.FormVisibilityUserRole on a.Id equals ur.VisibilityId
            //         where a.TypeId == TypeId && a.FormId == FormId && (ur.UserId == UserId || roleIds.Contains(ur.RoleId.Value))
            //         select a;
            return GetAllIncluding(i => i.FormVisibilityDetails, i => i.FormVisibilityUserRoles).Where(i => i.FormId == FormId
             && i.TypeId == TypeId && (i.FormVisibilityUserRoles.Exists(ur => ur.CreatorUserId == UserId))).Distinct().ToList();
        }


        /// <summary>
        /// 获取隐藏列
        /// </summary>
        /// <param name="FormId">表单ID</param>
        /// <param name="listIds">ID集合</param>
        /// <param name="UserId">当前登录用户</param>
        /// <param name="roleIds">当前登录用户所在的组</param>
        /// <returns></returns>
        public List<Entities.FormVisibilityDetail> QryVisFields(string FormId, List<long> listIds, long UserId, List<int> roleIds)
        {
            AIOServiceDbContext db = this.Context;
            var q = from b in db.FormVisibilityDetail
                    join a in db.FormVisibility on b.FormVisibilityId equals a.Id
                    join c in db.FormVisibilityUserRole on a.Id equals c.FormVisibilityId
                    where (a.FormId == FormId && b.TypeId == "90" && listIds.Contains(a.Id) && (c.UserId == UserId || roleIds.Contains(c.RoleId.Value)))
                    select b;
            return q.Distinct().ToList();
        }
        /// <summary>
        /// 查询表单的数据标签明细条件
        /// </summary>
        /// <param name="type">1-系统标签，2用户标签</param>
        /// <param name="formId"></param>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public List<FormVisibilityDetail> QryVisbilityDetail(int type, string formId, long userId, List<int> roleIds, int? tenantId)
        {
            var ctx = this.Context;
            var qry = from d in ctx.FormVisibilityDetail
                      join v in ctx.FormVisibility on d.FormVisibilityId equals v.Id
                      join ur in ctx.FormVisibilityUserRole on d.FormVisibilityId equals ur.FormVisibilityId
                      where v.FormId == formId && v.TypeId == type && (ur.UserId == userId || roleIds.Contains(ur.RoleId.Value))
                      select d;
            return qry.Distinct().ToList();
        }
        /// <summary>
        /// 查询表单的数据标签明细条件
        /// </summary>
        /// <param name="type">1-系统标签，2用户标签</param>
        /// <param name="formIds"></param>
        /// <param name="userId"></param>
        /// <param name="roleIds"></param>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public List<FormVisibilityDetail> QryVisbilityDetail(int type, List<string> formIds, long userId, List<int> roleIds, int? tenantId)
        {
            var ctx = this.Context;
            var qry = from d in ctx.FormVisibilityDetail
                      join v in ctx.FormVisibility on d.FormVisibilityId equals v.Id
                      join ur in ctx.FormVisibilityUserRole on d.FormVisibilityId equals ur.FormVisibilityId
                      where formIds.Contains(v.FormId) && v.TypeId == type && (ur.UserId == userId || roleIds.Contains(ur.RoleId.Value))
                      select d;
            return qry.Distinct().ToList();
        }
        public List<VisibilityDetail> QryVisbility(int type, List<string> formIds, long userId, List<int> roleIds)
        {
            var ctx = this.Context;
            var qry = from d in ctx.FormVisibilityDetail
                      join v in ctx.FormVisibility on d.FormVisibilityId equals v.Id
                      join ur in ctx.FormVisibilityUserRole on d.FormVisibilityId equals ur.FormVisibilityId
                      where formIds.Contains(v.FormId) && v.TypeId == type && (ur.UserId == userId || roleIds.Contains(ur.RoleId.Value))
                      select new
                      {
                          v.FormId,
                          d.DataType,
                          d.FieldId,
                          d.Filter,
                          d.FormVisibilityId,
                          d.GridRowColor,
                          d.Id,
                          d.IsReverse,
                          d.TypeId
                      };
            List<VisibilityDetail> vis = new List<VisibilityDetail>();
            qry.ToList().ForEach((i) =>
            {
                vis.Add(new VisibilityDetail()
                {
                    Id = i.Id,
                    FormId = i.FormId,
                    FormVisibilityId = i.FormVisibilityId,
                    FieldId = i.FieldId,
                    Filter = i.Filter,
                    TypeId = i.TypeId,
                    IsReverse = i.IsReverse.HasValue ? i.IsReverse.Value : false,
                    DataType = i.DataType,
                    GridRowColor = i.GridRowColor,
                });
            });
            return vis;
        }
    }
}
