using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
    /// <summary>
    /// 自定义交互界面
    /// 用户可自定义实现查询界面、数据维护界面、报表展示界面的任意拼接，实现系统界面的高度自定义。
    /// </summary>
    [AutoMap(typeof(Entities.AioView))]
    public class AioViewDto : EntityDto<string>
    {
        public AioViewDto()
        {
            AioViewPartDtos = new List<AioViewPartDto>();
        }
        public string Id { get; set; }             //布局编号
        public string Name { get; set; }            //布局简称
        public int LayoutType { get; set; }         //1-表格布局、2-流式布局
        public long? CreatorUserId { get; set; }    //创建用户
        public DateTime? CreationTime { get; set; } //创建时间
        public string ImgPath { get; set; }         //图片路径
        public string Description { get; set; }     //描述
        public List<AioViewPartDto> AioViewPartDtos { get; set; }
    }
}
