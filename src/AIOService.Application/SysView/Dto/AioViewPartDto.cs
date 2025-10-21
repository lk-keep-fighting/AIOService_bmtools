using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
    [AutoMap(typeof(AioViewPart))]
    public class AioViewPartDto: EntityDto
    {
        public string VId { get; set; }              //布局编号
        public int Row { get; set; }                //行号
        public int Col { get; set; }           //列号
        public string ComponentId { get; set; }   //组件编号
        public string Pars { get; set; }         //组件展示补充参数，Json
        public string Height { get; set; }
        public string Width { get; set; }
    }
}
