using System.Collections.Generic;
using System.Linq;
using AIOService.Dto;

namespace AIOService.Core.FormEngine.Extension
{
    public static class FormAndField
    {
        /// <summary>
        /// 根据传入dataIndex获取field传输对象
        /// 传入的dataIndex有可能是已通过mapping转换的字段，在这里统一解析
        /// 先解析mapping，再解析dataIndex
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="dataIndexOrMapping"></param>
        /// <returns></returns>
        public static FormFieldDto FindByDataIndexOrMapping(this List<FormFieldDto> fields, string dataIndexOrMapping)
        {
            var f = fields.FirstOrDefault(i => i.Mapping?.ToLower() == dataIndexOrMapping.ToLower());
            if (f == null) f = fields.FirstOrDefault(i => i.DataIndex.ToLower() == dataIndexOrMapping.ToLower());
            if (f == null) f = fields.FirstOrDefault(i => (i.DataIndex.ToLower() + "_key") == dataIndexOrMapping.ToLower());
            return f;
        }
    }
}
