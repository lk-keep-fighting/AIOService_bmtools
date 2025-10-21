using System;
using System.Collections.Generic;
using System.Text;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Dto;
using AIOService.Entities;
using AIOService.IRepositories;
using System.Linq;
using AIOService.Core.FormEngine;
using Newtonsoft.Json;
using Abp.Domain.Uow;
using AIOService.Authorization;
using Abp.Application.Services.Dto;
using Newtonsoft.Json.Linq;

namespace AIOService.DataQuery
{
    public class ShareAppService : AIOServiceAppServiceBase, IShareAppService
    {
        IRepository<AioDataShare, string> _repAioDataShare;
        IFormDataRepository _dataRepository;
        DataFilter _dataFilter;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public ShareAppService(IRepository<AioDataShare, string> repAioDataShare, DataFilter dataFilter,
        IFormDataRepository dataRepository, IUnitOfWorkManager unitOfWorkManager
        )
        {
            _repAioDataShare = repAioDataShare;
            _dataFilter = dataFilter;
            _dataRepository = dataRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }

        /// <summary>
        /// 创建
        /// </summary>
        public ShareQryInput Create(ShareDto input)
        {
            if (input == null) throw new UserFriendlyException("未获取到有效参数");
            try
            {
                AioDataShare aioDataShare = new AioDataShare();
                aioDataShare.Id = Guid.NewGuid().ToString();
                aioDataShare.CreationTime = DateTime.Now;
                aioDataShare.CreatorUserId = AbpSession.UserId ?? 0;
                aioDataShare.FormId = input.FormId;
                aioDataShare.Filters = input.Filters;
                aioDataShare.TenantId = AbpSession.TenantId ?? 0;
                aioDataShare.TopRow = input.TopRow == 0 ? 10000 : input.TopRow;
                aioDataShare.ModifierUserId = AbpSession.UserId ?? 0;
                aioDataShare.ModificationTime = DateTime.Now;
                if (input.DataIds != null && input.DataIds.Length > 0)
                {

                    foreach (string dataId in input.DataIds)
                        aioDataShare.DataIds += dataId + ",";
                    aioDataShare.DataIds = aioDataShare.DataIds.Substring(0, aioDataShare.DataIds.Length - 1);
                }
                if (input.RelaFormIds != null)
                {
                    foreach (string rfId in input.RelaFormIds)
                    {
                        aioDataShare.RelaFormIds += rfId + ",";
                    }
                    if (!string.IsNullOrEmpty(aioDataShare.RelaFormIds)) aioDataShare.RelaFormIds = aioDataShare.RelaFormIds.Substring(input.RelaFormIds.Length - 1, 1);
                }
                var entity = _repAioDataShare.Insert(aioDataShare);
                if (entity == null) throw new UserFriendlyException("创建失败！");
                else return new ShareQryInput()
                {
                    TenantId = AbpSession.TenantId,
                    Id = entity.Id
                };
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("创建异常：" + ex.Message);
            }
        }
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public PagedDataWithFieldDto ShareQuery(ShareQryInput input)
        {
            if (input == null) throw new UserFriendlyException("未获取到相关参数！");
            if (input.TenantId == null) throw new UserFriendlyException("请传递租户！");
            PagedDataWithFieldDto pdwfd = null;
            List<string> DataIds = new List<string>();
            try
            {
                //工作单元，当不登录的情况下，使用_unitOfWorkManager.Current.SetTenantId(input.TenantId)方法传递租户，不然无法使用ef自带方法获取数据，前提类继承了IMayHaveTenant
                using (_unitOfWorkManager.Current.SetTenantId(input.TenantId))
                {
                    var aioDataShare = _repAioDataShare.FirstOrDefault(i => i.Id == input.Id);

                    if (aioDataShare != null)
                    {
                        AuthInfoDto auth = new AuthInfoDto();
                        auth.UserId = aioDataShare.CreatorUserId;
                        auth.TenantId = aioDataShare.TenantId;

                        if (!string.IsNullOrEmpty(aioDataShare.DataIds)) DataIds = aioDataShare.DataIds.Split(",").ToList();
                        AbpSession.Use(input.TenantId, aioDataShare.CreatorUserId);
                        List<QryColumn> qcList = new List<QryColumn>();
                        if (!string.IsNullOrEmpty(aioDataShare.Filters))
                        {
                            var qryColumn = JsonConvert.DeserializeObject<List<PubQryColumn>>(aioDataShare.Filters);
                            foreach (PubQryColumn pqc in qryColumn)
                            {
                                if (!string.IsNullOrEmpty(pqc.Type))
                                    pqc.Type = pqc.Type.ToString() == "sort" ? "Sort" : "Filter";
                                qcList.Add(new QryColumn()
                                {
                                    Id = pqc.Id,
                                    DataType = pqc.DataType,
                                    ForeignFormId = pqc.ForeignFormId,
                                    IsReverse = pqc.IsReverse,
                                    LableType = pqc.Type,
                                    OrderNo = pqc.OrderNo,
                                    QryType = pqc.QryType,
                                    Value = pqc.Filter
                                });
                            }
                        }
                        pdwfd = _dataFilter.QueryAndReturnField(new QryFormDataInput()
                        {
                            PageSize = aioDataShare.TopRow,
                            PageNumber = 1,
                            FormId = aioDataShare.FormId,
                            Ids = DataIds,
                            ColumnList = qcList
                        }, auth);
                    }
                }

            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("获取分享异常：" + ex.Message);
            }
            return pdwfd;
        }

        /// <summary>
        /// 查询分页数据，无权限认证
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public PagedResultWithStatisticsDto<JObject> Query(QryFormDataInput input)
        {
            var list = _dataFilter.Query(input, new AuthInfoDto() { RoleIds = new List<int>() });
            return list;
        }

        public bool Exist(DataFilterDto input)
        {
            var cnt = _dataFilter.CountFilterData(input, new AuthInfoDto() { RoleIds = new List<int>() });
            return cnt > 0;
        }
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="Id"></param>
        public void EntityDelete(string Id)
        {
            try
            {
                if (_dataRepository.ApiDeleteForm("AioDataShare", " Id='" + Id + "'", AbpSession.TenantId) <= 0)
                {
                    throw new UserFriendlyException("删除失败");
                }
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException("删除异常：" + ex.Message);
            }
        }
    }
}
