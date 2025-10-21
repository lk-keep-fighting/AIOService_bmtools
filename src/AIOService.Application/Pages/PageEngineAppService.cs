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

namespace AIOService.Pages
{
    /// <summary>
    /// 页面管理服务
    /// </summary>
    public class PageEngineAppService : AIOServiceAppServiceBase, IPageEngineAppService
    {
        IRepository<PageEngine, string> _pageEngineRepository;
        public PageEngineAppService(
            IRepository<PageEngine, string> pageEngineRepository
            )
        {
            _pageEngineRepository = pageEngineRepository;
        }

        public PageEngineDto Create(PageEngineDto input)
        {
            if (string.IsNullOrEmpty(input.Id)) input.Id = Guid.NewGuid().ToString();
            var entity = ObjectMapper.Map<PageEngine>(input);
            return ObjectMapper.Map<PageEngineDto>(_pageEngineRepository.Insert(entity));
        }

        public void Delete(EntityDto<string> input)
        {
            _pageEngineRepository.Delete(input.Id);
        }

        public PageEngineDto Get(EntityDto<string> input)
        {
            var entity = _pageEngineRepository.Get(input.Id);
            return ObjectMapper.Map<PageEngineDto>(entity);
        }

        public PagedResultDto<PageEngineDto> GetAll(PagedAndSortedResultRequestDto input)
        {
            var l = _pageEngineRepository.GetAll();
            
            l = string.IsNullOrEmpty(input.Sorting) ? l.OrderByDescending(x => x.Code).OrderByDescending(x => x.Name) : l.OrderBy(x => input.Sorting);
            var res = new PagedResultDto<PageEngineDto>(l.Count(), ObjectMapper.Map<List<PageEngineDto>>(l.Skip(input.SkipCount).Take(input.MaxResultCount).ToList()));
            // var res = GetPagedResultDto<PageEngineDto, PageEngine>(l, input);

            return res;
        }

        public PageEngineDto Update(PageEngineDto input)
        {
            return ObjectMapper.Map<PageEngineDto>(_pageEngineRepository.Update(ObjectMapper.Map<PageEngine>(input)));
        }
    }
}
