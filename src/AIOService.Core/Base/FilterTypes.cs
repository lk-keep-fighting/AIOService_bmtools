public enum FilterTypes
{
    /// <summary>
    /// 关联显示值模糊查询
    /// </summary>
    ValueLike = 0,
    /// <summary>
    /// 通过Id=精准查询
    /// </summary>
    Id = 1,
    /// <summary>
    /// 区间查询，介于begin和end之间的num条数据
    /// 传一个值，按大于等于做条件；传两个值按第一个大于等于，第二个小于等于做条件
    /// </summary>
    ValueRange = 20,
    /// <summary>
    /// 大于等于begin值的num条数据
    /// </summary>
    ValueLarge = 21,   
    /// <summary>
    /// 小于等于end值的num条数据
    /// </summary>
    ValueSmall = 22,
    /// <summary>
    /// 隐藏列
    /// </summary>
    HideColumn =90,
    /// <summary>
    /// 不可用
    /// </summary>
    DoNotUse=-1
}