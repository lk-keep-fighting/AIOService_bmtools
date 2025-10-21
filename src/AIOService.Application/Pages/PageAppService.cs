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
using Abp.UI;

namespace AIOService.Pages
{
    /// <summary>
    /// 页面管理服务
    /// </summary>
    public class PageAppService : AIOServiceAppServiceBase, IPageAppService
    {
        IRepository<AioPage, string> _pageRepository;
        IRepository<AioPageArea, string> _pageAreaRepository;
        IRepository<AioChart, string> _chartRepository;

        public PageAppService(
            IRepository<AioPage, string> pageRepository,
            IRepository<AioPageArea, string> pageAreaRepository,
            IRepository<AioChart, string> chartRepository
            )
        {
            _pageRepository = pageRepository;
            _pageAreaRepository = pageAreaRepository;
            _chartRepository = chartRepository;
        }

        public PageDto Create(PageDto input)
        {
            if (string.IsNullOrEmpty(input.Id)) input.Id = Guid.NewGuid().ToString();
            var pageEntity = ObjectMapper.Map<AioPage>(input);
            return ObjectMapper.Map<PageDto>(_pageRepository.Insert(pageEntity));
        }

        public void Delete(EntityDto<string> input)
        {
            _pageRepository.Delete(input.Id);
        }

        public PageDto Get(EntityDto<string> input)
        {
            var entity = _pageRepository.FirstOrDefault(input.Id);
            if (entity == null) throw new UserFriendlyException(404, "请求的页面不存在!");
            return ObjectMapper.Map<PageDto>(entity);
        }
        /// <summary>
        /// 获取页面及页面区域完整信息
        /// </summary>
        /// <param name="pageId"></param>
        /// <returns></returns>
        public PageDto GetPageAndAreas(string id)
        {
            var entity = _pageRepository.Get(id);
            var areas = _pageAreaRepository.GetAll().Where(i => i.PageId == id).ToList();
            List<PageAreaDto> areaDtos = ObjectMapper.Map<List<PageAreaDto>>(areas);
            var pageDto = ObjectMapper.Map<PageDto>(entity);
            // foreach (var item in areaDtos)
            // {
            //     switch (item.Render)
            //     {
            //         case PageAreaRenderConst.chart:
            //             item.ChartDto = ObjectMapper.Map<ChartDto>(_chartRepository.FirstOrDefault(i => i.Id == item.RenderConfig));
            //             break;
            //         case "":
            //             break;
            //         default:
            //             break;
            //     }
            // }
            pageDto.PageAreaDtos = areaDtos;
            return pageDto;
        }

        public PagedResultDto<PageDto> GetAll(QueryPageInput input)
        {
            var l = _pageRepository.GetAll();
            if (!string.IsNullOrEmpty(input.Render)) l = l.Where(i => i.Render == input.Render);
            l = string.IsNullOrEmpty(input.Sorting) ? l.OrderByDescending(x => x.LastModificationTime).OrderByDescending(x => x.CreationTime) : l.OrderBy(x => input.Sorting);
            var res = new PagedResultDto<PageDto>(l.Count(), ObjectMapper.Map<List<PageDto>>(l.Skip(input.SkipCount).Take(input.MaxResultCount).ToList()));
            // var res = GetPagedResultDto<PageDto, AioPage>(l, input);
            return res;
        }

        public PageDto Update(PageDto input)
        {
            var res = _pageRepository.Update(input.Id,
              i =>
              {
                  i.Code = input.Code == null ? i.Code : input.Code;
                  i.ImgUrl = input.ImgUrl == null ? i.ImgUrl : input.ImgUrl;
                  i.Render = input.Render == null ? i.Render : input.Render;//防止漏传导致丢失页面引擎配置
                  i.RenderConfig = input.RenderConfig == null ? i.RenderConfig : input.RenderConfig;
                  i.Name = input.Name == null ? i.Name : input.Name;
                  i.Version = input.Version == null ? i.Name : input.Name;
                  i.Memo = input.Memo == null ? i.Memo : input.Memo;
              }

              );
            return ObjectMapper.Map<PageDto>(res);
        }
        /// <summary>
        /// 更新页面布局参数，X，Y，W，H
        /// </summary>
        /// <param name="areaDtos"></param>
        public void UpdateAreaLayout(List<PageAreaDto> areaDtos)
        {
            foreach (var item in areaDtos)
            {
                _pageAreaRepository.Update(item.Id, i =>
                {
                    i.X = item.X;
                    i.Y = item.Y;
                    i.W = item.W;
                    i.H = item.H;
                });
            }
        }
        /// <summary>
        /// 添加区块
        /// </summary>
        /// <param name="areaId"></param>
        public void AddArea(PageAreaDto dto)
        {
            var entity = ObjectMapper.Map<AioPageArea>(dto);
            _pageAreaRepository.Insert(entity);
        }

        public PageAreaDto GetArea(EntityDto<string> input)
        {
            var entity = _pageAreaRepository.FirstOrDefault(input.Id);
            return ObjectMapper.Map<PageAreaDto>(entity);
        }
        public PageAreaDto UpdateAreaInfo(PageAreaDto input)
        {

            var res = _pageAreaRepository.Update(input.Id, i =>
               {
                   i.Name = input.Name;
                   i.Render = input.Render;
                   i.RenderConfig = input.RenderConfig;
                   i.Memo = input.Memo;
               });
            return ObjectMapper.Map<PageAreaDto>(res);
        }
        /// <summary>
        /// 删除区块
        /// </summary>
        /// <param name="areaId"></param>
        public void DeleteArea(string id)
        {
            _pageAreaRepository.Delete(id);
        }
    }
}
