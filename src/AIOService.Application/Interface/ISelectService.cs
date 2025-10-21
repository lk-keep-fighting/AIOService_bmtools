using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Interface
{
    /// <summary>
    /// 选择服务接口
    /// </summary>
    /// <typeparam name="TSelectDto">选择项Dto</typeparam>
    public interface ISelectService<TSelectDto>
    {
        /// <summary>
        /// 获取可选择的数据列表
        /// </summary>
        /// <param name="qryStr">筛选字符串</param>
        /// <param name="topNum">获取符合条件的数据数量</param>
        /// <returns></returns>
        List<TSelectDto> GetSelectList(string pId, string qryStr, int topNum);
    }
}
