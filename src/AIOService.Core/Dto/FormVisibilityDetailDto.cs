using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using AIOService.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    /// <summary>
    /// 自定义表单字段信息
    /// </summary>
    [AutoMap(typeof(FormVisibilityDetail))]
    public class FormVisibilityDetailDto : EntityDto
    {
        public int? FormVisibilityId { get; set; }
        public string FieldId { get; set; }
        public string FieldName { get; set; }
        public string Filter { get; set; }
        public string TypeId { get; set; }   //0:模糊查询 10:精准查询 21:区间查询_开始 22:区间查询_截至   81:升序 82:降序  90:隐藏
        public bool IsReverse { get; set; }   //是否反向
        public string DataType { get; set; }
        public string GridRowColor { get; set; }   //表格行背景颜色
    }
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
