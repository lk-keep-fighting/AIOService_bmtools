using System;

namespace AIOService.Core.Dto
{
    public class DefaultValueConfig
    {
        public DefaultValueConfig()
        {
            Type = -1;
        }
        /// <summary>
        /// -1-没有默认值，0-默认值，1-计算字段，2-取本表字段值，3-取本表关联字段的其他值
        /// </summary>
        /// <value></value>
        public int Type { get; set; }
        public string Value { get; set; }
    }
}
