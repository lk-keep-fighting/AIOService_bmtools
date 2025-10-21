using System;
namespace AIOService.Base
{
    public class VisibleDetailType
    {
        public const string 模糊查询 = "0";
        public const string 精准查询 = "10";
        public const string 区间查询 = "20";
        public const string 小于 = "21";
        public const string 大于 = "22";
        public const string 排序 = "80";
        public const string 隐藏列 = "90";
    }
}
