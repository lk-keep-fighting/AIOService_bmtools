using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Forms.Dto
{
    /// <summary>
    /// 可见范围筛选类型
    /// </summary>
    public enum VisibilityType
    {
        /// <summary>
        /// 模糊查询
        /// </summary>
        模糊查询 = 0,
        /// <summary>
        /// 精准查询
        /// </summary>
        精准查询 = 10,
        /// <summary>
        /// 大于begin值的num条数据
        /// </summary>
        区间查询_开始 = 21,
        /// <summary>
        /// 小于end值的num条数据
        /// </summary>
        区间查询_截至 = 22,
        ///// <summary>
        ///// 正向筛选
        ///// </summary>
        //正向筛选 = 1,

        ///// <summary>
        ///// 反向筛选
        ///// </summary>
        //反向筛选 = 2,

        /// <summary>
        /// 隐藏列
        /// </summary>
        隐藏列 = 90
    }
}
