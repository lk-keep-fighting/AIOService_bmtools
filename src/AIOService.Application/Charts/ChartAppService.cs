using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using AIOService.Dto;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using AIOService.Authorization;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services;
using AIOService.PageStore.Pages;
using AIOService.ChartStore.Charts;

namespace AIOService.Charts
{
    /// <summary>
    /// 图表管理服务
    /// </summary>
    public class ChartAppService : AIOServiceAppServiceBase, IChartAppService
    {
        IRepository<AioChart, string> _chartRepository;

        public ChartAppService(
            IRepository<AioChart, string> chartRepository
            )
        {
            _chartRepository = chartRepository;
        }

        public ChartDto Create(ChartDto input)
        {
            if (string.IsNullOrEmpty(input.Id)) input.Id = Guid.NewGuid().ToString();
            var entity = ObjectMapper.Map<AioChart>(input);
            return ObjectMapper.Map<ChartDto>(_chartRepository.Insert(entity));
        }

        public void Delete(EntityDto<string> input)
        {
            _chartRepository.Delete(input.Id);
        }

        public ChartDto Get(EntityDto<string> input)
        {
            var entity = _chartRepository.Get(input.Id);
            return ObjectMapper.Map<ChartDto>(entity);
        }

        public PagedResultDto<ChartDto> GetAll(PagedAndSortedResultRequestDto input)
        {
            var l = _chartRepository.GetAll().OrderBy(i => i.Name);
            // .OrderBy(i => input.Sorting).Skip(input.SkipCount);
            var res = new PagedResultDto<ChartDto>(l.Count(), ObjectMapper.Map<List<ChartDto>>(l.Skip(input.SkipCount).Take(input.MaxResultCount).ToList()));
            return res;
        }
        /// <summary>
        /// 根据绑定的数据源获取所有图表
        /// 可称之为同源图表
        /// 在早期版本中，数据源即为formId
        /// 后期将新增数据源表丰富数据源的管理，兼容更多数据源类型
        /// </summary>
        /// <param name="dataSrcId"></param>
        /// <returns></returns>
        public PagedResultDto<ChartDto> GetAllByDataSrc(string dataSrcId)
        {
            var l = _chartRepository.GetAll().Where(i => i.DataSrcId == dataSrcId);
            var res = new PagedResultDto<ChartDto>(l.Count(), ObjectMapper.Map<List<ChartDto>>(l.ToList()));
            return res;
        }

        public ChartDto Update(ChartDto input)
        {
            return ObjectMapper.Map<ChartDto>(_chartRepository.Update(ObjectMapper.Map<AioChart>(input)));
        }
    }
}
