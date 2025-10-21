using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class SyncDataInput
    {
        public SyncDataInput()
        {
            ProjectId = "0";
        }
        /// <summary>
        /// 分类
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string TypeId { get; set; }
        /// <summary>
        /// 所属往来单位
        /// </summary>
        public List<string> ExecIdList { get; set; }
        /// <summary>
        /// 最后修改日期
        /// </summary>
        public DateTime LastModifyTime { get; set; }
        public string ProjectId { get; set; }
    }
}
