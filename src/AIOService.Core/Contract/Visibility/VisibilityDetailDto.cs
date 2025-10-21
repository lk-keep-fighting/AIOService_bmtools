
using Abp.AutoMapper;
using AIOService.Entities;

namespace AIOService.VisibilityStore.Visibility
{
    [AutoMap(typeof(FormVisibilityDetail))]
    public class VisibilityDetail
    {
        public long Id { get; set; }
        public string FormId { get; set; }
        public long FormVisibilityId { get; set; }
        // [ForeignKey("FormVisibilityId")]
        // public FormVisibility FormVisibilityEntity { get; set; }
        public string FieldId { get; set; }    //字段ID
        public string Filter { get; set; }   //（筛选值）
        /// <summary>
        /// 0-模糊查询
        ///10-精准查询
        ///20-区间查询，介于begin和end之间的num条数据
        ///21-大于begin值的num条数据
        ///22-小于end值的num条数据
        ///80--排序
        /// 90-隐藏列
        /// </summary>
        public string TypeId { get; set; }   //（筛选类型：值筛选、反向值筛选）)
        public bool IsReverse { get; set; }  //是否反向取补集数据，即正向或反向筛选
        public string DataType { get; set; } //文本、数字、时间、日期、天、周、月、年
        public string GridRowColor { get; set; }  //表格行背景颜色，颜色要变，同时字体颜色也要变（通常为白色）
    }
}