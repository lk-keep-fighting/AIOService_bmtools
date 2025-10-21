using AIOService.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.DataQuery
{
   public class PubQryColumn
    {
        /// <summary>
        /// FormField列编号
        /// </summary>
        public string Id { get; set; }
        ///// <summary>
        ///// 2：根据（FormForeignKeys配置）的关联关系查找表记录信息。其它：正常业务查询
        ///// </summary>
        //public int Type { get; set; }
        /// <summary>
        /// 当Type=2时，此值必传，外关联表的FormId
        /// </summary>
        public string ForeignFormId { get; set; }
        /// <summary>
        /// 列值，当Type=2时，此值必传，外关联表主键字段对应的值
        /// </summary>
        public List<string> Filter { get; set; }  //
        /// <summary>
        /// Sort:排序，Filter:过滤值
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 是否反向取补集数据，即正向或反向筛选
        /// </summary>
        public bool IsReverse { get; set; }
        /// <summary>
        /// 查询方式
        /// </summary>
        /// <value></value>
        public FilterTypes QryType { get; set; }
        /// <summary>
        /// 日期查询类型（DT:日期,YY:年,MM:月,WW:周,DD:日）
        /// </summary>
        public DataTypes DataType { get; set; }
        /// <summary>
        /// 排序执行秩序
        /// </summary>
        /// <value></value>
        public int OrderNo { get; set; }  /*执行排序*/
        /// <summary>
        /// 时间戳，同步时用。正常表格查询此字段不用传值，QryFormDataInput类中FormTypes=F3时，检测此值
        /// </summary>
        public string timeStamp { get; set; }
    }
}
