using System;
using System.Collections.Generic;
using System.Text;

namespace AIOService.Dto
{
    public class FormRelaTableDto
    {
        public string FormId { get; set; }
        public string FormName { get; set; }
        public string ForeignKey { get; set; }
        public int OrderNo { get; set; }
        public int Type { get; set; }    //1：表示正常_id关联   2：表示通过配置外键关联关系，关联数据（这种情况是通过FormForeignKeys表配置关联的）。如果二者都存在，那么以配置外键关联关系为准
        public List<string> RelaFormFieldId { get; set; }
    }
}
