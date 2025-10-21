using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using AIOService.PageStore.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AIOService.AppStore.Apps
{
    [AutoMap(typeof(AioMenu))]
    public class AioMenuDto : EntityDto<string>
    {

        [Required]
        public string Name { get; set; }
        public string Path { get; set; }
        public string Icon { get; set; }
        public string PId { get; set; }
        [Required]
        public string AppId { get; set; }
        public AioApp AioApp { get; set; }
        // 菜单指向的界面，当前全部是Form，通过Form判断再跳转
        public string ViewId { get; set; }
        public int ViewType { get; set; }
        public AioMenuType Type { get; set; }
        public Form FormEntity { get; set; }
        public string PageId { get; set; }
        /// <summary>
        /// 页面实体，当type=1时通过viewId加载
        /// </summary>
        /// <value></value>
        // public AioPage PageEntity { get; set; }
        /// <summary>
        /// 排序编号
        /// </summary>
        public int OrderNo { get; set; }

        /// <summary>
        /// 打开模式，是否在新窗口打开
        /// </summary>
        public int Target { get; set; }
        public string TargetContainer { get; set; }
        /// <summary>
        /// 菜单编号，用于前端鉴权
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 子菜单
        /// </summary>
        /// <value></value>
        public List<AioMenuDto> SubMenus { get; set; }
    }
}
