using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService
{
   public class FormImportInputDto
    {
        public string FormId { get; set; }    //添加数据的表单
        public string FilePath { get; set; }  //导入的Excel文件路径
        public long? UserId { get; set; }   //操作用户
        public int? TenantId { get; set; }  //操作租户
    }
}
