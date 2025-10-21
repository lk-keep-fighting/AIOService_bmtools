using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.UI;
using AIOService.Entities;
using AIOService.IRepositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
    /// <summary>
    /// 自定义交互界面
    /// </summary>
    public class AioViewAppService : AIOServiceAppServiceBase, IAioViewAppService
    {
        IRepository<AioView, string> _viewRepository;
        public AioViewAppService(IRepository<AioView, string> viewRepository)
        {
            _viewRepository = viewRepository;
        }

        /// <summary>
        /// 用户可自定义实现查询界面、数据维护界面、报表展示界面的任意拼接，实现系统界面的高度自定义。
        /// </summary>
        /// <param name="input">主表，明细</param>
        /// <returns>true,false</returns>
        // [HttpPost]
        // public bool CreateList(AioViewDto input)
        // {
        //     if (input == null)
        //     {
        //         throw new UserFriendlyException(string.Format("未获取到参数值！"));
        //     }
        //     AioView view = new AioView();
        //     view.Id = Guid.NewGuid().ToString();
        //     view.CreationTime = DateTime.Now;
        //     view.CreatorUserId = AbpSession.UserId ?? 0;
        //     view.LayoutType = input.LayoutType;
        //     view.Name = input.Name;
        //     view.ImgPath = input.ImgPath;
        //     view.AioViewParts = ObjectMapper.Map<List<AioViewPart>>(input.AioViewPartDtos);
        //     var result = _viewRepository.Create(view, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         throw new UserFriendlyException(string.Format("添加失败！"));
        //     }
        //     return true;
        // }
        /// <summary>
        /// 批量添加明细
        /// </summary>
        /// <param name="input">明细</param>
        /// <returns>true,false</returns>
        // public bool CreateDetails(List<AioViewPartDto> input)
        // {
        //     if (input != null && input.Count == 0)
        //     {
        //         throw new UserFriendlyException(string.Format("未获取到参数值!"));
        //     }
        //     var result = _viewRepository.CreateDetalist(ObjectMapper.Map<List<Entities.AioViewPart>>(input), AbpSession.TenantId);
        //     if (!result)
        //     {
        //         throw new UserFriendlyException(string.Format("添加失败！"));
        //     }
        //     return true;
        // }
        /// <summary>
        /// 表单列，行可见范围；主表，明细批量更新。明细不传值，则只添加主表
        /// </summary>
        /// <param name="input">主表,明细</param>
        /// <returns></returns>
        // public bool ModifyList(AioViewDto input)
        // {
        //     if (input == null || string.IsNullOrEmpty(input.Id))
        //     {
        //         throw new UserFriendlyException(string.Format("未获取到参数值！"));
        //     }
        //     Entities.AioView sys_View = new AioView();
        //     sys_View.Id = input.Id;
        //     sys_View.LayoutType = input.LayoutType;
        //     sys_View.ImgPath = input.ImgPath;
        //     sys_View.Name = input.Name;
        //     sys_View.AioViewParts = ObjectMapper.Map<List<Entities.AioViewPart>>(input.AioViewPartDtos);
        //     var result = _viewRepository.ModifyList(sys_View, AbpSession.TenantId);
        //     if (!result)
        //     {
        //         throw new UserFriendlyException(string.Format("修改失败！"));
        //     }
        //     return true;
        // }
        /// <summary>
        /// 批量删除主单+明细
        /// </summary>
        /// <param name="input">主表，主键ID集合</param>
        /// <returns>true,fasle</returns>
        // [HttpPost]
        // public void Delete(List<string> IdLists)
        // {
        //     if (IdLists == null || IdLists.Count == 0)
        //     {
        //         throw new UserFriendlyException(string.Format("未接收的参数值！"));
        //     }
        //     if (!_viewRepository.Delete(IdLists))
        //     {
        //         throw new UserFriendlyException(string.Format("删除失败！"));
        //     }
        //     //return true;
        // }
        /// <summary>
        /// 批量删除明细
        /// </summary>
        /// <param name="IdLists">明细主键集合</param>
        /// <returns>true,false</returns>
        // [HttpPost]
        // public void DeleteDetails(List<int> IdLists)
        // {
        //     if (IdLists == null || IdLists.Count == 0)
        //     {
        //         throw new UserFriendlyException(string.Format("未接收的参数值！"));
        //     }
        //     if (!_viewRepository.DeleteDetails(IdLists))
        //     {
        //         throw new UserFriendlyException(string.Format("批量删除失败！"));
        //     }
        //     //  return true;
        // }
        /// <summary>
        /// 获取全部自定义交互界面信息
        /// </summary>
        /// <returns></returns>
        // public List<AioView> QryAll()
        // {
        //     return _viewRepository.QryALLList(AbpSession.UserId, AbpSession.TenantId);
        // }
        /// <summary>
        /// 根据值获取单个自定义交互界面信息
        /// </summary>
        /// <returns></returns>
        // public AioView QryEntity(EntityDto<string> input)
        // {
        //     return _viewRepository.QryALLById(input.Id, AbpSession.TenantId);
        // }

        public AioView Get(string id)
        {
            return _viewRepository.Get(id);
        }

    }
}
